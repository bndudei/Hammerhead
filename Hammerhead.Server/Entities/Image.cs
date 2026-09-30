namespace Hammerhead.Server.Entities;

public class Image
{
    public int ImageId { get; set; }
    public int ProjectId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}