using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Entities.UserEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;

namespace Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            // Primary Key
            builder.HasKey(u => u.Id);

            // Properties
            builder.Property(u => u.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(u => u.LastName)
                .HasMaxLength(50)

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


            builder.Property(u => u.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(u => u.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(u => u.IsPrivateProfile)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(u => u.AvatarId)
                .IsRequired(false);

            builder.HasOne(u => u.Avatar)
                .WithMany(a => a.Users)
                .HasForeignKey(u => u.AvatarId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasIndex(u => u.Role);
            builder.HasIndex(u => u.IsActive);
            builder.HasIndex(u => u.CreatedAt);

        }
    }
}