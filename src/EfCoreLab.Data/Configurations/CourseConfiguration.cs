using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> b)
    {
        b.ToTable("Courses", t =>
            t.HasCheckConstraint("CK_Courses_UnitPrice", "(\"UnitPrice\") >= 0"));

        b.HasKey(c => c.Id);

        b.Property(c => c.Code).HasMaxLength(16).IsRequired();
        b.Property(c => c.Title).HasMaxLength(120).IsRequired();
        b.Property(c => c.Description).HasMaxLength(2000);
        b.Property(c => c.UnitPrice).HasPrecision(12, 4);
        b.Property(c => c.Status)
            .HasConversion<string>()          // R4
            .HasMaxLength(16)
            .IsRequired();
        b.Property(c => c.IsArchived).HasDefaultValue(false);
        b.Ignore(c => c.DisplayName);

        b.HasAlternateKey(c => c.Code).HasName("AK_Courses_Code");       // R12
        b.HasIndex(c => new { c.CategoryId, c.Status })
            .HasDatabaseName("IX_Courses_Category_Status");               // R13

        b.HasOne(c => c.Teacher)
            .WithMany(t => t.Courses)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);                            // R7

        b.HasOne(c => c.Category)
            .WithMany(cat => cat.Courses)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);                             // R7

        b.HasQueryFilter(c => !c.IsArchived);                              // R11

        b.Property(c => c.Title).HasMaxLength(120).IsRequired();
        b.Property(c => c.TitleUpper)
            .HasMaxLength(120)
            .HasComputedColumnSql("upper(\"Title\")", stored: true);

        b.HasData(
            new Course
            {
                Id = 1,
                Code = "CS-101",
                Title = "Основы C#",
                UnitPrice = 12000.0000m,
                Status = CourseStatus.Published,
                IsArchived = false,
                TeacherId = 1,
                CategoryId = 1
            },
            new Course
            {
                Id = 2,
                Code = "DB-201",
                Title = "Проектирование БД",
                UnitPrice = 15000.0000m,
                Status = CourseStatus.Published,
                IsArchived = false,
                TeacherId = 1,
                CategoryId = 2
            },
            new Course
            {
                Id = 3,
                Code = "AN-301",
                Title = "Аналитика данных",
                UnitPrice = 18000.0000m,
                Status = CourseStatus.Draft,
                IsArchived = false,
                TeacherId = 2,
                CategoryId = 3
            });
    }
}