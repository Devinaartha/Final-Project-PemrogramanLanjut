namespace KosMate_v2
{
    partial class FormTambahKamar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTambahKamar));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIconHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.iconJudul = new FontAwesome.Sharp.IconPictureBox();
            this.lblSubJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNomor = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblHarga = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTipe = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtNomor = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtHarga = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTipe = new Guna.UI2.WinForms.Guna2TextBox();
            this.rbKosong = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbTerisi = new Guna.UI2.WinForms.Guna2RadioButton();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.btnSimpan = new Guna.UI2.WinForms.Guna2Button();
            this.txtFasilitas = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFasilitas = new Guna.UI2.WinForms.Guna2HtmlLabel();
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
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(547, 70);
            this.guna2Panel1.TabIndex = 2;
            // 
            // pnlIconHeader
            // 
            this.pnlIconHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlIconHeader.BorderRadius = 22;
            this.pnlIconHeader.Controls.Add(this.iconJudul);
            this.pnlIconHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.pnlIconHeader.Location = new System.Drawing.Point(24, 13);
            this.pnlIconHeader.Name = "pnlIconHeader";
            this.pnlIconHeader.Size = new System.Drawing.Size(44, 44);
            this.pnlIconHeader.TabIndex = 3;
            this.pnlIconHeader.UseTransparentBackground = true;
            // 
            // iconJudul
            // 
            this.iconJudul.BackColor = System.Drawing.Color.Transparent;
            this.iconJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.iconJudul.IconChar = FontAwesome.Sharp.IconChar.Bed;
            this.iconJudul.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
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
            this.lblSubJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.lblSubJudul.Location = new System.Drawing.Point(80, 42);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(241, 22);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Isi data kamar baru dengan lengkap";
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(80, 12);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(164, 33);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Tambah Kamar";
            // 
            // lblNomor
            // 
            this.lblNomor.BackColor = System.Drawing.Color.Transparent;
            this.lblNomor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNomor.Location = new System.Drawing.Point(24, 90);
            this.lblNomor.Name = "lblNomor";
            this.lblNomor.Size = new System.Drawing.Size(95, 22);
            this.lblNomor.TabIndex = 3;
            this.lblNomor.Text = "Nomor kamar";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStatus.Location = new System.Drawing.Point(24, 392);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(90, 22);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status Kamar";
            // 
            // lblHarga
            // 
            this.lblHarga.BackColor = System.Drawing.Color.Transparent;
            this.lblHarga.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHarga.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblHarga.Location = new System.Drawing.Point(24, 242);
            this.lblHarga.Name = "lblHarga";
            this.lblHarga.Size = new System.Drawing.Size(160, 22);
            this.lblHarga.TabIndex = 5;
            this.lblHarga.Text = "Harga sewa /bulan (Rp)";
            // 
            // lblTipe
            // 
            this.lblTipe.BackColor = System.Drawing.Color.Transparent;
            this.lblTipe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTipe.Location = new System.Drawing.Point(24, 166);
            this.lblTipe.Name = "lblTipe";
            this.lblTipe.Size = new System.Drawing.Size(77, 22);
            this.lblTipe.TabIndex = 6;
            this.lblTipe.Text = "Tipe kamar";
            // 
            // txtNomor
            // 
            this.txtNomor.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNomor.BorderRadius = 12;
            this.txtNomor.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomor.DefaultText = "";
            this.txtNomor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNomor.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNomor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNomor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNomor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtNomor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNomor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtNomor.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtNomor.Location = new System.Drawing.Point(24, 112);
            this.txtNomor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNomor.MaxLength = 10;
            this.txtNomor.Name = "txtNomor";
            this.txtNomor.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtNomor.PlaceholderText = "Contoh: A01";
            this.txtNomor.SelectedText = "";
            this.txtNomor.Size = new System.Drawing.Size(392, 36);
            this.txtNomor.TabIndex = 7;
            // 
            // txtHarga
            // 
            this.txtHarga.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtHarga.BorderRadius = 12;
            this.txtHarga.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHarga.DefaultText = "";
            this.txtHarga.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtHarga.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtHarga.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHarga.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHarga.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtHarga.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHarga.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtHarga.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtHarga.Location = new System.Drawing.Point(24, 264);
            this.txtHarga.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtHarga.MaxLength = 12;
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtHarga.PlaceholderText = "Contoh: 1500000";
            this.txtHarga.SelectedText = "";
            this.txtHarga.Size = new System.Drawing.Size(392, 36);
            this.txtHarga.TabIndex = 8;
            this.txtHarga.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHarga_KeyPress);
            // 
            // txtTipe
            // 
            this.txtTipe.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTipe.BorderRadius = 12;
            this.txtTipe.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTipe.DefaultText = "";
            this.txtTipe.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTipe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTipe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTipe.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTipe.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtTipe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTipe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTipe.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtTipe.Location = new System.Drawing.Point(24, 188);
            this.txtTipe.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTipe.MaxLength = 30;
            this.txtTipe.Name = "txtTipe";
            this.txtTipe.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtTipe.PlaceholderText = "Contoh: Standar";
            this.txtTipe.SelectedText = "";
            this.txtTipe.Size = new System.Drawing.Size(392, 36);
            this.txtTipe.TabIndex = 9;
            // 
            // rbKosong
            // 
            this.rbKosong.AutoSize = true;
            this.rbKosong.BackColor = System.Drawing.Color.Transparent;
            this.rbKosong.Checked = true;
            this.rbKosong.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.rbKosong.CheckedState.BorderThickness = 0;
            this.rbKosong.CheckedState.FillColor = System.Drawing.Color.White;
            this.rbKosong.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.rbKosong.CheckedState.InnerOffset = -4;
            this.rbKosong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbKosong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rbKosong.Location = new System.Drawing.Point(24, 416);
            this.rbKosong.Name = "rbKosong";
            this.rbKosong.Size = new System.Drawing.Size(80, 24);
            this.rbKosong.TabIndex = 11;
            this.rbKosong.TabStop = true;
            this.rbKosong.Text = "Kosong";
            this.rbKosong.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.rbKosong.UncheckedState.BorderThickness = 2;
            this.rbKosong.UncheckedState.FillColor = System.Drawing.Color.White;
            this.rbKosong.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            this.rbKosong.UseVisualStyleBackColor = false;
            // 
            // rbTerisi
            // 
            this.rbTerisi.AutoSize = true;
            this.rbTerisi.BackColor = System.Drawing.Color.Transparent;
            this.rbTerisi.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.rbTerisi.CheckedState.BorderThickness = 0;
            this.rbTerisi.CheckedState.FillColor = System.Drawing.Color.White;
            this.rbTerisi.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.rbTerisi.CheckedState.InnerOffset = -4;
            this.rbTerisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTerisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rbTerisi.Location = new System.Drawing.Point(150, 416);
            this.rbTerisi.Name = "rbTerisi";
            this.rbTerisi.Size = new System.Drawing.Size(64, 24);
            this.rbTerisi.TabIndex = 12;
            this.rbTerisi.Text = "Terisi";
            this.rbTerisi.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.rbTerisi.UncheckedState.BorderThickness = 2;
            this.rbTerisi.UncheckedState.FillColor = System.Drawing.Color.White;
            this.rbTerisi.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            this.rbTerisi.UseVisualStyleBackColor = false;
            // 
            // btnBatal
            // 
            this.btnBatal.Animated = true;
            this.btnBatal.BackColor = System.Drawing.Color.Transparent;
            this.btnBatal.BorderRadius = 20;
            this.btnBatal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBatal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBatal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBatal.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.White;
            this.btnBatal.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnBatal.Image = ((System.Drawing.Image)(resources.GetObject("btnBatal.Image")));
            this.btnBatal.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBatal.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnBatal.ImageSize = new System.Drawing.Size(16, 16);
            this.btnBatal.Location = new System.Drawing.Point(296, 462);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(120, 40);
            this.btnBatal.TabIndex = 16;
            this.btnBatal.Text = "Batal";
            this.btnBatal.TextOffset = new System.Drawing.Point(6, 0);
            this.btnBatal.UseTransparentBackground = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Animated = true;
            this.btnSimpan.BackColor = System.Drawing.Color.Transparent;
            this.btnSimpan.BorderRadius = 20;
            this.btnSimpan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimpan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimpan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnSimpan.Image = ((System.Drawing.Image)(resources.GetObject("btnSimpan.Image")));
            this.btnSimpan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSimpan.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnSimpan.ImageSize = new System.Drawing.Size(16, 16);
            this.btnSimpan.Location = new System.Drawing.Point(166, 462);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(120, 40);
            this.btnSimpan.TabIndex = 15;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.TextOffset = new System.Drawing.Point(6, 0);
            this.btnSimpan.UseTransparentBackground = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // txtFasilitas
            // 
            this.txtFasilitas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtFasilitas.BorderRadius = 12;
            this.txtFasilitas.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFasilitas.DefaultText = "";
            this.txtFasilitas.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFasilitas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFasilitas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFasilitas.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFasilitas.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtFasilitas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFasilitas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtFasilitas.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtFasilitas.Location = new System.Drawing.Point(24, 349);
            this.txtFasilitas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFasilitas.MaxLength = 12;
            this.txtFasilitas.Name = "txtFasilitas";
            this.txtFasilitas.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtFasilitas.PlaceholderText = "Contoh: AC, WiFi, KM Dalam";
            this.txtFasilitas.SelectedText = "";
            this.txtFasilitas.Size = new System.Drawing.Size(392, 36);
            this.txtFasilitas.TabIndex = 18;
            // 
            // lblFasilitas
            // 
            this.lblFasilitas.BackColor = System.Drawing.Color.Transparent;
            this.lblFasilitas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFasilitas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblFasilitas.Location = new System.Drawing.Point(24, 327);
            this.lblFasilitas.Name = "lblFasilitas";
            this.lblFasilitas.Size = new System.Drawing.Size(55, 22);
            this.lblFasilitas.TabIndex = 17;
            this.lblFasilitas.Text = "Fasilitas";
            // 
            // FormTambahKamar
            // 
            this.AcceptButton = this.btnSimpan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnBatal;
            this.ClientSize = new System.Drawing.Size(547, 542);
            this.Controls.Add(this.txtFasilitas);
            this.Controls.Add(this.lblFasilitas);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.rbTerisi);
            this.Controls.Add(this.rbKosong);
            this.Controls.Add(this.txtTipe);
            this.Controls.Add(this.txtHarga);
            this.Controls.Add(this.txtNomor);
            this.Controls.Add(this.lblTipe);
            this.Controls.Add(this.lblHarga);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblNomor);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTambahKamar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form Tambah Kamar";
            this.Load += new System.EventHandler(this.FormTambahKamar_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.pnlIconHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconJudul)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel pnlIconHeader;
        private FontAwesome.Sharp.IconPictureBox iconJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNomor;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStatus;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblHarga;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTipe;
        private Guna.UI2.WinForms.Guna2TextBox txtNomor;
        private Guna.UI2.WinForms.Guna2TextBox txtHarga;
        private Guna.UI2.WinForms.Guna2TextBox txtTipe;
        private Guna.UI2.WinForms.Guna2RadioButton rbKosong;
        private Guna.UI2.WinForms.Guna2RadioButton rbTerisi;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private Guna.UI2.WinForms.Guna2Button btnSimpan;
        private Guna.UI2.WinForms.Guna2TextBox txtFasilitas;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFasilitas;
    }
}