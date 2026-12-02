using GaaTeamApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using MySql.EntityFrameworkCore.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GaaTeamApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Default");

        if (builder.Environment.IsDevelopment())
        {
            // Local XAMPP MySQL
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySQL(connectionString!));
        }
        else
        {
            // Production Cloud SQLite
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=GaaTeamApi.db"));
        }

        // --- ADD AUTHENTICATION ---
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            });

        builder.Services.AddControllers();

        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        var app = builder.Build();

        // Create SQLite database automatically on the cloud server
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (!app.Environment.IsDevelopment())
            {
                db.Database.EnsureCreated();
            }
        }

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseDefaultFiles();  // Serves your index.html
        app.UseStaticFiles();   // Serves your index.html

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}