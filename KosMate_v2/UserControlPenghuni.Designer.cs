namespace KosMate_v2
{
    partial class UserControlPenghuni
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlPenghuni));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSubJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtCari = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbListStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnUbah = new Guna.UI2.WinForms.Guna2Button();
            this.elipsedgv = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.dgvPenghuni = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colNIK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoKamar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTglMasuk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotalPenghuni = new Guna.UI2.WinForms.Guna2Panel();
            this.picTotalPenghuni = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblAngkaTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlPenghuniAktif = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CircleButton3 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblAngkaAktif = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlPenghuniKeluar = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CircleButton4 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblAngkaKeluar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnTambah = new Guna.UI2.WinForms.Guna2Button();
            this.btnHapus = new Guna.UI2.WinForms.Guna2Button();
            this.lblStatusTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJumlah = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPenghuni)).BeginInit();
            this.pnlTotalPenghuni.SuspendLayout();
            this.pnlPenghuniAktif.SuspendLayout();
            this.pnlPenghuniKeluar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.lblSubJudul);
            this.pnlHeader.Controls.Add(this.lblJudul);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(904, 80);
            this.pnlHeader.TabIndex = 14;
            // 
            // lblSubJudul
            // 
            this.lblSubJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSubJudul.Location = new System.Drawing.Point(18, 52);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(252, 25);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Kelola data penghuni dan kamar";
            this.lblSubJudul.Click += new System.EventHandler(this.lblSubJudul_Click);
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblJudul.Location = new System.Drawing.Point(18, 7);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(246, 39);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Data Penghuni Kos";
            this.lblJudul.Click += new System.EventHandler(this.lblJudul_Click);
            // 
            // txtCari
            // 
            this.txtCari.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtCari.BorderRadius = 12;
            this.txtCari.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCari.DefaultText = "";
            this.txtCari.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCari.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCari.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCari.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCari.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtCari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtCari.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.txtCari.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtCari.IconLeft")));
            this.txtCari.Location = new System.Drawing.Point(20, 205);
            this.txtCari.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCari.Name = "txtCari";
            this.txtCari.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtCari.PlaceholderText = "Cari nama atau NIK";
            this.txtCari.SelectedText = "";
            this.txtCari.Size = new System.Drawing.Size(600, 36);
            this.txtCari.TabIndex = 16;
            // 
            // cmbListStatus
            // 
            this.cmbListStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbListStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbListStatus.BorderRadius = 12;
            this.cmbListStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbListStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbListStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.cmbListStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.cmbListStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbListStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbListStatus.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.cmbListStatus.ItemHeight = 30;
            this.cmbListStatus.Items.AddRange(new object[] {
            "Semua status",
            "Aktif",
            "Keluar"});
            this.cmbListStatus.ItemsAppearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbListStatus.Location = new System.Drawing.Point(632, 205);
            this.cmbListStatus.Name = "cmbListStatus";
            this.cmbListStatus.Size = new System.Drawing.Size(252, 36);
            this.cmbListStatus.StartIndex = 0;
            this.cmbListStatus.TabIndex = 17;
            this.cmbListStatus.SelectedIndexChanged += new System.EventHandler(this.cmbListStatus_SelectedIndexChanged);
            // 
            // btnUbah
            // 
            this.btnUbah.BorderRadius = 18;
            this.btnUbah.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUbah.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUbah.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUbah.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUbah.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnUbah.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUbah.ForeColor = System.Drawing.Color.White;
            this.btnUbah.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnUbah.Image = ((System.Drawing.Image)(resources.GetObject("btnUbah.Image")));
            this.btnUbah.Location = new System.Drawing.Point(162, 252);
            this.btnUbah.Name = "btnUbah";
            this.btnUbah.Size = new System.Drawing.Size(119, 36);
            this.btnUbah.TabIndex = 21;
            this.btnUbah.Text = "Ubah";
            this.btnUbah.Click += new System.EventHandler(this.btnUbah_Click_1);
            // 
            // elipsedgv
            // 
            this.elipsedgv.BorderRadius = 12;
            this.elipsedgv.TargetControl = this.dgvPenghuni;
            // 
            // dgvPenghuni
            // 
            this.dgvPenghuni.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPenghuni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPenghuni.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPenghuni.ColumnHeadersHeight = 40;
            this.dgvPenghuni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvPenghuni.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNIK,
            this.colNama,
            this.colNoHP,
            this.colNoKamar,
            this.colTglMasuk,
            this.colStatus});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPenghuni.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPenghuni.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPenghuni.Location = new System.Drawing.Point(20, 300);
            this.dgvPenghuni.Name = "dgvPenghuni";
            this.dgvPenghuni.ReadOnly = true;
            this.dgvPenghuni.RowHeadersVisible = false;
            this.dgvPenghuni.RowHeadersWidth = 51;
            this.dgvPenghuni.RowTemplate.Height = 36;
            this.dgvPenghuni.Size = new System.Drawing.Size(864, 340);
            this.dgvPenghuni.TabIndex = 40;
            this.dgvPenghuni.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.dgvPenghuni.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            this.dgvPenghuni.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPenghuni.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.dgvPenghuni.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPenghuni.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvPenghuni.ThemeStyle.ReadOnly = true;
            this.dgvPenghuni.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPenghuni.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.ThemeStyle.RowsStyle.Height = 36;
            this.dgvPenghuni.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            this.dgvPenghuni.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPenghuni.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPenghuni_CellContentClick);
            // 
            // colNIK
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNIK.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNIK.FillWeight = 130F;
            this.colNIK.HeaderText = "NIK";
            this.colNIK.MinimumWidth = 40;
            this.colNIK.Name = "colNIK";
            this.colNIK.ReadOnly = true;
            this.colNIK.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colNama
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNama.DefaultCellStyle = dataGridViewCellStyle4;
            this.colNama.FillWeight = 150F;
            this.colNama.HeaderText = "Nama";
            this.colNama.MinimumWidth = 40;
            this.colNama.Name = "colNama";
            this.colNama.ReadOnly = true;
            this.colNama.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colNoHP
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNoHP.DefaultCellStyle = dataGridViewCellStyle5;
            this.colNoHP.FillWeight = 110F;
            this.colNoHP.HeaderText = "No. HP";
            this.colNoHP.MinimumWidth = 40;
            this.colNoHP.Name = "colNoHP";
            this.colNoHP.ReadOnly = true;
            this.colNoHP.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colNoKamar
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colNoKamar.DefaultCellStyle = dataGridViewCellStyle6;
            this.colNoKamar.FillWeight = 70F;
            this.colNoKamar.HeaderText = "No. Kamar";
            this.colNoKamar.MinimumWidth = 40;
            this.colNoKamar.Name = "colNoKamar";
            this.colNoKamar.ReadOnly = true;
            this.colNoKamar.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colTglMasuk
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.Format = "dd MMM yyyy";
            dataGridViewCellStyle7.NullValue = null;
            this.colTglMasuk.DefaultCellStyle = dataGridViewCellStyle7;
            this.colTglMasuk.FillWeight = 90F;
            this.colTglMasuk.HeaderText = "Tgl masuk";
            this.colTglMasuk.MinimumWidth = 40;
            this.colTglMasuk.Name = "colTglMasuk";
            this.colTglMasuk.ReadOnly = true;
            this.colTglMasuk.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colStatus
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.DefaultCellStyle = dataGridViewCellStyle8;
            this.colStatus.FillWeight = 40F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 40;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // pnlTotalPenghuni
            // 
            this.pnlTotalPenghuni.BackColor = System.Drawing.Color.Transparent;
            this.pnlTotalPenghuni.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.pnlTotalPenghuni.BorderRadius = 12;
            this.pnlTotalPenghuni.BorderThickness = 1;
            this.pnlTotalPenghuni.Controls.Add(this.picTotalPenghuni);
            this.pnlTotalPenghuni.Controls.Add(this.guna2HtmlLabel1);
            this.pnlTotalPenghuni.Controls.Add(this.lblAngkaTotal);
            this.pnlTotalPenghuni.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.pnlTotalPenghuni.Location = new System.Drawing.Point(20, 100);
            this.pnlTotalPenghuni.Name = "pnlTotalPenghuni";
            this.pnlTotalPenghuni.Size = new System.Drawing.Size(270, 90);
            this.pnlTotalPenghuni.TabIndex = 27;
            this.pnlTotalPenghuni.UseTransparentBackground = true;
            // 
            // picTotalPenghuni
            // 
            this.picTotalPenghuni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.picTotalPenghuni.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.picTotalPenghuni.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.picTotalPenghuni.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.picTotalPenghuni.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.picTotalPenghuni.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.picTotalPenghuni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.picTotalPenghuni.ForeColor = System.Drawing.Color.White;
            this.picTotalPenghuni.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.picTotalPenghuni.Image = ((System.Drawing.Image)(resources.GetObject("picTotalPenghuni.Image")));
            this.picTotalPenghuni.ImageSize = new System.Drawing.Size(26, 26);
            this.picTotalPenghuni.Location = new System.Drawing.Point(20, 21);
            this.picTotalPenghuni.Name = "picTotalPenghuni";
            this.picTotalPenghuni.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            this.picTotalPenghuni.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picTotalPenghuni.Size = new System.Drawing.Size(48, 48);
            this.picTotalPenghuni.TabIndex = 28;
            this.picTotalPenghuni.TabStop = false;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(100, 12);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(102, 22);
            this.guna2HtmlLabel1.TabIndex = 26;
            this.guna2HtmlLabel1.Text = "Total Penghuni";
            // 
            // lblAngkaTotal
            // 
            this.lblAngkaTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblAngkaTotal.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAngkaTotal.ForeColor = System.Drawing.Color.White;
            this.lblAngkaTotal.Location = new System.Drawing.Point(100, 30);
            this.lblAngkaTotal.Name = "lblAngkaTotal";
            this.lblAngkaTotal.Size = new System.Drawing.Size(41, 47);
            this.lblAngkaTotal.TabIndex = 27;
            this.lblAngkaTotal.Text = "25";
            // 
            // pnlPenghuniAktif
            // 
            this.pnlPenghuniAktif.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.pnlPenghuniAktif.BorderRadius = 12;
            this.pnlPenghuniAktif.BorderThickness = 1;
            this.pnlPenghuniAktif.Controls.Add(this.guna2CircleButton3);
            this.pnlPenghuniAktif.Controls.Add(this.guna2HtmlLabel7);
            this.pnlPenghuniAktif.Controls.Add(this.lblAngkaAktif);
            this.pnlPenghuniAktif.FillColor = System.Drawing.Color.White;
            this.pnlPenghuniAktif.Location = new System.Drawing.Point(313, 100);
            this.pnlPenghuniAktif.Name = "pnlPenghuniAktif";
            this.pnlPenghuniAktif.Size = new System.Drawing.Size(270, 90);
            this.pnlPenghuniAktif.TabIndex = 28;
            // 
            // guna2CircleButton3
            // 
            this.guna2CircleButton3.BackColor = System.Drawing.Color.White;
            this.guna2CircleButton3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.guna2CircleButton3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton3.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton3.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.guna2CircleButton3.Image = ((System.Drawing.Image)(resources.GetObject("guna2CircleButton3.Image")));
            this.guna2CircleButton3.ImageSize = new System.Drawing.Size(26, 26);
            this.guna2CircleButton3.Location = new System.Drawing.Point(20, 21);
            this.guna2CircleButton3.Name = "guna2CircleButton3";
            this.guna2CircleButton3.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            this.guna2CircleButton3.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton3.Size = new System.Drawing.Size(48, 48);
            this.guna2CircleButton3.TabIndex = 28;
            this.guna2CircleButton3.TabStop = false;
            // 
            // guna2HtmlLabel7
            // 
            this.guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.guna2HtmlLabel7.Location = new System.Drawing.Point(100, 12);
            this.guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            this.guna2HtmlLabel7.Size = new System.Drawing.Size(99, 22);
            this.guna2HtmlLabel7.TabIndex = 26;
            this.guna2HtmlLabel7.Text = "Penghuni Aktif";
            // 
            // lblAngkaAktif
            // 
            this.lblAngkaAktif.BackColor = System.Drawing.Color.Transparent;
            this.lblAngkaAktif.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAngkaAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAngkaAktif.Location = new System.Drawing.Point(100, 30);
            this.lblAngkaAktif.Name = "lblAngkaAktif";
            this.lblAngkaAktif.Size = new System.Drawing.Size(41, 47);
            this.lblAngkaAktif.TabIndex = 27;
            this.lblAngkaAktif.Text = "22";
            // 
            // pnlPenghuniKeluar
            // 
            this.pnlPenghuniKeluar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.pnlPenghuniKeluar.BorderRadius = 12;
            this.pnlPenghuniKeluar.BorderThickness = 1;
            this.pnlPenghuniKeluar.Controls.Add(this.guna2CircleButton4);
            this.pnlPenghuniKeluar.Controls.Add(this.guna2HtmlLabel9);
            this.pnlPenghuniKeluar.Controls.Add(this.lblAngkaKeluar);
            this.pnlPenghuniKeluar.FillColor = System.Drawing.Color.White;
            this.pnlPenghuniKeluar.Location = new System.Drawing.Point(606, 100);
            this.pnlPenghuniKeluar.Name = "pnlPenghuniKeluar";
            this.pnlPenghuniKeluar.Size = new System.Drawing.Size(270, 90);
            this.pnlPenghuniKeluar.TabIndex = 29;
            // 
            // guna2CircleButton4
            // 
            this.guna2CircleButton4.BackColor = System.Drawing.Color.White;
            this.guna2CircleButton4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.guna2CircleButton4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton4.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton4.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.guna2CircleButton4.Image = ((System.Drawing.Image)(resources.GetObject("guna2CircleButton4.Image")));
            this.guna2CircleButton4.ImageSize = new System.Drawing.Size(26, 26);
            this.guna2CircleButton4.Location = new System.Drawing.Point(20, 21);
            this.guna2CircleButton4.Name = "guna2CircleButton4";
            this.guna2CircleButton4.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(211)))), ((int)(((byte)(252)))));
            this.guna2CircleButton4.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton4.Size = new System.Drawing.Size(48, 48);
            this.guna2CircleButton4.TabIndex = 28;
            this.guna2CircleButton4.TabStop = false;
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(100, 12);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(122, 22);
            this.guna2HtmlLabel9.TabIndex = 26;
            this.guna2HtmlLabel9.Text = "Keluar/Tidak Aktif";
            // 
            // lblAngkaKeluar
            // 
            this.lblAngkaKeluar.BackColor = System.Drawing.Color.Transparent;
            this.lblAngkaKeluar.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAngkaKeluar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAngkaKeluar.Location = new System.Drawing.Point(100, 30);
            this.lblAngkaKeluar.Name = "lblAngkaKeluar";
            this.lblAngkaKeluar.Size = new System.Drawing.Size(22, 47);
            this.lblAngkaKeluar.TabIndex = 27;
            this.lblAngkaKeluar.Text = "3";
            // 
            // btnTambah
            // 
            this.btnTambah.BorderRadius = 18;
            this.btnTambah.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTambah.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTambah.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTambah.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTambah.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(74)))), ((int)(((byte)(110)))));
            this.btnTambah.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambah.ForeColor = System.Drawing.Color.White;
            this.btnTambah.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnTambah.Image = ((System.Drawing.Image)(resources.GetObject("btnTambah.Image")));
            this.btnTambah.Location = new System.Drawing.Point(20, 252);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(136, 36);
            this.btnTambah.TabIndex = 39;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click_1);
            // 
            // btnHapus
            // 
            this.btnHapus.BorderRadius = 18;
            this.btnHapus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHapus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHapus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHapus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHapus.ForeColor = System.Drawing.Color.White;
            this.btnHapus.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHapus.Image = ((System.Drawing.Image)(resources.GetObject("btnHapus.Image")));
            this.btnHapus.Location = new System.Drawing.Point(288, 252);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(119, 36);
            this.btnHapus.TabIndex = 38;
            this.btnHapus.Text = "Hapus";
            // 
            // lblStatusTotal
            // 
            this.lblStatusTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatusTotal.Location = new System.Drawing.Point(18, 646);
            this.lblStatusTotal.Name = "lblStatusTotal";
            this.lblStatusTotal.Size = new System.Drawing.Size(129, 18);
            this.lblStatusTotal.TabIndex = 41;
            this.lblStatusTotal.Text = "Status total penghuni:";
            // 
            // lblJumlah
            // 
            this.lblJumlah.BackColor = System.Drawing.Color.Transparent;
            this.lblJumlah.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblJumlah.Location = new System.Drawing.Point(153, 646);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(21, 22);
            this.lblJumlah.TabIndex = 42;
            this.lblJumlah.Text = "12";
            // 
            // UserControlPenghuni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.lblJumlah);
            this.Controls.Add(this.lblStatusTotal);
            this.Controls.Add(this.dgvPenghuni);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.pnlPenghuniKeluar);
            this.Controls.Add(this.pnlPenghuniAktif);
            this.Controls.Add(this.pnlTotalPenghuni);
            this.Controls.Add(this.btnUbah);
            this.Controls.Add(this.cmbListStatus);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UserControlPenghuni";
            this.Size = new System.Drawing.Size(904, 690);
            this.Load += new System.EventHandler(this.UserControlPenghuni_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPenghuni)).EndInit();
            this.pnlTotalPenghuni.ResumeLayout(false);
            this.pnlTotalPenghuni.PerformLayout();
            this.pnlPenghuniAktif.ResumeLayout(false);
            this.pnlPenghuniAktif.PerformLayout();
            this.pnlPenghuniKeluar.ResumeLayout(false);
            this.pnlPenghuniKeluar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJudul;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubJudul;
        private Guna.UI2.WinForms.Guna2TextBox txtCari;
        private Guna.UI2.WinForms.Guna2ComboBox cmbListStatus;
        private Guna.UI2.WinForms.Guna2Button btnUbah;
        private Guna.UI2.WinForms.Guna2Elipse elipsedgv;
        private Guna.UI2.WinForms.Guna2Panel pnlTotalPenghuni;
        private Guna.UI2.WinForms.Guna2CircleButton picTotalPenghuni;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAngkaTotal;
        private Guna.UI2.WinForms.Guna2Panel pnlPenghuniAktif;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAngkaAktif;
        private Guna.UI2.WinForms.Guna2Panel pnlPenghuniKeluar;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAngkaKeluar;
        private Guna.UI2.WinForms.Guna2Button btnTambah;
        private Guna.UI2.WinForms.Guna2Button btnHapus;
        private Guna.UI2.WinForms.Guna2DataGridView dgvPenghuni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNIK;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoKamar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTglMasuk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStatusTotal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblJumlah;
    }
}