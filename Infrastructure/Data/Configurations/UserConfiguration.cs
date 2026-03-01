using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< Updated upstream
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

=======

// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;
>>>>>>> Stashed changes
namespace Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
<<<<<<< Updated upstream
            builder.Property(x => x.FirstName)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.LastName)
                .HasMaxLength(20)
=======
            // Primary Key
            builder.HasKey(u => u.Id);

            // Properties
            builder.Property(u => u.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(u => u.LastName)
                .HasMaxLength(50)
>>>>>>> Stashed changes
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Role)
                .HasConversion<byte>(); // tinyint

            builder.Property(x => x.Gender)
                .IsRequired();

            builder.Property(x => x.BirthDate)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();
<<<<<<< Updated upstream
=======

            builder.Property(u => u.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(u => u.IsActive)
                .IsRequired();

            // Indexes
            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasIndex(u => u.Role);
            builder.HasIndex(u => u.IsActive);
            builder.HasIndex(u => u.CreatedAt);
>>>>>>> Stashed changes
        }
    }
}