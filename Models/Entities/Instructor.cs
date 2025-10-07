using System;
using System.Collections.Generic;
using Bachend.Models.Enums;

namespace Bachend.Models.Entities;

public class Instructor
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public InstructorJobTitle JobTitle { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}


