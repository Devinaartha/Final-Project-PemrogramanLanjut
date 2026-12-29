using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KosMate_v2
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            AturLinkBuatAkun();
        }

        // Link "Buat akun" hanya tampil selama belum ada akun (akun pertama = pemilik kos)
        private void AturLinkBuatAkun()
        {
            lnkBuatAkun.Visible = true;
        }

        private void lnkBuatAkun_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var daftar = new FormDaftar())
            {
                if (daftar.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = daftar.UsernameBaru;
                }
            }
            AturLinkBuatAkun();
            txtPassword.Focus();
        }

        private void btnMasuk_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                Peringatan("Username dan password harus diisi.");
                return;
            }

            if (!AkunRepository.CekLogin(username, password))
            {
                Peringatan("Username atau password salah.");
                txtPassword.Text = "";
                txtPassword.Focus();
                return;
            }

            Program.Pindah(new Dashboard());
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Tombol Enter sama dengan klik btnMasuk
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnMasuk_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Menggambar ikon rumah di panel kiri
        private void pnlKiri_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var teal = new System.Drawing.SolidBrush(System.Drawing.Color.Teal))
            {
                e.Graphics.FillEllipse(teal, 56, 188, 103, 103);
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
        }

        private void Peringatan(string pesan)
        {
            MessageBox.Show(this, pesan, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
