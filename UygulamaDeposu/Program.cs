using System;
using System.Windows.Forms;
using UygulamaDeposu.Data.Database;

namespace UygulamaDeposu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DatabaseManager.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulama Deposu veritabanı başlatılamadı.\n\n" +
                    ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            Application.Run(new MainForm());
        }
    }
}