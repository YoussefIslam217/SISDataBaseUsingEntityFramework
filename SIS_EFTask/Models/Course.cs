using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [MaxLength(200, ErrorMessage = "Title of Course must be less than or equal 200 characters")]
        public string Title { get; set; } = null!;
        public int Credits { get; set; }

        #region 1-to-M Course with Department
        public int DepartmentId { get; set; }
        [InverseProperty(nameof(Department.Courses))]
        public Department Department { get; set; } = null!;
        #endregion

        #region M-to-M with Student with Course
        public ICollection<Enrollments> Enrollments { get; set; } = new HashSet<Enrollments>();
        #endregion

        #region M-to-M with Instructor with Course && ClassRooms with Course
        [InverseProperty(nameof(CourseSchedule.Course))]
        public ICollection<CourseSchedule> courseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion

        #region 1-to-M Course With Assignment
        [InverseProperty(nameof(Assignment.Course))]
        public ICollection<Assignment> Assignments { get; set; } = new HashSet<Assignment>();

        #endregion

        #region 1-to-M Exam With Course
        [InverseProperty(nameof(Exam.Course))]
        public ICollection<Exam> Exams { get; set; } = new HashSet<Exam>(); 
        #endregion

    }
}
