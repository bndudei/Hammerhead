namespace Hammerhead.Server.DTOs.Project;

public record CreateTagRequestDto(
    string Name,
    string? Description
);

public record UpdateTagRequestDto(
    int TagId,
    string Name,
    string? Description
);

public record TagResponseDto(
    int TagId,
    string Name,
    string? Description
);