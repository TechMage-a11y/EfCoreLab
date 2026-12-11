using EfCoreLab.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace EfCoreLab.Tests.Integration;

[Collection("postgres")]
public class EnrollmentConstraintsTests
{
    private readonly PostgresFixture _fixture;

    public EnrollmentConstraintsTests(PostgresFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Duplicate_enrollment_violates_composite_primary_key()
    {
        await using var db = _fixture.CreateContext();

        db.Enrollments.Add(new Enrollment { StudentId = 1, CourseId = 1, Progress = 0 });

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        var postgres = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal("23505", postgres.SqlState);
    }

    [Fact]
    public async Task Progress_above_100_violates_check_constraint()
    {
        await using var db = _fixture.CreateContext();

        var enrollment = await db.Enrollments.FirstAsync();
        enrollment.Progress = 150;

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        var postgres = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal("23514", postgres.SqlState);
    }
}
