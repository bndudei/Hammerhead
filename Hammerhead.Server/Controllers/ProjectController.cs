using Hammerhead.Server.DTOs.Project;
using Hammerhead.Server.Helpers.ImageHelper;
using Hammerhead.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hammerhead.Server.Controllers;

[ApiController]
[Route("api/projects")]
public sealed class ProjectController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProjectResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListProjects(CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetListProjectsAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = nameof(GetProjectById))]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(int id, CancellationToken cancellationToken)
    {
        var project = await projectService.GetProjectByIdAsync(id, cancellationToken);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProject(
        [FromBody] ProjectRequestDto projectRequest,
        CancellationToken cancellationToken)
    {
        var createdProject = await projectService.CreateProjectAsync(projectRequest, cancellationToken);
        return CreatedAtAction(
            nameof(GetProjectById),
            new { id = createdProject.ProjectId },
            createdProject);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateProject(
        int id,
        [FromBody] ProjectRequestDto projectRequest,
        CancellationToken cancellationToken)
    {
        var updatedProject = await projectService.UpdateProjectAsync(id, projectRequest, cancellationToken);
        return updatedProject is null ? NotFound() : Ok(updatedProject);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProject(int id, CancellationToken cancellationToken)
    {
        var deleted = await projectService.DeleteProjectAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{projectId:int}/images")]
    [ProducesResponseType(typeof(IEnumerable<ImageResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetListImagesByProjectId(
        int projectId,
        CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetListImagesByProjectIdAsync(projectId, cancellationToken));
    }

    [HttpGet("{projectId:int}/images/{imageId:int}", Name = nameof(GetImageById))]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImageById(
        int projectId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var image = await projectService.GetImageByIdAsync(projectId, imageId, cancellationToken);
        return Ok(image);
    }

    [HttpGet("{projectId:int}/images/{imageId:int}/content")]
    [Produces("image/jpeg", "image/png")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImageContent(
        int projectId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var content = await projectService.GetImageContentAsync(projectId, imageId, cancellationToken);
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "no-cache";
        return File(content.Data, content.ContentType);
    }

    [HttpPost("{projectId:int}/images")]
    [Authorize(Policy = "PortfolioAdmin")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImagePolicy.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImagePolicy.MaxRequestBytes)]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateImage(
        int projectId,
        [FromForm] UploadImageRequestDto imageRequest,
        CancellationToken cancellationToken)
    {
        var createdImage = await projectService.CreateImageAsync(projectId, imageRequest, cancellationToken);
        return CreatedAtAction(
            nameof(GetImageById),
            new { projectId, imageId = createdImage.ImageId },
            createdImage);
    }

    [HttpPatch("{projectId:int}/images/{imageId:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateImage(
        int projectId,
        int imageId,
        [FromBody] UpdateImageRequestDto imageRequest,
        CancellationToken cancellationToken)
    {
        var updatedImage = await projectService.UpdateImageAsync(
            projectId,
            imageId,
            imageRequest,
            cancellationToken);
        return Ok(updatedImage);
    }

    [HttpDelete("{projectId:int}/images/{imageId:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteImage(
        int projectId,
        int imageId,
        CancellationToken cancellationToken)
    {
        await projectService.DeleteImageAsync(projectId, imageId, cancellationToken);
        return NoContent();
    }

    [HttpGet("statuses")]
    [ProducesResponseType(typeof(IEnumerable<StatusResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListStatuses(CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetListStatusesAsync(cancellationToken));
    }

    [HttpGet("statuses/{id:int}", Name = nameof(GetStatusById))]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatusById(int id, CancellationToken cancellationToken)
    {
        var status = await projectService.GetStatusByIdAsync(id, cancellationToken);
        return status is null ? NotFound() : Ok(status);
    }

    [HttpPost("statuses")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateStatus(
        [FromBody] StatusRequestDto statusRequest,
        CancellationToken cancellationToken)
    {
        var createdStatus = await projectService.CreateStatusAsync(statusRequest, cancellationToken);
        return CreatedAtAction(
            nameof(GetStatusById),
            new { id = createdStatus.StatusId },
            createdStatus);
    }

    [HttpPut("statuses/{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] StatusRequestDto statusRequest,
        CancellationToken cancellationToken)
    {
        var updatedStatus = await projectService.UpdateStatusAsync(id, statusRequest, cancellationToken);
        return updatedStatus is null ? NotFound() : Ok(updatedStatus);
    }

    [HttpDelete("statuses/{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteStatus(int id, CancellationToken cancellationToken)
    {
        var deleted = await projectService.DeleteStatusAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("tags")]
    [ProducesResponseType(typeof(IEnumerable<TagResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListTags(CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetListTagsAsync(cancellationToken));
    }

    [HttpGet("tags/{id:int}", Name = nameof(GetTagById))]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTagById(int id, CancellationToken cancellationToken)
    {
        var tag = await projectService.GetTagByIdAsync(id, cancellationToken);
        return tag is null ? NotFound() : Ok(tag);
    }

    [HttpPost("tags")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateTag(
        [FromBody] TagRequestDto tagRequest,
        CancellationToken cancellationToken)
    {
        var createdTag = await projectService.CreateTagAsync(tagRequest, cancellationToken);
        return CreatedAtAction(
            nameof(GetTagById),
            new { id = createdTag.TagId },
            createdTag);
    }

    [HttpPut("tags/{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateTag(
        int id,
        [FromBody] TagRequestDto tagRequest,
        CancellationToken cancellationToken)
    {
        var updatedTag = await projectService.UpdateTagAsync(id, tagRequest, cancellationToken);
        return updatedTag is null ? NotFound() : Ok(updatedTag);
    }

    [HttpDelete("tags/{id:int}")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteTag(int id, CancellationToken cancellationToken)
    {
        var deleted = await projectService.DeleteTagAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPut("{projectId:int}/tags")]
    [Authorize(Policy = "PortfolioAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SetProjectTags(
        int projectId,
        [FromBody] List<int> tagIds,
        CancellationToken cancellationToken)
    {
        await projectService.SetProjectTagsAsync(projectId, tagIds, cancellationToken);
        return NoContent();
    }
}
