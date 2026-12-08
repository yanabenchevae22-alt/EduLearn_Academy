using System;
using System.ComponentModel.DataAnnotations;

public class Quiz : IEntities
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string QuizName { get; set; } = null!;

    public DateTime Date { get; set; }

    public int ModuleID { get; set; }

    public Module Module { get; set; } = null!;

    public ICollection<Question> Questions { get; set; } = new List<Question>();

    public ICollection<QuizResult> QuizResults { get; set; } = new List<QuizResult>();
}
