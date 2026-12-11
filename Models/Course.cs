using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new();
}
