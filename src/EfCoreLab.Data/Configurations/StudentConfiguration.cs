using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("Students");
        b.HasKey(s => s.Id);

        b.Property(s => s.FullName).HasMaxLength(120).IsRequired();
        b.Property(s => s.Email).HasMaxLength(256).IsRequired();
        b.HasIndex(s => s.Email).IsUnique().HasDatabaseName("UX_Students_Email");   // R2
        b.Property(s => s.BirthDate).HasColumnType("date");

        b.HasOne(s => s.Profile)
         .WithOne(p => p.Student)
         .HasForeignKey<StudentProfile>(p => p.StudentId)
         .OnDelete(DeleteBehavior.Cascade);                                        // R7

        b.HasData(
            new Student
            {
                Id = 1,
                FullName = "Сидоров Пётр",
                Email = "sidorov@mail.local",
                BirthDate = new DateOnly(2003, 5, 17)
            },
            new Student
            {
                Id = 2,
                FullName = "Кузнецова Мария",
                Email = "kuznetsova@mail.local",
                BirthDate = new DateOnly(2001, 11, 2)
            });
    }
}