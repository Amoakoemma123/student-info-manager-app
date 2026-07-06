using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        [Required, StringLength(10)]
        public string Code { get; set; }
        public virtual ICollection<Student> Students { get; set; }
        public virtual ICollection<Lecturer> Lecturers { get; set; }
        public virtual ICollection<Course> Courses { get; set; }
    }
}
