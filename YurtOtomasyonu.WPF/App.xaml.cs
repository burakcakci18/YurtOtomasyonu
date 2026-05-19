using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.BusinessLayer.Concrete;
using YurtOtomasyonu.DataAccessLayer.Context;
using YurtOtomasyonu.DataAccessLayer.UoW;
using YurtOtomasyonu.WPF.Mappings;
using AutoMapper;

namespace YurtOtomasyonu.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);

            _serviceProvider = services.BuildServiceProvider();

            // DB: Migration uygula
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<YurtDbContext>();
                db.Database.Migrate();
            }

            // Ana pencereyi aç
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // DbContext
            services.AddDbContext<YurtDbContext>(options =>
                options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=YurtAppDb;Trusted_Connection=True;"),
                ServiceLifetime.Transient);

            // UnitOfWork
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            // Business Services
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IKullaniciService, KullaniciService>();
            services.AddTransient<IOdaService, OdaService>();
            services.AddTransient<IKayitService, KayitService>();
            services.AddTransient<IYoklamaService, YoklamaService>();

            // AutoMapper
            services.AddAutoMapper(typeof(YurtMappingProfile));

            // MainWindow
            services.AddTransient<MainWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }

}
