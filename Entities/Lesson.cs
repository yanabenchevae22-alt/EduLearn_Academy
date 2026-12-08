using System;
using System.ComponentModel.DataAnnotations;

public class Lesson : IEntities
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string LessonTitle { get; set; } = null!;

    public DateTime Start { get; set; }

    public int IdCourse { get; set; }

    public Course Course { get; set; } = null!;
}
