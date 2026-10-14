using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace Hammerhead.Server.DTOs.Project;

public sealed record UpdateImageRequestDto
{
    [JsonRequired]
    public bool IsPrimary { get; init; }
}

public sealed record ImageResponseDto(
    int ImageId,
    int ProjectId,
    string ContentType,
    string OriginalFileName,
    long ByteLength,
    bool IsPrimary
);

public sealed class UploadImageRequestDto
{
    [Required]
    public IFormFile? File { get; set; }

    public bool IsPrimary { get; set; }
}