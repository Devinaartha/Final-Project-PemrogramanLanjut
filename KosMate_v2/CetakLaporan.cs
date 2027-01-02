using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    public class BarisLaporan
    {
        public string Bulan { get; set; }
        public decimal Tagihan { get; set; }
        public decimal Dibayar { get; set; }
        public decimal Sisa { get { return Tagihan - Dibayar; } }
    }

    // Mencetak / menampilkan pratinjau Laporan Keuangan dengan tampilan rapi
    public class LaporanCetak
    {
        private readonly List<BarisLaporan> _data;
        private readonly string _periode;

        private int _idx;
        private int _halaman;
        private bool _totalSudah;

        private Font _fMerek, _fJudul, _fKecil, _fTabel, _fTabelB, _fNilai;

        // Warna (palet Ocean Blue)
        private static readonly Color BiruTua = Color.FromArgb(12, 74, 110);
        private static readonly Color TeksGelap = Color.FromArgb(15, 23, 42);
        private static readonly Color TeksRedup = Color.FromArgb(100, 116, 139);
        private static readonly Color GarisTipis = Color.FromArgb(220, 229, 238);
        private static readonly Color Zebra = Color.FromArgb(240, 249, 255);
        private static readonly Color BiruMuda = Color.FromArgb(186, 230, 253);
        private static readonly Color Biru = Color.FromArgb(3, 105, 161);
        private static readonly Color Merah = Color.FromArgb(220, 38, 38);

        // Kolom tabel: No, Bulan, Tagihan, Dibayar, Sisa
        private static readonly float[] Frak = { 0.07f, 0.31f, 0.21f, 0.21f, 0.20f };
        private static readonly string[] Judul = { "No", "Bulan", "Tagihan", "Dibayar", "Sisa" };
        private static readonly StringAlignment[] Rata =
        {
            StringAlignment.Center, StringAlignment.Near, StringAlignment.Far, StringAlignment.Far, StringAlignment.Far
        };

        private const float TinggiBaris = 28f;

        public LaporanCetak(List<BarisLaporan> data, string periode)
        {
            _data = data ?? new List<BarisLaporan>();
            _periode = string.IsNullOrWhiteSpace(periode) ? "Semua periode" : periode;
        }

        // Tampilkan jendela pratinjau (dari sini pengguna bisa menekan tombol cetak)
        public void TampilkanPreview(IWin32Window pemilik)
        {
            using (PrintDocument doc = new PrintDocument())
            using (PrintPreviewDialog dlg = new PrintPreviewDialog())
            {
                doc.DocumentName = "Laporan Keuangan Kos Samudra";
                doc.DefaultPageSettings.Margins = new Margins(70, 70, 70, 70);
                doc.BeginPrint += MulaiCetak;
                doc.EndPrint += SelesaiCetak;
                doc.PrintPage += CetakHalaman;

                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!doc.PrinterSettings.IsValid)
                    doc.PrinterSettings = new PrinterSettings(); // kembali ke printer default

                dlg.Document = doc;
                dlg.Text = "Pratinjau Laporan Keuangan";
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.Size = new Size(1000, 850);
                dlg.UseAntiAlias = true;
                dlg.ShowDialog(pemilik);
            }
        }

        private void MulaiCetak(object sender, PrintEventArgs e)
        {
            _idx = 0;
            _halaman = 0;
            _totalSudah = false;

            _fMerek = new Font("Segoe UI", 20, FontStyle.Bold);
            _fJudul = new Font("Segoe UI", 12);
            _fKecil = new Font("Segoe UI", 9);
            _fTabel = new Font("Segoe UI", 10);
            _fTabelB = new Font("Segoe UI", 10, FontStyle.Bold);
            _fNilai = new Font("Segoe UI", 13, FontStyle.Bold);
        }

        private void SelesaiCetak(object sender, PrintEventArgs e)
        {
            foreach (Font f in new[] { _fMerek, _fJudul, _fKecil, _fTabel, _fTabelB, _fNilai })
                if (f != null) f.Dispose();
        }

        private static void Teks(Graphics g, string s, Font f, Color c, float x, float y, float w, float h, StringAlignment rata)
        {
            using (Brush b = new SolidBrush(c))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = rata;
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(s, f, b, new RectangleF(x, y, w, h), sf);
            }
        }

        private static void Isi(Graphics g, Color c, float x, float y, float w, float h)
        {
            using (Brush b = new SolidBrush(c)) g.FillRectangle(b, x, y, w, h);
        }

        private static void Garis(Graphics g, Color c, float tebal, float x1, float y1, float x2, float y2)
        {
            using (Pen p = new Pen(c, tebal)) g.DrawLine(p, x1, y1, x2, y2);
        }

        private void CetakHalaman(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            _halaman++;

            Rectangle m = e.MarginBounds;
            float kiri = m.Left;
            float lebar = m.Width;
            float y = m.Top;
            float batas = m.Bottom - 40; // sisakan ruang untuk footer

            decimal tTagihan = _data.Sum(d => d.Tagihan);
            decimal tBayar = _data.Sum(d => d.Dibayar);
            decimal tSisa = tTagihan - tBayar;

            // ================= KEPALA LAPORAN =================
            if (_halaman == 1)
            {
                Teks(g, "Kos Samudra", _fMerek, BiruTua, kiri, y, lebar * 0.6f, 36, StringAlignment.Near);
                Teks(g, "Laporan Keuangan", _fJudul, TeksGelap, kiri, y + 36, lebar * 0.6f, 24, StringAlignment.Near);
                Teks(g, "Periode: " + _periode, _fKecil, TeksRedup, kiri, y + 60, lebar * 0.6f, 20, StringAlignment.Near);
                Teks(g, "Dicetak: " + DateTime.Now.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("id-ID")), _fKecil, TeksRedup,
                    kiri + lebar * 0.6f, y, lebar * 0.4f, 20, StringAlignment.Far);

                y += 90;
                Garis(g, BiruTua, 3f, kiri, y, kiri + lebar, y);
                y += 18;

                // ----- Kartu ringkasan -----
                float gap = 12f;
                float bw = (lebar - 2 * gap) / 3f;
                float bh = 62f;
                string[] label = { "Total Tagihan", "Total Pemasukan", "Sisa Tunggakan" };
                decimal[] nilai = { tTagihan, tBayar, tSisa };
                Color[] warna = { TeksGelap, Biru, tSisa > 0 ? Merah : TeksGelap };

                for (int i = 0; i < 3; i++)
                {
                    float x = kiri + i * (bw + gap);
                    Isi(g, Zebra, x, y, bw, bh);
                    using (Pen p = new Pen(GarisTipis, 1f)) g.DrawRectangle(p, x, y, bw, bh);
                    Teks(g, label[i], _fKecil, TeksRedup, x + 12, y + 8, bw - 24, 20, StringAlignment.Near);
                    Teks(g, Koneksi.Rupiah(nilai[i]), _fNilai, warna[i], x + 12, y + 28, bw - 24, 28, StringAlignment.Near);
                }
                y += bh + 22;
            }
            else
            {
                Teks(g, "Laporan Keuangan Kos Samudra (lanjutan)", _fJudul, BiruTua, kiri, y, lebar, 26, StringAlignment.Near);
                y += 30;
                Garis(g, BiruTua, 2f, kiri, y, kiri + lebar, y);
                y += 14;
            }

            // ================= HEADER TABEL =================
            float[] kx = new float[Frak.Length + 1];
            kx[0] = kiri;
            for (int i = 0; i < Frak.Length; i++) kx[i + 1] = kx[i] + lebar * Frak[i];

            Isi(g, BiruTua, kiri, y, lebar, TinggiBaris);
            for (int i = 0; i < Judul.Length; i++)
                Teks(g, Judul[i], _fTabelB, Color.White, kx[i] + 8, y, kx[i + 1] - kx[i] - 16, TinggiBaris, Rata[i]);
            y += TinggiBaris;

            // ================= BARIS DATA =================
            while (_idx < _data.Count && y + TinggiBaris <= batas)
            {
                BarisLaporan d = _data[_idx];

                if (_idx % 2 == 1) Isi(g, Zebra, kiri, y, lebar, TinggiBaris);

                string[] sel =
                {
                    (_idx + 1).ToString(), d.Bulan,
                    Koneksi.Rupiah(d.Tagihan), Koneksi.Rupiah(d.Dibayar), Koneksi.Rupiah(d.Sisa)
                };

                for (int i = 0; i < sel.Length; i++)
                {
                    Color c = (i == 4 && d.Sisa > 0) ? Merah : TeksGelap;
                    Teks(g, sel[i], _fTabel, c, kx[i] + 8, y, kx[i + 1] - kx[i] - 16, TinggiBaris, Rata[i]);
                }

                Garis(g, GarisTipis, 1f, kiri, y + TinggiBaris, kiri + lebar, y + TinggiBaris);
                _idx++;
                y += TinggiBaris;
            }

            // ================= TOTAL & TANDA TANGAN =================
            if (_idx < _data.Count)
            {
                e.HasMorePages = true; // masih ada baris, lanjut halaman berikutnya
            }
            else
            {
                if (_data.Count == 0)
                {
                    Teks(g, "Tidak ada data untuk periode ini.", _fTabel, TeksRedup, kiri, y + 10, lebar, 30, StringAlignment.Center);
                    y += 50;
                    _totalSudah = true;
                }
                else if (!_totalSudah && y + TinggiBaris + 4 <= batas)
                {
                    Isi(g, BiruMuda, kiri, y, lebar, TinggiBaris + 2);
                    Garis(g, BiruTua, 2f, kiri, y, kiri + lebar, y);
                    Teks(g, "TOTAL", _fTabelB, TeksGelap, kx[0] + 8, y, kx[2] - kx[0] - 16, TinggiBaris + 2, StringAlignment.Near);
                    Teks(g, Koneksi.Rupiah(tTagihan), _fTabelB, TeksGelap, kx[2] + 8, y, kx[3] - kx[2] - 16, TinggiBaris + 2, StringAlignment.Far);
                    Teks(g, Koneksi.Rupiah(tBayar), _fTabelB, BiruTua, kx[3] + 8, y, kx[4] - kx[3] - 16, TinggiBaris + 2, StringAlignment.Far);
                    Teks(g, Koneksi.Rupiah(tSisa), _fTabelB, tSisa > 0 ? Merah : TeksGelap, kx[4] + 8, y, kx[5] - kx[4] - 16, TinggiBaris + 2, StringAlignment.Far);
                    y += TinggiBaris + 2;
                    _totalSudah = true;
                }

                // Kolom tanda tangan (hanya jika masih muat di halaman ini)
                if (_totalSudah && y + 130 <= batas)
                {
                    float tw = 190f;
                    float tx = kiri + lebar - tw;
                    Teks(g, "Mengetahui,", _fKecil, TeksGelap, tx, y + 24, tw, 18, StringAlignment.Center);
                    Teks(g, "Pemilik Kos", _fKecil, TeksGelap, tx, y + 42, tw, 18, StringAlignment.Center);
                    Garis(g, TeksGelap, 1f, tx + 15, y + 110, tx + tw - 15, y + 110);
                }

                e.HasMorePages = !_totalSudah; // total terdorong ke halaman berikutnya bila tidak muat
            }

            // ================= FOOTER =================
            float yf = m.Bottom - 24;
            Garis(g, GarisTipis, 1f, kiri, yf, kiri + lebar, yf);
            Teks(g, "KosMate - Sistem Pengelolaan Kos", _fKecil, TeksRedup, kiri, yf + 4, lebar * 0.7f, 18, StringAlignment.Near);
            Teks(g, "Halaman " + _halaman, _fKecil, TeksRedup, kiri + lebar * 0.7f, yf + 4, lebar * 0.3f, 18, StringAlignment.Far);
        }
    }
}