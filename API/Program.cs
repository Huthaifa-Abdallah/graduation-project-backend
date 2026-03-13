using Infrastructure.Repos;
using Application.Abstractions;
using Application.Security;
using Application.User.Create_User;
using Application.User.DeleteUser;
using Application.User.GetUserByID;
using Application.User.GetUsers;
using Application.User.UpdateEmail;
using Application.User.UpdateUser;

using Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

namespace API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<ApplicationDbContext>
                (options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));





            // ?? Repository
          
            builder.Services.AddScoped<IReaderProfileRepository, ReaderProfileRepository>();  
            builder.Services.AddScoped<IAuthorProfileRepository, AuthorProfileRepository>();  
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPasswordHasher, Infrastructure.Repos.BCryptPasswordHasher>();
            // ?? Handlers
            builder.Services.AddScoped<CreateUserHandler>();
            builder.Services.AddScoped<DeleteUserHandler>();
            builder.Services.AddScoped<GetUserByIdHandler>();
            builder.Services.AddScoped<GetUsersHandler>();
            builder.Services.AddScoped<UpdateUserEmailHandler>();
            builder.Services.AddScoped<UpdateUserHandler>();
        

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            

            app.Run();
        }
    }
}
