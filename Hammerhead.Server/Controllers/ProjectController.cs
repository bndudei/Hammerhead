using Hammerhead.Server.Services;
using Hammerhead.Server.DTOs.Project;
using Microsoft.AspNetCore.Mvc;

namespace Hammerhead.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    #region Project

    [HttpGet("", Name = "GetListProjects")]
    [ProducesResponseType(typeof(List<ProjectResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListProjects()
    {
        var projects = await _projectService.GetListProjectsAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}", Name = "GetProjectById")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project is null)
        {
            return NotFound();
        }
        return Ok(project);
    }

    [HttpPost("", Name = "CreateProject")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequestDto projectRequest)
    {
        var createdProject = await _projectService.CreateProjectAsync(projectRequest);
        return CreatedAtAction(nameof(GetProjectById), new { id = createdProject.ProjectId }, createdProject);
    }

    [HttpPut("update",Name = "UpdateProject")]
    [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject([FromBody] UpdateProjectRequestDto projectRequest)
    {
        var updatedProject = await _projectService.UpdateProjectAsync(projectRequest);
        if (updatedProject is null)
        {
            return NotFound();
        }
        return Ok(updatedProject);
    }

    [HttpDelete("{id:int}", Name = "DeleteProject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var deleted = await _projectService.DeleteProjectAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    #endregion

    #region Image

    [HttpGet("images",Name = "GetListImages")]
    [ProducesResponseType(typeof(List<ImageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListImages()
    {
        var images = await _projectService.GetListImagesAsync();
        return Ok(images);
    }

    [HttpGet("{projectId:int}/images", Name = "GetListImagesByProjectId")]
    [ProducesResponseType(typeof(List<ImageResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetListImagesByProjectId(int projectId)
    {
        if (!await _projectService.ProjectExistsAsync(projectId))
        {
            return NotFound();
        }

        var images = await _projectService.GetListImagesByProjectIdAsync(projectId);
        return Ok(images);
    }

    [HttpGet("images/{id:int}", Name = "GetImageById")]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImageById(int id)
    {
        var image = await _projectService.GetImageByIdAsync(id);
        if (image is null)
        {
            return NotFound();
        }
        return Ok(image);
    }

    [HttpPost("images", Name = "CreateImage")]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateImage([FromBody] CreateImageRequestDto imageRequest)
    {
        var createdImage = await _projectService.CreateImageAsync(imageRequest);
        return CreatedAtAction(nameof(GetImageById), new { id = createdImage.ImageId }, createdImage);
    }

    [HttpPut("images/update", Name = "UpdateImage")]
    [ProducesResponseType(typeof(ImageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateImage([FromBody] UpdateImageRequestDto imageRequest)
    {
        var updatedImage = await _projectService.UpdateImageAsync(imageRequest);
        if (updatedImage is null)
        {
            return NotFound();
        }
        return Ok(updatedImage);
    }

    [HttpDelete("images/{id:int}", Name = "DeleteImage")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteImage(int id)
    {
        var deleted = await _projectService.DeleteImageAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    #endregion

    #region Status

    [HttpGet("status",Name = "GetListStatuses")]
    [ProducesResponseType(typeof(List<StatusResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListStatuses()
    {
        var statuses = await _projectService.GetListStatusesAsync();
        return Ok(statuses);
    }

    [HttpGet("status/{id:int}", Name = "GetStatusById")]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatusById(int id)
    {
        var status = await _projectService.GetStatusByIdAsync(id);
        if (status is null)
        {
            return NotFound();
        }
        return Ok(status);
    }

    [HttpPost("status", Name = "CreateStatus")]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateStatus([FromBody] CreateStatusRequestDto statusRequest)
    {
        var createdStatus = await _projectService.CreateStatusAsync(statusRequest);
        return CreatedAtAction(nameof(GetStatusById), new { id = createdStatus.StatusId }, createdStatus);
    }

    [HttpPut("status/update", Name = "UpdateStatus")]
    [ProducesResponseType(typeof(StatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequestDto statusRequest)
    {
        var updatedStatus = await _projectService.UpdateStatusAsync(statusRequest);
        if (updatedStatus is null)
        {
            return NotFound();
        }
        return Ok(updatedStatus);
    }

    [HttpDelete("status/{id:int}", Name = "DeleteStatus")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStatus(int id)
    {
        var deleted = await _projectService.DeleteStatusAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    #endregion

    #region Tag

    [HttpGet("tag",Name = "GetListTags")]
    [ProducesResponseType(typeof(List<TagResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListTags()
    {
        var tags = await _projectService.GetListTagsAsync();
        return Ok(tags);
    }

    [HttpGet("tag/{id:int}", Name = "GetTagById")]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTagById(int id)
    {
        var tag = await _projectService.GetTagByIdAsync(id);
        if (tag is null)
        {
            return NotFound();
        }
        return Ok(tag);
    }

    [HttpPost("tag", Name = "CreateTag")]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTag([FromBody] CreateTagRequestDto tagRequest)
    {
        var createdTag = await _projectService.CreateTagAsync(tagRequest);
        return CreatedAtAction(nameof(GetTagById), new { id = createdTag.TagId }, createdTag);
    }

    [HttpPut("tag/update", Name = "UpdateTag")]
    [ProducesResponseType(typeof(TagResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTag([FromBody] UpdateTagRequestDto tagRequest)
    {
        var updatedTag = await _projectService.UpdateTagAsync(tagRequest);
        if (updatedTag is null)
        {
            return NotFound();
        }
        return Ok(updatedTag);
    }

    [HttpDelete("tag/{id:int}", Name = "DeleteTag")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var deleted = await _projectService.DeleteTagAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    #endregion
}