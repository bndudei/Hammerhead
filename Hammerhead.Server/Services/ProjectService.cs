using Hammerhead.Server.DTOs.Project;
using Hammerhead.Server.Data;
using Microsoft.EntityFrameworkCore;
using Hammerhead.Server.Entities;


namespace Hammerhead.Server.Services;

public class ProjectService(HammerheadDbContext hammerheadDbContext) : IProjectService
{
    private readonly HammerheadDbContext _db = hammerheadDbContext;

    #region Project
    public async Task<IEnumerable<ProjectResponseDto>> GetListProjectsAsync()
    {
        Dictionary<int, string> statusNames = await GetStatusDictionaryAsync();
        Dictionary<int, List<int>> tagIdsByProjectId = await GetProjectToTagsDictionaryAsync();

        var projects = await _db.Projects
            .AsNoTracking()
            .ToListAsync();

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

    public async Task<ProjectResponseDto?> GetProjectByIdAsync(int id)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .Where(p => p.ProjectId == id)
            .FirstOrDefaultAsync();

        if (project is null)
        {
            return null;
        }

        string statusName = await GetStatusNameByIdAsync(project.StatusId);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId);

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds);
    }

    public Task<bool> ProjectExistsAsync(int projectId)
    {
        return _db.Projects.AnyAsync(project => project.ProjectId == projectId);
    }

    public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectRequestDto request)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var project = new Project()
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            StatusId = request.StatusId
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        AddProjectTagRelations(project.ProjectId, request.TagIds);
        await _db.SaveChangesAsync();

        string statusName = await GetStatusNameByIdAsync(project.StatusId);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId);
        await transaction.CommitAsync();

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds
        );
    }

    public async Task<ProjectResponseDto?> UpdateProjectAsync(UpdateProjectRequestDto request)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == request.ProjectId);

        if (project is null)
        {
            return null;
        }

        project.Name = request.Name.Trim();
        project.Description = request.Description.Trim();
        project.StatusId = request.StatusId;

        await _db.SaveChangesAsync();

        await _db.ProjectTagRelations
            .Where(relation => relation.ProjectId == project.ProjectId)
            .ExecuteDeleteAsync();
        AddProjectTagRelations(project.ProjectId, request.TagIds);
        await _db.SaveChangesAsync();

        string statusName = await GetStatusNameByIdAsync(project.StatusId);
        List<int> tagIds = await GetTagIdsByProjectIdAsync(project.ProjectId);
        await transaction.CommitAsync();

        return new ProjectResponseDto(
            project.ProjectId,
            project.Name,
            project.Description,
            project.StatusId,
            statusName,
            tagIds
        );
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _db.ProjectTagRelations
            .Where(relation => relation.ProjectId == id)
            .ExecuteDeleteAsync();

        int rowsAffected = await _db.Projects
            .Where(p => p.ProjectId == id)
            .ExecuteDeleteAsync();

        await transaction.CommitAsync();
        return rowsAffected > 0;
    }
    #endregion

    #region Image
    public async Task<IEnumerable<ImageResponseDto>> GetListImagesAsync()
    {
        return await _db.Images
            .AsNoTracking()
            .Select(i => new ImageResponseDto(i.ImageId, i.ProjectId, i.FilePath, i.IsPrimary))
            .ToListAsync();
    }

    public async Task<IEnumerable<ImageResponseDto>> GetListImagesByProjectIdAsync(int projectId)
    {
        return await _db.Images
            .AsNoTracking()
            .Where(i => i.ProjectId == projectId)
            .Select(i => new ImageResponseDto(i.ImageId, i.ProjectId, i.FilePath, i.IsPrimary))
            .ToListAsync();
    }

    public async Task<ImageResponseDto?> GetImageByIdAsync(int id)
    {
        return await _db.Images
            .AsNoTracking()
            .Where(i => i.ImageId == id)
            .Select(i => new ImageResponseDto(i.ImageId, i.ProjectId, i.FilePath, i.IsPrimary))
            .FirstOrDefaultAsync();
    }

    public async Task<ImageResponseDto> CreateImageAsync(CreateImageRequestDto request)
    {
        var image = new Image
        {
            ProjectId = request.ProjectId,
            FilePath = request.FilePath.Trim(),
            IsPrimary = request.IsPrimary
        };

        _db.Images.Add(image);
        await _db.SaveChangesAsync();

        return new ImageResponseDto(image.ImageId, image.ProjectId, image.FilePath, image.IsPrimary);
    }

    public async Task<ImageResponseDto?> UpdateImageAsync(UpdateImageRequestDto request)
    {
        var image = await _db.Images
            .FirstOrDefaultAsync(i => i.ImageId == request.ImageId);

        if (image is null)
        {
            return null;
        }

        image.ProjectId = request.ProjectId;
        image.FilePath = request.FilePath.Trim();
        image.IsPrimary = request.IsPrimary;

        await _db.SaveChangesAsync();

        return new ImageResponseDto(image.ImageId, image.ProjectId, image.FilePath, image.IsPrimary);
    }

    public async Task<bool> DeleteImageAsync(int id)
    {
        int rowsAffected = await _db.Images
            .Where(i => i.ImageId == id)
            .ExecuteDeleteAsync();

        return rowsAffected > 0;
    }
    #endregion

    #region Status
    public async Task<IEnumerable<StatusResponseDto>> GetListStatusesAsync()
    {
        return await _db.Statuses
            .AsNoTracking()
            .Select(s => new StatusResponseDto(s.StatusId, s.Name))
            .ToListAsync();
    }

    public async Task<StatusResponseDto?> GetStatusByIdAsync(int id)
    {
        return await _db.Statuses
            .AsNoTracking()
            .Where(s => s.StatusId == id)
            .Select(s => new StatusResponseDto(s.StatusId, s.Name))
            .FirstOrDefaultAsync();
    }

    public async Task<StatusResponseDto> CreateStatusAsync(CreateStatusRequestDto request)
    {
        var status = new Status
        {
            Name = request.Name.Trim()
        };

        _db.Statuses.Add(status);
        await _db.SaveChangesAsync();

        return new StatusResponseDto(status.StatusId, status.Name);
    }

    public async Task<StatusResponseDto?> UpdateStatusAsync(UpdateStatusRequestDto request)
    {
        var status = await _db.Statuses
            .FirstOrDefaultAsync(s => s.StatusId == request.StatusId);

        if (status is null)
        {
            return null;
        }

        status.Name = request.Name.Trim();

        await _db.SaveChangesAsync(); 

        return new StatusResponseDto(status.StatusId, status.Name);
    }

    public async Task<bool> DeleteStatusAsync(int id)
    {
        int rowsAffected = await _db.Statuses
            .Where(s => s.StatusId == id)
            .ExecuteDeleteAsync();

        return rowsAffected > 0;
    }
    #endregion

    #region Tag
    public async Task<IEnumerable<TagResponseDto>> GetListTagsAsync()
    {
        return await _db.Tags
            .AsNoTracking()
            .Select(t => new TagResponseDto(t.TagId, t.Name, t.Description))
            .ToListAsync();
    }

    public async Task<TagResponseDto?> GetTagByIdAsync(int id)
    {
        return await _db.Tags
            .AsNoTracking()
            .Where(t => t.TagId == id)
            .Select(t => new TagResponseDto(t.TagId, t.Name, t.Description))
            .FirstOrDefaultAsync();
    }

    public async Task<TagResponseDto> CreateTagAsync(CreateTagRequestDto request)
    {
        var tag = new Tag
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        _db.Tags.Add(tag);
        await _db.SaveChangesAsync();

        return new TagResponseDto(tag.TagId, tag.Name, tag.Description);
    }

    public async Task<TagResponseDto?> UpdateTagAsync(UpdateTagRequestDto request)
    {
        var tag = await _db.Tags
            .FirstOrDefaultAsync(t => t.TagId == request.TagId);

        if (tag is null)
        {
            return null;
        }

        tag.Name = request.Name.Trim();
        tag.Description = request.Description?.Trim();

        await _db.SaveChangesAsync(); 

        return new TagResponseDto(tag.TagId, tag.Name, tag.Description);
    }

    public async Task<bool> DeleteTagAsync(int id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _db.ProjectTagRelations
            .Where(relation => relation.TagId == id)
            .ExecuteDeleteAsync();

        int rowsAffected = await _db.Tags
            .Where(t => t.TagId == id)
            .ExecuteDeleteAsync();

        await transaction.CommitAsync();
        return rowsAffected > 0;
    }
    #endregion

    #region Relations
    public async Task<List<int>> GetTagIdsByProjectIdAsync(int projectId)
    {
        return await _db.ProjectTagRelations
            .AsNoTracking()
            .Where(ptr => ptr.ProjectId == projectId)
            .Select(ptr => ptr.TagId)
            .ToListAsync();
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

    private async Task<Dictionary<int, string>> GetStatusDictionaryAsync()
    {
        return await _db.Statuses
            .AsNoTracking()
            .ToDictionaryAsync(s => s.StatusId, s => s.Name);
    }

    private async Task<string> GetStatusNameByIdAsync(int statusId)
    {
        var status = await _db.Statuses
            .AsNoTracking()
            .Where(s => s.StatusId == statusId)
            .FirstOrDefaultAsync();
        
        return status?.Name ?? "Unknown";
    }

    private async Task<Dictionary<int, List<int>>> GetProjectToTagsDictionaryAsync()
    {
        Dictionary<int, List<int>> projectToTags = new Dictionary<int, List<int>>();
        var allRelations = await _db.ProjectTagRelations.AsNoTracking().ToListAsync();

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