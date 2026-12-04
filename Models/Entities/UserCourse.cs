using EduLearn_Academy.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;



public class UserCourse : IEntities
{


    [PrimaryKey(nameof(IdUser), nameof(TheIdCourse))]
    public int IdUser { get; set; }

        public int TheIdCourse { get; set; }

        [ForeignKey(nameof(IdUser))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(TheIdCourse))]
        public Course Course { get; set; } = null!;
}

