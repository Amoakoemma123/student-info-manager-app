using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }
        public int CourseId { get; set; }
        public virtual Course Course { get; set; }
        [Required, StringLength(10)]
        public string Semester { get; set; }
        public int Year { get; set; }
        public DateTime EnrolledOn { get; set; }
    }
}
