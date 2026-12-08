using System;
using System.ComponentModel.DataAnnotations;

public class Review : IEntities
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(45)]
    public string? Feedback { get; set; }

    public User User { get; set; } = null!;
}
