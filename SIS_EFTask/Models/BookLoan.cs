using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class BookLoan
    {
        public int LoanId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        #region 1-to-M Book with BookLoan
        public int BookId { get; set; }

        [InverseProperty(nameof(Book.BookLoans))]
        public Book Book { get; set; } = null!;
        #endregion

        #region 1-to-M Student with BookLoan
        public int StudentId { get; set; }

        [InverseProperty(nameof(Student.BookLoans))]
        public Student Student { get; set; } = null!;
        #endregion
    }
}
