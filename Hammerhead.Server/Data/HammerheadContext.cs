using Hammerhead.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hammerhead.Server.Data;

public class HammerheadDbContext : DbContext
{
    public HammerheadDbContext(DbContextOptions<HammerheadDbContext> options) : base(options) { }

    
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ProjectTagRelation> ProjectTagRelations => Set<ProjectTagRelation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Project");
            entity.HasKey(p => p.ProjectId);

            entity.Property(p => p.Name)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(2048)
                .IsRequired();
            
            entity.HasOne<Status>()
                .WithMany()
                .HasForeignKey(project => project.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Image>(entity =>
        {
            entity.ToTable("ProjectImage");
            entity.HasKey(i => i.ImageId);

            entity.Property(i => i.Data)
                .HasColumnType("BLOB")
                .IsRequired();
            
            entity.Property(i => i.ContentType)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(i => i.OriginalFileName)
                .HasMaxLength(255);

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(image => image.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("ProjectStatus");
            entity.HasKey(s => s.StatusId);

            entity.Property(s => s.Name)
                .HasMaxLength(256)
                .IsRequired();
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("ProjectTag");
            entity.HasKey(t => t.TagId);

            entity.Property(t => t.Name)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(t => t.Description)
                .HasMaxLength(1024);
            
        });

        modelBuilder.Entity<ProjectTagRelation>(entity =>
        {
            entity.ToTable("ProjectTagRelation");
            entity.HasKey(ptr => ptr.ProjectTagRelationId);
            entity.Property(ptr => ptr.ProjectTagRelationId)
                .HasColumnName("RelationId");

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(ptr => ptr.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Tag>()
                .WithMany()
                .HasForeignKey(ptr => ptr.TagId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(relation => new { relation.ProjectId, relation.TagId })
                .IsUnique();
        });
    }
}
