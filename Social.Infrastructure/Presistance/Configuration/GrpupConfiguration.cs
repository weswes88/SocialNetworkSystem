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
    public class GrpupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.Property(p => p.GroupName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.GroupTitle)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.About)
                .HasMaxLength(400);

            builder.Property(p => p.Description)
                .HasMaxLength(400);

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

        }
    }
}
