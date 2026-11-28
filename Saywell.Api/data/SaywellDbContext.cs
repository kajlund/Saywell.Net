using Microsoft.EntityFrameworkCore;
using Saywell.Api.Entities;

namespace Saywell.Api.Data;

public class SaywellDbContext : DbContext
{
  public SaywellDbContext(
    DbContextOptions<SaywellDbContext> options
  ) : base(options)
  { }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Proverb>(entity =>
    {
      entity.ToTable("proverbs");

      entity.HasKey(p => p.Id);

      entity.Property(p => p.Id)
        .HasColumnName("id");

      entity.Property(p => p.Title)
        .HasColumnName("title")
        .HasMaxLength(200)
        .IsRequired();

      entity.Property(p => p.Content)
        .HasColumnName("content")
        .HasMaxLength(5000)
        .IsRequired();

      entity.Property(p => p.Author)
        .HasColumnName("author")
        .HasMaxLength(200)
        .IsRequired();

      entity.Property(p => p.Category)
        .HasColumnName("category")
        .HasMaxLength(100)
        .IsRequired();
    });
  }

  public DbSet<Proverb> Proverbs => Set<Proverb>();
}