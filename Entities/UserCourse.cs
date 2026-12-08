using System;
using System.ComponentModel.DataAnnotations;

public class UserCourse : IEntities
{
    [Key]
    public int Id { get; set; }

    public int IdUser { get; set; }

    public User User { get; set; } = null!;

    public int TheIdCourse { get; set; }

    public Course Course { get; set; } = null!;
}
