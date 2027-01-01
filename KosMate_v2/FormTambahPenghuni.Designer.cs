namespace KosMate_v2
{
    partial class FormTambahPenghuni
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTambahPenghuni));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIconHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.iconJudul = new FontAwesome.Sharp.IconPictureBox();
            this.lblSubJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNama = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTanggal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblKamar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTelp = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNik = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtNama = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTelp = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNik = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbKamar = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpMasuk = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnSimpan = new Guna.UI2.WinForms.Guna2Button();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            this.pnlIconHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconJudul)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.pnlIconHeader);
            this.guna2Panel1.Controls.Add(this.lblSubJudul);
            this.guna2Panel1.Controls.Add(this.lblJudul);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(497, 70);
            this.guna2Panel1.TabIndex = 0;
            // 
            // pnlIconHeader
            // 
            this.pnlIconHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlIconHeader.BorderRadius = 22;
            this.pnlIconHeader.Controls.Add(this.iconJudul);
            this.pnlIconHeader.FillColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.pnlIconHeader.Location = new System.Drawing.Point(24, 13);
            this.pnlIconHeader.Name = "pnlIconHeader";
            this.pnlIconHeader.Size = new System.Drawing.Size(44, 44);
            this.pnlIconHeader.TabIndex = 3;
            this.pnlIconHeader.UseTransparentBackground = true;
            // 
            // iconJudul
            // 
            this.iconJudul.BackColor = System.Drawing.Color.Transparent;
            this.iconJudul.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.iconJudul.IconColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.iconJudul.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconJudul.IconSize = 24;
            this.iconJudul.Location = new System.Drawing.Point(10, 10);
            this.iconJudul.Name = "iconJudul";
            this.iconJudul.Size = new System.Drawing.Size(24, 24);
            this.iconJudul.TabIndex = 3;
            this.iconJudul.TabStop = false;
            // 
            // lblSubJudul
            // 
            this.lblSubJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubJudul.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblSubJudul.Location = new System.Drawing.Point(80, 42);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(262, 22);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Isi data penghuni baru dengan lengkap";
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(80, 12);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(198, 33);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Tambah Penghuni";
            // 
            // lblNama
            // 
            this.lblNama.BackColor = System.Drawing.Color.Transparent;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNama.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNama.Location = new System.Drawing.Point(24, 90);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(100, 22);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "Nama lengkap";
            // 
            // lblTanggal
            // 
            this.lblTanggal.BackColor = System.Drawing.Color.Transparent;
            this.lblTanggal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTanggal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTanggal.Location = new System.Drawing.Point(24, 394);
            this.lblTanggal.Name = "lblTanggal";
            this.lblTanggal.Size = new System.Drawing.Size(103, 22);
            this.lblTanggal.TabIndex = 2;
            this.lblTanggal.Text = "Tanggal masuk";
            // 
            // lblKamar
            // 
            this.lblKamar.BackColor = System.Drawing.Color.Transparent;
            this.lblKamar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKamar.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKamar.Location = new System.Drawing.Point(24, 318);
            this.lblKamar.Name = "lblKamar";
            this.lblKamar.Size = new System.Drawing.Size(132, 22);
            this.lblKamar.TabIndex = 3;
            this.lblKamar.Text = "Kamar yang disewa";
            // 
            // lblTelp
            // 
            this.lblTelp.BackColor = System.Drawing.Color.Transparent;
            this.lblTelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelp.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTelp.Location = new System.Drawing.Point(24, 242);
            this.lblTelp.Name = "lblTelp";
            this.lblTelp.Size = new System.Drawing.Size(81, 22);
            this.lblTelp.TabIndex = 4;
            this.lblTelp.Text = "No. telepon";
            // 
            // lblNik
            // 
            this.lblNik.BackColor = System.Drawing.Color.Transparent;
            this.lblNik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNik.Location = new System.Drawing.Point(24, 166);
            this.lblNik.Name = "lblNik";
            this.lblNik.Size = new System.Drawing.Size(98, 22);
            this.lblNik.TabIndex = 5;
            this.lblNik.Text = "NIK / identitas";
            // 
            // txtNama
            // 
            this.txtNama.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtNama.BorderRadius = 12;
            this.txtNama.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNama.DefaultText = "";
            this.txtNama.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNama.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNama.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNama.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNama.FillColor = System.Drawing.Color.White;
            this.txtNama.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNama.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtNama.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNama.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtNama.IconLeft")));
            this.txtNama.IconLeftOffset = new System.Drawing.Point(8, 0);
            this.txtNama.IconLeftSize = new System.Drawing.Size(18, 18);
            this.txtNama.Location = new System.Drawing.Point(24, 112);
            this.txtNama.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNama.MaxLength = 100;
            this.txtNama.Name = "txtNama";
            this.txtNama.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtNama.PlaceholderText = "Masukan nama lengkap";
            this.txtNama.SelectedText = "";
            this.txtNama.Size = new System.Drawing.Size(392, 36);
            this.txtNama.TabIndex = 6;
            // 
            // txtTelp
            // 
            this.txtTelp.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtTelp.BorderRadius = 12;
            this.txtTelp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelp.DefaultText = "";
            this.txtTelp.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTelp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTelp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelp.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelp.FillColor = System.Drawing.Color.White;
            this.txtTelp.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtTelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelp.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTelp.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtTelp.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtTelp.IconLeft")));
            this.txtTelp.IconLeftOffset = new System.Drawing.Point(8, 0);
            this.txtTelp.IconLeftSize = new System.Drawing.Size(18, 18);
            this.txtTelp.Location = new System.Drawing.Point(24, 264);
            this.txtTelp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTelp.MaxLength = 15;
            this.txtTelp.Name = "txtTelp";
            this.txtTelp.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtTelp.PlaceholderText = "08xxxxxxxxxx";
            this.txtTelp.SelectedText = "";
            this.txtTelp.Size = new System.Drawing.Size(392, 36);
            this.txtTelp.TabIndex = 7;
            this.txtTelp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelp_KeyPress);
            // 
            // txtNik
            // 
            this.txtNik.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtNik.BorderRadius = 12;
            this.txtNik.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNik.DefaultText = "";
            this.txtNik.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNik.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNik.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNik.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNik.FillColor = System.Drawing.Color.White;
            this.txtNik.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtNik.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNik.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtNik.IconLeft")));
            this.txtNik.IconLeftOffset = new System.Drawing.Point(8, 0);
            this.txtNik.IconLeftSize = new System.Drawing.Size(18, 18);
            this.txtNik.Location = new System.Drawing.Point(24, 188);
            this.txtNik.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNik.MaxLength = 16;
            this.txtNik.Name = "txtNik";
            this.txtNik.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtNik.PlaceholderText = "16 digit NIK";
            this.txtNik.SelectedText = "";
            this.txtNik.Size = new System.Drawing.Size(392, 36);
            this.txtNik.TabIndex = 8;
            this.txtNik.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNik_KeyPress);
            // 
            // cmbKamar
            // 
            this.cmbKamar.BackColor = System.Drawing.Color.Transparent;
            this.cmbKamar.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cmbKamar.BorderRadius = 12;
            this.cmbKamar.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbKamar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKamar.FillColor = System.Drawing.Color.White;
            this.cmbKamar.FocusedColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbKamar.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbKamar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbKamar.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbKamar.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbKamar.ItemHeight = 30;
            this.cmbKamar.Location = new System.Drawing.Point(24, 340);
            this.cmbKamar.Name = "cmbKamar";
            this.cmbKamar.Size = new System.Drawing.Size(140, 36);
            this.cmbKamar.TabIndex = 9;
            // 
            // dtpMasuk
            // 
            this.dtpMasuk.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dtpMasuk.BorderRadius = 12;
            this.dtpMasuk.BorderThickness = 1;
            this.dtpMasuk.Checked = true;
            this.dtpMasuk.CustomFormat = "dd MMM yyyy";
            this.dtpMasuk.FillColor = System.Drawing.Color.White;
            this.dtpMasuk.FocusedColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.dtpMasuk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpMasuk.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMasuk.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.dtpMasuk.Location = new System.Drawing.Point(24, 416);
            this.dtpMasuk.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpMasuk.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpMasuk.Name = "dtpMasuk";
            this.dtpMasuk.Size = new System.Drawing.Size(392, 36);
            this.dtpMasuk.TabIndex = 10;
            this.dtpMasuk.Value = new System.DateTime(2026, 11, 24, 21, 57, 42, 984);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Animated = true;
            this.btnSimpan.BorderRadius = 20;
            this.btnSimpan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimpan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimpan.FillColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.btnSimpan.Image = ((System.Drawing.Image)(resources.GetObject("btnSimpan.Image")));
            this.btnSimpan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSimpan.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnSimpan.ImageSize = new System.Drawing.Size(16, 16);
            this.btnSimpan.Location = new System.Drawing.Point(166, 490);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(120, 40);
            this.btnSimpan.TabIndex = 11;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.TextOffset = new System.Drawing.Point(6, 0);
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnBatal
            // 
            this.btnBatal.Animated = true;
            this.btnBatal.BorderRadius = 20;
            this.btnBatal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBatal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBatal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBatal.FillColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.White;
            this.btnBatal.HoverState.FillColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnBatal.Image = ((System.Drawing.Image)(resources.GetObject("btnBatal.Image")));
            this.btnBatal.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBatal.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnBatal.ImageSize = new System.Drawing.Size(16, 16);
            this.btnBatal.Location = new System.Drawing.Point(296, 490);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(120, 40);
            this.btnBatal.TabIndex = 12;
            this.btnBatal.Text = "Batal";
            this.btnBatal.TextOffset = new System.Drawing.Point(6, 0);
            // 
            // FormTambahPenghuni
            // 
            this.AcceptButton = this.btnSimpan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnBatal;
            this.ClientSize = new System.Drawing.Size(497, 542);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.dtpMasuk);
            this.Controls.Add(this.cmbKamar);
            this.Controls.Add(this.txtNik);
            this.Controls.Add(this.txtTelp);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.lblNik);
            this.Controls.Add(this.lblTelp);
            this.Controls.Add(this.lblKamar);
            this.Controls.Add(this.lblTanggal);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTambahPenghuni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form Tambah Penghuni";
            this.Load += new System.EventHandler(this.FormTambahPenghuni_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.pnlIconHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconJudul)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNama;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTanggal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblKamar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTelp;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNik;
        private Guna.UI2.WinForms.Guna2TextBox txtNama;
        private Guna.UI2.WinForms.Guna2TextBox txtTelp;
        private Guna.UI2.WinForms.Guna2TextBox txtNik;
        private Guna.UI2.WinForms.Guna2ComboBox cmbKamar;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpMasuk;
        private Guna.UI2.WinForms.Guna2Button btnSimpan;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private Guna.UI2.WinForms.Guna2Panel pnlIconHeader;
        private FontAwesome.Sharp.IconPictureBox iconJudul;
    }
}