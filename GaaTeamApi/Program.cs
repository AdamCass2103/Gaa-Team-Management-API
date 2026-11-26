using GaaTeamApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;   // Fix CS0246: must reference the Scalar namespace
using MySql.EntityFrameworkCore.Extensions;   // Fix CS1061: UseMySQL extension method is in this namespace

namespace GaaTeamApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Default")
            ?? "Server=localhost;Port=3306;Database=gaa_team_db;User=root;Password=;";

        // Fix CS1061 and CS0103: Oracle provider uses UseMySQL (case-sensitive), no need for ServerVersion
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySQL(connectionString));

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();   // Fix CS1061 on WebApplication
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}