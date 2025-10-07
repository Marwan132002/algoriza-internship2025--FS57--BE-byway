using System;

namespace Bachend.Models.Entities;

public class OrderDetail
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid CourseId { get; set; }
    public decimal Price { get; set; }

    // Navigation
    public Order? Order { get; set; }
    public Course? Course { get; set; }
}


