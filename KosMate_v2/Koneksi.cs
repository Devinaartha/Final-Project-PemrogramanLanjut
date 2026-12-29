using System;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Windows.Forms;

namespace KosMate_v2
{
    public class Koneksi
    {
        public static bool ModeDesain { get; set; } = false;

        public static string ConnectionString
        {
            get
            {
                string dbPath = @"D:\PL\Final Project\Pemrograman Lanjut\Database\PengelolaanKos.db";
                return $"Data Source={dbPath};Version=3;Foreign Keys=True;";
            }
        }

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            using (var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
                cmd.ExecuteNonQuery();
            return conn;
        }

        // --- PARAMETER ---
        public static SQLiteParameter P(string nama, object nilai)
            => new SQLiteParameter(nama, nilai ?? DBNull.Value);

        // --- FORMAT ANGKA / RUPIAH / TANGGAL ---
        public static CultureInfo Indo()
            => new CultureInfo("id-ID");

        public static string Indo(decimal angka)
            => angka.ToString("N0", new CultureInfo("id-ID"));

        public static string Indo(int angka)
            => angka.ToString("N0", new CultureInfo("id-ID"));

        public static string Indo(double angka)
            => angka.ToString("N0", new CultureInfo("id-ID"));

        public static string Rupiah(decimal angka)
            => "Rp " + angka.ToString("N0", new CultureInfo("id-ID"));

        public static string Rupiah(int angka)
            => "Rp " + angka.ToString("N0", new CultureInfo("id-ID"));

        // --- TABEL (SELECT -> DataTable) ---
        public static DataTable Tabel(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = GetConnection())
                return Tabel(conn, sql, parameters);
        }

        public static DataTable Tabel(SQLiteConnection conn, string sql, params SQLiteParameter[] parameters)
        {
            var dt = new DataTable();
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var da = new SQLiteDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        // --- SKALAR (SELECT 1 nilai) ---
        public static object Skalar(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = GetConnection())
                return Skalar(conn, sql, parameters);
        }

        public static object Skalar(SQLiteConnection conn, string sql, params SQLiteParameter[] parameters)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        // --- JALANKAN (INSERT / UPDATE / DELETE) ---
        public static int Jalankan(string sql, params SQLiteParameter[] parameters)
        {
            using (var conn = GetConnection())
                return Jalankan(conn, sql, parameters);
        }

        public static int Jalankan(SQLiteConnection conn, string sql, params SQLiteParameter[] parameters)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        // --- TEMUKAN DATA (1 baris) ---
        public static DataRow Temukan(string sql, params SQLiteParameter[] parameters)
        {
            var dt = Tabel(sql, parameters);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // --- TEMUKAN KONTROL UI (mendukung 1 sampai 3 fallback nama kontrol) ---
        public static Control Temukan(Control parent, string nama)
        {
            if (parent == null || string.IsNullOrWhiteSpace(nama)) return null;
            var matches = parent.Controls.Find(nama, true);
            return matches.Length > 0 ? matches[0] : null;
        }

        public static Control Temukan(Control parent, string nama, string fallback)
            => Temukan(parent, nama) ?? Temukan(parent, fallback);

        public static Control Temukan(Control parent, string n1, string n2, string n3)
            => Temukan(parent, n1) ?? Temukan(parent, n2) ?? Temukan(parent, n3);

        // --- HELPER UI ---
        public static void SetTeks(Control parent, string nama, string teks)
        {
            var ctrl = Temukan(parent, nama);
            if (ctrl != null) ctrl.Text = teks;
        }

        public static void Pasang(ComboBox combo, DataTable dt, string display, string value)
        {
            if (combo == null || dt == null) return;
            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataSource = dt;
        }

        // --- LOGIKA BISNIS KOSMATE ---
        public static void SinkronStatusKamar(int idKamar)
        {
            string sql = @"
                UPDATE tb_kamar
                SET status_kamar = CASE
                    WHEN EXISTS (SELECT 1 FROM tb_penghuni WHERE id_kamar = @id)
                    THEN 'Terisi'
                    ELSE 'Kosong'
                END
                WHERE id_kamar = @id;";
            Jalankan(sql, P("@id", idKamar));
        }

        public static void HitungUlangTagihan(int idTagihan)
        {
            string sql = @"
                UPDATE tb_tagihan
                SET status_tagihan = CASE
                    WHEN IFNULL((SELECT SUM(nominal_bayar) FROM tb_pembayaran WHERE id_tagihan = @id), 0) >= jumlah_tagihan
                    THEN 'Lunas'
                    ELSE 'Belum Lunas'
                END
                WHERE id_tagihan = @id;";
            Jalankan(sql, P("@id", idTagihan));
        }
    }
}