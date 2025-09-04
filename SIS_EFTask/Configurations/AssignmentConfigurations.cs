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
    internal class AssignmentConfigurations : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.HasKey(A => A.AssignmentId);
            builder.Property(A => A.AssignmentId)
                .UseIdentityColumn(1, 1);

            builder.Property(A => A.Title)
                .IsRequired();

            builder.Property(A => A.Description)
                .IsRequired(false);

            builder.Property(A => A.DueDate)
                .IsRequired();

            builder.HasOne(A => A.Course)
                .WithMany(C => C.Assignments)
                .HasForeignKey(A => A.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
