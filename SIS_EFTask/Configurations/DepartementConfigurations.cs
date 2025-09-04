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
    internal class DepartementConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(D => D.DepartmentId);
            builder.Property(D => D.DepartmentId)
                .UseIdentityColumn(1, 1);

            builder.Property(D => D.Name)
                .IsRequired();
            builder.HasIndex(D => D.Name)
                .IsUnique();

            builder.Property(D => D.OfficeLocation)
                .IsRequired(false);

            builder.HasOne(D => D.HeadOfDepartment)
                .WithOne(I => I.DepartmentHeaded)
                .HasForeignKey<Department>(D => D.HeadOfDepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
