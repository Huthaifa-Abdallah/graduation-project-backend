using Domain.Entities;
using Domain.Entities.UserEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;
namespace Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<DomainUser>
    {
        public void Configure(EntityTypeBuilder<DomainUser> builder)
        {
            builder.Property(u => u.FirstName)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(u => u.LastName)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(u => u.Email)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.Gender)
                 .HasConversion<int>();

            builder.Property(u => u.Role)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(u => u.BirthDate)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(u => u.PasswordHash).HasColumnType("nvarchar(255)")
                .HasMaxLength(255)
                .IsRequired();
             builder.Property(u => u.IsActive)
                .IsRequired();
        }
    }
}
