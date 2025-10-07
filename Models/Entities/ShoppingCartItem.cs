using System;

namespace Bachend.Models.Entities;

public class ShoppingCartItem
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User? User { get; set; }
    public Course? Course { get; set; }
}


