using EduLearn_Academy.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Review : IEntities
{

        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int TheIdUser { get; set; }

        [StringLength(45)]
        public string? Feedback { get; set; }

        public User User { get; set; } = null!;
    

}
