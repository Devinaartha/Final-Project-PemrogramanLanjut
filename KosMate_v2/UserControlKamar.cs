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
    public partial class UserControlKamar : UserControl
    {
        public UserControlKamar()
        {
            InitializeComponent();

            if (txtCari != null)
            {
                txtCari.TextChanged -= txtCariKamar_TextChanged;
                txtCari.TextChanged += txtCariKamar_TextChanged;
            }

            if (cmbListStatus != null)
            {
                cmbListStatus.SelectedIndexChanged -= cmbFilterStatus_SelectedIndexChanged;
                cmbListStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
            }

            if (btnHapus != null) // Ganti btnHapus dengan nama tombol di Designer jika berbeda
            {
                btnHapus.Click -= btnHapusKamar_Click;
                btnHapus.Click += btnHapusKamar_Click;
            }
        }


        private void UserControlKamar_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;

            if (cmbListStatus != null && cmbListStatus.Items.Count == 0)
            {
                cmbListStatus.Items.AddRange(new object[] { "Semua", "Kosong", "Terisi" });
                cmbListStatus.SelectedIndex = 0;
            }

            LoadDataKamar();
        }

        public void LoadDataKamar()
        {
            if (Koneksi.ModeDesain) return;

            string keyword = txtCari != null ? txtCari.Text.Trim() : string.Empty;
            string status = (cmbListStatus != null && cmbListStatus.SelectedItem != null)
                ? cmbListStatus.SelectedItem.ToString()
                : "Semua";

            string query = @"
                SELECT
                    id_kamar,
                    no_kamar AS [No. Kamar],
                    tipe_kamar AS [Tipe],
                    harga_per_bulan AS [Harga / Bulan],
                    status_kamar AS [Status],
                    fasilitas AS [Fasilitas]
                FROM tb_kamar
                WHERE (@Status = 'Semua status' OR @Status = 'Semua' OR status_kamar = @Status)
                  AND (
                        @Keyword = '' OR
                        no_kamar LIKE @LikeKeyword OR
                        tipe_kamar LIKE @LikeKeyword OR
                        IFNULL(fasilitas, '') LIKE @LikeKeyword
                      )
                ORDER BY no_kamar ASC;";

            try
            {
                DataTable dt = new DataTable();

                using (SQLiteConnection conn = Koneksi.GetConnection())
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.Add(Koneksi.P("@Status", status));
                    cmd.Parameters.Add(Koneksi.P("@Keyword", keyword));
                    cmd.Parameters.Add(Koneksi.P("@LikeKeyword", "%" + keyword + "%"));

                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                if (dgvKamar != null)
                {
                    dgvKamar.Columns.Clear();
                    dgvKamar.DataSource = dt;

                    if (dgvKamar.Columns["id_kamar"] != null)
                        dgvKamar.Columns["id_kamar"].Visible = false;

                    if (dgvKamar.Columns["Harga / Bulan"] != null)
                        dgvKamar.Columns["Harga / Bulan"].DefaultCellStyle.Format = "N0";
                }

                MuatRingkasanKamar(dt.Rows.Count);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal memuat data kamar (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data kamar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatRingkasanKamar(int jumlahDitampilkan)
        {
            int total = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_kamar;"));
            int terisi = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_kamar WHERE status_kamar = 'Terisi';"));
            int kosong = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_kamar WHERE status_kamar = 'Kosong';"));

            if (lblKamar != null) lblKamar.Text = total.ToString();
            if (lblTerisi != null) lblTerisi.Text = terisi.ToString();
            if (lblKosong != null) lblKosong.Text = kosong.ToString();
            if (lblJumlah != null) lblJumlah.Text = jumlahDitampilkan.ToString();
        }

        private void txtCariKamar_TextChanged(object sender, EventArgs e)
        {
            LoadDataKamar();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataKamar();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (txtCari != null) txtCari.Clear();
            if (cmbListStatus != null && cmbListStatus.Items.Count > 0) cmbListStatus.SelectedIndex = 0;
            LoadDataKamar();
        }

        private void btnTambahKamar_Click(object sender, EventArgs e)
        {
            using (FormTambahKamar frm = new FormTambahKamar())
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                    LoadDataKamar();
            }
        }

        private void btnHapusKamar_Click(object sender, EventArgs e)
        {
            if (dgvKamar == null || dgvKamar.CurrentRow == null)
            {
                MessageBox.Show("Pilih data kamar terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object idVal = dgvKamar.CurrentRow.Cells["id_kamar"]?.Value;
            if (idVal == null || idVal == DBNull.Value) return;

            int idKamar = Convert.ToInt32(idVal);
            string noKamar = dgvKamar.CurrentRow.Cells["No. Kamar"]?.Value?.ToString() ?? idKamar.ToString();

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus kamar {noKamar}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                Koneksi.Jalankan(
                    "DELETE FROM tb_kamar WHERE id_kamar = @Id;",
                    Koneksi.P("@Id", idKamar));

                LoadDataKamar();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal menghapus kamar (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus kamar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            btnTambahKamar_Click(sender, e);
        }

        private void dgvKamar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var grid = sender as DataGridView;
            if (grid == null)
                return;

            string colName = grid.Columns[e.ColumnIndex].Name;

            if ((colName == "colHarga" || colName == "Harga / Bulan") &&
                e.Value != null && e.Value != DBNull.Value &&
                decimal.TryParse(e.Value.ToString(), out decimal harga))
            {
                e.Value = Koneksi.Rupiah(harga);
                e.FormattingApplied = true;
            }

            if (colName == "colStatus" && e.Value != null && e.Value != DBNull.Value)
            {
                string status = e.Value.ToString().Trim();
                if (status.Equals("Kosong", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.FromArgb(3, 105, 161);
                else if (status.Equals("Terisi", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.FromArgb(12, 74, 110);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgvKamar.CurrentRow == null)
            {
                MessageBox.Show("Pilih data kamar yang ingin diubah terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idKamar = Convert.ToInt32(dgvKamar.CurrentRow.Cells["id_kamar"].Value);

            using (FormTambahKamar frm = new FormTambahKamar(idKamar))
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                    LoadDataKamar();
            }
        }
    }
}