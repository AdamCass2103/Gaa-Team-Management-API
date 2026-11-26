using GaaTeamApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using MySql.EntityFrameworkCore.Extensions;

namespace GaaTeamApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Default")
            ?? "Server=localhost;Port=3306;Database=gaa_team_db;User=root;Password=;";

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySQL(connectionString));

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}