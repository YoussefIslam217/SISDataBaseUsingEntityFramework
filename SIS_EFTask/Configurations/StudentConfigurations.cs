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
    public class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(S => S.StudentId);
            builder.Property(S=>S.StudentId)
                .UseIdentityColumn(1,1);

            builder.Property(S => S.FullName)
                .IsRequired();

            builder.HasIndex(S => S.Email)
                .IsUnique();
            builder.Property(S => S.Email)
                .IsRequired();

            builder.Property(S => S.Phone)
                .IsRequired(false);

            builder.Property(S => S.BirthDate)
                .IsRequired();

            builder.Property(S => S.Address)
                .IsRequired(false);

            #region 1-to-M Student with Department
            builder.HasOne(S => S.Department)
                .WithMany(D => D.Students)
                .HasForeignKey(S => S.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
