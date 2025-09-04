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
    public class CourseScheduleConfigurations : IEntityTypeConfiguration<CourseSchedule>
    {
        public void Configure(EntityTypeBuilder<CourseSchedule> builder)
        {
            builder.HasKey(CS => CS.ScheduleId);
            builder.Property(CS => CS.ScheduleId)
                .UseIdentityColumn(1, 1);

            builder.Property(CS => CS.DayOfWeek)
                .IsRequired();

            builder.Property(CS => CS.StartTime)
                .IsRequired();

            builder.Property(CS => CS.EndTime)
                .IsRequired();

            builder.HasOne(CS => CS.Course)
                .WithMany(C => C.courseSchedules)
                .HasForeignKey(CS => CS.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(CS => CS.Instructor)
                .WithMany(I => I.courseSchedules)
                .HasForeignKey(CS => CS.InstructorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(CS => CS.ClassRooms)
                .WithMany(CR => CR.courseSchedules)
                .HasForeignKey(CS => CS.ClassRoomsId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
