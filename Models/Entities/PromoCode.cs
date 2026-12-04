using EduLearn_Academy.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class PromoCode : IEntities
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string Code { get; set; } = null!;

    [ForeignKey(nameof(User))]
    public int IdForUser { get; set; }

    public User User { get; set; } = null!;
}
