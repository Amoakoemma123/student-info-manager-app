using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }
        public int EnrollmentId { get; set; }
        public virtual Enrollment Enrollment { get; set; }
        public DateTime Date { get; set; }
        public bool Present { get; set; }
        public DateTime RecordedOn { get; set; }
    }
}
