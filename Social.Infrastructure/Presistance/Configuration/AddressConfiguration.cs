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
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(a => a.Town)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(a => a.Street)
                .HasMaxLength(150);

        }
    }
}
