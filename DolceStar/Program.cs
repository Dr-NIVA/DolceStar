using DolceStar.ApplicationViews;
using DolceStar.ApplicationViews.Configuration;
using DolceStar.ApplicationViews.Users;
using DolceStar.Infrastructure.Database;
using DolceStar.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DolceStar
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            //for onli one instance of my app
            var instance = Process.GetProcessesByName("DolceStar");
            if (instance.Length == 1)
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                new DolceStarDbContext().Database.Migrate();
                //-- Declare services --//
                var licenseService = new LicenseService();
                var configurationService = new ConfigurationService();
                var userService = new UserService();

                Application.Run(new ApplicationViews.License.LicenseHandlerView());

                var license = await licenseService.GetLicenseInfoAsync();

                if (license == null)
                {
                    return;
                }

                if (!license.Active)
                {
                    return;
                }

                if (!await configurationService.ExistAsync())
                {
                    Application.Run(new DolceConfig(null));
                }

                if (!await configurationService.ExistAsync())
                {
                    return;
                }

                if (!await userService.ExistAsync())
                {
                    Application.Run(new UserForm(null, -1));
                }

                if (!await userService.ExistAsync())
                {
                    return;
                }

                Application.Run(new DolceStarHome());
            }
        }
    }
}