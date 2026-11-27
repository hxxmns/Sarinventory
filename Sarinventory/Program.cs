using tryulit.CLASSES;
using tryulit.FORMS;

namespace tryulit
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ApplicationConfiguration.Initialize();

            Database1.InitializeDatabase();
            Application.Run(new HomepageForm());
        }
    }
}