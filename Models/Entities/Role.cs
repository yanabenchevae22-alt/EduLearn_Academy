using EduLearn_Academy.Models;
using System;
using System.ComponentModel.DataAnnotations;

public class Role : IEntities
{


    
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(45)]
        public string RoleName { get; set; } = null!;

        public ICollection<User> Users { get; set; } = new List<User>();
    

}

