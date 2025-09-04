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
    public class ExamConfigurations : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasKey(E => E.ExamId);
            builder.Property(E=>E.ExamId)
                .UseIdentityColumn(1,1);

            builder.Property(E => E.ExamDate)
                .IsRequired();

            builder.Property(E => E.ExamType)
                .IsRequired()
                .HasConversion<string>();

            builder.HasOne(E=>E.Course)
                .WithMany(C=>C.Exams)
                .HasForeignKey(C => C.ExamId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
