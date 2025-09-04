using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Submission
    {
        public int SubmissionId { get; set; }
        public DateTime SubmissionDate  { get; set; }

        [Precision(5, 2)]
        public decimal? Grade { get; set; }
        #region 1-to-M with Assignment
        public int AssignmentId { get; set; }
        [InverseProperty(nameof(Assignment.Submissions))]
        public Assignment Assignment { get; set; } = null!;
        #endregion

        #region 1-to-M with Student
        public int StudentId { get; set; }
        [InverseProperty(nameof(Student.Submissions))]
        public Student Student { get; set; } = null!;
        #endregion
    }
}
