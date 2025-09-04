using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class ExamResult
    {
        public int ExamResultId { get; set; }

        [Precision(5, 2)]
        public decimal Score { get; set; }

        #region 1-to-M Student With ExamResult
        public int StudentId { get; set; }
        [InverseProperty(nameof(Student.ExamResults))]
        public Student Student { get; set; } = null!;
        #endregion

        #region 1-to-M Exam With ExamResult
        public int ExamId { get; set; }

        [InverseProperty(nameof(Exam.ExamResults))]
        public Exam Exam { get; set; } = null!;
        #endregion
    }
}
