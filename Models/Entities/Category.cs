using System;
using System.Collections.Generic;

namespace Bachend.Models.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }

    // Navigation
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}


