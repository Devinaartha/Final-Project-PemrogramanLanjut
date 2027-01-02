using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace KosMate_v2
{
    public partial class FormTambahKamar : Form
    {
        private readonly int? _idKamarEdit;
        private Guna2ComboBox cmbTipe;

        public FormTambahKamar(int? idKamarEdit = null)
        {
            InitializeComponent();
            rbKosong.Enabled = false;
            rbTerisi.Enabled = false;
            _idKamarEdit = idKamarEdit;

            if (txtNomor != null)
            {
                txtNomor.MaxLength = 3;
                txtNomor.KeyPress += txtNomor_KeyPress;
            }

            // Fasilitas boleh panjang (menimpa batas yang diatur di Designer)
            if (txtFasilitas != null)
                txtFasilitas.MaxLength = 200;

            BuatDropdownTipe();
        }

        // Dropdown tipe kamar, menggantikan textbox tipe di posisi yang sama
        private void BuatDropdownTipe()
        {
            cmbTipe = new Guna2ComboBox
            {
                Location = txtTipe.Location,
                Width = txtTipe.Width,
                ItemHeight = txtTipe.Height - 6,
                BorderRadius = txtTipe.BorderRadius,
                BorderColor = txtTipe.BorderColor,
                FillColor = txtTipe.FillColor,
                ForeColor = txtTipe.ForeColor,
                Font = txtTipe.Font,
                TabIndex = txtTipe.TabIndex
            };
            cmbTipe.Items.AddRange(new object[] { "Standar", "VIP", "VVIP" });

            txtTipe.Visible = false;
            txtTipe.Parent.Controls.Add(cmbTipe);
            cmbTipe.BringToFront();
        }

        private void FormTambahKamar_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;

            if (_idKamarEdit.HasValue)
            {
                MuatDataKamar(_idKamarEdit.Value);
            }
            else
            {
                if (rbKosong != null) rbKosong.Checked = true;
                if (rbTerisi != null) rbTerisi.Checked = false;
            }
        }

        private void MuatDataKamar(int idKamar)
        {
            try
            {
                DataRow row = Koneksi.Temukan(
                    "SELECT no_kamar, tipe_kamar, harga_per_bulan, status_kamar, fasilitas FROM tb_kamar WHERE id_kamar = @id;",
                    Koneksi.P("@id", idKamar));

                if (row == null) return;

                if (txtNomor != null) txtNomor.Text = row["no_kamar"]?.ToString() ?? string.Empty;
                cmbTipe.SelectedIndex = cmbTipe.FindStringExact(row["tipe_kamar"]?.ToString() ?? string.Empty);
                if (txtHarga != null) txtHarga.Text = row["harga_per_bulan"]?.ToString() ?? string.Empty;
                if (txtFasilitas != null) txtFasilitas.Text = row["fasilitas"]?.ToString() ?? string.Empty;

                string status = row["status_kamar"]?.ToString() ?? "Kosong";
                bool isTerisi = status.Equals("Terisi", StringComparison.OrdinalIgnoreCase);

                if (rbTerisi != null) rbTerisi.Checked = isTerisi;
                if (rbKosong != null) rbKosong.Checked = !isTerisi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data kamar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nomor = txtNomor != null ? txtNomor.Text.Trim() : string.Empty;
            string tipe = cmbTipe.SelectedItem?.ToString() ?? string.Empty;
            string hargaText = txtHarga != null ? txtHarga.Text.Trim() : string.Empty;
            string fasilitas = txtFasilitas != null ? txtFasilitas.Text.Trim() : string.Empty;
            string status = (rbTerisi != null && rbTerisi.Checked) ? "Terisi" : "Kosong";

            if (string.IsNullOrWhiteSpace(nomor) || !decimal.TryParse(hargaText, out decimal harga))
            {
                MessageBox.Show("Nomor kamar dan harga bulanan wajib diisi dengan benar.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(nomor, @"^[A-Z](0[1-9]|10)$"))
            {
                MessageBox.Show(
                    "Nomor kamar harus seperti A01 sampai Z10.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNomor?.Focus();
                return;
            }

            if (tipe.Length == 0)
            {
                MessageBox.Show("Pilih tipe kamar: Standar, VIP, atau VVIP.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipe.Focus();
                return;
            }

            try
            {
                if (_idKamarEdit.HasValue)
                {
                    string sqlUpdate = @"
                    UPDATE tb_kamar
                    SET no_kamar = @nomor,
                        tipe_kamar = @tipe,
                        harga_per_bulan = @harga,
                        fasilitas = @fasilitas,
                        status_kamar = @status
                    WHERE id_kamar = @id;";

                    Koneksi.Jalankan(sqlUpdate,
                        Koneksi.P("@nomor", nomor),
                        Koneksi.P("@tipe", tipe),
                        Koneksi.P("@harga", harga),
                        Koneksi.P("@fasilitas", fasilitas),
                        Koneksi.P("@status", status),
                        Koneksi.P("@id", _idKamarEdit.Value));
                }
                else
                {
                    string sqlInsert = @"
                    INSERT INTO tb_kamar (no_kamar, tipe_kamar, harga_per_bulan, fasilitas, status_kamar)
                    VALUES (@nomor, @tipe, @harga, @fasilitas, @status);";

                    Koneksi.Jalankan(sqlInsert,
                        Koneksi.P("@nomor", nomor),
                        Koneksi.P("@tipe", tipe),
                        Koneksi.P("@harga", harga),
                        Koneksi.P("@fasilitas", fasilitas),
                        Koneksi.P("@status", status));
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Gagal menyimpan data kamar: " + ex.Message, "Error SQLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtHarga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtNomor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return; // Backspace, Ctrl+C, dll.

            // Huruf kecil otomatis jadi besar; hanya A-Z dan 0-9
            e.KeyChar = char.ToUpper(e.KeyChar);
            bool boleh = (e.KeyChar >= 'A' && e.KeyChar <= 'Z')
                      || (e.KeyChar >= '0' && e.KeyChar <= '9');

            if (!boleh) e.Handled = true;
        }
    }
}