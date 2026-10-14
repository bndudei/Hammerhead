using Hammerhead.Server.DTOs.Project;

namespace Hammerhead.Server.Services;

public sealed record ImageContent(byte[] Data, string ContentType);

public interface IProjectService
{
    // Project
    Task<IEnumerable<ProjectResponseDto>> GetListProjectsAsync(CancellationToken cancellationToken = default);
    Task<ProjectResponseDto?> GetProjectByIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<bool> ProjectExistsAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto> CreateProjectAsync(ProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto?> UpdateProjectAsync(int projectId, ProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteProjectAsync(int projectId, CancellationToken cancellationToken = default);

    // Image
    Task<IEnumerable<ImageResponseDto>> GetListImagesByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ImageResponseDto> GetImageByIdAsync(int projectId, int imageId, CancellationToken cancellationToken = default);
    Task<ImageContent> GetImageContentAsync(int projectId, int imageId, CancellationToken cancellationToken = default);
    Task<ImageResponseDto> CreateImageAsync(int projectId, UploadImageRequestDto request, CancellationToken cancellationToken = default);
    Task<ImageResponseDto> UpdateImageAsync(int projectId, int imageId, UpdateImageRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteImageAsync(int projectId, int imageId, CancellationToken cancellationToken = default);

    // Status
    Task<IEnumerable<StatusResponseDto>> GetListStatusesAsync(CancellationToken cancellationToken = default);
    Task<StatusResponseDto?> GetStatusByIdAsync(int statusId, CancellationToken cancellationToken = default);
    Task<StatusResponseDto> CreateStatusAsync(StatusRequestDto request, CancellationToken cancellationToken = default);
    Task<StatusResponseDto?> UpdateStatusAsync(int statusId, StatusRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteStatusAsync(int statusId, CancellationToken cancellationToken = default);

    // Tag
    Task<IEnumerable<TagResponseDto>> GetListTagsAsync(CancellationToken cancellationToken = default);
    Task<TagResponseDto?> GetTagByIdAsync(int tagId, CancellationToken cancellationToken = default);
    Task<TagResponseDto> CreateTagAsync(TagRequestDto request, CancellationToken cancellationToken = default);
    Task<TagResponseDto?> UpdateTagAsync(int tagId, TagRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTagAsync(int tagId, CancellationToken cancellationToken = default);

    // Relations
    Task<List<int>> GetTagIdsByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task SetProjectTagsAsync(int projectId, IReadOnlyCollection<int> tagIds, CancellationToken cancellationToken = default);
}
