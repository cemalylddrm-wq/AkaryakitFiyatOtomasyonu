using System;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => Ui.Hata(null, e.Exception);
            Application.Run(new MainForm());
        }
    }
}
