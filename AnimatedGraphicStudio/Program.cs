using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace AnimatedGraphicStudio
{
    //     Боян Ангелов Мирчев
    //         F113037

    internal static class Program
    {
        [System.STAThread]
        static void Main()
        {
            var settings = AppSettings.Load(AppPaths.SettingsFile);

            // Прилагаме културата преди UI да се построи

            var ci = new CultureInfo(settings.UiCulture);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(settings));
        }
    }
}