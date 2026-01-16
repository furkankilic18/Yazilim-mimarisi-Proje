
using BLL.Services.KategoriServices;
using BLL.Services.KitapServices;
using BLL.Services.OduncServices;
using BLL.Services.UyeServices;
using BLL.Services.YazarServices;
using DAL.Context;
using DAL.Repository.Abstract;
using DAL.Repository.Concrate;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PL
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ServiceCollection services = new ServiceCollection();

            services.AddTransient<DbContext, KutuphaneDbContext>();

            services.AddTransient<IKitapRepository, KitapRepository>();
            services.AddTransient<IKategoriRepository, KategoriRepository>();
            services.AddTransient<IYazarRepository, YazarRepository>();
            services.AddTransient<IUyeRepository, UyeRepository>();
            services.AddTransient<IOduncRepository, OduncRepository>();

            services.AddTransient<IKitapServices, KitapServices>();
            services.AddTransient<IKategoriServices, KategoriServices>();
            services.AddTransient<IYazarServices, YazarServices>();
            services.AddTransient<IUyeServices, UyeServices>();
            services.AddTransient<IOduncServices, OduncServices>();
            services.AddTransient<FrmAnaMenu>();

            ServiceProvider serviceProvider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();
            Application.Run(serviceProvider.GetService<FrmAnaMenu>());
        }
    }
}