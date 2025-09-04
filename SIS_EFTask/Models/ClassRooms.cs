using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class ClassRooms
    {
        public int ClassRoomsId { get; set; }

        [MaxLength(100, ErrorMessage = "Name of Building must be less than or equal 100 characters")]
        public string Building { get; set; } = null!;

        [MaxLength(50, ErrorMessage = "Room Number must be less than or equal 50 characters")]
        public string RoomNumber { get; set; } = null!;
        public int Capacity { get; set; }

        #region M-to-M with Course with ClassRooms
        [InverseProperty(nameof(CourseSchedule.ClassRooms))]
        public ICollection<CourseSchedule> courseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion
    }
}
