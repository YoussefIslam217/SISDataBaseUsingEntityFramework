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
    public class LibraryConfiguration : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(L => L.LibraryId);
            builder.Property(L=>L.LibraryId)
                .UseIdentityColumn(1,1);

            builder.Property(L => L.Name)
                .IsRequired();

            builder.Property(L => L.Location)
                .IsRequired();

        }
    }
}
