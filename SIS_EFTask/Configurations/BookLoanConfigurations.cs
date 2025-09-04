using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS_EFTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIS_EFTask.Configurations
{
    public class BookLoanConfigurations : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.HasKey(BL => BL.LoanId);
            builder.Property(BL => BL.LoanId)
                .UseIdentityColumn(1, 1);

            builder.Property(BL => BL.LoanDate)
                .IsRequired();

            builder.Property(BL => BL.ReturnDate)
                .IsRequired(false);

            builder.HasOne(BL => BL.Book)
                .WithMany(B => B.BookLoans)
                .HasForeignKey(BL => BL.BookId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(BL => BL.Student)
                .WithMany(S => S.BookLoans)
                .HasForeignKey(BL => BL.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
