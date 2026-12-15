using Hammerhead.Server.DTOs.Project;
using Hammerhead.Server.Data;
using Hammerhead.Server.Errors;
using Hammerhead.Server.Helpers.ImageHelper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Hammerhead.Server.Entities;
using DbImage = Hammerhead.Server.Entities.Image;


namespace Hammerhead.Server.Services;

public class ProjectService(
    HammerheadDbContext hammerheadDbContext,
    ImageInspector imageInspector) : IProjectService
{
    private readonly HammerheadDbContext _db = hammerheadDbContext;
    private readonly ImageInspector _imageInspector = imageInspector;

    #region Project
    public async Task<IEnumerable<ProjectResponseDto>> GetListProjectsAsync(CancellationToken cancellationToken = default)
    {
        Dictionary<int, string> statusNames = await GetStatusDictionaryAsync(cancellationToken);
        Dictionary<int, List<int>> tagIdsByProjectId = await GetProjectToTagsDictionaryAsync(cancellationToken);

        var projects = await _db.Projects
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return projects
            .Select(project => new ProjectResponseDto(
                project.ProjectId,
                project.Name,
                project.Description,
                project.StatusId,
                statusNames.GetValueOrDefault(project.StatusId, "Unknown"),
                tagIdsByProjectId.GetValueOrDefault(project.ProjectId, new List<int>())))
            .ToList();
    }

    public async Task<ProjectResponseDto?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .Where(p => p.ProjectId == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            return null;
        }

        string statusName = await GetStatusNameByIdAsync(project.StatusId, cancellationToken);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId, cancellationToken);

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds);
    }

    public Task<bool> ProjectExistsAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return _db.Projects.AnyAsync(project => project.ProjectId == projectId, cancellationToken);
    }

    public async Task<ProjectResponseDto> CreateProjectAsync(
        ProjectRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        ArgumentNullException.ThrowIfNull(request.TagIds);
        var requestedTagIds = request.TagIds.Distinct().ToList();
        await EnsureProjectReferencesExistAsync(
            request.StatusId,
            requestedTagIds,
            cancellationToken);

        var project = new Project()
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            StatusId = request.StatusId
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        AddProjectTagRelations(project.ProjectId, requestedTagIds);
        await _db.SaveChangesAsync(cancellationToken);

        string statusName = await GetStatusNameByIdAsync(project.StatusId, cancellationToken);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds
        );
    }

    public async Task<ProjectResponseDto?> UpdateProjectAsync(
        int projectId,
        ProjectRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var project = await _db.Projects.FirstOrDefaultAsync(
            p => p.ProjectId == projectId,
            cancellationToken);

        if (project is null)
        {
            return null;
        }

        ArgumentNullException.ThrowIfNull(request.TagIds);
        var requestedTagIds = request.TagIds.Distinct().ToList();
        await EnsureProjectReferencesExistAsync(
            request.StatusId,
            requestedTagIds,
            cancellationToken);

        project.Name = request.Name.Trim();
        project.Description = request.Description.Trim();
        project.StatusId = request.StatusId;

        await _db.SaveChangesAsync(cancellationToken);

        await _db.ProjectTagRelations
            .Where(relation => relation.ProjectId == project.ProjectId)
            .ExecuteDeleteAsync(cancellationToken);
        AddProjectTagRelations(project.ProjectId, requestedTagIds);
        await _db.SaveChangesAsync(cancellationToken);

        string statusName = await GetStatusNameByIdAsync(project.StatusId, cancellationToken);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds
        );
    }

    public async Task<bool> DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        await _db.ProjectTagRelations
            .Where(relation => relation.ProjectId == id)
            .ExecuteDeleteAsync(cancellationToken);

        await _db.Images
            .Where(image => image.ProjectId == id)
            .ExecuteDeleteAsync(cancellationToken);

        int rowsAffected = await _db.Projects
            .Where(p => p.ProjectId == id)
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return rowsAffected > 0;
    }
    #endregion

    #region Image
    public async Task<IEnumerable<ImageResponseDto>> GetListImagesByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        return await _db.Images
            .AsNoTracking()
            .Where(i => i.ProjectId == projectId)
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.ImageId)
            .Select(i => new ImageResponseDto(
                i.ImageId,
                i.ProjectId,
                i.ContentType,
                i.OriginalFileName,
                i.ByteLength,
                i.IsPrimary))
            .ToListAsync(cancellationToken);
    }

    public async Task<ImageResponseDto> GetImageByIdAsync(
        int projectId,
        int imageId,
        CancellationToken cancellationToken = default)
    {
        return await _db.Images
            .AsNoTracking()
            .Where(image => image.ProjectId == projectId && image.ImageId == imageId)
            .Select(image => new ImageResponseDto(
                image.ImageId,
                image.ProjectId,
                image.ContentType,
                image.OriginalFileName,
                image.ByteLength,
                image.IsPrimary))
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ApiException(404, "Image not found.");
    }

    public async Task<ImageContent> GetImageContentAsync(
        int projectId,
        int imageId,
        CancellationToken cancellationToken = default)
    {
        return await _db.Images
            .AsNoTracking()
            .Where(image => image.ProjectId == projectId && image.ImageId == imageId)
            .Select(image => new ImageContent(image.Data, image.ContentType))
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ApiException(404, "Image not found.");
    }

    public async Task<ImageResponseDto> CreateImageAsync(
        int projectId,
        UploadImageRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        var file = request.File
            ?? throw new ApiException(400, "File is required.");

        if (file.Length == 0 || file.Length > ImagePolicy.MaxBytes)
        {
            throw new ApiException(400, "Image must contain 1 byte to 5 MiB.");
        }

        await using var input = file.OpenReadStream();
        await using var output = new MemoryStream();
        var buffer = new byte[81920];

        while (true)
        {
            int read = await input.ReadAsync(buffer.AsMemory(), cancellationToken);
            if (read == 0)
            {
                break;
            }

            if (output.Length + read > ImagePolicy.MaxBytes)
            {
                throw new ApiException(400, "Image exceeds 5 MiB.");
            }

            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        var storedImage = await _imageInspector.InspectImageAsync(
            output.ToArray(),
            file.FileName,
            cancellationToken);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        if (request.IsPrimary)
        {
            var existingPrimaryImages = await _db.Images
                .Where(image => image.ProjectId == projectId && image.IsPrimary)
                .ToListAsync(cancellationToken);

            foreach (var existingImage in existingPrimaryImages)
            {
                existingImage.IsPrimary = false;
            }

            if (existingPrimaryImages.Count > 0)
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        var image = new DbImage
        {
            ProjectId = projectId,
            Data = storedImage.Data,
            ContentType = storedImage.ContentType,
            OriginalFileName = storedImage.OriginalFileName,
            ByteLength = storedImage.Data.LongLength,
            IsPrimary = request.IsPrimary
        };

        _db.Images.Add(image);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException sqliteException
                && sqliteException.SqliteExtendedErrorCode == 2067)
        {
            throw new ApiException(409, "Primary image changed concurrently; refresh and retry.");
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException sqliteException
                && sqliteException.SqliteExtendedErrorCode == 787)
        {
            throw new ApiException(404, "Project not found.");
        }

        return ToImageResponse(image);
    }

    public async Task<ImageResponseDto> UpdateImageAsync(
        int projectId,
        int imageId,
        UpdateImageRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var image = await _db.Images
            .SingleOrDefaultAsync(
                currentImage => currentImage.ProjectId == projectId && currentImage.ImageId == imageId,
                cancellationToken)
            ?? throw new ApiException(404, "Image not found.");

        if (request.IsPrimary && !image.IsPrimary)
        {
            var previousPrimaryImages = await _db.Images
                .Where(currentImage => currentImage.ProjectId == projectId
                    && currentImage.IsPrimary
                    && currentImage.ImageId != imageId)
                .ToListAsync(cancellationToken);

            foreach (var previousImage in previousPrimaryImages)
            {
                previousImage.IsPrimary = false;
            }

            if (previousPrimaryImages.Count > 0)
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        image.IsPrimary = request.IsPrimary;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException sqliteException
                && sqliteException.SqliteExtendedErrorCode == 2067)
        {
            throw new ApiException(409, "Primary image changed concurrently; refresh and retry.");
        }

        return ToImageResponse(image);
    }

    public async Task DeleteImageAsync(
        int projectId,
        int imageId,
        CancellationToken cancellationToken = default)
    {
        var image = await _db.Images
            .SingleOrDefaultAsync(
                currentImage => currentImage.ProjectId == projectId && currentImage.ImageId == imageId,
                cancellationToken)
            ?? throw new ApiException(404, "Image not found.");

        _db.Images.Remove(image);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureProjectExistsAsync(int projectId, CancellationToken cancellationToken)
    {
        if (!await _db.Projects.AnyAsync(project => project.ProjectId == projectId, cancellationToken))
        {
            throw new ApiException(404, "Project not found.");
        }
    }

    private async Task EnsureProjectReferencesExistAsync(
        int statusId,
        IReadOnlyCollection<int> tagIds,
        CancellationToken cancellationToken)
    {
        if (!await _db.Statuses.AnyAsync(status => status.StatusId == statusId, cancellationToken))
        {
            throw new ApiException(400, "StatusId does not identify an existing status.");
        }

        int existingTagCount = await _db.Tags
            .CountAsync(tag => tagIds.Contains(tag.TagId), cancellationToken);
        if (existingTagCount != tagIds.Count)
        {
            throw new ApiException(400, "One or more tag IDs are invalid.");
        }
    }

    private static ImageResponseDto ToImageResponse(DbImage image)
    {
        return new ImageResponseDto(
            image.ImageId,
            image.ProjectId,
            image.ContentType,
            image.OriginalFileName,
            image.ByteLength,
            image.IsPrimary);
    }
    #endregion

    #region Status
    public async Task<IEnumerable<StatusResponseDto>> GetListStatusesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _db.Statuses
            .AsNoTracking()
            .Select(s => new StatusResponseDto(s.StatusId, s.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<StatusResponseDto?> GetStatusByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _db.Statuses
            .AsNoTracking()
            .Where(s => s.StatusId == id)
            .Select(s => new StatusResponseDto(s.StatusId, s.Name))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<StatusResponseDto> CreateStatusAsync(
        StatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var status = new Status
        {
            Name = request.Name.Trim()
        };

        _db.Statuses.Add(status);
        await _db.SaveChangesAsync(cancellationToken);

        return new StatusResponseDto(status.StatusId, status.Name);
    }

    public async Task<StatusResponseDto?> UpdateStatusAsync(
        int statusId,
        StatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var status = await _db.Statuses
            .FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);

        if (status is null)
        {
            return null;
        }

        status.Name = request.Name.Trim();

        await _db.SaveChangesAsync(cancellationToken);

        return new StatusResponseDto(status.StatusId, status.Name);
    }

    public async Task<bool> DeleteStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        bool statusInUse = await _db.Projects
            .AnyAsync(project => project.StatusId == id, cancellationToken);
        if (statusInUse)
        {
            throw new ApiException(409, "A status assigned to a project cannot be deleted.");
        }

        int rowsAffected;
        try
        {
            rowsAffected = await _db.Statuses
                .Where(s => s.StatusId == id)
                .ExecuteDeleteAsync(cancellationToken);
        }
        catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == 787)
        {
            throw new ApiException(409, "A status assigned to a project cannot be deleted.");
        }

        return rowsAffected > 0;
    }
    #endregion

    #region Tag
    public async Task<IEnumerable<TagResponseDto>> GetListTagsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _db.Tags
            .AsNoTracking()
            .Select(t => new TagResponseDto(t.TagId, t.Name, t.Description))
            .ToListAsync(cancellationToken);
    }

    public async Task<TagResponseDto?> GetTagByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _db.Tags
            .AsNoTracking()
            .Where(t => t.TagId == id)
            .Select(t => new TagResponseDto(t.TagId, t.Name, t.Description))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TagResponseDto> CreateTagAsync(
        TagRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var tag = new Tag
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        _db.Tags.Add(tag);
        await _db.SaveChangesAsync(cancellationToken);

        return new TagResponseDto(tag.TagId, tag.Name, tag.Description);
    }

    public async Task<TagResponseDto?> UpdateTagAsync(
        int tagId,
        TagRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var tag = await _db.Tags
            .FirstOrDefaultAsync(t => t.TagId == tagId, cancellationToken);

        if (tag is null)
        {
            return null;
        }

        tag.Name = request.Name.Trim();
        tag.Description = request.Description?.Trim();

        await _db.SaveChangesAsync(cancellationToken);

        return new TagResponseDto(tag.TagId, tag.Name, tag.Description);
    }

    public async Task<bool> DeleteTagAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        await _db.ProjectTagRelations
            .Where(relation => relation.TagId == id)
            .ExecuteDeleteAsync(cancellationToken);

        int rowsAffected = await _db.Tags
            .Where(t => t.TagId == id)
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return rowsAffected > 0;
    }
    #endregion

    #region Relations
    public async Task<List<int>> GetTagIdsByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        return await _db.ProjectTagRelations
            .AsNoTracking()
            .Where(ptr => ptr.ProjectId == projectId)
            .Select(ptr => ptr.TagId)
            .ToListAsync(cancellationToken);
    }

    public async Task SetProjectTagsAsync(
        int projectId,
        IReadOnlyCollection<int> tagIds,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        if (tagIds is null)
        {
            throw new ApiException(400, "A tag ID list is required.");
        }

        await EnsureProjectExistsAsync(projectId, cancellationToken);

        var distinctTagIds = tagIds.Distinct().ToList();
        int existingTagCount = await _db.Tags
            .CountAsync(tag => distinctTagIds.Contains(tag.TagId), cancellationToken);

        if (existingTagCount != distinctTagIds.Count)
        {
            throw new ApiException(400, "One or more tag IDs are invalid.");
        }

        await _db.ProjectTagRelations
            .Where(relation => relation.ProjectId == projectId)
            .ExecuteDeleteAsync(cancellationToken);

        AddProjectTagRelations(projectId, distinctTagIds);
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
    #endregion

    #region Private Helpers
    private void AddProjectTagRelations(int projectId, List<int> tagIds)
    {
        var relations = tagIds.Select(tagId => new ProjectTagRelation
        {
            ProjectId = projectId,
            TagId = tagId
        }).ToList();

        _db.ProjectTagRelations.AddRange(relations);
    }

    private async Task<Dictionary<int, string>> GetStatusDictionaryAsync(CancellationToken cancellationToken)
    {
        return await _db.Statuses
            .AsNoTracking()
            .ToDictionaryAsync(s => s.StatusId, s => s.Name, cancellationToken);
    }

    private async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken)
    {
        var status = await _db.Statuses
            .AsNoTracking()
            .Where(s => s.StatusId == statusId)
            .FirstOrDefaultAsync(cancellationToken);
        
        return status?.Name ?? "Unknown";
    }

    private async Task<Dictionary<int, List<int>>> GetProjectToTagsDictionaryAsync(
        CancellationToken cancellationToken)
    {
        Dictionary<int, List<int>> projectToTags = new Dictionary<int, List<int>>();
        var allRelations = await _db.ProjectTagRelations
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var rel in allRelations)
        {
            if (!projectToTags.TryGetValue(rel.ProjectId, out var currentTags))
            {
                currentTags = new List<int>();
                projectToTags.Add(rel.ProjectId, currentTags);
            }

            currentTags.Add(rel.TagId);
        }
        return projectToTags;
    }
    #endregion
}