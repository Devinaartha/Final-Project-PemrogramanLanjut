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
            this.picLogo = new FontAwesome.Sharp.IconPictureBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlKartu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKiri
            // 
            this.pnlKiri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.pnlKiri.Controls.Add(this.picLogo);
            this.pnlKiri.Controls.Add(this.lblBrand);
            this.pnlKiri.Controls.Add(this.lblJudul);
            this.pnlKiri.Controls.Add(this.lblDeskripsi);
            this.pnlKiri.Controls.Add(this.lblCopyright);
            this.pnlKiri.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKiri.Location = new System.Drawing.Point(0, 0);
            this.pnlKiri.Name = "pnlKiri";
            this.pnlKiri.Size = new System.Drawing.Size(480, 690);
            this.pnlKiri.TabIndex = 1;
            this.pnlKiri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKiri_Paint);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.picLogo.IconChar = FontAwesome.Sharp.IconChar.Water;
            this.picLogo.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.picLogo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.picLogo.Location = new System.Drawing.Point(56, 48);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(32, 32);
            this.picLogo.TabIndex = 5;
            this.picLogo.TabStop = false;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(94, 44);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(338, 36);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Kos Samudra";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(50, 312);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(398, 46);
            this.lblJudul.TabIndex = 2;
            this.lblJudul.Text = "Sistem Pengelolaan Kos";
            // 
            // lblDeskripsi
            // 
            this.lblDeskripsi.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblDeskripsi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.lblDeskripsi.Location = new System.Drawing.Point(54, 368);
            this.lblDeskripsi.Name = "lblDeskripsi";
            this.lblDeskripsi.Size = new System.Drawing.Size(372, 56);
            this.lblDeskripsi.TabIndex = 3;
            this.lblDeskripsi.Text = "Kelola data kamar, penghuni, tagihan, dan pembayaran dalam satu aplikasi.";
            // 
            // lblCopyright
            // 
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.lblCopyright.Location = new System.Drawing.Point(52, 636);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(300, 22);
            this.lblCopyright.TabIndex = 4;
            this.lblCopyright.Text = "© 2026 Kos Samudra";
            // 
            // pnlKartu
            // 
            this.pnlKartu.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.pnlKartu.BorderRadius = 14;
            this.pnlKartu.BorderThickness = 1;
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
            this.pnlKartu.FillColor = System.Drawing.Color.White;
            this.pnlKartu.Location = new System.Drawing.Point(592, 95);
            this.pnlKartu.Name = "pnlKartu";
            this.pnlKartu.Size = new System.Drawing.Size(420, 490);
            this.pnlKartu.TabIndex = 0;
            // 
            // lblSelamat
            // 
            this.lblSelamat.BackColor = System.Drawing.Color.Transparent;
            this.lblSelamat.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSelamat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSelamat.Location = new System.Drawing.Point(36, 32);
            this.lblSelamat.Name = "lblSelamat";
            this.lblSelamat.Size = new System.Drawing.Size(344, 42);
            this.lblSelamat.TabIndex = 0;
            this.lblSelamat.Text = "Selamat Datang";
            // 
            // lblSub
            // 
            this.lblSub.BackColor = System.Drawing.Color.Transparent;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSub.Location = new System.Drawing.Point(38, 76);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(344, 22);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Silakan masuk untuk melanjutkan";
            // 
            // lblUsername
            // 
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUsername.Location = new System.Drawing.Point(38, 116);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(344, 22);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtUsername.BorderRadius = 12;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtUsername.Location = new System.Drawing.Point(40, 140);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtUsername.PlaceholderText = "Masukkan username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(340, 44);
            this.txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPassword.Location = new System.Drawing.Point(38, 198);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(344, 22);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtPassword.BorderRadius = 12;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtPassword.Location = new System.Drawing.Point(40, 222);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtPassword.PlaceholderText = "Masukkan password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(340, 44);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkTampil
            // 
            this.chkTampil.AutoSize = true;
            this.chkTampil.BackColor = System.Drawing.Color.Transparent;
            this.chkTampil.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.chkTampil.CheckedState.BorderRadius = 2;
            this.chkTampil.CheckedState.BorderThickness = 1;
            this.chkTampil.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.chkTampil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkTampil.Location = new System.Drawing.Point(40, 282);
            this.chkTampil.Name = "chkTampil";
            this.chkTampil.Size = new System.Drawing.Size(165, 24);
            this.chkTampil.TabIndex = 2;
            this.chkTampil.Text = "Tampilkan password";
            this.chkTampil.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.chkTampil.UncheckedState.BorderRadius = 2;
            this.chkTampil.UncheckedState.BorderThickness = 1;
            this.chkTampil.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkTampil.UseVisualStyleBackColor = false;
            this.chkTampil.CheckedChanged += new System.EventHandler(this.chkTampil_CheckedChanged);
            // 
            // btnMasuk
            // 
            this.btnMasuk.BackColor = System.Drawing.Color.White;
            this.btnMasuk.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnMasuk.BorderRadius = 22;
            this.btnMasuk.BorderThickness = 1;
            this.btnMasuk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasuk.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnMasuk.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnMasuk.ForeColor = System.Drawing.Color.White;
            this.btnMasuk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnMasuk.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnMasuk.Location = new System.Drawing.Point(40, 320);
            this.btnMasuk.Name = "btnMasuk";
            this.btnMasuk.Size = new System.Drawing.Size(340, 46);
            this.btnMasuk.TabIndex = 3;
            this.btnMasuk.Text = "Masuk";
            this.btnMasuk.Click += new System.EventHandler(this.btnMasuk_Click);
            // 
            // btnKeluar
            // 
            this.btnKeluar.BackColor = System.Drawing.Color.White;
            this.btnKeluar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnKeluar.BorderRadius = 22;
            this.btnKeluar.BorderThickness = 1;
            this.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeluar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnKeluar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnKeluar.ForeColor = System.Drawing.Color.White;
            this.btnKeluar.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnKeluar.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnKeluar.Location = new System.Drawing.Point(40, 378);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(340, 46);
            this.btnKeluar.TabIndex = 4;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // lnkBuatAkun
            // 
            this.lnkBuatAkun.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lnkBuatAkun.BackColor = System.Drawing.Color.Transparent;
            this.lnkBuatAkun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lnkBuatAkun.LinkArea = new System.Windows.Forms.LinkArea(18, 9);
            this.lnkBuatAkun.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1125, 690);
            this.Controls.Add(this.pnlKartu);
            this.Controls.Add(this.pnlKiri);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.pnlKiri.ResumeLayout(false);
            this.pnlKiri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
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
        private FontAwesome.Sharp.IconPictureBox picLogo;
    }
}