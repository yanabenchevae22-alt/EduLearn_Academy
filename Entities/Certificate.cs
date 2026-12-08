using System;
using System.ComponentModel.DataAnnotations;

public class Certificate : IEntities
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int Grade { get; set; }

    public User User { get; set; } = null!;
}
