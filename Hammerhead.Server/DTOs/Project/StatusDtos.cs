using System.ComponentModel.DataAnnotations;

namespace Hammerhead.Server.DTOs.Project;

public sealed record StatusRequestDto
{
    [Required, StringLength(256, MinimumLength = 1), RegularExpression(@".*\S.*")]
    public required string Name { get; init; }
}

public sealed record StatusResponseDto(
    int StatusId,
    string Name
);