using Microsoft.EntityFrameworkCore;

namespace FileStore.Models
{
    public class FilestoreContext : DbContext
    {
        public FilestoreContext(DbContextOptions<FilestoreContext> options) : base(options)
        {
        }

        public DbSet<File> Files { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<File>(entity =>
            {
                entity.ToTable("files");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnType("char(36)");
                entity.Property(e => e.FileData).HasColumnName("fileData").HasColumnType("longblob");
                entity.Property(e => e.FileName).HasColumnName("fileName").HasColumnType("text");
                entity.Property(e => e.ContentType).HasColumnName("contentType").HasColumnType("text");
                entity.Property(e => e.RegTime).HasColumnName("regTime").HasColumnType("datetime");
            });
        }
    }
}
