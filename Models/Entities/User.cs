using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace EduLearn_Academy.Models
{

        public class User
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(45)]
            public string UserName { get; set; } = null!;

            [Required]
            [StringLength(45)]
            [EmailAddress]
            public string Email { get; set; } = null!;

            [Required]
            [StringLength(255)]
            public string PasswordHash { get; set; } = null!;

            [Range(0, 120)]
            public int Age { get; set; }

            [ForeignKey(nameof(Role))]
            public int RoleID { get; set; }

            public Role Role { get; set; } = null!;

            public ICollection<UserCourse> UserCourses { get; set; }
                = new List<UserCourse>();

            public ICollection<Enrollement> Enrollements { get; set; }
                = new List<Enrollement>();

            public ICollection<PromoCode> PromoCodes { get; set; }
                = new List<PromoCode>();

            public ICollection<Review> Reviews { get; set; }
                = new List<Review>();

            public ICollection<Certificate> Certificates { get; set; }
                = new List<Certificate>();
        }



    
}
