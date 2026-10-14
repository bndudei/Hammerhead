using System.ComponentModel.DataAnnotations;

namespace Hammerhead.Server.DTOs.Project;

public sealed record ProjectRequestDto
{
    [Required, StringLength(256, MinimumLength = 1), RegularExpression(@".*\S.*")]
    public required string Name { get; init; }

    [Required, StringLength(2048), RegularExpression(@".*\S.*")]
    public required string Description { get; init; }

    [Range(1, int.MaxValue)]
    public int StatusId { get; init; }

    [Required]
    public required List<int> TagIds { get; init; }
}

public sealed record ProjectResponseDto(
    int ProjectId,
    string Name,
    string Description,
    int StatusId,
    string StatusName,
    List<int> TagIds
);
