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
    internal class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(C => C.CourseId);
            builder.Property(C => C.CourseId)
                .UseIdentityColumn(1, 1);

            builder.Property(C => C.Title)
                .IsRequired();

            builder.Property(C => C.Credits)
                .IsRequired();
            builder.HasCheckConstraint("CK_Course_Credits", "[Credits] > 0");

            #region 1-to-M Course with Department
            builder.HasOne(C => C.Department)
                .WithMany(D => D.Courses)
                .HasForeignKey(C => C.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion

        }
    }
}
