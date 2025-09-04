using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public enum ExamType
    {
        MidTerm,
        Final
    }
    public class Exam
    {
        public int ExamId { get; set; }
        public DateTime ExamDate { get; set; }
        public ExamType ExamType { get; set; }

        #region 1-to-M Exam With Course
        public int CourseId { get; set; }
        [InverseProperty(nameof(Course.Exams))]
        public Course Course { get; set; }
        #endregion

        #region M-to-M Student With Exam
        [InverseProperty(nameof(ExamResult.Exam))]
        public ICollection<ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();
        #endregion
    }
}
