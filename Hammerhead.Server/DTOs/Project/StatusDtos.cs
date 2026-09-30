namespace Hammerhead.Server.DTOs.Project;

public record CreateStatusRequestDto(
    string Name
);

public record UpdateStatusRequestDto(
    int StatusId,
    string Name
);

public record StatusResponseDto(
    int StatusId,
    string Name
);