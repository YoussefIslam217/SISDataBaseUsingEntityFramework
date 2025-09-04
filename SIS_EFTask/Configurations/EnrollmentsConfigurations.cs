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
    public class EnrollmentsConfigurations : IEntityTypeConfiguration<Enrollments>
    {
        public void Configure(EntityTypeBuilder<Enrollments> builder)
        {
            builder.HasKey(E => E.EnollmentId);
            builder.Property(E => E.EnollmentId)
                .UseIdentityColumn(1, 1);

            builder.HasIndex(E => new { E.StudentId, E.CourseId })
                .IsUnique();


            #region 1-to-M with Student with Enrollments
            builder.HasOne(E => E.Student)
                .WithMany(S => S.Enrollments)
                .HasForeignKey(E => E.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion

            #region 1-to-M with Course with Enrollments
            builder.HasOne(E => E.Course)
                .WithMany(C => C.Enrollments)
                .HasForeignKey(E => E.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }

}
