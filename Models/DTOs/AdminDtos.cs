using System;
using Bachend.Models.Enums;

namespace Bachend.Models.DTOs;

public class InstructorCreateDto
{
    public string Name { get; set; } = string.Empty;
    public InstructorJobTitle JobTitle { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
}

public class InstructorReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public InstructorJobTitle JobTitle { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
}

public class CourseCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public CourseLevel Level { get; set; }
    public Guid CategoryId { get; set; }
    public Guid InstructorId { get; set; }
    public string? Image { get; set; }
}

public class CourseReadDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public CourseLevel Level { get; set; }
    public Guid CategoryId { get; set; }
    public Guid InstructorId { get; set; }
    public string? Image { get; set; }
}


