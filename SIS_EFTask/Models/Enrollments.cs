using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Enrollments
    {
        public int EnollmentId { get; set; }

        [Precision(5, 2)]
        public decimal? Grade { get; set; }

        #region 1-to-M with Student with Enrollments
        public int StudentId { get; set; }
        [InverseProperty(nameof(Student.Enrollments))]
        public Student Student { get; set; } = null!;
        #endregion

        #region 1-to-M with Course with Enrollments
        public int CourseId { get; set; }
        [InverseProperty(nameof(Course.Enrollments))]
        public Course Course { get; set; } = null!;
        #endregion
    }
}
