using System.ComponentModel.DataAnnotations;

namespace Hammerhead.Server.DTOs.Project;

public sealed record TagRequestDto
{
    [Required, StringLength(256, MinimumLength = 1), RegularExpression(@".*\S.*")]
    public required string Name { get; init; }

    [StringLength(1024)]
    public string? Description { get; init; }
}

public sealed record TagResponseDto(
    int TagId,
    string Name,
    string? Description
);