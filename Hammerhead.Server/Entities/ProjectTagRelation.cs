namespace Hammerhead.Server.Entities;

public class ProjectTagRelation
{
    public int ProjectTagRelationId { get; set; }
    public int ProjectId { get; set; }
    public int TagId { get; set; }
}