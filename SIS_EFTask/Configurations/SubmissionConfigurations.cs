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
    public class SubmissionConfigurations : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {
            builder.HasKey(Su => Su.SubmissionId);
            builder.Property(Su => Su.SubmissionId)
                .UseIdentityColumn(1, 1);

            builder.Property(Su => Su.SubmissionDate)
                .IsRequired();

            builder.Property(Su => Su.Grade)
                .IsRequired(false);

            #region 1-to-M with Assignment
            builder.HasOne(Su => Su.Assignment)
                .WithMany(A => A.Submissions)
                .HasForeignKey(Su => Su.AssignmentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion

            #region 1-to-M with Student
            builder.HasOne(Su => Su.Student)
                .WithMany(St => St.Submissions)
                .HasForeignKey(Su => Su.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
