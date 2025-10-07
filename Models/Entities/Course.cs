using System;
using System.Collections.Generic;
using Bachend.Models.Enums;

namespace Bachend.Models.Entities;

public class Course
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
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Category? Category { get; set; }
    public Instructor? Instructor { get; set; }
    public ICollection<CourseReview> Reviews { get; set; } = new List<CourseReview>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}


