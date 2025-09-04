using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        [MaxLength(200, ErrorMessage = "Name of Department must be less than or equal 200 characters")]
        public string Name { get; set; } = null!;
        [MaxLength(10000, ErrorMessage = "Name of Office Location must be less than or equal 100 characters")]
        public string? OfficeLocation { get; set; }

        #region 1-to-M Student with Department
        [InverseProperty(nameof(Student.Department))]
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        #endregion

        #region 1-to-M with Instructor with Department
        [InverseProperty(nameof(Instructor.Department))]
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
        #endregion

        #region 1-to-1 Instructor With Department
        public int? HeadOfDepartmentId { get; set; }
        [InverseProperty(nameof(Instructor.DepartmentHeaded))]
        public Instructor? HeadOfDepartment { get; set; }
        #endregion

        #region 1-to-M Course with Department

        [InverseProperty(nameof(Course.Department))]
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        #endregion
    }
}
