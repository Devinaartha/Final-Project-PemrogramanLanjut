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
    public partial class UserControlPenghuni : UserControl
    {
        public UserControlPenghuni()
        {
            InitializeComponent();

            if (txtCari != null)
            {
                txtCari.TextChanged -= txtCariPenghuni_TextChanged;
                txtCari.TextChanged += txtCariPenghuni_TextChanged;
            }

            if (cmbListStatus != null)
            {
                cmbListStatus.SelectedIndexChanged -= cmbListStatus_SelectedIndexChanged;
                cmbListStatus.SelectedIndexChanged += cmbListStatus_SelectedIndexChanged;
            }

            if (btnHapus != null) // Sesuaikan jika nama tombol di Designer berbeda
            {
                btnHapus.Click -= btnHapusPenghuni_Click;
                btnHapus.Click += btnHapusPenghuni_Click;
            }
        }

        private void UserControlPenghuni_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;

            if (cmbListStatus != null && cmbListStatus.Items.Count == 0)
            {
                cmbListStatus.Items.AddRange(new object[] { "Semua status", "Aktif", "Keluar/Non Aktif" });
                cmbListStatus.SelectedIndex = 0;
            }

            LoadDataPenghuni();
            LoadStatistikPenghuni();
        }

        public void LoadDataPenghuni()
        {
            if (Koneksi.ModeDesain) return;

            string keyword = txtCari != null ? txtCari.Text.Trim() : string.Empty;
            string status = (cmbListStatus != null && cmbListStatus.SelectedItem != null)
                ? cmbListStatus.SelectedItem.ToString()
                : "Semua";

            string query = @"
                SELECT
                    p.id_penghuni,
                    p.nik AS [NIK],
                    p.nama_penghuni AS [Nama Penghuni],
                    p.no_hp AS [No. HP],
                    IFNULL(k.no_kamar, '-') AS [Kamar],
                    p.tgl_masuk AS [Tgl Masuk],
                    p.tgl_keluar AS [Tgl Keluar],
                    p.status_penghuni AS [Status]
                FROM tb_penghuni p
                LEFT JOIN tb_kamar k ON p.id_kamar = k.id_kamar
                WHERE (
                        @Status = 'Semua' OR
                        @Status = 'Semua status' OR
                        p.status_penghuni = @Status OR
                        (@Status = 'Keluar/Non Aktif' AND p.status_penghuni <> 'Aktif')
                      )
                  AND (
                        @Keyword = '' OR
                        p.nama_penghuni LIKE @LikeKeyword OR
                        p.nik LIKE @LikeKeyword OR
                        p.no_hp LIKE @LikeKeyword OR
                        IFNULL(k.no_kamar, '') LIKE @LikeKeyword
                      )
                ORDER BY p.id_penghuni DESC;";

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

                if (dgvPenghuni != null)
                {
                    dgvPenghuni.Columns.Clear();

                    dgvPenghuni.DataSource = dt;

                    if (dgvPenghuni.Columns["id_penghuni"] != null)
                        dgvPenghuni.Columns["id_penghuni"].Visible = false;
                }
                if (lblJumlah != null)
                    lblJumlah.Text = dt.Rows.Count.ToString();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal memuat data penghuni (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penghuni: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatistikPenghuni()
        {
            if (Koneksi.ModeDesain) return;

            string query = @"
                SELECT
                    COUNT(*) AS TotalSemua,
                    IFNULL(SUM(CASE WHEN status_penghuni = 'Aktif' THEN 1 ELSE 0 END), 0) AS TotalAktif,
                    IFNULL(SUM(CASE WHEN status_penghuni <> 'Aktif' THEN 1 ELSE 0 END), 0) AS TotalNonAktif
                FROM tb_penghuni;";

            try
            {
                using (SQLiteConnection conn = Koneksi.GetConnection())
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (lblAngkaTotal != null)
                            lblAngkaTotal.Text = (reader["TotalSemua"] ?? 0).ToString();
                        if (lblAngkaAktif != null)
                            lblAngkaAktif.Text = (reader["TotalAktif"] ?? 0).ToString();
                        if (lblAngkaKeluar != null)
                            lblAngkaKeluar.Text = (reader["TotalNonAktif"] ?? 0).ToString();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal memuat statistik penghuni (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat statistik penghuni: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCariPenghuni_TextChanged(object sender, EventArgs e)
        {
            LoadDataPenghuni();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataPenghuni();
        }

        private void btnTambahPenghuni_Click(object sender, EventArgs e)
        {
            using (FormTambahPenghuni frm = new FormTambahPenghuni())
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadDataPenghuni();
                    LoadStatistikPenghuni();
                }
            }
        }

        private void btnHapusPenghuni_Click(object sender, EventArgs e)
        {
            if (dgvPenghuni == null || dgvPenghuni.CurrentRow == null)
            {
                MessageBox.Show("Pilih data penghuni terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object idVal = dgvPenghuni.CurrentRow.Cells["id_penghuni"]?.Value;
            if (idVal == null || idVal == DBNull.Value) return;

            int idPenghuni = Convert.ToInt32(idVal);
            string nama = dgvPenghuni.CurrentRow.Cells["Nama Penghuni"]?.Value?.ToString() ?? idPenghuni.ToString();

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus penghuni \"{nama}\"?\nRiwayat tagihan penghuni ini juga akan ikut terhapus.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                int? idKamarLama = null;

                using (SQLiteConnection conn = Koneksi.GetConnection())
                {
                    using (var cmdCek = new SQLiteCommand(
                        "SELECT id_kamar FROM tb_penghuni WHERE id_penghuni = @Id;", conn))
                    {
                        cmdCek.Parameters.Add(Koneksi.P("@Id", idPenghuni));
                        object valKamar = cmdCek.ExecuteScalar();
                        if (valKamar != null && valKamar != DBNull.Value)
                            idKamarLama = Convert.ToInt32(valKamar);
                    }

                    using (var cmdDel = new SQLiteCommand(
                        "DELETE FROM tb_penghuni WHERE id_penghuni = @Id;", conn))
                    {
                        cmdDel.Parameters.Add(Koneksi.P("@Id", idPenghuni));
                        cmdDel.ExecuteNonQuery();
                    }
                }

                if (idKamarLama.HasValue)
                    Koneksi.SinkronStatusKamar(idKamarLama.Value);

                LoadDataPenghuni();
                LoadStatistikPenghuni();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal menghapus penghuni (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus penghuni: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblSubJudul_Click(object sender, EventArgs e) { }
        private void lblJudul_Click(object sender, EventArgs e) { }

        private void cmbListStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataPenghuni();
        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            btnTambahPenghuni_Click(sender, e);
        }

        private void btnUbah_Click_1(object sender, EventArgs e)
        {
            if (dgvPenghuni == null || dgvPenghuni.CurrentRow == null)
            {
                MessageBox.Show("Pilih data penghuni terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object idVal = dgvPenghuni.CurrentRow.Cells["id_penghuni"]?.Value;
            if (idVal == null || idVal == DBNull.Value) return;

            int idPenghuni = Convert.ToInt32(idVal);

            using (FormTambahPenghuni frm = new FormTambahPenghuni(idPenghuni))
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadDataPenghuni();
                    LoadStatistikPenghuni();
                }
            }
        }

        private void dgvPenghuni_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}