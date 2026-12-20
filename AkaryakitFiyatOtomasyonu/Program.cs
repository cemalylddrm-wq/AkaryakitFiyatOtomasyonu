using System;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            // Beklenmeyen hatalarda uygulamanın sessizce kapanmasını engeller.
            Application.ThreadException += (sender, e) =>
                MessageBox.Show(e.Exception.Message, "Beklenmeyen Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new MainForm());
        }
    }
}
