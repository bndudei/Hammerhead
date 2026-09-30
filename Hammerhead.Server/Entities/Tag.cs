namespace Hammerhead.Server.Entities;

public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; } = string.Empty;    
    public string? Description { get; set; }
}