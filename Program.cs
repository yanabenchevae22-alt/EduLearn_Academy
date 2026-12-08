using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

        var app = builder.Build();

        await SeedDataAsync(app.Services);

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }

    private static async Task SeedDataAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var courseRepository = scope.ServiceProvider.GetRequiredService<IRepository<Course>>();

        var courses = new List<Course>
        {
            new Course { Id = 1, CourseName = "Програмиране" },
            new Course { Id = 2, CourseName = "Математика" },
            new Course { Id = 3, CourseName = "Чужди езици" }
        };

        foreach (var course in courses)
        {
            await courseRepository.AddAsync(course);
        }
    }
}
