using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> b)
    {
        b.ToTable("Teachers");
        b.HasKey(t => t.Id);

        b.Property(t => t.FullName).HasMaxLength(120).IsRequired();
        b.Property(t => t.Email).HasMaxLength(256).IsRequired();
        b.HasIndex(t => t.Email).IsUnique().HasDatabaseName("UX_Teachers_Email");
        b.Property(t => t.HiredOn).HasColumnType("date");

        // R16: owned-тип разворачивается в колонки той же таблицы
        b.OwnsOne(t => t.Address, a =>
        {
            a.Property(x => x.City).HasColumnName("Address_City").HasMaxLength(120);
            a.Property(x => x.Street).HasColumnName("Address_Street").HasMaxLength(200);
            a.Property(x => x.Zip).HasColumnName("Address_Zip").HasMaxLength(10);
        });

        b.HasData(
            new Teacher
            {
                Id = 1,
                FullName = "Иванов Иван Иванович",
                Email = "ivanov@school.local",
                HiredOn = new DateOnly(2019, 9, 1)
            },
            new Teacher
            {
                Id = 2,
                FullName = "Петрова Анна Сергеевна",
                Email = "petrova@school.local",
                HiredOn = new DateOnly(2021, 2, 15)
            });
    }
}