namespace Hammerhead.Server.Entities;

public class Image
{
    public int ImageId { get; set; }
    public int ProjectId { get; set; }
    public bool IsPrimary { get; set; }

    public byte[] Data { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long ByteLength { get; set; }

}