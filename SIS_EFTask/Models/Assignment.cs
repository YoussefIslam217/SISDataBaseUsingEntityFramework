using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }

        [MaxLength(200, ErrorMessage = "Title of Assignment must be less than or equal 200 characters")]
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }

        #region 1-to-M with Course
        public int CourseId { get; set; }
        [InverseProperty(nameof(Course.Assignments))]
        public Course Course { get; set; } = null!;
        #endregion

        #region 1-to-M with Instructor
        #endregion


        #region M-to-M with Student with Assignment
        [InverseProperty(nameof(Submission.Assignment))]
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();
        #endregion
    }
}
