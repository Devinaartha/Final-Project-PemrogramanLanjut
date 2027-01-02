using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    public partial class FormDaftar : Form
    {
        public string UsernameBaru { get; private set; }

        public FormDaftar()
        {
            InitializeComponent();
        }

        private void btnBuatAkun_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (nama.Length == 0 || username.Length == 0 || password.Length == 0)
            {
                Peringatan("Semua data harus diisi.", txtNama);
                return;
            }
            if (!Regex.IsMatch(username, "^[A-Za-z0-9_]{4,30}$"))
            {
                Peringatan("Username 4-30 karakter: huruf, angka, atau garis bawah.", txtUsername);
                return;
            }
            if (password.Length < 8)
            {
                Peringatan("Password minimal 8 karakter.", txtPassword);
                return;
            }
            if (password != txtKonfirmasi.Text)
            {
                Peringatan("Konfirmasi password tidak sama.", txtKonfirmasi);
                return;
            }
            if (!AkunRepository.Tambah(nama, username, password))
            {
                Peringatan("Username sudah dipakai.", txtUsername);
                return;
            }

            MessageBox.Show(this, "Akun berhasil dibuat. Silakan masuk.", "Buat Akun",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            UsernameBaru = username;
            DialogResult = DialogResult.OK;
            Close();
        }

        // Tombol Enter sama dengan klik btnBuatAkun
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnBuatAkun_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Menggambar ikon rumah di panel kiri
        // Menggambar ikon rumah di panel kiri
        private void pnlKiri_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var biru = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(14, 165, 233)))
            {
                e.Graphics.FillEllipse(biru, 56, 188, 103, 103);
            }
            e.Graphics.FillPolygon(System.Drawing.Brushes.White, new[]
            {
        new System.Drawing.Point(108, 218), new System.Drawing.Point(84, 238),
        new System.Drawing.Point(91, 238), new System.Drawing.Point(91, 261),
        new System.Drawing.Point(103, 261), new System.Drawing.Point(103, 247),
        new System.Drawing.Point(113, 247), new System.Drawing.Point(113, 261),
        new System.Drawing.Point(125, 261), new System.Drawing.Point(125, 238),
        new System.Drawing.Point(132, 238)
    });
        }

        private void chkTampil_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkTampil.Checked;
            txtKonfirmasi.UseSystemPasswordChar = !chkTampil.Checked;
        }

        private void lnkMasuk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void Peringatan(string pesan, Control fokus)
        {
            MessageBox.Show(this, pesan, "Buat Akun", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            fokus.Focus();
        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
