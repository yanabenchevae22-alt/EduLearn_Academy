using System;
using System.ComponentModel.DataAnnotations;

public class Question : IEntities
{
    [Key]
    public int Id { get; set; }

    public int QuizId { get; set; }

    public Quiz Quiz { get; set; } = null!;

    [Range(0, 1000)]
    public int Points { get; set; }

    [Required]
    [StringLength(255)]
    public string TextOfQuestion { get; set; } = null!;
}
