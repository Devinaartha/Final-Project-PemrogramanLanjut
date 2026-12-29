namespace KosMate_v2
{
    partial class FormLogin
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
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblDeskripsi = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.pnlKartu = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSelamat = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkTampil = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnMasuk = new Guna.UI2.WinForms.Guna2Button();
            this.btnKeluar = new Guna.UI2.WinForms.Guna2Button();
            this.lnkBuatAkun = new System.Windows.Forms.LinkLabel();
            this.pnlKiri.SuspendLayout();
            this.pnlKartu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlKiri
            //
            this.pnlKiri.BackColor = System.Drawing.Color.FromArgb(0, 63, 63);
            this.pnlKiri.Controls.Add(this.lblBrand);
            this.pnlKiri.Controls.Add(this.lblJudul);
            this.pnlKiri.Controls.Add(this.lblDeskripsi);
            this.pnlKiri.Controls.Add(this.lblCopyright);
            this.pnlKiri.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKiri.Name = "pnlKiri";
            this.pnlKiri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKiri_Paint);
            this.pnlKiri.Size = new System.Drawing.Size(480, 690);
            //
            // lblBrand
            //
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(52, 44);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(380, 36);
            this.lblBrand.Text = "Kos KataKita";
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
            this.lblDeskripsi.ForeColor = System.Drawing.Color.FromArgb(185, 230, 225);
            this.lblDeskripsi.Location = new System.Drawing.Point(54, 368);
            this.lblDeskripsi.Name = "lblDeskripsi";
            this.lblDeskripsi.Size = new System.Drawing.Size(372, 56);
            this.lblDeskripsi.Text = "Kelola data kamar, penghuni, tagihan, dan pembayaran dalam satu aplikasi.";
            //
            // lblCopyright
            //
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(185, 230, 225);
            this.lblCopyright.Location = new System.Drawing.Point(52, 636);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(300, 22);
            this.lblCopyright.Text = "© 2026 Kos KataKita";
            //
            // txtUsername
            //
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(105, 105, 105);
            this.txtUsername.BorderRadius = 12;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.FillColor = System.Drawing.Color.Black;
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.Teal;
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.Teal;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(40, 140);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtUsername.PlaceholderText = "Masukkan username";
            this.txtUsername.Size = new System.Drawing.Size(340, 44);
            this.txtUsername.TabIndex = 0;
            //
            // txtPassword
            //
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(105, 105, 105);
            this.txtPassword.BorderRadius = 12;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.FillColor = System.Drawing.Color.Black;
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.Teal;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.Teal;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(40, 222);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtPassword.PlaceholderText = "Masukkan password";
            this.txtPassword.Size = new System.Drawing.Size(340, 44);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // pnlKartu
            //
            this.pnlKartu.Controls.Add(this.lblSelamat);
            this.pnlKartu.Controls.Add(this.lblSub);
            this.pnlKartu.Controls.Add(this.lblUsername);
            this.pnlKartu.Controls.Add(this.txtUsername);
            this.pnlKartu.Controls.Add(this.lblPassword);
            this.pnlKartu.Controls.Add(this.txtPassword);
            this.pnlKartu.Controls.Add(this.chkTampil);
            this.pnlKartu.Controls.Add(this.btnMasuk);
            this.pnlKartu.Controls.Add(this.btnKeluar);
            this.pnlKartu.Controls.Add(this.lnkBuatAkun);
            this.pnlKartu.Location = new System.Drawing.Point(592, 95);
            this.pnlKartu.Name = "pnlKartu";
            this.pnlKartu.BorderColor = System.Drawing.Color.FromArgb(105, 105, 105);
            this.pnlKartu.BorderRadius = 14;
            this.pnlKartu.BorderThickness = 1;
            this.pnlKartu.FillColor = System.Drawing.Color.Black;
            this.pnlKartu.Size = new System.Drawing.Size(420, 490);
            this.pnlKartu.TabIndex = 0;
            //
            // lblSelamat
            //
            this.lblSelamat.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSelamat.ForeColor = System.Drawing.Color.White;
            this.lblSelamat.Location = new System.Drawing.Point(36, 32);
            this.lblSelamat.Name = "lblSelamat";
            this.lblSelamat.Size = new System.Drawing.Size(344, 42);
            this.lblSelamat.Text = "Selamat Datang";
            //
            // lblSub
            //
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(185, 230, 225);
            this.lblSub.Location = new System.Drawing.Point(38, 76);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(344, 22);
            this.lblSub.Text = "Silakan masuk untuk melanjutkan";
            //
            // lblUsername
            //
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Location = new System.Drawing.Point(38, 116);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(344, 22);
            this.lblUsername.Text = "Username";
            //
            // lblPassword
            //
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPassword.ForeColor = System.Drawing.Color.White;
            this.lblPassword.Location = new System.Drawing.Point(38, 198);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(344, 22);
            this.lblPassword.Text = "Password";
            //
            // chkTampil
            //
            this.chkTampil.AutoSize = true;
            this.chkTampil.CheckedState.BorderColor = System.Drawing.Color.Teal;
            this.chkTampil.CheckedState.FillColor = System.Drawing.Color.Teal;
            this.chkTampil.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.chkTampil.UncheckedState.FillColor = System.Drawing.Color.Black;
            this.chkTampil.Location = new System.Drawing.Point(40, 282);
            this.chkTampil.Name = "chkTampil";
            this.chkTampil.TabIndex = 2;
            this.chkTampil.Text = "Tampilkan password";
            this.chkTampil.CheckedChanged += new System.EventHandler(this.chkTampil_CheckedChanged);
            //
            // btnMasuk
            //
            this.btnMasuk.BorderRadius = 22;
            this.btnMasuk.FillColor = System.Drawing.Color.FromArgb(0, 128, 128);
            this.btnMasuk.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 150, 150);
            this.btnMasuk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasuk.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnMasuk.ForeColor = System.Drawing.Color.White;
            this.btnMasuk.Location = new System.Drawing.Point(40, 320);
            this.btnMasuk.Name = "btnMasuk";
            this.btnMasuk.Size = new System.Drawing.Size(340, 46);
            this.btnMasuk.TabIndex = 3;
            this.btnMasuk.Text = "Masuk";
            this.btnMasuk.BorderColor = System.Drawing.Color.FromArgb(0, 128, 128);
            this.btnMasuk.BorderThickness = 1;
            this.btnMasuk.Click += new System.EventHandler(this.btnMasuk_Click);
            //
            // btnKeluar
            //
            this.btnKeluar.BorderRadius = 22;
            this.btnKeluar.FillColor = System.Drawing.Color.Black;
            this.btnKeluar.HoverState.FillColor = System.Drawing.Color.FromArgb(45, 15, 20);
            this.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeluar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnKeluar.ForeColor = System.Drawing.Color.FromArgb(255, 138, 154);
            this.btnKeluar.Location = new System.Drawing.Point(40, 378);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(340, 46);
            this.btnKeluar.TabIndex = 4;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.BorderColor = System.Drawing.Color.FromArgb(255, 138, 154);
            this.btnKeluar.BorderThickness = 1;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            //
            // lnkBuatAkun
            //
            this.lnkBuatAkun.LinkArea = new System.Windows.Forms.LinkArea(18, 9);
            this.lnkBuatAkun.LinkColor = System.Drawing.Color.FromArgb(127, 224, 212);
            this.lnkBuatAkun.ActiveLinkColor = System.Drawing.Color.White;
            this.lnkBuatAkun.Location = new System.Drawing.Point(40, 442);
            this.lnkBuatAkun.Name = "lnkBuatAkun";
            this.lnkBuatAkun.Size = new System.Drawing.Size(340, 24);
            this.lnkBuatAkun.TabIndex = 5;
            this.lnkBuatAkun.TabStop = true;
            this.lnkBuatAkun.Text = "Belum punya akun? Buat akun";
            this.lnkBuatAkun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkBuatAkun.UseCompatibleTextRendering = true;
            this.lnkBuatAkun.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBuatAkun_LinkClicked);
            //
            // FormLogin
            //
            this.AcceptButton = this.btnMasuk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1125, 690);
            this.Controls.Add(this.pnlKartu);
            this.Controls.Add(this.pnlKiri);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.pnlKiri.ResumeLayout(false);
            this.pnlKiri.PerformLayout();
            this.pnlKartu.ResumeLayout(false);
            this.pnlKartu.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKiri;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblDeskripsi;
        private System.Windows.Forms.Label lblCopyright;
        private Guna.UI2.WinForms.Guna2Panel pnlKartu;
        private System.Windows.Forms.Label lblSelamat;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2CheckBox chkTampil;
        private Guna.UI2.WinForms.Guna2Button btnMasuk;
        private Guna.UI2.WinForms.Guna2Button btnKeluar;
        private System.Windows.Forms.LinkLabel lnkBuatAkun;
    }
}