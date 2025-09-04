using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Models
{
    public class Library
    {
        public int LibraryId { get; set; }
        [MaxLength(200, ErrorMessage = "Name of Library must be less than or equal 200 characters")]
        public string Name { get; set; } = null!;
        [MaxLength(200, ErrorMessage = "Location of Library must be less than or equal 200 characters")]
        public string Location { get; set; } = null!;


        #region 1-to-M Library With Book
        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
        #endregion
    }
}
