using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    public partial class UserControlLaporanKeuangan : UserControl
    {
        private static readonly CultureInfo Indonesia = new CultureInfo("id-ID");
        private int barisCetak;
        private bool _siap;

        public UserControlLaporanKeuangan()
        {
            InitializeComponent();
            this.VisibleChanged += (s, e) => { if (_siap && Visible && !Koneksi.ModeDesain) TampilkanLaporan(); };
            dtpDari.ValueChanged += (s, e) => AturFormatBulan(dtpDari);
            dtpSampai.ValueChanged += (s, e) => AturFormatBulan(dtpSampai);
        }

        private void UserControlLaporan_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;
            dtpDari.Value = DateTime.Today.AddMonths(-5);
            dtpSampai.Value = DateTime.Today;
            AturFormatBulan(dtpDari);
            AturFormatBulan(dtpSampai);
            _siap = true;
            TampilkanLaporan();
        }

        private static void AturFormatBulan(Guna.UI2.WinForms.Guna2DateTimePicker dtp)
        {
            if (dtp == null) return;
            string namaBulan = Indonesia.TextInfo.ToTitleCase(dtp.Value.ToString("MMMM", Indonesia));
            string fmt = $"'{namaBulan}' yyyy";
            if (dtp.Format != DateTimePickerFormat.Custom) dtp.Format = DateTimePickerFormat.Custom;
            if (dtp.CustomFormat != fmt) dtp.CustomFormat = fmt;
            dtp.Invalidate();
        }

        private void btnTampilkan_Click(object sender, EventArgs e)
        {
            TampilkanLaporan();
        }

        private static bool ParseBulan(object val, out DateTime bulan)
        {
            string s = Convert.ToString(val)?.Trim() ?? "";
            string[] fmt = { "yyyy-MM", "yyyy-M", "MMMM yyyy", "MMM yyyy", "yyyy-MM-dd", "dd/MM/yyyy" };
            bool ok = DateTime.TryParseExact(s, fmt, Indonesia, DateTimeStyles.AllowWhiteSpaces, out var d)
                   || DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out d)
                   || DateTime.TryParse(s, Indonesia, DateTimeStyles.AllowWhiteSpaces, out d);
            bulan = ok ? new DateTime(d.Year, d.Month, 1) : DateTime.MinValue;
            return ok;
        }

        // Kolom yang dikembalikan: bulan (DateTime), tagihan (decimal), dibayar (decimal)
        private DataTable AmbilData(DateTime dari, DateTime sampai)
        {
            var tabel = new DataTable();
            tabel.Columns.Add("bulan", typeof(DateTime));
            tabel.Columns.Add("tagihan", typeof(decimal));
            tabel.Columns.Add("dibayar", typeof(decimal));
            if (Koneksi.ModeDesain) return tabel;

            DataTable dt = Koneksi.Tabel(@"
                SELECT t.bulan_tagihan,
                       IFNULL(t.jumlah_tagihan, 0) AS tagihan,
                       IFNULL((SELECT SUM(b.nominal_bayar) FROM tb_pembayaran b WHERE b.id_tagihan = t.id_tagihan), 0) AS dibayar
                FROM tb_tagihan t;");

            var rekap = new SortedDictionary<DateTime, decimal[]>();
            foreach (DataRow r in dt.Rows)
            {
                if (!ParseBulan(r["bulan_tagihan"], out DateTime bulan) || bulan < dari || bulan > sampai)
                    continue;

                if (!rekap.ContainsKey(bulan)) rekap[bulan] = new decimal[2];
                rekap[bulan][0] += Convert.ToDecimal(r["tagihan"]);
                rekap[bulan][1] += Convert.ToDecimal(r["dibayar"]);
            }

            foreach (var item in rekap)
                tabel.Rows.Add(item.Key, item.Value[0], item.Value[1]);

            return tabel;
        }

        private void TampilkanLaporan()
        {
            var dari = new DateTime(dtpDari.Value.Year, dtpDari.Value.Month, 1);
            var sampai = new DateTime(dtpSampai.Value.Year, dtpSampai.Value.Month, 1);
            if (dari > sampai)
            {
                MessageBox.Show("Bulan awal tidak boleh setelah bulan akhir.", "Laporan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalTagihan = 0, totalDibayar = 0;
            dgvLaporan.Rows.Clear();

            foreach (DataRow baris in AmbilData(dari, sampai).Rows)
            {
                var tagihan = (decimal)baris["tagihan"];
                var dibayar = (decimal)baris["dibayar"];
                totalTagihan += tagihan;
                totalDibayar += dibayar;

                dgvLaporan.Rows.Add(((DateTime)baris["bulan"]).ToString("MMMM yyyy", Indonesia),
                    Rupiah(tagihan), Rupiah(dibayar), Rupiah(tagihan - dibayar));
            }

            lblPemasukan.Text = Rupiah(totalDibayar);
            lblTagihan.Text = Rupiah(totalTagihan);
            lblTunggakan.Text = Rupiah(totalTagihan - totalDibayar);
            lblJumlah.Text = dgvLaporan.Rows.Count.ToString();
        }

        private static string Rupiah(decimal nilai)
        {
            return "Rp " + nilai.ToString("N0", Indonesia);
        }

        // Mengambil angka saja dari teks seperti "Rp 1.250.000" -> 1250000
        private static decimal Angka(object nilai)
        {
            if (nilai == null) return 0;
            string digit = new string(nilai.ToString().Where(char.IsDigit).ToArray());
            return digit == "" ? 0 : decimal.Parse(digit);
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            List<BarisLaporan> data = new List<BarisLaporan>();

            foreach (DataGridViewRow baris in dgvLaporan.Rows)
            {
                if (baris.IsNewRow) continue; // lewati baris kosong di bawah tabel

                data.Add(new BarisLaporan
                {
                    Bulan = baris.Cells[0].Value == null ? "" : baris.Cells[0].Value.ToString(),
                    Tagihan = Angka(baris.Cells[1].Value),
                    Dibayar = Angka(baris.Cells[2].Value)
                });
            }

            string periode = dtpDari.Value.ToString("MMMM yyyy", Indonesia) + " - " +
                             dtpSampai.Value.ToString("MMMM yyyy", Indonesia);

            new LaporanCetak(data, periode).TampilkanPreview(this.FindForm());
        }

        private void MulaiCetak(object sender, PrintEventArgs e)
        {
            barisCetak = 0;
        }

        private void docLaporan_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (var judul = new Font("Segoe UI", 16, FontStyle.Bold))
            using (var tebal = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var biasa = new Font("Segoe UI", 10))
            {
                Graphics g = e.Graphics;
                int x = e.MarginBounds.Left, y = e.MarginBounds.Top;
                int lebar = e.MarginBounds.Width / 4;

                g.DrawString("Laporan Keuangan Kos Samudra", judul, Brushes.Black, x, y);
                y += 45;
                for (int k = 0; k < 4; k++)
                    g.DrawString(dgvLaporan.Columns[k].HeaderText, tebal, Brushes.Black, x + k * lebar, y);
                y += 28;

                while (barisCetak < dgvLaporan.Rows.Count)
                {
                    if (y + 100 > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    for (int k = 0; k < 4; k++)
                        g.DrawString(Convert.ToString(dgvLaporan.Rows[barisCetak].Cells[k].Value),
                            biasa, Brushes.Black, x + k * lebar, y);
                    y += 24;
                    barisCetak++;
                }

                y += 16;
                g.DrawString("Total tagihan: " + lblTagihan.Text, tebal, Brushes.Black, x, y);
                g.DrawString("Total pemasukan: " + lblPemasukan.Text, tebal, Brushes.Black, x, y + 22);
                g.DrawString("Sisa tunggakan: " + lblTunggakan.Text, tebal, Brushes.Black, x, y + 44);
            }
        }

        private void ikonTunggakan_Click(object sender, EventArgs e)
        {

        }

        private void lblPemasukan_Click(object sender, EventArgs e)
        {

        }
    }
}