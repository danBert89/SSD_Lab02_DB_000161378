using as1_Bertrand_000161378.Data;
using as1_Bertrand_000161378.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace as1_Bertrand_000161378
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
                            .AddEntityFrameworkStores<ApplicationDbContext>()
                            .AddDefaultTokenProviders()
                            .AddDefaultUI();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            var configuration = app.Services.GetService<IConfiguration>();

            // if you run this in a non dev enviroment it will fail
            //var hosting = app.Services.GetService<IWebHostEnvironment>();

            //if(hosting.IsDevelopment())
            //{
            var secrets = configuration.GetSection("Secrets").Get<AppSecrets>();
            DbInitializer.appSecrets = secrets;
            //}


            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    DbInitializer.SeedUsersAndRoles(scope.ServiceProvider).Wait();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Seeding failed: " + ex.InnerException?.Message ?? ex.Message);
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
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
            app.MapRazorPages();

            app.Run();
        }
    }
}
