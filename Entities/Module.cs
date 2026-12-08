using System;
using System.ComponentModel.DataAnnotations;

public class Module : IEntities
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string ModuleName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int IdForCourse { get; set; }

    public Course Course { get; set; } = null!;

    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
