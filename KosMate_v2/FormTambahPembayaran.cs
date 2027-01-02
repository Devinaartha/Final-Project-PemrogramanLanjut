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

namespace KosMate_v2
{
    public partial class FormTambahPembayaran : Form
    {
        private static readonly CultureInfo Indonesia = new CultureInfo("id-ID");
        private int _idEdit = 0;       // 0 = mode Tambah, selain itu = id_pembayaran yang diubah
        private int _idTagihan = 0;    // tagihan yang sedang dipilih
        private decimal _sisa = 0;     // sisa tagihan yang masih harus dibayar

        // Constructor 1: Tambah pembayaran
        public FormTambahPembayaran()
        {
            InitializeComponent();
            Siapkan();

            if (Koneksi.ModeDesain) return;

            DataTable dt = Koneksi.Tabel(@"
                SELECT p.id_penghuni,
                       p.nama_penghuni || ' (' || IFNULL(k.no_kamar, '-') || ')' AS teks
                FROM tb_penghuni p
                LEFT JOIN tb_kamar k ON k.id_kamar = p.id_kamar
                WHERE EXISTS (SELECT 1 FROM tb_tagihan t
                            WHERE t.id_penghuni = p.id_penghuni AND t.status_tagihan <> 'Lunas')
                ORDER BY p.nama_penghuni;");

            cmbPenghuni.DisplayMember = "teks";
            cmbPenghuni.ValueMember = "id_penghuni";
            cmbPenghuni.DataSource = dt;

            PasangEvent();
            cmbPenghuni_Changed(null, EventArgs.Empty);

            this.Shown += (s, e) =>
            {
                if (cmbPenghuni.Items.Count == 0)
                {
                    MessageBox.Show("Tidak ada tagihan yang belum lunas. Buat tagihan terlebih dahulu di menu Data Tagihan.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };
        }

        // Constructor 2: Ubah pembayaran
        public FormTambahPembayaran(int idPembayaran)
        {
            InitializeComponent();
            Siapkan();

            _idEdit = idPembayaran;
            Koneksi.SetTeks(this, "lblJudul", "Ubah Pembayaran");
            Koneksi.SetTeks(this, "lblSubJudul", "Perbarui nominal pembayaran penghuni");

            int idPenghuni = 0;
            decimal nominal = 0;

            DataTable dtBayar = Koneksi.Tabel(
                "SELECT id_penghuni, id_tagihan, nominal_bayar FROM tb_pembayaran WHERE id_pembayaran = @id;",
                Koneksi.P("@id", _idEdit));

            if (dtBayar.Rows.Count > 0)
            {
                idPenghuni = Convert.ToInt32(dtBayar.Rows[0]["id_penghuni"]);
                _idTagihan = Convert.ToInt32(dtBayar.Rows[0]["id_tagihan"]);
                nominal = Convert.ToDecimal(dtBayar.Rows[0]["nominal_bayar"]);
            }

            DataTable dt = Koneksi.Tabel(@"
                SELECT p.id_penghuni,
                       p.nama_penghuni || ' (' || IFNULL(k.no_kamar, '-') || ')' AS teks
                FROM tb_penghuni p
                LEFT JOIN tb_kamar k ON k.id_kamar = p.id_kamar
                WHERE p.id_penghuni = @p;",
                Koneksi.P("@p", idPenghuni));

            cmbPenghuni.DisplayMember = "teks";
            cmbPenghuni.ValueMember = "id_penghuni";
            cmbPenghuni.DataSource = dt;

            MuatBulan(idPenghuni);
            if (_idTagihan > 0)
                cmbBulan.SelectedValue = _idTagihan;
            AmbilSisa();

            txtNominal.Text = nominal.ToString("0");

            // penghuni & bulan tidak boleh diganti saat edit
            cmbPenghuni.Enabled = false;
            cmbBulan.Enabled = false;

            PasangEvent();
            HitungStatus();
        }

        private void Siapkan()
        {
            // Status pembayaran ditentukan otomatis dari nominal (hanya sebagai informasi)
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Lunas", "Sebagian" });
            cmbStatus.SelectedIndex = 1;
            cmbStatus.Enabled = false;

            // Pasang satu handler Simpan tanpa overload 6 argumen
            Control simpan = Koneksi.Temukan(this, "btnSimpan");
            if (simpan != null)
            {
                simpan.Click -= btnSimpan_Click;
                simpan.Click -= btnSimpan_Click_1;
                simpan.Click -= btnSimpan_Click_2;
                simpan.Click -= Simpan;
                simpan.Click += Simpan;
            }

            Control batal = Koneksi.Temukan(this, "btnBatal");
            if (batal != null)
            {
                batal.Click += (s, e) =>
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                };
            }
        }

        private void PasangEvent()
        {
            cmbPenghuni.SelectedIndexChanged -= cmbPenghuni_Changed;
            cmbBulan.SelectedIndexChanged -= cmbBulan_Changed;
            txtNominal.TextChanged -= txtNominal_TextChanged;

            cmbPenghuni.SelectedIndexChanged += cmbPenghuni_Changed;
            cmbBulan.SelectedIndexChanged += cmbBulan_Changed;
            txtNominal.TextChanged += txtNominal_TextChanged;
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

        // Daftar bulan = tagihan penghuni yang belum lunas (plus tagihan yang sedang diedit)
        private void MuatBulan(int idPenghuni)
        {
            DataTable dt = Koneksi.Tabel(@"
                SELECT t.id_tagihan, t.bulan_tagihan,
                       t.jumlah_tagihan - IFNULL((SELECT SUM(b.nominal_bayar) FROM tb_pembayaran b
                                                  WHERE b.id_tagihan = t.id_tagihan
                                                    AND b.id_pembayaran <> @pay), 0) AS sisa
                FROM tb_tagihan t
                WHERE t.id_penghuni = @p
                 AND (t.status_tagihan <> 'Lunas' OR t.id_tagihan = @tag)
                ORDER BY t.id_tagihan;",
                Koneksi.P("@p", idPenghuni), Koneksi.P("@pay", _idEdit), Koneksi.P("@tag", _idTagihan));

            dt.Columns.Add("bulan_tampil", typeof(string));
            foreach (DataRow row in dt.Rows)
                row["bulan_tampil"] = FormatBulan(row["bulan_tagihan"]);

            cmbBulan.DisplayMember = "bulan_tampil";
            cmbBulan.ValueMember = "id_tagihan";
            cmbBulan.DataSource = dt;
        }

        private void AmbilSisa()
        {
            DataRowView r = cmbBulan.SelectedItem as DataRowView;
            if (r == null)
            {
                _sisa = 0;
                _idTagihan = 0;
                return;
            }
            _sisa = Convert.ToDecimal(r["sisa"]);
            _idTagihan = Convert.ToInt32(r["id_tagihan"]);
        }

        private void HitungStatus()
        {
            decimal nominal;
            bool lunas = decimal.TryParse(txtNominal.Text, out nominal) && _sisa > 0 && nominal >= _sisa;
            cmbStatus.SelectedItem = lunas ? "Lunas" : "Sebagian";
        }

        private void cmbPenghuni_Changed(object sender, EventArgs e)
        {
            DataRowView r = cmbPenghuni.SelectedItem as DataRowView;
            if (r == null)
            {
                cmbBulan.DataSource = null;
                _sisa = 0;
                _idTagihan = 0;
                return;
            }

            MuatBulan(Convert.ToInt32(r["id_penghuni"]));
            cmbBulan_Changed(null, EventArgs.Empty);
        }

        private void cmbBulan_Changed(object sender, EventArgs e)
        {
            AmbilSisa();
            if (_idEdit == 0)
                txtNominal.Text = _sisa > 0 ? _sisa.ToString("0") : "";
            HitungStatus();
        }

        private void txtNominal_TextChanged(object sender, EventArgs e)
        {
            HitungStatus();
        }

        private void txtNominal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void Simpan(object sender, EventArgs e)
        {
            DataRowView penghuni = cmbPenghuni.SelectedItem as DataRowView;
            DataRowView bulan = cmbBulan.SelectedItem as DataRowView;

            if (penghuni == null || bulan == null)
            {
                MessageBox.Show("Pilih penghuni dan bulan tagihan.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtNominal.Text, out decimal nominal) || nominal <= 0)
            {
                MessageBox.Show("Nominal harus berupa angka lebih dari 0.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AmbilSisa();
            if (nominal > _sisa)
            {
                MessageBox.Show("Nominal melebihi sisa tagihan (" + Koneksi.Rupiah(_sisa) + ").", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPenghuni = Convert.ToInt32(penghuni["id_penghuni"]);
            string namaBulan = bulan["bulan_tagihan"].ToString();

            try
            {
                using (SQLiteConnection conn = Koneksi.GetConnection())
                {
                    using (SQLiteTransaction tx = conn.BeginTransaction())
                    {
                        if (_idEdit == 0)
                        {
                            using (var cmdIns = new SQLiteCommand(@"
                                INSERT INTO tb_pembayaran
                                    (id_penghuni, id_tagihan, tgl_bayar, bulan_dibayar, nominal_bayar, status_pembayaran)
                                VALUES
                                    (@p, @t, @tgl, @bln, @nom, @st);", conn, tx))
                            {
                                cmdIns.Parameters.Add(Koneksi.P("@p", idPenghuni));
                                cmdIns.Parameters.Add(Koneksi.P("@t", _idTagihan));
                                cmdIns.Parameters.Add(Koneksi.P("@tgl", DateTime.Today.ToString("yyyy-MM-dd")));
                                cmdIns.Parameters.Add(Koneksi.P("@bln", namaBulan));
                                cmdIns.Parameters.Add(Koneksi.P("@nom", nominal));
                                cmdIns.Parameters.Add(Koneksi.P("@st", cmbStatus.Text));
                                cmdIns.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmdUpd = new SQLiteCommand(
                                "UPDATE tb_pembayaran SET nominal_bayar = @nom WHERE id_pembayaran = @id;", conn, tx))
                            {
                                cmdUpd.Parameters.Add(Koneksi.P("@nom", nominal));
                                cmdUpd.Parameters.Add(Koneksi.P("@id", _idEdit));
                                cmdUpd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                }

                // Status tagihan (Lunas / Belum Lunas) diperbarui lewat helper aktif
                Koneksi.HitungUlangTagihan(_idTagihan);

                MessageBox.Show(_idEdit == 0 ? "Pembayaran berhasil dicatat!" : "Pembayaran berhasil diperbarui!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal menyimpan pembayaran (SQLite): " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan pembayaran: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Stub dari Designer (dibiarkan kosong supaya tidak error) ----
        private void btnSimpan_Click(object sender, EventArgs e) { }
        private void btnSimpan_Click_1(object sender, EventArgs e) { }
        private void btnSimpan_Click_2(object sender, EventArgs e) { }
        private void btnBatal_Click(object sender, EventArgs e) { }
        private void FormTambahPembayaran_Load(object sender, EventArgs e) { }
    }
}