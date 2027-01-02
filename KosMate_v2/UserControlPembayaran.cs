using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace KosMate_v2
{
    public partial class UserControlPembayaran : UserControl
    {
        private static readonly CultureInfo Indonesia = new CultureInfo("id-ID");
        private bool _siap = false;
        private bool _sudahLoad = false;
        private Control _txtCari;
        private ComboBox _cmbFilter;
        private Control _btnUbah;
        private Control _btnHapus;

        public UserControlPembayaran()
        {
            InitializeComponent();
            PastikanTabelBisaDipilih();
            SambungkanTombolAksi();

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

            // Refresh otomatis saat pengguna kembali dari halaman lain (mis. Data Tagihan)
            this.VisibleChanged += (s, e) =>
            {
                if (_sudahLoad && this.Visible && !Koneksi.ModeDesain)
                    IsiTabel();
            };

            if (!Koneksi.ModeDesain)
            {
                _siap = true;
                IsiTabel();
            }
        }

        private void PastikanAktif(Control ctrl)
        {
            if (ctrl == null) return;

            ctrl.Enabled = true;
            Control parent = ctrl.Parent;
            while (parent != null && parent != this)
            {
                parent.Enabled = true;
                parent = parent.Parent;
            }
        }

        private void PastikanTabelBisaDipilih()
        {
            if (dgvPembayaran == null) return;

            PastikanAktif(dgvPembayaran);
            dgvPembayaran.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPembayaran.MultiSelect = false;
            dgvPembayaran.ReadOnly = true;
            dgvPembayaran.AllowUserToAddRows = false;
            dgvPembayaran.TabStop = true;
            dgvPembayaran.CellFormatting -= dgvPembayaran_CellFormatting;
            dgvPembayaran.CellFormatting += dgvPembayaran_CellFormatting;
            dgvPembayaran.BringToFront();
        }

        private void SambungkanTombolAksi()
        {
            _btnUbah = CariTombol(this, new[] { "btnUbah", "btnUbahPembayaran", "btnEdit", "btnEditPembayaran" }, "Ubah");
            if (_btnUbah != null)
            {
                PastikanAktif(_btnUbah);
                _btnUbah.Click -= btnUbah_Click;
                _btnUbah.Click -= btnUbahPembayaran_Click;
                _btnUbah.Click += btnUbahPembayaran_Click;
                _btnUbah.BringToFront();
            }

            _btnHapus = CariTombol(this, new[] { "btnHapus", "btnHapusPembayaran" }, "Hapus");
            if (_btnHapus != null)
            {
                PastikanAktif(_btnHapus);
                _btnHapus.Click -= btnHapus_Click;
                _btnHapus.Click -= btnHapusPembayaran_Click;
                _btnHapus.Click += btnHapusPembayaran_Click;
                _btnHapus.BringToFront();
            }
        }

        private Control CariTombol(Control parent, string[] namaKandidat, string teksFallback)
        {
            foreach (string nama in namaKandidat)
            {
                Control[] found = parent.Controls.Find(nama, true);
                if (found != null && found.Length > 0)
                    return found[0];
            }

            return CariTombolDariTeks(parent, teksFallback);
        }

        private Control CariTombolDariTeks(Control parent, string teks)
        {
            foreach (Control c in parent.Controls)
            {
                if ((c is ButtonBase || c is Guna2Button) &&
                    !string.IsNullOrWhiteSpace(c.Text) &&
                    c.Text.Trim().Equals(teks, StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }

                if (c.HasChildren)
                {
                    Control nested = CariTombolDariTeks(c, teks);
                    if (nested != null) return nested;
                }
            }

            return null;
        }

        private void UserControlPembayaran_Load(object sender, EventArgs e)
        {
            if (!Koneksi.ModeDesain)
            {
                PastikanTabelBisaDipilih();
                SambungkanTombolAksi();
            }

            _siap = true;
            IsiTabel();
            _sudahLoad = true;
        }

        private void SinkronkanStatusOtomatis()
        {
            string sqlSync = @"
                UPDATE tb_tagihan
                SET status_tagihan = CASE
                    WHEN IFNULL((SELECT SUM(b.nominal_bayar)
                                 FROM tb_pembayaran b
                                 WHERE b.id_tagihan = tb_tagihan.id_tagihan), 0) >= IFNULL(jumlah_tagihan, 0)
                         AND IFNULL(jumlah_tagihan, 0) > 0 THEN 'Lunas'
                    WHEN IFNULL((SELECT SUM(b.nominal_bayar)
                                 FROM tb_pembayaran b
                                 WHERE b.id_tagihan = tb_tagihan.id_tagihan), 0) > 0 THEN 'Sebagian'
                    ELSE 'Belum Lunas'
                END
                WHERE IFNULL(status_tagihan, '') <> CASE
                    WHEN IFNULL((SELECT SUM(b.nominal_bayar)
                                 FROM tb_pembayaran b
                                 WHERE b.id_tagihan = tb_tagihan.id_tagihan), 0) >= IFNULL(jumlah_tagihan, 0)
                         AND IFNULL(jumlah_tagihan, 0) > 0 THEN 'Lunas'
                    WHEN IFNULL((SELECT SUM(b.nominal_bayar)
                                 FROM tb_pembayaran b
                                 WHERE b.id_tagihan = tb_tagihan.id_tagihan), 0) > 0 THEN 'Sebagian'
                    ELSE 'Belum Lunas'
                END;";

            Koneksi.Jalankan(sqlSync);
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

                if (dgvPembayaran != null)
                {
                    dgvPembayaran.Columns.Clear();
                    dgvPembayaran.AutoGenerateColumns = true;
                    dgvPembayaran.DataSource = dt;

                    if (dgvPembayaran.Columns["id_pembayaran"] != null)
                        dgvPembayaran.Columns["id_pembayaran"].Visible = false;

                    if (dgvPembayaran.Columns["Jumlah Bayar"] != null)
                        dgvPembayaran.Columns["Jumlah Bayar"].DefaultCellStyle.Format = "N0";
                }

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
            // Pastikan status di tb_tagihan selalu selaras dengan total bayar di tb_pembayaran
            SinkronkanStatusOtomatis();

            int totalLunas = Convert.ToInt32(Koneksi.Skalar(
                "SELECT COUNT(*) FROM tb_pembayaran WHERE LOWER(TRIM(IFNULL(status_pembayaran, ''))) = 'lunas';"));

            // Hitung semua tagihan yang belum lunas (baik 'Belum Lunas' maupun 'Sebagian')
            int totalBelumBayar = Convert.ToInt32(Koneksi.Skalar(
                "SELECT COUNT(*) FROM tb_tagihan WHERE LOWER(TRIM(IFNULL(status_tagihan, ''))) <> 'lunas';"));

            decimal totalPendapatan = Convert.ToDecimal(Koneksi.Skalar(
                "SELECT IFNULL(SUM(nominal_bayar), 0) FROM tb_pembayaran;"));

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

        private void btnUbahPembayaran_Click(object sender, EventArgs e)
        {
            if (dgvPembayaran == null || dgvPembayaran.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pembayaran terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!dgvPembayaran.Columns.Contains("id_pembayaran")) return;
            object idVal = dgvPembayaran.CurrentRow.Cells["id_pembayaran"]?.Value;
            if (idVal == null || idVal == DBNull.Value) return;

            int idPembayaran = Convert.ToInt32(idVal);

            try
            {
                // Mendukung constructor FormTambahPembayaran(int? id) maupun FormTambahPembayaran(int id)
                ConstructorInfo ctorNullable = typeof(FormTambahPembayaran).GetConstructor(new[] { typeof(int?) });
                ConstructorInfo ctorInt = typeof(FormTambahPembayaran).GetConstructor(new[] { typeof(int) });

                Form frm = null;
                if (ctorNullable != null)
                    frm = ctorNullable.Invoke(new object[] { (int?)idPembayaran }) as Form;
                else if (ctorInt != null)
                    frm = ctorInt.Invoke(new object[] { idPembayaran }) as Form;

                if (frm == null)
                {
                    MessageBox.Show(
                        "FormTambahPembayaran belum mendukung mode edit (belum ada constructor penerima id_pembayaran).",
                        "Info",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                using (frm)
                {
                    if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                        IsiTabel();
                }
            }
            catch (TargetInvocationException ex)
            {
                MessageBox.Show("Gagal membuka form ubah pembayaran: " + (ex.InnerException?.Message ?? ex.Message),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka form ubah pembayaran: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapusPembayaran_Click(object sender, EventArgs e)
        {
            if (dgvPembayaran == null || dgvPembayaran.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pembayaran terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!dgvPembayaran.Columns.Contains("id_pembayaran")) return;
            object idVal = dgvPembayaran.CurrentRow.Cells["id_pembayaran"]?.Value;
            if (idVal == null || idVal == DBNull.Value) return;

            int idPembayaran = Convert.ToInt32(idVal);
            string nama = dgvPembayaran.CurrentRow.Cells["Nama Penghuni"]?.Value?.ToString() ?? idPembayaran.ToString();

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

        private static string FormatBulan(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            string s = val.ToString().Trim();
            string[] fmt = { "yyyy-MM", "yyyy-M", "MMMM yyyy", "MMM yyyy", "yyyy-MM-dd", "dd/MM/yyyy" };
            if (DateTime.TryParseExact(s, fmt, Indonesia, DateTimeStyles.AllowWhiteSpaces, out DateTime d) ||
                DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out d))
                return Indonesia.TextInfo.ToTitleCase(d.ToString("MMMM yyyy", Indonesia));
            return s;
        }

        private void dgvPembayaran_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvPembayaran.Columns[e.ColumnIndex].Name;
            if (colName == "Bulan Tagihan" || colName == "colBulanTagihan")
            {
                e.Value = FormatBulan(e.Value);
                e.FormattingApplied = true;
                return;
            }

            if (e.Value == null || e.Value == DBNull.Value) return;

            if ((colName == "Jumlah Bayar" || colName == "colJumlahBayar") &&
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
        private void btnUbah_Click(object sender, EventArgs e) => btnUbahPembayaran_Click(sender, e);
        private void btnHapus_Click(object sender, EventArgs e) => btnHapusPembayaran_Click(sender, e);
    }
}