using System;
using System.ComponentModel.DataAnnotations;

public class QuizResult : IEntities
{
    [Key]
    public int Id { get; set; }

    public int Points { get; set; }

    [StringLength(255)]
    public string? QuizResultText { get; set; }

    public int IdQuiz { get; set; }

    public Quiz Quiz { get; set; } = null!;
}
