using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    public partial class FormBuatTagihan : Form
    {
        public FormBuatTagihan()
        {
            InitializeComponent();

            if (Koneksi.ModeDesain) return;

            // 12 bulan ke depan, mulai dari bulan ini
            for (int i = 0; i < 12; i++)
            {
                var bulan = DateTime.Today.AddMonths(i);
                cmbBulan.Items.Add(bulan.ToString("MMMM yyyy", Koneksi.Indo()));
            }
            if (cmbBulan.Items.Count > 0)
                cmbBulan.SelectedIndex = 0;

            MuatPenghuni();
            cmbPenghuni.SelectedIndexChanged += cmbPenghuni_SelectedIndexChanged;
            IsiHargaOtomatis();

            Control batal = Koneksi.Temukan(this, "btnBatal");
            if (batal != null)
            {
                batal.Click += (s, e) =>
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                };
            }

            this.Shown += (s, e) =>
            {
                if (cmbPenghuni.Items.Count == 0)
                {
                    MessageBox.Show("Belum ada penghuni aktif. Tambahkan penghuni terlebih dahulu.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };
        }

        // Hanya penghuni berstatus Aktif yang bisa dibuatkan tagihan
        private void MuatPenghuni()
        {
            DataTable dt = Koneksi.Tabel(@"
                SELECT p.id_penghuni,
                       p.nama_penghuni || ' (' || IFNULL(k.no_kamar, '-') || ')' AS teks,
                       IFNULL(k.harga_per_bulan, 0) AS harga
                FROM tb_penghuni p
                LEFT JOIN tb_kamar k ON k.id_kamar = p.id_kamar
                WHERE p.status_penghuni = 'Aktif'
                ORDER BY p.nama_penghuni;");

            cmbPenghuni.DisplayMember = "teks";
            cmbPenghuni.ValueMember = "id_penghuni";
            cmbPenghuni.DataSource = dt;
        }

        // Jumlah tagihan otomatis terisi dengan harga sewa kamar penghuni
        private void IsiHargaOtomatis()
        {
            DataRowView r = cmbPenghuni.SelectedItem as DataRowView;
            if (r == null) return;
            decimal harga = Convert.ToDecimal(r["harga"]);
            txtJumlah.Text = harga > 0 ? harga.ToString("0") : "";
        }

        private void cmbPenghuni_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsiHargaOtomatis();
        }

        private void txtJumlah_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            DataRowView pilih = cmbPenghuni.SelectedItem as DataRowView;
            if (pilih == null || cmbBulan.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih penghuni dan bulan tagihan.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtJumlah.Text, out decimal jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah tagihan harus berupa angka lebih dari 0.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPenghuni = Convert.ToInt32(pilih["id_penghuni"]);
            string bulan = cmbBulan.SelectedItem.ToString();

            try
            {
                using (SQLiteConnection conn = Koneksi.GetConnection())
                {
                    // Cegah tagihan ganda untuk penghuni & bulan yang sama
                    int ada;
                    using (var cmdCek = new SQLiteCommand(
                        "SELECT COUNT(*) FROM tb_tagihan WHERE id_penghuni = @p AND bulan_tagihan = @b;", conn))
                    {
                        cmdCek.Parameters.Add(Koneksi.P("@p", idPenghuni));
                        cmdCek.Parameters.Add(Koneksi.P("@b", bulan));
                        ada = Convert.ToInt32(cmdCek.ExecuteScalar());
                    }

                    if (ada > 0)
                    {
                        MessageBox.Show("Tagihan bulan " + bulan + " untuk penghuni ini sudah ada.",
                            "Duplikat Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var cmdIns = new SQLiteCommand(
                        "INSERT INTO tb_tagihan (id_penghuni, bulan_tagihan, jumlah_tagihan, status_tagihan) " +
                        "VALUES (@p, @b, @j, 'Belum Lunas');", conn))
                    {
                        cmdIns.Parameters.Add(Koneksi.P("@p", idPenghuni));
                        cmdIns.Parameters.Add(Koneksi.P("@b", bulan));
                        cmdIns.Parameters.Add(Koneksi.P("@j", jumlah));
                        cmdIns.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Tagihan berhasil dibuat!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal menyimpan tagihan (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan tagihan: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}