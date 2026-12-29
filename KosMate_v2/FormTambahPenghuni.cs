using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KosMate_v2
{
    public partial class FormTambahPenghuni : Form
    {
        // 0 = mode Tambah, selain itu = id_penghuni yang sedang diubah
        private int _idEdit = 0;

        // Dibuat lewat kode, hanya muncul di mode Ubah
        private ComboBox cmbStatusEdit;

        // Constructor 1: Tambah penghuni
        public FormTambahPenghuni()
        {
            InitializeComponent();
            Siapkan();

            if (Koneksi.ModeDesain) return;

            dtpMasuk.Value = DateTime.Today;
            MuatKamar();
        }

        // Constructor 2: Ubah penghuni (data dibaca langsung dari database)
        public FormTambahPenghuni(int idPenghuni)
        {
            InitializeComponent();
            Siapkan();

            _idEdit = idPenghuni;
            Koneksi.SetTeks(this, "lblJudul", "Ubah Penghuni");
            Koneksi.SetTeks(this, "lblSubJudul", "Perbarui data penghuni yang dipilih");

            BuatKomboStatus();
            MuatKamar();
            MuatDataLama();
        }

        private void Siapkan()
        {
            txtNama.MaxLength = 100;
            txtNik.MaxLength = 16;
            txtTelp.MaxLength = 15;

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

        // Combo "Status penghuni" (Aktif / Keluar) ditaruh di sebelah kanan combo kamar
        private void BuatKomboStatus()
        {
            Label lbl = new Label
            {
                Text = "Status penghuni",
                AutoSize = true,
                ForeColor = Color.Gainsboro,
                BackColor = Color.Transparent,
                Font = cmbKamar.Font,
                Location = new Point(cmbKamar.Right + 24, cmbKamar.Top - 26)
            };

            cmbStatusEdit = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = cmbKamar.Font,
                Width = 150,
                Location = new Point(cmbKamar.Right + 24, cmbKamar.Top)
            };
            cmbStatusEdit.Items.AddRange(new object[] { "Aktif", "Keluar" });
            cmbStatusEdit.SelectedIndex = 0;

            Control induk = cmbKamar.Parent;
            induk.Controls.Add(lbl);
            induk.Controls.Add(cmbStatusEdit);
            lbl.BringToFront();
            cmbStatusEdit.BringToFront();
        }

        // Daftar kamar yang BELUM dihuni penghuni aktif lain (+ kamar milik penghuni ini sendiri)
        private void MuatKamar()
        {
            DataTable dt = Koneksi.Tabel(@"
                SELECT id_kamar, no_kamar
                FROM tb_kamar
                WHERE id_kamar NOT IN (
                    SELECT id_kamar
                    FROM tb_penghuni
                    WHERE status_penghuni = 'Aktif'
                      AND id_kamar IS NOT NULL
                      AND id_penghuni <> @id
                )
                ORDER BY no_kamar",
                Koneksi.P("@id", _idEdit));

            cmbKamar.DisplayMember = "no_kamar";
            cmbKamar.ValueMember = "id_kamar";
            cmbKamar.DataSource = dt;

            if (dt.Rows.Count == 0) cmbKamar.SelectedIndex = -1;
        }

        private void MuatDataLama()
        {
            try
            {
                DataRow r = Koneksi.Temukan(
                    "SELECT nama_penghuni, nik, no_hp, id_kamar, tgl_masuk, status_penghuni " +
                    "FROM tb_penghuni WHERE id_penghuni = @id",
                    Koneksi.P("@id", _idEdit));

                if (r == null) return;

                txtNama.Text = r["nama_penghuni"]?.ToString() ?? string.Empty;
                txtNik.Text = r["nik"]?.ToString() ?? string.Empty;
                txtTelp.Text = r["no_hp"]?.ToString() ?? string.Empty;

                if (r["tgl_masuk"] != DBNull.Value && DateTime.TryParse(r["tgl_masuk"].ToString(), out DateTime tgl))
                    dtpMasuk.Value = tgl;

                if (r["id_kamar"] != DBNull.Value)
                    cmbKamar.SelectedValue = Convert.ToInt32(r["id_kamar"]);

                string statusLama = r["status_penghuni"]?.ToString() ?? "Aktif";
                if (cmbStatusEdit != null)
                    cmbStatusEdit.SelectedItem = statusLama;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penghuni: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNik_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtTelp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                string.IsNullOrWhiteSpace(txtNik.Text) ||
                string.IsNullOrWhiteSpace(txtTelp.Text) ||
                cmbKamar.SelectedIndex < 0)
            {
                MessageBox.Show("Semua kolom wajib diisi (termasuk kamar yang tersedia).", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNik.Text.Length != 16 || !txtNik.Text.All(char.IsDigit))
            {
                MessageBox.Show("NIK harus 16 digit angka.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTelp.Text.Length < 10)
            {
                MessageBox.Show("No. telepon minimal 10 digit.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView kamar = cmbKamar.SelectedItem as DataRowView;
            if (kamar == null)
            {
                MessageBox.Show("Pilih kamar terlebih dahulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idKamar = Convert.ToInt32(kamar["id_kamar"]);
            string status = (_idEdit == 0 || cmbStatusEdit == null || cmbStatusEdit.SelectedItem == null)
                ? "Aktif"
                : cmbStatusEdit.SelectedItem.ToString();

            try
            {
                int? idKamarLama = null;

                using (SQLiteConnection conn = Koneksi.GetConnection())
                {
                    using (SQLiteTransaction tx = conn.BeginTransaction())
                    {
                        if (_idEdit != 0)
                        {
                            using (var cmdLama = new SQLiteCommand(
                                "SELECT id_kamar FROM tb_penghuni WHERE id_penghuni = @id", conn, tx))
                            {
                                cmdLama.Parameters.Add(Koneksi.P("@id", _idEdit));
                                object valLama = cmdLama.ExecuteScalar();
                                if (valLama != null && valLama != DBNull.Value)
                                    idKamarLama = Convert.ToInt32(valLama);
                            }
                        }

                        // Satu kamar hanya boleh dihuni satu penghuni aktif
                        if (status == "Aktif")
                        {
                            using (var cmdCek = new SQLiteCommand(
                                "SELECT COUNT(*) FROM tb_penghuni " +
                                "WHERE id_kamar = @k AND status_penghuni = 'Aktif' AND id_penghuni <> @id",
                                conn, tx))
                            {
                                cmdCek.Parameters.Add(Koneksi.P("@k", idKamar));
                                cmdCek.Parameters.Add(Koneksi.P("@id", _idEdit));
                                int bentrok = Convert.ToInt32(cmdCek.ExecuteScalar());

                                if (bentrok > 0)
                                {
                                    tx.Rollback();
                                    MessageBox.Show("Kamar tersebut sudah dihuni penghuni aktif lain.", "Peringatan",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        if (_idEdit == 0)
                        {
                            using (var cmdIns = new SQLiteCommand(
                                "INSERT INTO tb_penghuni (id_kamar, nama_penghuni, no_hp, nik, tgl_masuk, status_penghuni) " +
                                "VALUES (@k, @nama, @hp, @nik, @masuk, 'Aktif')", conn, tx))
                            {
                                cmdIns.Parameters.Add(Koneksi.P("@k", idKamar));
                                cmdIns.Parameters.Add(Koneksi.P("@nama", txtNama.Text.Trim()));
                                cmdIns.Parameters.Add(Koneksi.P("@hp", txtTelp.Text.Trim()));
                                cmdIns.Parameters.Add(Koneksi.P("@nik", txtNik.Text.Trim()));
                                cmdIns.Parameters.Add(Koneksi.P("@masuk", dtpMasuk.Value.ToString("yyyy-MM-dd")));
                                cmdIns.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmdUpd = new SQLiteCommand(
                                "UPDATE tb_penghuni SET id_kamar = @k, nama_penghuni = @nama, no_hp = @hp, nik = @nik, " +
                                "tgl_masuk = @masuk, status_penghuni = @status, " +
                                "tgl_keluar = CASE WHEN @status = 'Keluar' THEN COALESCE(tgl_keluar, @hari) ELSE NULL END " +
                                "WHERE id_penghuni = @id", conn, tx))
                            {
                                cmdUpd.Parameters.Add(Koneksi.P("@k", idKamar));
                                cmdUpd.Parameters.Add(Koneksi.P("@nama", txtNama.Text.Trim()));
                                cmdUpd.Parameters.Add(Koneksi.P("@hp", txtTelp.Text.Trim()));
                                cmdUpd.Parameters.Add(Koneksi.P("@nik", txtNik.Text.Trim()));
                                cmdUpd.Parameters.Add(Koneksi.P("@masuk", dtpMasuk.Value.ToString("yyyy-MM-dd")));
                                cmdUpd.Parameters.Add(Koneksi.P("@status", status));
                                cmdUpd.Parameters.Add(Koneksi.P("@hari", DateTime.Today.ToString("yyyy-MM-dd")));
                                cmdUpd.Parameters.Add(Koneksi.P("@id", _idEdit));
                                cmdUpd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                }

                // Sinkronkan status kamar (menggunakan helper Koneksi yang aktif)
                Koneksi.SinkronStatusKamar(idKamar);
                if (idKamarLama.HasValue && idKamarLama.Value != idKamar)
                    Koneksi.SinkronStatusKamar(idKamarLama.Value);

                MessageBox.Show(_idEdit == 0 ? "Data penghuni berhasil ditambahkan!" : "Data penghuni berhasil diperbarui!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint)
                    MessageBox.Show("NIK sudah terdaftar pada penghuni lain atau melanggar aturan database.", "Duplikat Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Terjadi kesalahan database SQLite: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormTambahPenghuni_Load(object sender, EventArgs e)
        {
        }
    }
}