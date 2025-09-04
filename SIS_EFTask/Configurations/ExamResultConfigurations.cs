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
    internal class ExamResultConfigurations : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(ER => ER.ExamResultId);
            builder.Property(ER => ER.ExamResultId)
                .UseIdentityColumn(1,1);

            builder.Property(ER => ER.Score)
                .IsRequired();
                     
            builder.HasOne(ER => ER.Student)
                .WithMany(S=>S.ExamResults)
                .HasForeignKey(ER => ER.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ER => ER.Exam)
                .WithMany(E => E.ExamResults)
                .HasForeignKey(ER => ER.ExamId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
