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
    public partial class UserControlKamar : UserControl
    {
        private Guna2Panel pnlTabel;

        public UserControlKamar()
        {
            InitializeComponent();
            BuildContainers();

            this.Load += (s, e) => LayoutKamar();
            this.SizeChanged += (s, e) => LayoutKamar();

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

            if (btnHapus != null)
            {
                btnHapus.Click -= btnHapusKamar_Click;
                btnHapus.Click += btnHapusKamar_Click;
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

            // pindahkan hanya kontrol tabel ke dalam kartu putih
            pnlTabel.Controls.AddRange(new Control[] { dgvKamar, lblJumlah, lblStatusTotal });

            // posisi diatur kode, jadi matikan anchor bawaan
            foreach (Control c in new Control[] { txtCari, cmbListStatus, btnTambah, btnUbah, btnHapus,
                                          dgvKamar, lblJumlah, lblStatusTotal,
                                          pnlTotalKamar, pnlKamarTerisi, pnlKamarKosong })
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dgvKamar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKamar.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvKamar.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void LayoutKamar()
        {
            if (pnlTabel == null || ClientSize.Width < 300 || ClientSize.Height < 300) return;
            SuspendLayout();

            const int padX = 20, gap = 14, cardH = 90, top1 = 100, foot = 36;
            const int gapRow = 10, gapBtn = 8, cmbW = 180;
            int w = ClientSize.Width - padX * 2;

            // ===== 3 kartu sama lebar =====
            int cw = (w - gap * 2) / 3;
            pnlTotalKamar.SetBounds(padX, top1, cw, cardH);
            pnlKamarTerisi.SetBounds(padX + cw + gap, top1, cw, cardH);
            pnlKamarKosong.SetBounds(padX + (cw + gap) * 2, top1, w - (cw + gap) * 2, cardH);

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

            // ===== Kartu tabel: isi sisa tinggi =====
            int topTabel = topTool + toolH + gap;
            int tabelH = Math.Max(120, ClientSize.Height - topTabel - padX);
            pnlTabel.SetBounds(padX, topTabel, w, tabelH);

            dgvKamar.SetBounds(10, 10, pnlTabel.Width - 20, Math.Max(60, pnlTabel.Height - 10 - foot));
            lblStatusTotal.AutoSize = true;
            lblStatusTotal.Location = new Point(14, pnlTabel.Height - foot + 8);
            lblJumlah.Location = new Point(lblStatusTotal.Right + 6, lblStatusTotal.Top);

            ResumeLayout();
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

            if (lblJumlah != null)
            {
                lblJumlah.Text = jumlahDitampilkan.ToString();
                if (lblStatusTotal != null)
                {
                    lblStatusTotal.AutoSize = true;
                    lblJumlah.Location = new Point(lblStatusTotal.Right + 6, lblStatusTotal.Top);
                }
            }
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

            if ((colName == "colStatus" || colName == "Status") && e.Value != null && e.Value != DBNull.Value)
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