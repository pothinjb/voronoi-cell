using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace VoronoiCell.Viewer
{
    internal static class Program
    {
        /// <summary>Entry point of the viewer.</summary>
        [STAThread]
        private static void Main()
        {
            // Decimal point, whatever the culture of the system.
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
