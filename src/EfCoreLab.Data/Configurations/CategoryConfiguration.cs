using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EfCoreLab.Data.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.ToTable("Categories", t => t.HasComment("Иерархический справочник категорий"));

        b.HasKey(c => c.Id);

        b.Property(c => c.Title).HasMaxLength(80).IsRequired();
        b.Property(c => c.Slug).HasMaxLength(80).IsRequired();
        b.HasIndex(c => c.Slug).IsUnique().HasDatabaseName("UX_Categories_Slug");

        // R6: самоссылка, запрет каскада
        b.HasOne(c => c.Parent)
         .WithMany(c => c.Children)
         .HasForeignKey(c => c.ParentId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasData(
            new Category { Id = 1, Title = "Программирование", Slug = "dev" },
            new Category { Id = 2, Title = "Базы данных", Slug = "db", ParentId = 1 },
            new Category { Id = 3, Title = "Аналитика", Slug = "analytics" });
    }
}