using System;
using System.ComponentModel.DataAnnotations;

public class Enrollment : IEntities
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime Date { get; set; }

    public User User { get; set; } = null!;
}
