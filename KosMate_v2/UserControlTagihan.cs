using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace KosMate_v2
{
    public partial class UserControlTagihan : UserControl
    {

        public UserControlTagihan()
        {
            InitializeComponent();

            if (txtCari != null)
            {
                txtCari.TextChanged -= txtCariTagihan_TextChanged;
                txtCari.TextChanged += txtCariTagihan_TextChanged;
            }

            if (cmbListStatus != null)
            {
                cmbListStatus.SelectedIndexChanged -= cmbFilterStatus_SelectedIndexChanged;
                cmbListStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
            }

            if (btnHapus != null) // Sesuaikan dengan (Name) tombol merah Hapus di Designer jika berbeda
            {
                btnHapus.Click -= btnHapusTagihan_Click;
                btnHapus.Click += btnHapusTagihan_Click;
            }
        }

        private void UserControlTagihan_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;

            if (cmbListStatus != null && cmbListStatus.Items.Count == 0)
            {
                cmbListStatus.Items.AddRange(new object[] { "Semua tagihan", "Belum Lunas", "Sebagian", "Lunas" });
                cmbListStatus.SelectedIndex = 0;
            }

            LoadDataTagihan();
        }

        public void LoadDataTagihan()
        {
            if (Koneksi.ModeDesain) return;

            string keyword = txtCari?.Text.Trim() ?? string.Empty;
            string status = cmbListStatus?.SelectedItem?.ToString() ?? "Semua";

            string query = @"
                SELECT
                    t.id_tagihan,
                    IFNULL(p.nama_penghuni, '-') AS [Nama Penghuni],
                    IFNULL(k.no_kamar, '-') AS [Kamar],
                    t.bulan_tagihan AS [Bulan],
                    t.jumlah_tagihan AS [Nominal],
                    t.status_tagihan AS [Status]
                FROM tb_tagihan t
                LEFT JOIN tb_penghuni p ON t.id_penghuni = p.id_penghuni
                LEFT JOIN tb_kamar k ON p.id_kamar = k.id_kamar
                WHERE (@Status = 'Semua' OR @Status = 'Semua tagihan' OR t.status_tagihan = @Status)
                  AND (
                        @Keyword = '' OR
                        IFNULL(p.nama_penghuni, '') LIKE @LikeKeyword OR
                        IFNULL(k.no_kamar, '') LIKE @LikeKeyword OR
                        t.bulan_tagihan LIKE @LikeKeyword
                      )
                ORDER BY t.id_tagihan DESC;";

            try
            {
                DataTable dt = Koneksi.Tabel(query,
                    Koneksi.P("@Status", status),
                    Koneksi.P("@Keyword", keyword),
                    Koneksi.P("@LikeKeyword", "%" + keyword + "%"));

                if (dgvTagihan != null)
                {
                    dgvTagihan.Columns.Clear();
                    dgvTagihan.AutoGenerateColumns = true;
                    dgvTagihan.DataSource = dt;

                    if (dgvTagihan.Columns["id_tagihan"] != null)
                        dgvTagihan.Columns["id_tagihan"].Visible = false;

                    if (dgvTagihan.Columns["Nominal"] != null)
                        dgvTagihan.Columns["Nominal"].DefaultCellStyle.Format = "N0";
                }

                MuatRingkasanTagihan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data tagihan: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MuatRingkasanTagihan()
        {
            int total = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan;"));
            int lunas = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan = 'Lunas';"));
            int belumLunas = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan <> 'Lunas';"));
            decimal totalRupiahBelumLunas = Convert.ToDecimal(Koneksi.Skalar(@"
                SELECT IFNULL(SUM(t.jumlah_tagihan - IFNULL((SELECT SUM(b.nominal_bayar)
                                                              FROM tb_pembayaran b
                                                              WHERE b.id_tagihan = t.id_tagihan), 0)), 0)
                FROM tb_tagihan t
                WHERE t.status_tagihan <> 'Lunas';"));

            // Sesuaikan nama ke-4 label ini dengan (Name) di Properties Designer kamu
            if (lblTotalTagihanKos != null) lblTotalTagihanKos.Text = total.ToString();
            if (lblSudahLunasKos != null) lblSudahLunasKos.Text = lunas.ToString();
            if (lblBelumLunasKos != null) lblBelumLunasKos.Text = belumLunas.ToString();
            if (lblNominalTotal != null) lblNominalTotal.Text = Koneksi.Rupiah(totalRupiahBelumLunas);
        }

        private void txtCariTagihan_TextChanged(object sender, EventArgs e) => LoadDataTagihan();

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e) => LoadDataTagihan();

        private void btnBuatTagihan_Click(object sender, EventArgs e)
        {
            using (FormBuatTagihan frm = new FormBuatTagihan())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDataTagihan();
            }
        }

        private void btnHapusTagihan_Click(object sender, EventArgs e)
        {
            if (dgvTagihan.CurrentRow == null)
            {
                MessageBox.Show("Pilih data tagihan terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idTagihan = Convert.ToInt32(dgvTagihan.CurrentRow.Cells["id_tagihan"].Value);
            string nama = dgvTagihan.CurrentRow.Cells["Nama Penghuni"].Value?.ToString();
            string bulan = dgvTagihan.CurrentRow.Cells["Bulan"].Value?.ToString();

            DialogResult konfirmasi = MessageBox.Show(
                $"Hapus tagihan {nama} untuk periode {bulan}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                Koneksi.Jalankan (
                    "DELETE FROM tb_tagihan WHERE id_tagihan = @Id;",
                    Koneksi.P("@Id", idTagihan));

                LoadDataTagihan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus tagihan: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTagihan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvTagihan.Columns[e.ColumnIndex].Name;
            if ((colName == "Nominal" || colName == "colNominal") && e.Value != null &&
                decimal.TryParse(e.Value.ToString(), out decimal nominal))
            {
                e.Value = "Rp " + nominal.ToString("N0", new CultureInfo("id-ID"));
                e.FormattingApplied = true;
            }

            if ((colName == "Status" || colName == "colStatus") && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status.Equals("Lunas", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.MediumSeaGreen;
                else if (status.Equals("Belum Lunas", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.IndianRed;
            }
        }

        // Stub aman jika masih ada wiring lama di Designer
        private void label1_Click(object sender, EventArgs e) { }
        private void btnCari_Click(object sender, EventArgs e) => LoadDataTagihan();
        private void dgvTagihan_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnTambah_Click(object sender, EventArgs e) => btnBuatTagihan_Click(sender, e);
    }
}