using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> b)
    {
        b.ToTable("Enrollments", t =>
        {
            t.HasCheckConstraint("CK_Enrollments_Progress",
                "(\"progress_percent\") BETWEEN 0 AND 100");                    // R8
            t.HasCheckConstraint("CK_Enrollments_FinalGrade",
                "(\"FinalGrade\") IS NULL OR ((\"FinalGrade\") >= 0 AND (\"FinalGrade\") <= 5)");
        });

        // R5: составной первичный ключ — только Fluent API
        b.HasKey(e => new { e.StudentId, e.CourseId });

        b.Property(e => e.Progress)
            .HasColumnName("progress_percent")                                  // R15
            .IsRequired();

        b.Property(e => e.FinalGrade).HasPrecision(3, 2);                       // R3
        b.Property(e => e.EnrolledAt)
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("now()")                                        // R9
            .ValueGeneratedOnAdd();

        // R10: теневое свойство, заполняется БД
        b.Property<DateTime>("CreatedAt")
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd();

        b.HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasData(
            new Enrollment
            {
                StudentId = 1,
                CourseId = 1,
                Progress = 40,
                EnrolledAt = new DateTime(2025, 9, 1, 10, 0, 0, DateTimeKind.Utc)
            },
            new Enrollment
            {
                StudentId = 2,
                CourseId = 2,
                Progress = 75,
                EnrolledAt = new DateTime(2025, 9, 3, 12, 30, 0, DateTimeKind.Utc)
            });
    }
}