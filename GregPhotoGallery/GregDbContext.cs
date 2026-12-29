using Microsoft.EntityFrameworkCore;

namespace GregPhotoGallery;

public class GregDbContext(DbContextOptions<GregDbContext> options) : DbContext(options)
{
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<Photo> Photos => Set<Photo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Folder>().HasIndex(folder => folder.Name).IsUnique();

        // Blob names are case-sensitive, but the database's default collation isn't.
        modelBuilder.Entity<Photo>().Property(photo => photo.BlobName).UseCollation("Latin1_General_100_BIN2");
        modelBuilder.Entity<Photo>().HasOne<Folder>().WithMany().HasForeignKey(photo => photo.FolderId);
    }
}
