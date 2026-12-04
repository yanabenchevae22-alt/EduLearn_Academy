using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class QuizResult : IEntities
{


        [Key]
        public int Id { get; set; }

        public int Points { get; set; }

        [StringLength(255)]
        public string? QuizResultText { get; set; }

        [ForeignKey(nameof(Quiz))]
        public int IdQuiz { get; set; }

        public Quiz Quiz { get; set; } = null!;
    

}
