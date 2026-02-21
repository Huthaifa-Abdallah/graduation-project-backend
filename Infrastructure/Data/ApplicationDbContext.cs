using Domain.Entities;
using Domain.Entities.UserEntity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<DomainUser> Users => Set<DomainUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {
            

        }
       
    }
}
