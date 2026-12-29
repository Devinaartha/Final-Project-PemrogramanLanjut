namespace KosMate_v2
{
    partial class UserControlPembayaran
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlPembayaran));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.incHeader = new FontAwesome.Sharp.IconPictureBox();
            this.lblSubJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnTambahPembayaran = new Guna.UI2.WinForms.Guna2Button();
            this.btnHapus = new Guna.UI2.WinForms.Guna2Button();
            this.cmbListStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtCari = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnUbah = new Guna.UI2.WinForms.Guna2Button();
            this.pnlPenghuniKeluar = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CircleButton4 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.lblBelumBayar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblBlmBayar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlPenghuniAktif = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CircleButton3 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.lblSudahBayar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblBayar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlTotalPenghuni = new Guna.UI2.WinForms.Guna2Panel();
            this.picTotalPenghuni = new Guna.UI2.WinForms.Guna2CircleButton();
            this.lblTotalPendapatan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPendapatan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dgvPembayaran = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTglBayar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNamaPenghuni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNominal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBulan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusPembayaran = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.elipsdgv = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.lblPembayaranditampilkan1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNominalPembayaran = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.incHeader)).BeginInit();
            this.pnlPenghuniKeluar.SuspendLayout();
            this.pnlPenghuniAktif.SuspendLayout();
            this.pnlTotalPenghuni.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPembayaran)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.incHeader);
            this.pnlHeader.Controls.Add(this.lblSubJudul);
            this.pnlHeader.Controls.Add(this.lblJudul);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(904, 80);
            this.pnlHeader.TabIndex = 30;
            // 
            // incHeader
            // 
            this.incHeader.BackColor = System.Drawing.Color.Transparent;
            this.incHeader.IconChar = FontAwesome.Sharp.IconChar.House;
            this.incHeader.IconColor = System.Drawing.Color.White;
            this.incHeader.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.incHeader.IconSize = 39;
            this.incHeader.Location = new System.Drawing.Point(18, 12);
            this.incHeader.Name = "incHeader";
            this.incHeader.Size = new System.Drawing.Size(43, 39);
            this.incHeader.TabIndex = 2;
            this.incHeader.TabStop = false;
            // 
            // lblSubJudul
            // 
            this.lblSubJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubJudul.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lblSubJudul.Location = new System.Drawing.Point(18, 52);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(357, 25);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Catat dan pantau pembayaran sewa penghuni";
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(67, 12);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(286, 39);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Data Pembayaran Kos";
            // 
            // btnTambahPembayaran
            // 
            this.btnTambahPembayaran.Animated = true;
            this.btnTambahPembayaran.BorderRadius = 18;
            this.btnTambahPembayaran.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTambahPembayaran.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTambahPembayaran.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTambahPembayaran.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTambahPembayaran.FillColor = System.Drawing.Color.Green;
            this.btnTambahPembayaran.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambahPembayaran.ForeColor = System.Drawing.Color.White;
            this.btnTambahPembayaran.HoverState.FillColor = System.Drawing.Color.DarkGreen;
            this.btnTambahPembayaran.Image = ((System.Drawing.Image)(resources.GetObject("btnTambahPembayaran.Image")));
            this.btnTambahPembayaran.Location = new System.Drawing.Point(20, 252);
            this.btnTambahPembayaran.Name = "btnTambahPembayaran";
            this.btnTambahPembayaran.Size = new System.Drawing.Size(207, 36);
            this.btnTambahPembayaran.TabIndex = 42;
            this.btnTambahPembayaran.Text = "Tambah Pembayaran";
            this.btnTambahPembayaran.Click += new System.EventHandler(this.btnTambahPembayaran_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Animated = true;
            this.btnHapus.BorderRadius = 18;
            this.btnHapus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHapus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHapus.FillColor = System.Drawing.Color.Crimson;
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHapus.ForeColor = System.Drawing.Color.White;
            this.btnHapus.HoverState.FillColor = System.Drawing.Color.Maroon;
            this.btnHapus.Image = ((System.Drawing.Image)(resources.GetObject("btnHapus.Image")));
            this.btnHapus.Location = new System.Drawing.Point(356, 252);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(119, 36);
            this.btnHapus.TabIndex = 41;
            this.btnHapus.Text = "Hapus";
            // 
            // cmbListStatus
            // 
            this.cmbListStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbListStatus.BorderColor = System.Drawing.Color.DimGray;
            this.cmbListStatus.BorderRadius = 12;
            this.cmbListStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbListStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbListStatus.FillColor = System.Drawing.Color.Black;
            this.cmbListStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.cmbListStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.cmbListStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbListStatus.ForeColor = System.Drawing.Color.White;
            this.cmbListStatus.HoverState.BorderColor = System.Drawing.Color.Gray;
            this.cmbListStatus.ItemHeight = 30;
            this.cmbListStatus.Items.AddRange(new object[] {
            "Semua status",
            "Lunas",
            "Cicil",
            "Belum bayar"});
            this.cmbListStatus.ItemsAppearance.ForeColor = System.Drawing.Color.White;
            this.cmbListStatus.Location = new System.Drawing.Point(632, 205);
            this.cmbListStatus.Name = "cmbListStatus";
            this.cmbListStatus.Size = new System.Drawing.Size(252, 36);
            this.cmbListStatus.StartIndex = 0;
            this.cmbListStatus.TabIndex = 40;
            // 
            // txtCari
            // 
            this.txtCari.BorderColor = System.Drawing.Color.DimGray;
            this.txtCari.BorderRadius = 12;
            this.txtCari.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCari.DefaultText = "";
            this.txtCari.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCari.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCari.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCari.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCari.FillColor = System.Drawing.Color.Black;
            this.txtCari.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.txtCari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCari.ForeColor = System.Drawing.Color.White;
            this.txtCari.HoverState.BorderColor = System.Drawing.Color.Gray;
            this.txtCari.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtCari.IconLeft")));
            this.txtCari.Location = new System.Drawing.Point(20, 205);
            this.txtCari.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCari.Name = "txtCari";
            this.txtCari.PlaceholderText = "Cari nama penghuni";
            this.txtCari.SelectedText = "";
            this.txtCari.Size = new System.Drawing.Size(600, 36);
            this.txtCari.TabIndex = 39;
            // 
            // btnUbah
            // 
            this.btnUbah.Animated = true;
            this.btnUbah.BorderRadius = 18;
            this.btnUbah.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUbah.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUbah.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUbah.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUbah.FillColor = System.Drawing.Color.DodgerBlue;
            this.btnUbah.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUbah.ForeColor = System.Drawing.Color.White;
            this.btnUbah.HoverState.FillColor = System.Drawing.Color.RoyalBlue;
            this.btnUbah.Image = ((System.Drawing.Image)(resources.GetObject("btnUbah.Image")));
            this.btnUbah.Location = new System.Drawing.Point(231, 252);
            this.btnUbah.Name = "btnUbah";
            this.btnUbah.Size = new System.Drawing.Size(119, 36);
            this.btnUbah.TabIndex = 43;
            this.btnUbah.Text = "Ubah";
            // 
            // pnlPenghuniKeluar
            // 
            this.pnlPenghuniKeluar.BackColor = System.Drawing.Color.Transparent;
            this.pnlPenghuniKeluar.BorderColor = System.Drawing.Color.DimGray;
            this.pnlPenghuniKeluar.BorderRadius = 12;
            this.pnlPenghuniKeluar.BorderThickness = 1;
            this.pnlPenghuniKeluar.Controls.Add(this.guna2CircleButton4);
            this.pnlPenghuniKeluar.Controls.Add(this.lblBelumBayar);
            this.pnlPenghuniKeluar.Controls.Add(this.lblBlmBayar);
            this.pnlPenghuniKeluar.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.pnlPenghuniKeluar.CustomBorderThickness = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlPenghuniKeluar.FillColor = System.Drawing.Color.Black;
            this.pnlPenghuniKeluar.Location = new System.Drawing.Point(606, 100);
            this.pnlPenghuniKeluar.Name = "pnlPenghuniKeluar";
            this.pnlPenghuniKeluar.Size = new System.Drawing.Size(270, 90);
            this.pnlPenghuniKeluar.TabIndex = 46;
            this.pnlPenghuniKeluar.UseTransparentBackground = true;
            // 
            // guna2CircleButton4
            // 
            this.guna2CircleButton4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2CircleButton4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton4.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton4.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.guna2CircleButton4.Image = ((System.Drawing.Image)(resources.GetObject("guna2CircleButton4.Image")));
            this.guna2CircleButton4.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2CircleButton4.Location = new System.Drawing.Point(28, 3);
            this.guna2CircleButton4.Name = "guna2CircleButton4";
            this.guna2CircleButton4.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.guna2CircleButton4.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton4.Size = new System.Drawing.Size(66, 84);
            this.guna2CircleButton4.TabIndex = 28;
            this.guna2CircleButton4.TabStop = false;
            // 
            // lblBelumBayar
            // 
            this.lblBelumBayar.BackColor = System.Drawing.Color.Transparent;
            this.lblBelumBayar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBelumBayar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblBelumBayar.Location = new System.Drawing.Point(100, 12);
            this.lblBelumBayar.Name = "lblBelumBayar";
            this.lblBelumBayar.Size = new System.Drawing.Size(86, 22);
            this.lblBelumBayar.TabIndex = 26;
            this.lblBelumBayar.Text = "Belum Bayar";
            // 
            // lblBlmBayar
            // 
            this.lblBlmBayar.BackColor = System.Drawing.Color.Transparent;
            this.lblBlmBayar.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBlmBayar.ForeColor = System.Drawing.Color.White;
            this.lblBlmBayar.Location = new System.Drawing.Point(100, 30);
            this.lblBlmBayar.Name = "lblBlmBayar";
            this.lblBlmBayar.Size = new System.Drawing.Size(22, 47);
            this.lblBlmBayar.TabIndex = 27;
            this.lblBlmBayar.Text = "7";
            // 
            // pnlPenghuniAktif
            // 
            this.pnlPenghuniAktif.BackColor = System.Drawing.Color.Transparent;
            this.pnlPenghuniAktif.BorderColor = System.Drawing.Color.DimGray;
            this.pnlPenghuniAktif.BorderRadius = 12;
            this.pnlPenghuniAktif.BorderThickness = 1;
            this.pnlPenghuniAktif.Controls.Add(this.guna2CircleButton3);
            this.pnlPenghuniAktif.Controls.Add(this.lblSudahBayar);
            this.pnlPenghuniAktif.Controls.Add(this.lblBayar);
            this.pnlPenghuniAktif.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.pnlPenghuniAktif.CustomBorderThickness = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlPenghuniAktif.FillColor = System.Drawing.Color.Black;
            this.pnlPenghuniAktif.Location = new System.Drawing.Point(313, 100);
            this.pnlPenghuniAktif.Name = "pnlPenghuniAktif";
            this.pnlPenghuniAktif.Size = new System.Drawing.Size(270, 90);
            this.pnlPenghuniAktif.TabIndex = 45;
            this.pnlPenghuniAktif.UseTransparentBackground = true;
            // 
            // guna2CircleButton3
            // 
            this.guna2CircleButton3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.guna2CircleButton3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton3.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton3.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.guna2CircleButton3.Image = ((System.Drawing.Image)(resources.GetObject("guna2CircleButton3.Image")));
            this.guna2CircleButton3.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2CircleButton3.Location = new System.Drawing.Point(28, 3);
            this.guna2CircleButton3.Name = "guna2CircleButton3";
            this.guna2CircleButton3.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.guna2CircleButton3.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton3.Size = new System.Drawing.Size(66, 84);
            this.guna2CircleButton3.TabIndex = 28;
            this.guna2CircleButton3.TabStop = false;
            // 
            // lblSudahBayar
            // 
            this.lblSudahBayar.BackColor = System.Drawing.Color.Transparent;
            this.lblSudahBayar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSudahBayar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblSudahBayar.Location = new System.Drawing.Point(100, 12);
            this.lblSudahBayar.Name = "lblSudahBayar";
            this.lblSudahBayar.Size = new System.Drawing.Size(85, 22);
            this.lblSudahBayar.TabIndex = 26;
            this.lblSudahBayar.Text = "Sudah Bayar";
            // 
            // lblBayar
            // 
            this.lblBayar.BackColor = System.Drawing.Color.Transparent;
            this.lblBayar.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBayar.ForeColor = System.Drawing.Color.White;
            this.lblBayar.Location = new System.Drawing.Point(100, 30);
            this.lblBayar.Name = "lblBayar";
            this.lblBayar.Size = new System.Drawing.Size(41, 47);
            this.lblBayar.TabIndex = 27;
            this.lblBayar.Text = "18";
            // 
            // pnlTotalPenghuni
            // 
            this.pnlTotalPenghuni.BackColor = System.Drawing.Color.Transparent;
            this.pnlTotalPenghuni.BorderColor = System.Drawing.Color.DimGray;
            this.pnlTotalPenghuni.BorderRadius = 12;
            this.pnlTotalPenghuni.BorderThickness = 1;
            this.pnlTotalPenghuni.Controls.Add(this.picTotalPenghuni);
            this.pnlTotalPenghuni.Controls.Add(this.lblTotalPendapatan);
            this.pnlTotalPenghuni.Controls.Add(this.lblPendapatan);
            this.pnlTotalPenghuni.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pnlTotalPenghuni.CustomBorderThickness = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlTotalPenghuni.FillColor = System.Drawing.Color.Black;
            this.pnlTotalPenghuni.Location = new System.Drawing.Point(20, 100);
            this.pnlTotalPenghuni.Name = "pnlTotalPenghuni";
            this.pnlTotalPenghuni.Size = new System.Drawing.Size(270, 90);
            this.pnlTotalPenghuni.TabIndex = 44;
            this.pnlTotalPenghuni.UseTransparentBackground = true;
            // 
            // picTotalPenghuni
            // 
            this.picTotalPenghuni.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.picTotalPenghuni.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.picTotalPenghuni.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.picTotalPenghuni.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.picTotalPenghuni.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.picTotalPenghuni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.picTotalPenghuni.ForeColor = System.Drawing.Color.White;
            this.picTotalPenghuni.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.picTotalPenghuni.Image = ((System.Drawing.Image)(resources.GetObject("picTotalPenghuni.Image")));
            this.picTotalPenghuni.ImageSize = new System.Drawing.Size(40, 40);
            this.picTotalPenghuni.Location = new System.Drawing.Point(28, 3);
            this.picTotalPenghuni.Name = "picTotalPenghuni";
            this.picTotalPenghuni.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.picTotalPenghuni.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picTotalPenghuni.Size = new System.Drawing.Size(66, 84);
            this.picTotalPenghuni.TabIndex = 28;
            this.picTotalPenghuni.TabStop = false;
            // 
            // lblTotalPendapatan
            // 
            this.lblTotalPendapatan.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPendapatan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPendapatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblTotalPendapatan.Location = new System.Drawing.Point(100, 12);
            this.lblTotalPendapatan.Name = "lblTotalPendapatan";
            this.lblTotalPendapatan.Size = new System.Drawing.Size(120, 22);
            this.lblTotalPendapatan.TabIndex = 26;
            this.lblTotalPendapatan.Text = "Total Pendapatan";
            // 
            // lblPendapatan
            // 
            this.lblPendapatan.BackColor = System.Drawing.Color.Transparent;
            this.lblPendapatan.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPendapatan.ForeColor = System.Drawing.Color.White;
            this.lblPendapatan.Location = new System.Drawing.Point(100, 30);
            this.lblPendapatan.Name = "lblPendapatan";
            this.lblPendapatan.Size = new System.Drawing.Size(41, 47);
            this.lblPendapatan.TabIndex = 27;
            this.lblPendapatan.Text = "25";
            // 
            // dgvPembayaran
            // 
            this.dgvPembayaran.AllowUserToAddRows = false;
            this.dgvPembayaran.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvPembayaran.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPembayaran.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPembayaran.BackgroundColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPembayaran.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPembayaran.ColumnHeadersHeight = 40;
            this.dgvPembayaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvPembayaran.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colTglBayar,
            this.colNamaPenghuni,
            this.colNominal,
            this.colBulan,
            this.colStatusPembayaran});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPembayaran.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPembayaran.Enabled = false;
            this.dgvPembayaran.GridColor = System.Drawing.Color.DarkSlateGray;
            this.dgvPembayaran.Location = new System.Drawing.Point(20, 300);
            this.dgvPembayaran.MinimumSize = new System.Drawing.Size(40, 0);
            this.dgvPembayaran.Name = "dgvPembayaran";
            this.dgvPembayaran.ReadOnly = true;
            this.dgvPembayaran.RowHeadersVisible = false;
            this.dgvPembayaran.RowHeadersWidth = 51;
            this.dgvPembayaran.RowTemplate.Height = 36;
            this.dgvPembayaran.Size = new System.Drawing.Size(668, 330);
            this.dgvPembayaran.TabIndex = 47;
            this.dgvPembayaran.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Teal;
            this.dgvPembayaran.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.DarkSlateGray;
            this.dgvPembayaran.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvPembayaran.ThemeStyle.BackColor = System.Drawing.Color.Black;
            this.dgvPembayaran.ThemeStyle.GridColor = System.Drawing.Color.DarkSlateGray;
            this.dgvPembayaran.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.Teal;
            this.dgvPembayaran.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPembayaran.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvPembayaran.ThemeStyle.ReadOnly = true;
            this.dgvPembayaran.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.Black;
            this.dgvPembayaran.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPembayaran.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvPembayaran.ThemeStyle.RowsStyle.Height = 36;
            this.dgvPembayaran.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            this.dgvPembayaran.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPembayaran.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPembayaran_CellContentClick);
            // 
            // colNo
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colNo.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNo.FillWeight = 35F;
            this.colNo.HeaderText = "No.";
            this.colNo.MinimumWidth = 6;
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            this.colNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colTglBayar
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.Format = "dd MMM yyyy";
            dataGridViewCellStyle4.NullValue = null;
            this.colTglBayar.DefaultCellStyle = dataGridViewCellStyle4;
            this.colTglBayar.FillWeight = 90F;
            this.colTglBayar.HeaderText = "Tanggal Bayar";
            this.colTglBayar.MinimumWidth = 6;
            this.colTglBayar.Name = "colTglBayar";
            this.colTglBayar.ReadOnly = true;
            // 
            // colNamaPenghuni
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNamaPenghuni.DefaultCellStyle = dataGridViewCellStyle5;
            this.colNamaPenghuni.FillWeight = 150F;
            this.colNamaPenghuni.HeaderText = "Nama Penghuni";
            this.colNamaPenghuni.MinimumWidth = 6;
            this.colNamaPenghuni.Name = "colNamaPenghuni";
            this.colNamaPenghuni.ReadOnly = true;
            // 
            // colNominal
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "\\R\\p#,##0";
            dataGridViewCellStyle6.NullValue = null;
            this.colNominal.DefaultCellStyle = dataGridViewCellStyle6;
            this.colNominal.HeaderText = "Nominal";
            this.colNominal.MinimumWidth = 6;
            this.colNominal.Name = "colNominal";
            this.colNominal.ReadOnly = true;
            // 
            // colBulan
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colBulan.DefaultCellStyle = dataGridViewCellStyle7;
            this.colBulan.FillWeight = 80F;
            this.colBulan.HeaderText = "Bulan";
            this.colBulan.MinimumWidth = 6;
            this.colBulan.Name = "colBulan";
            this.colBulan.ReadOnly = true;
            // 
            // colStatusPembayaran
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatusPembayaran.DefaultCellStyle = dataGridViewCellStyle8;
            this.colStatusPembayaran.HeaderText = "Status Pembayaran";
            this.colStatusPembayaran.MinimumWidth = 6;
            this.colStatusPembayaran.Name = "colStatusPembayaran";
            this.colStatusPembayaran.ReadOnly = true;
            // 
            // elipsdgv
            // 
            this.elipsdgv.BorderRadius = 12;
            this.elipsdgv.TargetControl = this.dgvPembayaran;
            // 
            // lblPembayaranditampilkan1
            // 
            this.lblPembayaranditampilkan1.BackColor = System.Drawing.Color.Transparent;
            this.lblPembayaranditampilkan1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPembayaranditampilkan1.ForeColor = System.Drawing.Color.Silver;
            this.lblPembayaranditampilkan1.Location = new System.Drawing.Point(20, 636);
            this.lblPembayaranditampilkan1.Name = "lblPembayaranditampilkan1";
            this.lblPembayaranditampilkan1.Size = new System.Drawing.Size(209, 22);
            this.lblPembayaranditampilkan1.TabIndex = 48;
            this.lblPembayaranditampilkan1.Text = "Total Pembayaran ditampilkan:";
            this.lblPembayaranditampilkan1.Click += new System.EventHandler(this.lblPembayaranditampilkan1_Click);
            // 
            // lblNominalPembayaran
            // 
            this.lblNominalPembayaran.BackColor = System.Drawing.Color.Transparent;
            this.lblNominalPembayaran.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNominalPembayaran.ForeColor = System.Drawing.Color.White;
            this.lblNominalPembayaran.Location = new System.Drawing.Point(235, 636);
            this.lblNominalPembayaran.Name = "lblNominalPembayaran";
            this.lblNominalPembayaran.Size = new System.Drawing.Size(22, 22);
            this.lblNominalPembayaran.TabIndex = 49;
            this.lblNominalPembayaran.Text = "Rp";
            // 
            // UserControlPembayaran
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.lblNominalPembayaran);
            this.Controls.Add(this.lblPembayaranditampilkan1);
            this.Controls.Add(this.dgvPembayaran);
            this.Controls.Add(this.pnlPenghuniKeluar);
            this.Controls.Add(this.pnlPenghuniAktif);
            this.Controls.Add(this.pnlTotalPenghuni);
            this.Controls.Add(this.btnUbah);
            this.Controls.Add(this.btnTambahPembayaran);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.cmbListStatus);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.pnlHeader);
            this.Name = "UserControlPembayaran";
            this.Size = new System.Drawing.Size(904, 690);
            this.Load += new System.EventHandler(this.UserControlPembayaran_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.incHeader)).EndInit();
            this.pnlPenghuniKeluar.ResumeLayout(false);
            this.pnlPenghuniKeluar.PerformLayout();
            this.pnlPenghuniAktif.ResumeLayout(false);
            this.pnlPenghuniAktif.PerformLayout();
            this.pnlTotalPenghuni.ResumeLayout(false);
            this.pnlTotalPenghuni.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPembayaran)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private FontAwesome.Sharp.IconPictureBox incHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudul;
        private Guna.UI2.WinForms.Guna2Button btnTambahPembayaran;
        private Guna.UI2.WinForms.Guna2Button btnHapus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbListStatus;
        private Guna.UI2.WinForms.Guna2TextBox txtCari;
        private Guna.UI2.WinForms.Guna2Button btnUbah;
        private Guna.UI2.WinForms.Guna2Panel pnlPenghuniKeluar;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton4;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBelumBayar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBlmBayar;
        private Guna.UI2.WinForms.Guna2Panel pnlPenghuniAktif;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton3;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSudahBayar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBayar;
        private Guna.UI2.WinForms.Guna2Panel pnlTotalPenghuni;
        private Guna.UI2.WinForms.Guna2CircleButton picTotalPenghuni;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalPendapatan;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPendapatan;
        private Guna.UI2.WinForms.Guna2DataGridView dgvPembayaran;
        private Guna.UI2.WinForms.Guna2Elipse elipsdgv;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPembayaranditampilkan1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNominalPembayaran;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTglBayar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamaPenghuni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNominal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBulan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusPembayaran;
    }
}
