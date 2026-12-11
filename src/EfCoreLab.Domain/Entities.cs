#nullable enable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace EfCoreLab.Domain;

[Table("Categories")]
[Comment("Иерархический справочник категорий курсов")]
public class Category
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Title { get; set; } = null!;

    [Required, MaxLength(80)]
    public string Slug { get; set; } = null!;

    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}

public class Address
{
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? Zip { get; set; }
}

[Index(nameof(Email), IsUnique = true, Name = "UX_Teachers_Email")]
public class Teacher
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(256)]
    [EmailAddress] // валидация, EF игнорирует
    public string Email { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateOnly HiredOn { get; set; }

    // public Address? Address { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}

public class Course
{
    public int Id { get; set; }

    [Required, MaxLength(16)]
    public string Code { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Title { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Precision(12, 4)]
    public decimal UnitPrice { get; set; }

    public CourseStatus Status { get; set; }
    public bool IsArchived { get; set; }

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [NotMapped]
    public string DisplayName => $"{Code} — {Title}";
}

[Index(nameof(Email), IsUnique = true, Name = "UX_Students_Email")]
public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(256)]
    public string Email { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateOnly? BirthDate { get; set; }

    public StudentProfile? Profile { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class StudentProfile
{
    public int Id { get; set; }

    [ForeignKey(nameof(Student))]
    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    [MaxLength(1000)]
    public string? Bio { get; set; }

    [MaxLength(120)]
    public string? City { get; set; }
}

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrolledAt { get; set; }
    public byte Progress { get; set; }

    [Precision(3, 2)]
    public decimal? FinalGrade { get; set; }
}
