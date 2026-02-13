using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<User> Users { get; set; } = default!;



        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {
            

        }
       
    }
}
