using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class CourseSchedule
    {
        public int ScheduleId { get; set; }

        [MaxLength(20, ErrorMessage = "Days of Week must be less than or equal 20 characters")]
        public string DayOfWeek { get; set; } = null!;
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }



        #region 1-to-M Course With CourseSchedule
        public int CourseId { get; set; }
        [InverseProperty(nameof(Course.courseSchedules))]
        public Course Course { get; set; } = null!;
        #endregion

        #region 1-to-M Instructor With CourseSchedule
        public int InstructorId { get; set; }
        [InverseProperty(nameof(Instructor.courseSchedules))]
        public Instructor Instructor { get; set; } = null!;
        #endregion

        #region 1-to-M ClassRooms with CourseSchedule
        public int ClassRoomsId { get; set; }

        public ClassRooms ClassRooms { get; set; } = null!;
        #endregion
    }
}
