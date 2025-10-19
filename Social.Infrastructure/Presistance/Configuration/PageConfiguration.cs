using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Infrastructure.Presistance.Configuration
{
    public class PageConfiguration : IEntityTypeConfiguration<Page>
    {
        public void Configure(EntityTypeBuilder<Page> builder)
        {
            builder.Property(p => p.PageName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.PageTitle)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.About)
                .HasMaxLength(400);

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

        }
    }
}
