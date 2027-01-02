using Guna.UI2.WinForms;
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
        private Guna2Panel pnlTabel;

        public UserControlPenghuni()
        {
            InitializeComponent();
            BuildContainers();

            this.Load += (s, e) => LayoutPenghuni();
            this.SizeChanged += (s, e) => LayoutPenghuni();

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

            if (btnHapus != null)
            {
                btnHapus.Click -= btnHapusPenghuni_Click;
                btnHapus.Click += btnHapusPenghuni_Click;
            }
        }

        private Guna2Panel MakeCard() => new Guna2Panel
        {
            FillColor = Color.White,
            BorderColor = Color.FromArgb(226, 232, 240),
            BorderThickness = 1,
            BorderRadius = 12,
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };

        private void BuildContainers()
        {
            pnlTabel = MakeCard();
            this.Controls.Add(pnlTabel);

            pnlTabel.Controls.AddRange(new Control[] { dgvPenghuni, lblJumlah, lblStatusTotal });

            foreach (Control c in new Control[] { txtCari, cmbListStatus, btnTambah, btnUbah, btnHapus,
                                          dgvPenghuni, lblJumlah, lblStatusTotal,
                                          pnlTotalPenghuni, pnlPenghuniAktif, pnlPenghuniKeluar })
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dgvPenghuni.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPenghuni.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvPenghuni.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void LayoutPenghuni()
        {
            if (pnlTabel == null || ClientSize.Width < 300 || ClientSize.Height < 300) return;
            SuspendLayout();

            const int padX = 20, gap = 14, cardH = 90, top1 = 100, foot = 36;
            const int gapRow = 10, gapBtn = 8, cmbW = 180;
            int w = ClientSize.Width - padX * 2;

            // ===== 3 kartu sama lebar =====
            int cw = (w - gap * 2) / 3;
            pnlTotalPenghuni.SetBounds(padX, top1, cw, cardH);
            pnlPenghuniAktif.SetBounds(padX + cw + gap, top1, cw, cardH);
            pnlPenghuniKeluar.SetBounds(padX + (cw + gap) * 2, top1, w - (cw + gap) * 2, cardH);

            // ===== Toolbar 2 baris (tanpa kotak putih) =====
            int row1H = Math.Max(txtCari.Height, cmbListStatus.Height);
            int row2H = Math.Max(btnTambah.Height, Math.Max(btnUbah.Height, btnHapus.Height));
            int toolH = row1H + gapRow + row2H;

            int topTool = top1 + cardH + gap;

            // Baris 1: kolom cari (fleksibel) + dropdown status di kanan
            int cariW = Math.Max(200, w - cmbW - 10);
            txtCari.SetBounds(padX, topTool + (row1H - txtCari.Height) / 2, cariW, txtCari.Height);
            cmbListStatus.SetBounds(txtCari.Right + 10, topTool + (row1H - cmbListStatus.Height) / 2, cmbW, cmbListStatus.Height);

            // Baris 2: tombol Tambah, Ubah, Hapus di bawah kolom cari (rata kiri)
            int row2Y = topTool + row1H + gapRow;
            int btnX = padX;
            foreach (var b in new[] { btnTambah, btnUbah, btnHapus })
            {
                b.Location = new Point(btnX, row2Y + (row2H - b.Height) / 2);
                btnX = b.Right + gapBtn;
            }

            // ===== Kartu tabel =====
            int topTabel = topTool + toolH + gap;
            int tabelH = Math.Max(120, ClientSize.Height - topTabel - padX);
            pnlTabel.SetBounds(padX, topTabel, w, tabelH);

            dgvPenghuni.SetBounds(10, 10, pnlTabel.Width - 20, Math.Max(60, pnlTabel.Height - 10 - foot));
            lblStatusTotal.Location = new Point(14, pnlTabel.Height - foot + 8);
            lblJumlah.Location = new Point(lblStatusTotal.Right + 8, lblStatusTotal.Top);

            ResumeLayout();
        }

        private void AturKolomTabel()
        {
            if (dgvPenghuni == null || dgvPenghuni.Columns.Count == 0) return;

            if (dgvPenghuni.Columns["id_penghuni"] != null)
                dgvPenghuni.Columns["id_penghuni"].Visible = false;

            // NIK dibuat AllCells supaya 16 digit tidak terpotong jadi "..."
            if (dgvPenghuni.Columns["NIK"] != null)
            {
                var col = dgvPenghuni.Columns["NIK"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                col.MinimumWidth = 150;
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            }

            if (dgvPenghuni.Columns["Nama Penghuni"] != null)
            {
                var col = dgvPenghuni.Columns["Nama Penghuni"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 28;
                col.MinimumWidth = 130;
            }

            if (dgvPenghuni.Columns["No. HP"] != null)
            {
                var col = dgvPenghuni.Columns["No. HP"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 22;
                col.MinimumWidth = 110;
            }

            if (dgvPenghuni.Columns["Kamar"] != null)
            {
                var col = dgvPenghuni.Columns["Kamar"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 11;
                col.MinimumWidth = 60;
            }

            if (dgvPenghuni.Columns["Tgl Masuk"] != null)
            {
                var col = dgvPenghuni.Columns["Tgl Masuk"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 17;
                col.MinimumWidth = 88;
            }

            if (dgvPenghuni.Columns["Tgl Keluar"] != null)
            {
                var col = dgvPenghuni.Columns["Tgl Keluar"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 17;
                col.MinimumWidth = 88;
            }

            if (dgvPenghuni.Columns["Status"] != null)
            {
                var col = dgvPenghuni.Columns["Status"];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 13;
                col.MinimumWidth = 68;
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
                    AturKolomTabel();
                }

                if (lblJumlah != null)
                {
                    lblJumlah.Text = dt.Rows.Count.ToString();
                    if (lblStatusTotal != null)
                        lblJumlah.Location = new Point(lblStatusTotal.Right + 8, lblStatusTotal.Top);
                }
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