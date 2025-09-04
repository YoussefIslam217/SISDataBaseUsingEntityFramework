using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [MaxLength(200, ErrorMessage = "Full Name of Student must be less than or equal 200 characters")]
        public string FullName { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [MaxLength(150, ErrorMessage = "Email of Student must be less than or equal 150 characters")]
        public string Email { get; set; } = null!;
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [MaxLength(20, ErrorMessage = "Phone number of Student must be less than or equal 20 characters")]
        public string? Phone { get; set; }
        public DateOnly BirthDate { get; set; }

        [MaxLength(300, ErrorMessage = "Address of Student must be less than or equal 300 characters")]
        public string? Address { get; set; }

        #region 1-to-M Student with Department
        public int DepartmentId { get; set; }
        [InverseProperty(nameof(Department.Students))]
        public Department Department { get; set; } = null!;
        #endregion

        #region M-to-M with Student with Course
        public ICollection<Enrollments> Enrollments { get; set; } = new HashSet<Enrollments>();
        #endregion

        #region M-to-M Student With Assignments
        [InverseProperty(nameof(Submission.Student))]
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();
        #endregion

        #region M-to-M Student With Exam
        [InverseProperty(nameof(ExamResult.Student))]
        public ICollection<ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();
        #endregion

        #region M-to-M Student With Book
        [InverseProperty(nameof(BookLoan.Student))]
        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
        #endregion
    }
}
