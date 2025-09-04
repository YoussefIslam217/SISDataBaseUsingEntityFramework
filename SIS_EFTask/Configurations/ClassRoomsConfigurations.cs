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
    public class ClassRoomsConfigurations : IEntityTypeConfiguration<ClassRooms>
    {
        public void Configure(EntityTypeBuilder<ClassRooms> builder)
        {
            builder.HasKey(CR => CR.ClassRoomsId);
            builder.Property(CR => CR.ClassRoomsId)
                .UseIdentityColumn(1,1);

            builder.Property(CR => CR.Building)
                .IsRequired();

            builder.Property(CR => CR.RoomNumber)
                .IsRequired();

            builder.Property(CR => CR.Capacity)
                .IsRequired();
            builder.HasCheckConstraint("CK_ClassRooms_Capacity", "[Capacity] > 0");
        }
    }
}
