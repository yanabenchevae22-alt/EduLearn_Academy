using EduLearn_Academy.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Certificate
{

   
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int TheUserId { get; set; }

        public int Grade { get; set; }

        public User User { get; set; } = null!;
    

}
