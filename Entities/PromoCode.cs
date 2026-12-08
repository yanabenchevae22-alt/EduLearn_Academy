using System;
using System.ComponentModel.DataAnnotations;

public class PromoCode : IEntities
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string Code { get; set; } = null!;

    public int UserId { get; set; }

    public User User { get; set; } = null!;
}
