using Application;
using Infrastructure;
using API.Middleware;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.JsonWebTokens;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            // Add Services from Layers
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);

            builder.Services.AddControllers();
            

            
            // ?? JWT Authentication Setup
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            string? rawToken = null;
                            
                            if (context.SecurityToken is JwtSecurityToken jwtToken)
                            {
                                rawToken = jwtToken.RawData;
                            }
                            else if (context.SecurityToken is JsonWebToken jsonToken)
                            {
                                rawToken = jsonToken.EncodedToken;
                            }

                            if (!string.IsNullOrEmpty(rawToken))
                            {
                                var repo = context.HttpContext.RequestServices.GetRequiredService<Application.Abstractions.IBlacklistedTokenRepository>();
                                var isBlacklisted = await repo.IsBlacklistedAsync(rawToken);
                                
                                if (isBlacklisted)
                                {
                                    context.Fail("This token has been deactivated (logged out).");
                                }
                            }
                        }
                    };
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter your JWT token in the text input below.\r\n\r\nExample: \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseSwagger();
            app.UseSwaggerUI();

            // app.UseHttpsRedirection();

            // Serve static files (avatars, etc.) from wwwroot/
            app.UseStaticFiles();

            app.UseAuthentication(); // Must be placed exactly here before UseAuthorization!
            app.UseAuthorization();

            app.MapControllers();
            app.MapGet("/", () => "API is running successfully");

            // Seed avatars on startup if table is empty
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.ApplicationDbContext>();
                    if (!db.Avatars.Any())
                    {
                        var baseUrl = "https://graduation-project-backend-j3bw.onrender.com/avatars/";
                        var avatarFiles = new[]
                        {
                            ("AOT Owl", "AOT_OWL.png"),
                            ("Astronaut Owl", "AstronautOWL.png"),
                            ("Bab Alahara Owl", "BabAlaharaOWL.png"),
                            ("Bedouin Owl", "BedawinOwl.png"),
                            ("Carpenter Owl", "CarpenterOWL.png"),
                            ("Celebrate Owl", "Celebrate_OWL.png"),
                            ("Chess Owl", "Chess_owl.png"),
                            ("Cooking Owl", "Cooking_owl.png"),
                            ("Death Note Owl", "Deathnote_OWL.png"),
                            ("Dexter Owl", "Dexter1OWL.png"),
                            ("Doctor Owl", "DoctorOWl.png"),
                            ("Egyptian Owl", "EgyptionOWL.png"),
                            ("Gamer Owl", "GamerOWL.png"),
                            ("Girl Gamer Owl", "GirlGamerOWl.png"),
                            ("Girl Owl", "GirlOWL.png"),
                            ("Gym Owl", "Gym_OWl.png"),
                            ("Italian Owl", "Italian_OWL.png"),
                            ("Ninja Owl", "Ninja_OWL.png"),
                            ("Painter Owl", "Painter_OWL.png"),
                            ("Palestinian Owl", "Palistanian_owl.png"),
                            ("Police Owl", "Police_Owl.png"),
                            ("Singer Owl", "Singer_owl.png"),
                            ("Superhero Owl", "Superhero_owl.png"),
                            ("Coffee Addict Owl", "coffee_addict_owl.png"),
                            ("Cute Girl Owl", "cute_girl_owl.png"),
                            ("Developer Owl", "developer_owl.png"),
                            ("Dexter 2 Owl", "dexter2_owl.png"),
                            ("Farmer Owl", "farmer_owl.png"),
                            ("Jordanian Owl", "jordanian_owl.png"),
                            ("Pirate Owl", "pirate_owl.png"),
                            ("Saudi Owl", "saudi_owl.png"),
                            ("Turkish Owl", "turkishOwl.png"),
                            ("Viking Owl", "viking_owl.png"),
                            ("Waving Owl", "wavingOwl.png"),
                        };

                        foreach (var (name, file) in avatarFiles)
                        {
                            db.Avatars.Add(new Domain.Entities.Avatar.Avatar(name, baseUrl + file));
                        }
                        db.SaveChanges();
                    }
                }
                catch { /* Silently skip if DB not ready */ }

                // Ensure br3e avatar exists (added after initial seed)
                try
                {
                    var db2 = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.ApplicationDbContext>();
                    var br3eUrl = "https://graduation-project-backend-j3bw.onrender.com/avatars/br3e.jpeg";
                    if (!db2.Avatars.Any(a => a.ImageUrl == br3eUrl))
                    {
                        db2.Avatars.Add(new Domain.Entities.Avatar.Avatar("Br3e Owl", br3eUrl));
                        db2.SaveChanges();
                    }
                }
                catch { }
            }

            app.Run();
        }
    }
}
