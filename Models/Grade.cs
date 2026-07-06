using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }
        public int EnrollmentId { get; set; }
        public virtual Enrollment Enrollment { get; set; }
        [Required]
        public decimal Score { get; set; }
        [StringLength(2)]
        public string GradeLetter { get; set; }
        public DateTime GradedOn { get; set; }
    }
}
