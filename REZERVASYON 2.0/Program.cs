using REZERVASYON_2._0.Services;

namespace REZERVASYON_2._0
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
            AppData.LoadAll();
            Application.Run(new Form1());

            ApplicationConfiguration.Initialize();
        }
    }
}