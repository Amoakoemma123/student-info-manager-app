using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required, StringLength(20)]
        public string Code { get; set; }
        [Required, StringLength(200)]
        public string Title { get; set; }
        public int Credits { get; set; }
        public int? DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        public int? LecturerId { get; set; }
        public virtual Lecturer Lecturer { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}
