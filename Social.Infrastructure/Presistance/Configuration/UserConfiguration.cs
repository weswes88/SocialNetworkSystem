using Microsoft.Data.SqlClient;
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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.UserName)
                 .IsRequired()
                 .HasMaxLength(200);

            builder.Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.Email)
                .IsRequired();
            
            builder.Property(u => u.Name)
                .IsRequired ()
                .HasMaxLength(200);

            builder.Property(u => u.Gender)
                .IsRequired()
                .HasDefaultValue('M');

            builder.Property(u => u.marital_status)
               .IsRequired()
               .HasDefaultValue('S');

        }
    }
}
