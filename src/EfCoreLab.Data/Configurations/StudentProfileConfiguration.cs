using EfCoreLab.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> b)
    {
        b.ToTable("StudentProfiles");
        b.HasKey(p => p.StudentId);          // PK = FK, общий ключ для 1:1
        b.Property(p => p.Bio).HasMaxLength(1000);
        b.Property(p => p.City).HasMaxLength(120);
    }
}