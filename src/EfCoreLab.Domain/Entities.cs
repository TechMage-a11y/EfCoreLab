#nullable enable
namespace EfCoreLab.Domain;

public class Category
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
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

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly HiredOn { get; set; }
    //public Address? Address { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public CourseStatus Status { get; set; }
    public bool IsArchived { get; set; }
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public string DisplayName => $"{Code} — {Title}";
}

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
    public StudentProfile? Profile { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class StudentProfile
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string? Bio { get; set; }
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
    public decimal? FinalGrade { get; set; }
}