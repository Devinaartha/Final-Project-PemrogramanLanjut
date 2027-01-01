namespace KosMate_v2
{
    partial class FormDaftar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlKiri = new System.Windows.Forms.Panel();
            this.lblIkon = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblDeskripsi = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.pnlKartu = new Guna.UI2.WinForms.Guna2Panel();
            this.lblBuatAkun = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblKonfirmasi = new System.Windows.Forms.Label();
            this.txtKonfirmasi = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkTampil = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnBuatAkun = new Guna.UI2.WinForms.Guna2Button();
            this.lnkMasuk = new System.Windows.Forms.LinkLabel();
            this.pnlKiri.SuspendLayout();
            this.pnlKartu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlKiri
            //
            this.pnlKiri.BackColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.pnlKiri.Controls.Add(this.lblIkon);
            this.pnlKiri.Controls.Add(this.lblBrand);
            this.pnlKiri.Controls.Add(this.lblJudul);
            this.pnlKiri.Controls.Add(this.lblDeskripsi);
            this.pnlKiri.Controls.Add(this.lblCopyright);
            this.pnlKiri.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKiri.Name = "pnlKiri";
            this.pnlKiri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKiri_Paint);
            this.pnlKiri.Size = new System.Drawing.Size(480, 690);
            //
            // lblIkon
            //
            this.lblIkon.Font = new System.Drawing.Font("Segoe UI Symbol", 21.75F);
            this.lblIkon.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblIkon.Location = new System.Drawing.Point(46, 42);
            this.lblIkon.Name = "lblIkon";
            this.lblIkon.Size = new System.Drawing.Size(44, 40);
            this.lblIkon.Text = "\u224B";
            this.lblIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBrand
            //
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(94, 44);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(338, 36);
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Text = "Kos Samudra";
            //
            // lblJudul
            //
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(50, 312);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(400, 46);
            this.lblJudul.Text = "Sistem Pengelolaan Kos";
            //
            // lblDeskripsi
            //
            this.lblDeskripsi.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblDeskripsi.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblDeskripsi.Location = new System.Drawing.Point(54, 368);
            this.lblDeskripsi.Name = "lblDeskripsi";
            this.lblDeskripsi.Size = new System.Drawing.Size(372, 56);
            this.lblDeskripsi.Text = "Kelola data kamar, penghuni, tagihan, dan pembayaran dalam satu aplikasi.";
            //
            // lblCopyright
            //
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblCopyright.Location = new System.Drawing.Point(52, 636);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(300, 22);
            this.lblCopyright.Text = "© 2026 Kos Samudra";
            //
            // txtNama
            //
            this.txtNama.BackColor = System.Drawing.Color.White;
            this.txtNama.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtNama.BorderRadius = 12;
            this.txtNama.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNama.FillColor = System.Drawing.Color.White;
            this.txtNama.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNama.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNama.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtNama.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtNama.Location = new System.Drawing.Point(40, 122);
            this.txtNama.MaxLength = 50;
            this.txtNama.Name = "txtNama";
            this.txtNama.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtNama.PlaceholderText = "Masukkan nama lengkap";
            this.txtNama.Size = new System.Drawing.Size(340, 42);
            this.txtNama.TabIndex = 0;
            //
            // txtUsername
            //
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtUsername.BorderRadius = 12;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.FillColor = System.Drawing.Color.White;
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtUsername.Location = new System.Drawing.Point(40, 194);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtUsername.PlaceholderText = "Buat username";
            this.txtUsername.Size = new System.Drawing.Size(340, 42);
            this.txtUsername.TabIndex = 1;
            //
            // txtPassword
            //
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtPassword.BorderRadius = 12;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.FillColor = System.Drawing.Color.White;
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtPassword.Location = new System.Drawing.Point(40, 266);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtPassword.PlaceholderText = "Minimal 8 karakter";
            this.txtPassword.Size = new System.Drawing.Size(340, 42);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // txtKonfirmasi
            //
            this.txtKonfirmasi.BackColor = System.Drawing.Color.White;
            this.txtKonfirmasi.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtKonfirmasi.BorderRadius = 12;
            this.txtKonfirmasi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKonfirmasi.FillColor = System.Drawing.Color.White;
            this.txtKonfirmasi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtKonfirmasi.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtKonfirmasi.Location = new System.Drawing.Point(40, 338);
            this.txtKonfirmasi.MaxLength = 50;
            this.txtKonfirmasi.Name = "txtKonfirmasi";
            this.txtKonfirmasi.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtKonfirmasi.PlaceholderText = "Ulangi password";
            this.txtKonfirmasi.Size = new System.Drawing.Size(340, 42);
            this.txtKonfirmasi.TabIndex = 3;
            this.txtKonfirmasi.UseSystemPasswordChar = true;
            //
            // pnlKartu
            //
            this.pnlKartu.Controls.Add(this.lblBuatAkun);
            this.pnlKartu.Controls.Add(this.lblSub);
            this.pnlKartu.Controls.Add(this.lblNama);
            this.pnlKartu.Controls.Add(this.txtNama);
            this.pnlKartu.Controls.Add(this.lblUsername);
            this.pnlKartu.Controls.Add(this.txtUsername);
            this.pnlKartu.Controls.Add(this.lblPassword);
            this.pnlKartu.Controls.Add(this.txtPassword);
            this.pnlKartu.Controls.Add(this.lblKonfirmasi);
            this.pnlKartu.Controls.Add(this.txtKonfirmasi);
            this.pnlKartu.Controls.Add(this.chkTampil);
            this.pnlKartu.Controls.Add(this.btnBuatAkun);
            this.pnlKartu.Controls.Add(this.lnkMasuk);
            this.pnlKartu.Location = new System.Drawing.Point(592, 75);
            this.pnlKartu.Name = "pnlKartu";
            this.pnlKartu.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.pnlKartu.BorderRadius = 14;
            this.pnlKartu.BorderThickness = 1;
            this.pnlKartu.FillColor = System.Drawing.Color.White;
            this.pnlKartu.Size = new System.Drawing.Size(420, 536);
            this.pnlKartu.TabIndex = 0;
            //
            // lblBuatAkun
            //
            this.lblBuatAkun.BackColor = System.Drawing.Color.Transparent;
            this.lblBuatAkun.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBuatAkun.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBuatAkun.Location = new System.Drawing.Point(36, 24);
            this.lblBuatAkun.Name = "lblBuatAkun";
            this.lblBuatAkun.Size = new System.Drawing.Size(344, 42);
            this.lblBuatAkun.Text = "Buat Akun";
            //
            // lblSub
            //
            this.lblSub.BackColor = System.Drawing.Color.Transparent;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(38, 66);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(344, 22);
            this.lblSub.Text = "Lengkapi data berikut untuk mendaftar";
            //
            // lblNama
            //
            this.lblNama.BackColor = System.Drawing.Color.Transparent;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNama.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNama.Location = new System.Drawing.Point(38, 100);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(344, 22);
            this.lblNama.Text = "Nama Lengkap";
            //
            // lblUsername
            //
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUsername.Location = new System.Drawing.Point(38, 172);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(344, 22);
            this.lblUsername.Text = "Username";
            //
            // lblPassword
            //
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPassword.Location = new System.Drawing.Point(38, 244);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(344, 22);
            this.lblPassword.Text = "Password";
            //
            // lblKonfirmasi
            //
            this.lblKonfirmasi.BackColor = System.Drawing.Color.Transparent;
            this.lblKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKonfirmasi.Location = new System.Drawing.Point(38, 316);
            this.lblKonfirmasi.Name = "lblKonfirmasi";
            this.lblKonfirmasi.Size = new System.Drawing.Size(344, 22);
            this.lblKonfirmasi.Text = "Konfirmasi Password";
            //
            // chkTampil
            //
            this.chkTampil.AutoSize = true;
            this.chkTampil.BackColor = System.Drawing.Color.Transparent;
            this.chkTampil.CheckedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.chkTampil.CheckedState.BorderRadius = 2;
            this.chkTampil.CheckedState.BorderThickness = 1;
            this.chkTampil.CheckedState.FillColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.chkTampil.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.chkTampil.UncheckedState.BorderRadius = 2;
            this.chkTampil.UncheckedState.BorderThickness = 1;
            this.chkTampil.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkTampil.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.chkTampil.Location = new System.Drawing.Point(40, 394);
            this.chkTampil.Name = "chkTampil";
            this.chkTampil.TabIndex = 4;
            this.chkTampil.Text = "Tampilkan password";
            this.chkTampil.CheckedChanged += new System.EventHandler(this.chkTampil_CheckedChanged);
            //
            // btnBuatAkun
            //
            this.btnBuatAkun.BackColor = System.Drawing.Color.White;
            this.btnBuatAkun.BorderRadius = 22;
            this.btnBuatAkun.FillColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.btnBuatAkun.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.btnBuatAkun.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.btnBuatAkun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuatAkun.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnBuatAkun.ForeColor = System.Drawing.Color.White;
            this.btnBuatAkun.Location = new System.Drawing.Point(40, 428);
            this.btnBuatAkun.Name = "btnBuatAkun";
            this.btnBuatAkun.Size = new System.Drawing.Size(340, 46);
            this.btnBuatAkun.TabIndex = 5;
            this.btnBuatAkun.Text = "Buat Akun";
            this.btnBuatAkun.BorderColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.btnBuatAkun.BorderThickness = 1;
            this.btnBuatAkun.Click += new System.EventHandler(this.btnBuatAkun_Click);
            //
            // lnkMasuk
            //
            this.lnkMasuk.BackColor = System.Drawing.Color.Transparent;
            this.lnkMasuk.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lnkMasuk.LinkArea = new System.Windows.Forms.LinkArea(18, 5);
            this.lnkMasuk.LinkColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.lnkMasuk.ActiveLinkColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.lnkMasuk.Location = new System.Drawing.Point(40, 488);
            this.lnkMasuk.Name = "lnkMasuk";
            this.lnkMasuk.Size = new System.Drawing.Size(340, 24);
            this.lnkMasuk.TabIndex = 6;
            this.lnkMasuk.TabStop = true;
            this.lnkMasuk.Text = "Sudah punya akun? Masuk";
            this.lnkMasuk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkMasuk.UseCompatibleTextRendering = true;
            this.lnkMasuk.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMasuk_LinkClicked);
            //
            // FormDaftar
            //
            this.AcceptButton = this.btnBuatAkun;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1125, 690);
            this.Controls.Add(this.pnlKartu);
            this.Controls.Add(this.pnlKiri);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormDaftar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Buat Akun";
            this.pnlKiri.ResumeLayout(false);
            this.pnlKiri.PerformLayout();
            this.pnlKartu.ResumeLayout(false);
            this.pnlKartu.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKiri;
        private System.Windows.Forms.Label lblIkon;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblDeskripsi;
        private System.Windows.Forms.Label lblCopyright;
        private Guna.UI2.WinForms.Guna2Panel pnlKartu;
        private System.Windows.Forms.Label lblBuatAkun;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblNama;
        private Guna.UI2.WinForms.Guna2TextBox txtNama;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private System.Windows.Forms.Label lblKonfirmasi;
        private Guna.UI2.WinForms.Guna2TextBox txtKonfirmasi;
        private Guna.UI2.WinForms.Guna2CheckBox chkTampil;
        private Guna.UI2.WinForms.Guna2Button btnBuatAkun;
        private System.Windows.Forms.LinkLabel lnkMasuk;
    }
}