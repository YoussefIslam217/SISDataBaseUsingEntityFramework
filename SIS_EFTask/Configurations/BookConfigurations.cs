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
    internal class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.BookId);
            builder.Property(b => b.BookId)
                .UseIdentityColumn(1, 1);

            builder.Property(b => b.Title)
                .IsRequired();

            builder.Property(b => b.Author)
                .IsRequired();

            builder.Property(b => b.ISBN)
                .IsRequired();
            builder.HasIndex(b => b.ISBN)
                .IsUnique();

            builder.HasOne(B => B.Library)
                .WithMany(L => L.Books)
                .HasForeignKey(B => B.LibraryId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

}
