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

            public UserControlLaporanKeuangan()
            {
                InitializeComponent();
            }

            private void UserControlLaporan_Load(object sender, EventArgs e)
            {
                dtpDari.Value = DateTime.Today.AddMonths(-5);
                dtpSampai.Value = DateTime.Today;
                TampilkanLaporan();
            }

            private void btnTampilkan_Click(object sender, EventArgs e)
            {
                TampilkanLaporan();
            }

            // CONTOH DATA, belum dari database. Ganti isi method ini dengan query.
            // Kolom yang dikembalikan: bulan (DateTime), tagihan (decimal), dibayar (decimal)
            private DataTable AmbilData(DateTime dari, DateTime sampai)
            {
                var tabel = new DataTable();
                tabel.Columns.Add("bulan", typeof(DateTime));
                tabel.Columns.Add("tagihan", typeof(decimal));
                tabel.Columns.Add("dibayar", typeof(decimal));

                decimal[,] contoh =
                {
                { 7, 850000, 850000 }, { 8, 850000, 850000 }, { 9, 850000, 850000 },
                { 10, 1250000, 1250000 }, { 11, 850000, 850000 }, { 12, 2950000, 1250000 }
            };
                for (int i = 0; i < contoh.GetLength(0); i++)
                {
                    var bulan = new DateTime(2026, (int)contoh[i, 0], 1);
                    if (bulan >= dari && bulan <= sampai)
                        tabel.Rows.Add(bulan, contoh[i, 1], contoh[i, 2]);
                }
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

                new LaporanCetak(data, "Oktober - November 2026").TampilkanPreview(this.FindForm());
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

                    g.DrawString("Laporan Keuangan Kos KataKita", judul, Brushes.Black, x, y);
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
