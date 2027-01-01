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

    public partial class UserControlPembayaran : UserControl
    {
        private bool _siap = false;
        private Control _txtCari;
        private ComboBox _cmbFilter;

        public UserControlPembayaran()
        {
            InitializeComponent();

            dgvPembayaran.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPembayaran.MultiSelect = false;
            dgvPembayaran.ReadOnly = true;
            dgvPembayaran.AllowUserToAddRows = false;

            _cmbFilter = Koneksi.Temukan(this, "cmbListStatus", "cmbStatus", "cmbFilter") as ComboBox;
            if (_cmbFilter != null)
            {
                _cmbFilter.Items.Clear();
                _cmbFilter.Items.AddRange(new object[] { "Semua status", "Lunas", "Sebagian" });
                _cmbFilter.SelectedIndex = 0;
                _cmbFilter.SelectedIndexChanged += (s, e) => { if (_siap) IsiTabel(); };
            }

            _txtCari = Koneksi.Temukan(this, "txtCari", "txtCariPembayaran");
            if (_txtCari != null)
                _txtCari.TextChanged += (s, e) => { if (_siap) IsiTabel(); };

            this.Load -= UserControlPembayaran_Load;
            this.Load += UserControlPembayaran_Load;

            if (!Koneksi.ModeDesain)
            {
                _siap = true;
                IsiTabel();
            }
        }

        private void UserControlPembayaran_Load(object sender, EventArgs e)
        {
            _siap = true;
            IsiTabel();
        }

        public void IsiTabel()
        {
            if (Koneksi.ModeDesain) return;

            string keyword = _txtCari != null ? _txtCari.Text.Trim() : string.Empty;
            string status = (_cmbFilter != null && _cmbFilter.SelectedItem != null)
                ? _cmbFilter.SelectedItem.ToString()
                : "Semua status";

            string query = @"
                SELECT
                    pb.id_pembayaran,
                    IFNULL(p.nama_penghuni, '-') AS [Nama Penghuni],
                    IFNULL(k.no_kamar, '-') AS [Kamar],
                    IFNULL(t.bulan_tagihan, '-') AS [Bulan Tagihan],
                    pb.tgl_bayar AS [Tanggal Bayar],
                    pb.nominal_bayar AS [Jumlah Bayar],
                    pb.status_pembayaran AS [Status]
                FROM tb_pembayaran pb
                LEFT JOIN tb_tagihan t ON pb.id_tagihan = t.id_tagihan
                LEFT JOIN tb_penghuni p ON t.id_penghuni = p.id_penghuni
                LEFT JOIN tb_kamar k ON p.id_kamar = k.id_kamar
                WHERE (@Status = 'Semua status' OR pb.status_pembayaran = @Status)
                  AND (
                        @Keyword = '' OR
                        IFNULL(p.nama_penghuni, '') LIKE @LikeKeyword OR
                        IFNULL(k.no_kamar, '') LIKE @LikeKeyword OR
                        IFNULL(t.bulan_tagihan, '') LIKE @LikeKeyword OR
                        IFNULL(pb.status_pembayaran, '') LIKE @LikeKeyword
                      )
                ORDER BY pb.tgl_bayar DESC, pb.id_pembayaran DESC;";

            try
            {
                DataTable dt = new DataTable();

                using (SQLiteConnection conn = Koneksi.GetConnection())
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Keyword", keyword);
                    cmd.Parameters.AddWithValue("@LikeKeyword", "%" + keyword + "%");

                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                dgvPembayaran.Columns.Clear();

                dgvPembayaran.DataSource = dt;

                if (dgvPembayaran.Columns["id_pembayaran"] != null)
                    dgvPembayaran.Columns["id_pembayaran"].Visible = false;

                if (dgvPembayaran.Columns["Jumlah Bayar"] != null)
                    dgvPembayaran.Columns["Jumlah Bayar"].DefaultCellStyle.Format = "N0";

                decimal total = 0m;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Jumlah Bayar"] != DBNull.Value &&
                        decimal.TryParse(row["Jumlah Bayar"].ToString(), out decimal nilai))
                    {
                        total += nilai;
                    }
                }

                Control lblNominal = Koneksi.Temukan(this, "lblNominalPembayaran");
                if (lblNominal != null)
                    lblNominal.Text = Koneksi.Rupiah(total);
                MuatRingkasanPembayaran(dt.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pembayaran: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatRingkasanPembayaran(int jumlahDitampilkan)
        {
            int totalLunas = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_pembayaran WHERE status_pembayaran = 'Lunas';"));
            int totalBelumBayar = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_pembayaran WHERE status_pembayaran <> 'Lunas';"));
            decimal totalPendapatan = Convert.ToDecimal(Koneksi.Skalar("SELECT IFNULL(SUM(nominal_bayar), 0) FROM tb_pembayaran;"));

            Control lblPendapatanCtrl = Koneksi.Temukan(this, "lblPendapatan");
            if (lblPendapatanCtrl != null) lblPendapatanCtrl.Text = Koneksi.Rupiah(totalPendapatan);

            Control lblBayarCtrl = Koneksi.Temukan(this, "lblBayar");
            if (lblBayarCtrl != null) lblBayarCtrl.Text = totalLunas.ToString();

            Control lblBlmBayarCtrl = Koneksi.Temukan(this, "lblBlmBayar");
            if (lblBlmBayarCtrl != null) lblBlmBayarCtrl.Text = totalBelumBayar.ToString();

            Control lblJumlah = Koneksi.Temukan(this, "lblJumlah", "lblPembayaranditampilkan");
            if (lblJumlah != null) lblJumlah.Text = jumlahDitampilkan.ToString();
        }

        private void btnTambahPembayaran_Click(object sender, EventArgs e)
        {
            using (FormTambahPembayaran frm = new FormTambahPembayaran())
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                    IsiTabel();
            }
        }

        private void btnHapusPembayaran_Click(object sender, EventArgs e)
        {
            if (dgvPembayaran.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pembayaran terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idPembayaran = Convert.ToInt32(dgvPembayaran.CurrentRow.Cells["id_pembayaran"].Value);
            string nama = dgvPembayaran.CurrentRow.Cells["Nama Penghuni"].Value?.ToString();

            DialogResult konfirmasi = MessageBox.Show(
                $"Hapus riwayat pembayaran atas nama {nama}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                object idTagihanObj = Koneksi.Skalar(
                    "SELECT id_tagihan FROM tb_pembayaran WHERE id_pembayaran = @Id;",
                    Koneksi.P("@Id", idPembayaran));

                Koneksi.Jalankan(
                    "DELETE FROM tb_pembayaran WHERE id_pembayaran = @Id;",
                    Koneksi.P("@Id", idPembayaran));

                if (idTagihanObj != null && idTagihanObj != DBNull.Value &&
                    int.TryParse(idTagihanObj.ToString(), out int idTagihan))
                {
                    Koneksi.HitungUlangTagihan(idTagihan);
                }

                IsiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus pembayaran: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPembayaran_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvPembayaran.Columns[e.ColumnIndex].Name;
            if ((colName == "Jumlah Bayar" || colName == "colJumlahBayar") && e.Value != null &&
                decimal.TryParse(e.Value.ToString(), out decimal jumlah))
            {
                e.Value = Koneksi.Rupiah(jumlah);
                e.FormattingApplied = true;
            }
        }

        // Stub aman untuk wiring lama di Designer
        private void lblPembayaranditampilkan1_Click(object sender, EventArgs e) { }
        private void dgvPembayaran_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnTambah_Click(object sender, EventArgs e) => btnTambahPembayaran_Click(sender, e);
        private void btnHapus_Click(object sender, EventArgs e) => btnHapusPembayaran_Click(sender, e);
    }
}