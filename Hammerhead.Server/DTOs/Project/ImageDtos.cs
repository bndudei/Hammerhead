namespace Hammerhead.Server.DTOs.Project;

public record CreateImageRequestDto(
    int ProjectId,
    string FilePath,
    bool IsPrimary
);

public record UpdateImageRequestDto(
    int ImageId,
    int ProjectId,
    string FilePath,
    bool IsPrimary
);

public record ImageResponseDto(
    int ImageId,
    int ProjectId,
    string FilePath,
    bool IsPrimary
);