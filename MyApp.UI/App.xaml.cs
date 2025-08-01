using MyApp.Application.Services;
using MyApp.Domain;
using System;
using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Infrastructure;

namespace MyApp.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql("your_connection_string_here"));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

            ServiceProvider = services.BuildServiceProvider();

            base.OnStartup(e);
        }


    }

}
