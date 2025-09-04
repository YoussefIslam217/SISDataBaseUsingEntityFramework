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
    internal class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(I => I.InstructorId);
            builder.Property(I => I.InstructorId)
                .UseIdentityColumn(1, 1);

            builder.Property(I => I.FullName)
                .IsRequired();

            builder.Property(I => I.Email)
                .IsRequired();
            builder.HasIndex(I => I.Email)
                .IsUnique();

            builder.Property(I => I.Phone)
                .IsRequired(false);

            builder.Property(I => I.HireDate)
                .IsRequired();

            #region 1-to-M with Instructor with Department
            builder.HasOne(I => I.Department)
                .WithMany(D => D.Instructors)
                .HasForeignKey(I => I.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
