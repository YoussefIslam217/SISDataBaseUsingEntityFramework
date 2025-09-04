using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        [MaxLength(200, ErrorMessage = "Full Name of Instructor must be less than or equal 200 characters")]
        public string FullName { get; set; } = null!;

        [MaxLength(150, ErrorMessage = "Email of Instructor must be less than or equal 150 characters")]
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public DateTime HireDate { get; set; }

        #region 1-to-M with Instructor with Department
        public int DepartmentId { get; set; }
        [InverseProperty(nameof(Department.Instructors))]
        public Department Department { get; set; } = null!;
        #endregion

        #region 1-to-1 Instructor with Department
        [InverseProperty(nameof(Department.HeadOfDepartment))]
        public Department? DepartmentHeaded { get; set; }
        #endregion

        #region M-to-M with Course with Instructor
        [InverseProperty(nameof(CourseSchedule.Instructor))]
        public ICollection<CourseSchedule> courseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion
    }
}
