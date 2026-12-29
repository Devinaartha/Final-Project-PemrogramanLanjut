using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    internal static class Program
    {
        private static ApplicationContext konteks;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            konteks = new ApplicationContext();
            Pindah(new FormLogin());
            Application.Run(konteks);
        }

        // Tampilkan form baru dulu, baru tutup yang lama
        public static void Pindah(Form formBaru)
        {
            Form formLama = konteks.MainForm;
            konteks.MainForm = formBaru;
            formBaru.Show();
            if (formLama != null) formLama.Close();
        }
    }
}
