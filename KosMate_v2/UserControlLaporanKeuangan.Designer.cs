namespace KosMate_v2
{
    partial class UserControlLaporanKeuangan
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlLaporanKeuangan));
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblIkon = new System.Windows.Forms.Label();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblSubjudul = new System.Windows.Forms.Label();
            this.pnlPemasukan = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIsiPemasukan = new Guna.UI2.WinForms.Guna2Panel();
            this.lblJudulPemasukan = new System.Windows.Forms.Label();
            this.lblPemasukan = new System.Windows.Forms.Label();
            this.pnlTagihan = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIsiTagihan = new Guna.UI2.WinForms.Guna2Panel();
            this.lblJudulTagihan = new System.Windows.Forms.Label();
            this.lblTagihan = new System.Windows.Forms.Label();
            this.pnlTunggakan = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIsiTunggakan = new Guna.UI2.WinForms.Guna2Panel();
            this.lblJudulTunggakan = new System.Windows.Forms.Label();
            this.lblTunggakan = new System.Windows.Forms.Label();
            this.lblDari = new System.Windows.Forms.Label();
            this.lblSampai = new System.Windows.Forms.Label();
            this.dtpDari = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpSampai = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnTampilkan = new Guna.UI2.WinForms.Guna2Button();
            this.btnCetak = new Guna.UI2.WinForms.Guna2Button();
            this.dgvLaporan = new System.Windows.Forms.DataGridView();
            this.colBulan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTagihan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDibayar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSisa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblJumlah = new System.Windows.Forms.Label();
            this.docLaporan = new System.Drawing.Printing.PrintDocument();
            this.dlgPreview = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlHeader.SuspendLayout();
            this.pnlPemasukan.SuspendLayout();
            this.pnlIsiPemasukan.SuspendLayout();
            this.pnlTagihan.SuspendLayout();
            this.pnlIsiTagihan.SuspendLayout();
            this.pnlTunggakan.SuspendLayout();
            this.pnlIsiTunggakan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblIkon);
            this.pnlHeader.Controls.Add(this.lblJudul);
            this.pnlHeader.Controls.Add(this.lblSubjudul);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(905, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblIkon
            // 
            this.lblIkon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.lblIkon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 22F);
            this.lblIkon.ForeColor = System.Drawing.Color.White;
            this.lblIkon.Location = new System.Drawing.Point(18, 14);
            this.lblIkon.Name = "lblIkon";
            this.lblIkon.Size = new System.Drawing.Size(44, 38);
            this.lblIkon.TabIndex = 0;
            this.lblIkon.Text = "";
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(66, 14);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(420, 36);
            this.lblJudul.TabIndex = 1;
            this.lblJudul.Text = "Laporan Keuangan Kos";
            // 
            // lblSubjudul
            // 
            this.lblSubjudul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.lblSubjudul.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.lblSubjudul.Location = new System.Drawing.Point(18, 52);
            this.lblSubjudul.Name = "lblSubjudul";
            this.lblSubjudul.Size = new System.Drawing.Size(460, 22);
            this.lblSubjudul.TabIndex = 2;
            this.lblSubjudul.Text = "Rekap tagihan dan pemasukan per periode";
            // 
            // pnlPemasukan
            // 
            this.pnlPemasukan.BorderRadius = 12;
            this.pnlPemasukan.Controls.Add(this.pnlIsiPemasukan);
            this.pnlPemasukan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.pnlPemasukan.Location = new System.Drawing.Point(20, 100);
            this.pnlPemasukan.Name = "pnlPemasukan";
            this.pnlPemasukan.Size = new System.Drawing.Size(270, 90);
            this.pnlPemasukan.TabIndex = 1;
            // 
            // pnlIsiPemasukan
            // 
            this.pnlIsiPemasukan.BackColor = System.Drawing.Color.Transparent;
            this.pnlIsiPemasukan.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.pnlIsiPemasukan.BorderRadius = 10;
            this.pnlIsiPemasukan.BorderThickness = 1;
            this.pnlIsiPemasukan.Controls.Add(this.lblJudulPemasukan);
            this.pnlIsiPemasukan.Controls.Add(this.lblPemasukan);
            this.pnlIsiPemasukan.FillColor = System.Drawing.Color.Black;
            this.pnlIsiPemasukan.Location = new System.Drawing.Point(6, 1);
            this.pnlIsiPemasukan.Name = "pnlIsiPemasukan";
            this.pnlIsiPemasukan.Size = new System.Drawing.Size(263, 88);
            this.pnlIsiPemasukan.TabIndex = 0;
            // 
            // lblJudulPemasukan
            // 
            this.lblJudulPemasukan.BackColor = System.Drawing.Color.Black;
            this.lblJudulPemasukan.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblJudulPemasukan.ForeColor = System.Drawing.Color.White;
            this.lblJudulPemasukan.Location = new System.Drawing.Point(13, 16);
            this.lblJudulPemasukan.Name = "lblJudulPemasukan";
            this.lblJudulPemasukan.Size = new System.Drawing.Size(178, 22);
            this.lblJudulPemasukan.TabIndex = 1;
            this.lblJudulPemasukan.Text = "Total Pemasukan";
            // 
            // lblPemasukan
            // 
            this.lblPemasukan.BackColor = System.Drawing.Color.Black;
            this.lblPemasukan.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblPemasukan.ForeColor = System.Drawing.Color.White;
            this.lblPemasukan.Location = new System.Drawing.Point(11, 42);
            this.lblPemasukan.Name = "lblPemasukan";
            this.lblPemasukan.Size = new System.Drawing.Size(184, 34);
            this.lblPemasukan.TabIndex = 2;
            this.lblPemasukan.Text = "Rp 0";
            this.lblPemasukan.Click += new System.EventHandler(this.lblPemasukan_Click);
            // 
            // pnlTagihan
            // 
            this.pnlTagihan.BorderRadius = 12;
            this.pnlTagihan.Controls.Add(this.pnlIsiTagihan);
            this.pnlTagihan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pnlTagihan.Location = new System.Drawing.Point(313, 100);
            this.pnlTagihan.Name = "pnlTagihan";
            this.pnlTagihan.Size = new System.Drawing.Size(270, 90);
            this.pnlTagihan.TabIndex = 2;
            // 
            // pnlIsiTagihan
            // 
            this.pnlIsiTagihan.BackColor = System.Drawing.Color.Transparent;
            this.pnlIsiTagihan.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.pnlIsiTagihan.BorderRadius = 10;
            this.pnlIsiTagihan.BorderThickness = 1;
            this.pnlIsiTagihan.Controls.Add(this.lblJudulTagihan);
            this.pnlIsiTagihan.Controls.Add(this.lblTagihan);
            this.pnlIsiTagihan.FillColor = System.Drawing.Color.Black;
            this.pnlIsiTagihan.Location = new System.Drawing.Point(6, 1);
            this.pnlIsiTagihan.Name = "pnlIsiTagihan";
            this.pnlIsiTagihan.Size = new System.Drawing.Size(263, 88);
            this.pnlIsiTagihan.TabIndex = 0;
            // 
            // lblJudulTagihan
            // 
            this.lblJudulTagihan.BackColor = System.Drawing.Color.Black;
            this.lblJudulTagihan.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblJudulTagihan.ForeColor = System.Drawing.Color.White;
            this.lblJudulTagihan.Location = new System.Drawing.Point(21, 16);
            this.lblJudulTagihan.Name = "lblJudulTagihan";
            this.lblJudulTagihan.Size = new System.Drawing.Size(178, 22);
            this.lblJudulTagihan.TabIndex = 1;
            this.lblJudulTagihan.Text = "Total Tagihan";
            // 
            // lblTagihan
            // 
            this.lblTagihan.BackColor = System.Drawing.Color.Black;
            this.lblTagihan.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTagihan.ForeColor = System.Drawing.Color.White;
            this.lblTagihan.Location = new System.Drawing.Point(19, 42);
            this.lblTagihan.Name = "lblTagihan";
            this.lblTagihan.Size = new System.Drawing.Size(184, 34);
            this.lblTagihan.TabIndex = 2;
            this.lblTagihan.Text = "Rp 0";
            // 
            // pnlTunggakan
            // 
            this.pnlTunggakan.BorderRadius = 12;
            this.pnlTunggakan.Controls.Add(this.pnlIsiTunggakan);
            this.pnlTunggakan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.pnlTunggakan.Location = new System.Drawing.Point(606, 100);
            this.pnlTunggakan.Name = "pnlTunggakan";
            this.pnlTunggakan.Size = new System.Drawing.Size(270, 90);
            this.pnlTunggakan.TabIndex = 3;
            // 
            // pnlIsiTunggakan
            // 
            this.pnlIsiTunggakan.BackColor = System.Drawing.Color.Transparent;
            this.pnlIsiTunggakan.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.pnlIsiTunggakan.BorderRadius = 10;
            this.pnlIsiTunggakan.BorderThickness = 1;
            this.pnlIsiTunggakan.Controls.Add(this.lblJudulTunggakan);
            this.pnlIsiTunggakan.Controls.Add(this.lblTunggakan);
            this.pnlIsiTunggakan.FillColor = System.Drawing.Color.Black;
            this.pnlIsiTunggakan.Location = new System.Drawing.Point(6, 1);
            this.pnlIsiTunggakan.Name = "pnlIsiTunggakan";
            this.pnlIsiTunggakan.Size = new System.Drawing.Size(263, 88);
            this.pnlIsiTunggakan.TabIndex = 0;
            // 
            // lblJudulTunggakan
            // 
            this.lblJudulTunggakan.BackColor = System.Drawing.Color.Black;
            this.lblJudulTunggakan.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblJudulTunggakan.ForeColor = System.Drawing.Color.White;
            this.lblJudulTunggakan.Location = new System.Drawing.Point(13, 16);
            this.lblJudulTunggakan.Name = "lblJudulTunggakan";
            this.lblJudulTunggakan.Size = new System.Drawing.Size(178, 22);
            this.lblJudulTunggakan.TabIndex = 1;
            this.lblJudulTunggakan.Text = "Sisa Tunggakan";
            // 
            // lblTunggakan
            // 
            this.lblTunggakan.BackColor = System.Drawing.Color.Black;
            this.lblTunggakan.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTunggakan.ForeColor = System.Drawing.Color.White;
            this.lblTunggakan.Location = new System.Drawing.Point(11, 42);
            this.lblTunggakan.Name = "lblTunggakan";
            this.lblTunggakan.Size = new System.Drawing.Size(184, 34);
            this.lblTunggakan.TabIndex = 2;
            this.lblTunggakan.Text = "Rp 0";
            // 
            // lblDari
            // 
            this.lblDari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDari.ForeColor = System.Drawing.Color.White;
            this.lblDari.Location = new System.Drawing.Point(20, 204);
            this.lblDari.Name = "lblDari";
            this.lblDari.Size = new System.Drawing.Size(170, 20);
            this.lblDari.TabIndex = 4;
            this.lblDari.Text = "Dari bulan";
            // 
            // lblSampai
            // 
            this.lblSampai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSampai.ForeColor = System.Drawing.Color.White;
            this.lblSampai.Location = new System.Drawing.Point(210, 204);
            this.lblSampai.Name = "lblSampai";
            this.lblSampai.Size = new System.Drawing.Size(170, 20);
            this.lblSampai.TabIndex = 5;
            this.lblSampai.Text = "Sampai bulan";
            // 
            // dtpDari
            // 
            this.dtpDari.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.dtpDari.BorderRadius = 10;
            this.dtpDari.BorderThickness = 1;
            this.dtpDari.Checked = true;
            this.dtpDari.CustomFormat = "MMMM yyyy";
            this.dtpDari.FillColor = System.Drawing.Color.Black;
            this.dtpDari.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpDari.ForeColor = System.Drawing.Color.White;
            this.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDari.Location = new System.Drawing.Point(20, 226);
            this.dtpDari.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDari.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDari.Name = "dtpDari";
            this.dtpDari.Size = new System.Drawing.Size(170, 36);
            this.dtpDari.TabIndex = 0;
            this.dtpDari.Value = new System.DateTime(2026, 12, 29, 18, 40, 1, 621);
            // 
            // dtpSampai
            // 
            this.dtpSampai.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.dtpSampai.BorderRadius = 10;
            this.dtpSampai.BorderThickness = 1;
            this.dtpSampai.Checked = true;
            this.dtpSampai.CustomFormat = "MMMM yyyy";
            this.dtpSampai.FillColor = System.Drawing.Color.Black;
            this.dtpSampai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpSampai.ForeColor = System.Drawing.Color.White;
            this.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSampai.Location = new System.Drawing.Point(210, 226);
            this.dtpSampai.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpSampai.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpSampai.Name = "dtpSampai";
            this.dtpSampai.Size = new System.Drawing.Size(170, 36);
            this.dtpSampai.TabIndex = 1;
            this.dtpSampai.Value = new System.DateTime(2026, 12, 29, 18, 40, 1, 647);
            // 
            // btnTampilkan
            // 
            this.btnTampilkan.BorderRadius = 18;
            this.btnTampilkan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnTampilkan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTampilkan.ForeColor = System.Drawing.Color.White;
            this.btnTampilkan.Location = new System.Drawing.Point(400, 226);
            this.btnTampilkan.Name = "btnTampilkan";
            this.btnTampilkan.Size = new System.Drawing.Size(130, 36);
            this.btnTampilkan.TabIndex = 2;
            this.btnTampilkan.Text = "Tampilkan";
            this.btnTampilkan.Click += new System.EventHandler(this.btnTampilkan_Click);
            // 
            // btnCetak
            // 
            this.btnCetak.BorderRadius = 18;
            this.btnCetak.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnCetak.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCetak.ForeColor = System.Drawing.Color.White;
            this.btnCetak.Location = new System.Drawing.Point(540, 226);
            this.btnCetak.Name = "btnCetak";
            this.btnCetak.Size = new System.Drawing.Size(160, 36);
            this.btnCetak.TabIndex = 3;
            this.btnCetak.Text = "Cetak Laporan";
            this.btnCetak.Click += new System.EventHandler(this.btnCetak_Click);
            // 
            // dgvLaporan
            // 
            this.dgvLaporan.AllowUserToAddRows = false;
            this.dgvLaporan.AllowUserToDeleteRows = false;
            this.dgvLaporan.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.dgvLaporan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvLaporan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLaporan.BackgroundColor = System.Drawing.Color.Black;
            this.dgvLaporan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLaporan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvLaporan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLaporan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvLaporan.ColumnHeadersHeight = 40;
            this.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLaporan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBulan,
            this.colTagihan,
            this.colDibayar,
            this.colSisa});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLaporan.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvLaporan.EnableHeadersVisualStyles = false;
            this.dgvLaporan.Location = new System.Drawing.Point(20, 282);
            this.dgvLaporan.Name = "dgvLaporan";
            this.dgvLaporan.ReadOnly = true;
            this.dgvLaporan.RowHeadersVisible = false;
            this.dgvLaporan.RowHeadersWidth = 51;
            this.dgvLaporan.RowTemplate.Height = 36;
            this.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLaporan.Size = new System.Drawing.Size(856, 360);
            this.dgvLaporan.TabIndex = 4;
            // 
            // colBulan
            // 
            this.colBulan.HeaderText = "Bulan";
            this.colBulan.MinimumWidth = 6;
            this.colBulan.Name = "colBulan";
            this.colBulan.ReadOnly = true;
            // 
            // colTagihan
            // 
            this.colTagihan.HeaderText = "Tagihan";
            this.colTagihan.MinimumWidth = 6;
            this.colTagihan.Name = "colTagihan";
            this.colTagihan.ReadOnly = true;
            // 
            // colDibayar
            // 
            this.colDibayar.HeaderText = "Dibayar";
            this.colDibayar.MinimumWidth = 6;
            this.colDibayar.Name = "colDibayar";
            this.colDibayar.ReadOnly = true;
            // 
            // colSisa
            // 
            this.colSisa.HeaderText = "Sisa";
            this.colSisa.MinimumWidth = 6;
            this.colSisa.Name = "colSisa";
            this.colSisa.ReadOnly = true;
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(22, 656);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(100, 22);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Total bulan ditampilkan:";
            // 
            // lblJumlah
            // 
            this.lblJumlah.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblJumlah.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblJumlah.ForeColor = System.Drawing.Color.White;
            this.lblJumlah.Location = new System.Drawing.Point(128, 656);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(60, 22);
            this.lblJumlah.TabIndex = 7;
            this.lblJumlah.Text = "0";
            // 
            // docLaporan
            // 
            this.docLaporan.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.docLaporan_PrintPage);
            // 
            // dlgPreview
            // 
            this.dlgPreview.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.dlgPreview.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.dlgPreview.ClientSize = new System.Drawing.Size(400, 300);
            this.dlgPreview.Document = this.docLaporan;
            this.dlgPreview.Enabled = true;
            this.dlgPreview.Icon = ((System.Drawing.Icon)(resources.GetObject("dlgPreview.Icon")));
            this.dlgPreview.Name = "dlgPreview";
            this.dlgPreview.Visible = false;
            // 
            // UserControlLaporanKeuangan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlPemasukan);
            this.Controls.Add(this.pnlTagihan);
            this.Controls.Add(this.pnlTunggakan);
            this.Controls.Add(this.lblDari);
            this.Controls.Add(this.lblSampai);
            this.Controls.Add(this.dtpDari);
            this.Controls.Add(this.dtpSampai);
            this.Controls.Add(this.btnTampilkan);
            this.Controls.Add(this.btnCetak);
            this.Controls.Add(this.dgvLaporan);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblJumlah);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UserControlLaporanKeuangan";
            this.Size = new System.Drawing.Size(905, 693);
            this.Load += new System.EventHandler(this.UserControlLaporan_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlPemasukan.ResumeLayout(false);
            this.pnlIsiPemasukan.ResumeLayout(false);
            this.pnlTagihan.ResumeLayout(false);
            this.pnlIsiTagihan.ResumeLayout(false);
            this.pnlTunggakan.ResumeLayout(false);
            this.pnlIsiTunggakan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblIkon;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSubjudul;
        private Guna.UI2.WinForms.Guna2Panel pnlPemasukan;
        private Guna.UI2.WinForms.Guna2Panel pnlIsiPemasukan;
        private System.Windows.Forms.Label lblJudulPemasukan;
        private System.Windows.Forms.Label lblPemasukan;
        private Guna.UI2.WinForms.Guna2Panel pnlTagihan;
        private Guna.UI2.WinForms.Guna2Panel pnlIsiTagihan;
        private System.Windows.Forms.Label lblJudulTagihan;
        private System.Windows.Forms.Label lblTagihan;
        private Guna.UI2.WinForms.Guna2Panel pnlTunggakan;
        private Guna.UI2.WinForms.Guna2Panel pnlIsiTunggakan;
        private System.Windows.Forms.Label lblJudulTunggakan;
        private System.Windows.Forms.Label lblTunggakan;
        private System.Windows.Forms.Label lblDari;
        private System.Windows.Forms.Label lblSampai;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDari;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpSampai;
        private Guna.UI2.WinForms.Guna2Button btnTampilkan;
        private Guna.UI2.WinForms.Guna2Button btnCetak;
        private System.Windows.Forms.DataGridView dgvLaporan;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblJumlah;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBulan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTagihan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDibayar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisa;
        private System.Drawing.Printing.PrintDocument docLaporan;
        private System.Windows.Forms.PrintPreviewDialog dlgPreview;
    }
}
