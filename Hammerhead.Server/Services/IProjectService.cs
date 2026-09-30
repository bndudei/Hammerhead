using Hammerhead.Server.DTOs.Project;

namespace Hammerhead.Server.Services;

public interface IProjectService
{
    // Project
    Task<IEnumerable<ProjectResponseDto>> GetListProjectsAsync();
    Task<ProjectResponseDto?> GetProjectByIdAsync(int projectId);
    Task<bool> ProjectExistsAsync(int projectId);
    Task<ProjectResponseDto> CreateProjectAsync(CreateProjectRequestDto request);
    Task<ProjectResponseDto?> UpdateProjectAsync(UpdateProjectRequestDto request);
    Task<bool> DeleteProjectAsync(int projectId);

    // Image
    Task<IEnumerable<ImageResponseDto>> GetListImagesAsync();
    Task<IEnumerable<ImageResponseDto>> GetListImagesByProjectIdAsync(int projectId);
    Task<ImageResponseDto?> GetImageByIdAsync(int imageId);
    Task<ImageResponseDto> CreateImageAsync(CreateImageRequestDto request);
    Task<ImageResponseDto?> UpdateImageAsync(UpdateImageRequestDto request);
    Task<bool> DeleteImageAsync(int imageId);

    // Status
    Task<IEnumerable<StatusResponseDto>> GetListStatusesAsync();
    Task<StatusResponseDto?> GetStatusByIdAsync(int statusId);
    Task<StatusResponseDto> CreateStatusAsync(CreateStatusRequestDto request);
    Task<StatusResponseDto?> UpdateStatusAsync(UpdateStatusRequestDto request);
    Task<bool> DeleteStatusAsync(int statusId);

    // Tag
    Task<IEnumerable<TagResponseDto>> GetListTagsAsync();
    Task<TagResponseDto?> GetTagByIdAsync(int tagId);
    Task<TagResponseDto> CreateTagAsync(CreateTagRequestDto request);
    Task<TagResponseDto?> UpdateTagAsync(UpdateTagRequestDto request);
    Task<bool> DeleteTagAsync(int tagId);

    // Relations
    Task<List<int>> GetTagIdsByProjectIdAsync(int projectId);
}
