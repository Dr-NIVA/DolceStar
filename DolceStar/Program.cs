using DolceStar.ApplicationViews.Users;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar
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
            ApplicationConfiguration.Initialize();
            new DolceStarDbContext().Database.Migrate();
            Application.Run(new Login());
        }
    }
}