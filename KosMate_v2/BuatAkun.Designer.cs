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
            this.picLogo = new FontAwesome.Sharp.IconPictureBox();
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
            this.pnlKartu.FillColor = System.Drawing.Color.White;
            this.pnlKartu.Location = new System.Drawing.Point(592, 75);
            this.pnlKartu.Name = "pnlKartu";
            this.pnlKartu.Size = new System.Drawing.Size(420, 536);
            this.pnlKartu.TabIndex = 0;
            // 
            // lblBuatAkun
            // 
            this.lblBuatAkun.BackColor = System.Drawing.Color.Transparent;
            this.lblBuatAkun.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBuatAkun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBuatAkun.Location = new System.Drawing.Point(36, 24);
            this.lblBuatAkun.Name = "lblBuatAkun";
            this.lblBuatAkun.Size = new System.Drawing.Size(344, 42);
            this.lblBuatAkun.TabIndex = 0;
            this.lblBuatAkun.Text = "Buat Akun";
            // 
            // lblSub
            // 
            this.lblSub.BackColor = System.Drawing.Color.Transparent;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSub.Location = new System.Drawing.Point(38, 66);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(344, 22);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Lengkapi data berikut untuk mendaftar";
            // 
            // lblNama
            // 
            this.lblNama.BackColor = System.Drawing.Color.Transparent;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNama.Location = new System.Drawing.Point(38, 100);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(344, 22);
            this.lblNama.TabIndex = 2;
            this.lblNama.Text = "Nama Lengkap";
            // 
            // txtNama
            // 
            this.txtNama.BackColor = System.Drawing.Color.White;
            this.txtNama.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNama.BorderRadius = 12;
            this.txtNama.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNama.DefaultText = "";
            this.txtNama.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtNama.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtNama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtNama.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtNama.Location = new System.Drawing.Point(40, 122);
            this.txtNama.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNama.MaxLength = 50;
            this.txtNama.Name = "txtNama";
            this.txtNama.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtNama.PlaceholderText = "Masukkan nama lengkap";
            this.txtNama.SelectedText = "";
            this.txtNama.Size = new System.Drawing.Size(340, 42);
            this.txtNama.TabIndex = 0;
            this.txtNama.TextChanged += new System.EventHandler(this.txtNama_TextChanged);
            // 
            // lblUsername
            // 
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUsername.Location = new System.Drawing.Point(38, 172);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(344, 22);
            this.lblUsername.TabIndex = 3;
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
            this.txtUsername.Location = new System.Drawing.Point(40, 194);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtUsername.PlaceholderText = "Buat username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(340, 42);
            this.txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPassword.Location = new System.Drawing.Point(38, 244);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(344, 22);
            this.lblPassword.TabIndex = 4;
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
            this.txtPassword.Location = new System.Drawing.Point(40, 266);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtPassword.PlaceholderText = "Minimal 8 karakter";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(340, 42);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblKonfirmasi
            // 
            this.lblKonfirmasi.BackColor = System.Drawing.Color.Transparent;
            this.lblKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblKonfirmasi.Location = new System.Drawing.Point(38, 316);
            this.lblKonfirmasi.Name = "lblKonfirmasi";
            this.lblKonfirmasi.Size = new System.Drawing.Size(344, 22);
            this.lblKonfirmasi.TabIndex = 5;
            this.lblKonfirmasi.Text = "Konfirmasi Password";
            // 
            // txtKonfirmasi
            // 
            this.txtKonfirmasi.BackColor = System.Drawing.Color.White;
            this.txtKonfirmasi.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtKonfirmasi.BorderRadius = 12;
            this.txtKonfirmasi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKonfirmasi.DefaultText = "";
            this.txtKonfirmasi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.txtKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtKonfirmasi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtKonfirmasi.Location = new System.Drawing.Point(40, 338);
            this.txtKonfirmasi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtKonfirmasi.MaxLength = 50;
            this.txtKonfirmasi.Name = "txtKonfirmasi";
            this.txtKonfirmasi.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtKonfirmasi.PlaceholderText = "Ulangi password";
            this.txtKonfirmasi.SelectedText = "";
            this.txtKonfirmasi.Size = new System.Drawing.Size(340, 42);
            this.txtKonfirmasi.TabIndex = 3;
            this.txtKonfirmasi.UseSystemPasswordChar = true;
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
            this.chkTampil.Location = new System.Drawing.Point(40, 394);
            this.chkTampil.Name = "chkTampil";
            this.chkTampil.Size = new System.Drawing.Size(165, 24);
            this.chkTampil.TabIndex = 4;
            this.chkTampil.Text = "Tampilkan password";
            this.chkTampil.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.chkTampil.UncheckedState.BorderRadius = 2;
            this.chkTampil.UncheckedState.BorderThickness = 1;
            this.chkTampil.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkTampil.UseVisualStyleBackColor = false;
            this.chkTampil.CheckedChanged += new System.EventHandler(this.chkTampil_CheckedChanged);
            // 
            // btnBuatAkun
            // 
            this.btnBuatAkun.BackColor = System.Drawing.Color.White;
            this.btnBuatAkun.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnBuatAkun.BorderRadius = 22;
            this.btnBuatAkun.BorderThickness = 1;
            this.btnBuatAkun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuatAkun.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnBuatAkun.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnBuatAkun.ForeColor = System.Drawing.Color.White;
            this.btnBuatAkun.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnBuatAkun.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnBuatAkun.Location = new System.Drawing.Point(40, 428);
            this.btnBuatAkun.Name = "btnBuatAkun";
            this.btnBuatAkun.Size = new System.Drawing.Size(340, 46);
            this.btnBuatAkun.TabIndex = 5;
            this.btnBuatAkun.Text = "Buat Akun";
            this.btnBuatAkun.Click += new System.EventHandler(this.btnBuatAkun_Click);
            // 
            // lnkMasuk
            // 
            this.lnkMasuk.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lnkMasuk.BackColor = System.Drawing.Color.Transparent;
            this.lnkMasuk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lnkMasuk.LinkArea = new System.Windows.Forms.LinkArea(18, 5);
            this.lnkMasuk.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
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
            this.Name = "FormDaftar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Buat Akun";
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
        private FontAwesome.Sharp.IconPictureBox picLogo;
    }
}