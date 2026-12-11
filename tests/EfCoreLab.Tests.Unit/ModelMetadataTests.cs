using EfCoreLab.Data;
using EfCoreLab.Domain;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EfCoreLab.Tests.Unit;

public class ModelMetadataTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=efcorelab_unused;Username=lab;Password=lab")
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void Course_title_has_max_length_120()
    {
        using var db = CreateContext();

        var property = db.Model.FindEntityType(typeof(Course))!
            .FindProperty(nameof(Course.Title))!;

        Assert.Equal(120, property.GetMaxLength());
    }

    [Fact]
    public void Enrollment_has_composite_primary_key()
    {
        using var db = CreateContext();

        var key = db.Model.FindEntityType(typeof(Enrollment))!.FindPrimaryKey()!;

        Assert.Equal(
            new[] { nameof(Enrollment.StudentId), nameof(Enrollment.CourseId) },
            key.Properties.Select(p => p.Name).ToArray());
    }

    [Fact]
    public void Progress_column_is_renamed()
    {
        using var db = CreateContext();

        var property = db.Model.FindEntityType(typeof(Enrollment))!
            .FindProperty(nameof(Enrollment.Progress))!;

        Assert.Equal("progress_percent", property.GetColumnName());
    }
}
