namespace Hammerhead.Server.DTOs.Project;

public record CreateProjectRequestDto(
    string Name,
    string Description,
    int StatusId,
    List<int> TagIds
);

public record UpdateProjectRequestDto(
    int ProjectId,
    string Name,
    string Description,
    int StatusId,
    List<int> TagIds
);

public record ProjectResponseDto(
    int ProjectId,
    string Name,
    string Description,
    int StatusId,
    string StatusName,
    List<int> TagIds
);


