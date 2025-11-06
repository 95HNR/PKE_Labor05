using System;
using System.Windows.Forms;
using System.Data.Entity;

namespace PKE_Labor05
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // egyedleges adatkönyvtár beállítása
            string dataDir = @"C:\Users\Hunor\Documents\Egyetem masodik ev 2025-2026\GitHub\PKE_Labor\PKE_Labor05";
            System.IO.Directory.CreateDirectory(dataDir);
            AppDomain.CurrentDomain.SetData("DataDirectory", dataDir);

            Database.SetInitializer(new AdatbazisInicializalo());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
