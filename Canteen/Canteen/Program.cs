using Canteen.Interfaces;
using Canteen.Models;
using Canteen.Reposs;

namespace Canteen
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<Context>();


            builder.Services.AddScoped<IUser,Userrepo>();
            builder.Services.AddScoped<Istaff,StaffRepo>();
            builder.Services.AddScoped<Ifood,FoodRepo>();
            builder.Services.AddScoped<IOrder, OederRepo>();


          var app = builder.Build();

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
    }
}
