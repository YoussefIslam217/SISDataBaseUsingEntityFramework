using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Book
    {
        public int BookId { get; set; }
        [MaxLength(200, ErrorMessage = "Title of Book must be less than or equal 200 characters")]
        public string Title { get; set; } = null!;
        [MaxLength(200, ErrorMessage = "Author of Book must be less than or equal 200 characters")]
        public string Author { get; set; } = null!;
        [MaxLength(20, ErrorMessage = "ISBN of Book must be less than or equal 20 characters")]
        public string ISBN { get; set; } = null!;

        #region 1-to-M Library With Book
        public int LibraryId { get; set; }
        public Library Library { get; set; }=null!;
        #endregion

        #region M-to-M Book With Student
        [InverseProperty(nameof(BookLoan.Book))]
        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
        #endregion

    }
}
