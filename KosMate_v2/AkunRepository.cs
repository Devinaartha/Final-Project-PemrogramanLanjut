using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace KosMate_v2
{
    internal static class AkunRepository
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KosKataKita");
        private static readonly string FileAkun = Path.Combine(Folder, "akun.txt");

        public static bool AdaAkun()
        {
            return File.Exists(FileAkun) && File.ReadLines(FileAkun).Any(b => b.Length > 0);
        }

        public static bool Tambah(string nama, string username, string password)
        {
            if (Cari(username) != null) return false;

            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            Directory.CreateDirectory(Folder);
            string baris = string.Join("|", username, nama.Replace("|", " "),
                Convert.ToBase64String(salt), Hash(password, salt));
            File.AppendAllText(FileAkun, baris + Environment.NewLine, Encoding.UTF8);
            return true;
        }

        public static bool CekLogin(string username, string password)
        {
            string[] data = Cari(username);
            return data != null && Hash(password, Convert.FromBase64String(data[2])) == data[3];
        }

        private static string[] Cari(string username)
        {
            if (!File.Exists(FileAkun)) return null;

            return File.ReadLines(FileAkun, Encoding.UTF8)
                .Select(b => b.Split('|'))
                .FirstOrDefault(d => d.Length == 4 &&
                    d[0].Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        private static string Hash(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(kdf.GetBytes(32));
            }
        }
    }
}
