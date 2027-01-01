namespace KosMate_v2
{
    partial class FormTambahPembayaran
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTambahPembayaran));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlIconHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.iconJudul = new FontAwesome.Sharp.IconPictureBox();
            this.lblSubJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblJudul = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPenghuni = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNominal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblBulan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbPenghuni = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbBulan = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtNominal = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.btnSimpan = new Guna.UI2.WinForms.Guna2Button();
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
            this.guna2Panel1.Size = new System.Drawing.Size(499, 70);
            this.guna2Panel1.TabIndex = 1;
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
            this.iconJudul.IconChar = FontAwesome.Sharp.IconChar.MoneyBill;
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
            this.lblSubJudul.Size = new System.Drawing.Size(228, 22);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Catat pembayaran sewa penghuni";
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Transparent;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.White;
            this.lblJudul.Location = new System.Drawing.Point(80, 12);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(227, 33);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Tambah Pembayaran";
            // 
            // lblPenghuni
            // 
            this.lblPenghuni.BackColor = System.Drawing.Color.Transparent;
            this.lblPenghuni.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPenghuni.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPenghuni.Location = new System.Drawing.Point(24, 90);
            this.lblPenghuni.Name = "lblPenghuni";
            this.lblPenghuni.Size = new System.Drawing.Size(108, 22);
            this.lblPenghuni.TabIndex = 2;
            this.lblPenghuni.Text = "Nama Penghuni";
            // 
            // lblNominal
            // 
            this.lblNominal.BackColor = System.Drawing.Color.Transparent;
            this.lblNominal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNominal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNominal.Location = new System.Drawing.Point(24, 318);
            this.lblNominal.Name = "lblNominal";
            this.lblNominal.Size = new System.Drawing.Size(92, 22);
            this.lblNominal.TabIndex = 3;
            this.lblNominal.Text = "Nominal (Rp)";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatus.Location = new System.Drawing.Point(24, 242);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(129, 22);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status Pembayaran";
            // 
            // lblBulan
            // 
            this.lblBulan.BackColor = System.Drawing.Color.Transparent;
            this.lblBulan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBulan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBulan.Location = new System.Drawing.Point(24, 166);
            this.lblBulan.Name = "lblBulan";
            this.lblBulan.Size = new System.Drawing.Size(94, 22);
            this.lblBulan.TabIndex = 5;
            this.lblBulan.Text = "Bulan tagihan";
            // 
            // cmbPenghuni
            // 
            this.cmbPenghuni.BackColor = System.Drawing.Color.Transparent;
            this.cmbPenghuni.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cmbPenghuni.BorderRadius = 12;
            this.cmbPenghuni.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPenghuni.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPenghuni.FillColor = System.Drawing.Color.White;
            this.cmbPenghuni.FocusedColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbPenghuni.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbPenghuni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPenghuni.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbPenghuni.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbPenghuni.ItemHeight = 30;
            this.cmbPenghuni.Location = new System.Drawing.Point(24, 112);
            this.cmbPenghuni.Name = "cmbPenghuni";
            this.cmbPenghuni.Size = new System.Drawing.Size(392, 36);
            this.cmbPenghuni.TabIndex = 6;
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatus.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cmbStatus.BorderRadius = 12;
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FillColor = System.Drawing.Color.White;
            this.cmbStatus.FocusedColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbStatus.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbStatus.ItemHeight = 30;
            this.cmbStatus.Location = new System.Drawing.Point(24, 264);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(392, 36);
            this.cmbStatus.TabIndex = 7;
            // 
            // cmbBulan
            // 
            this.cmbBulan.BackColor = System.Drawing.Color.Transparent;
            this.cmbBulan.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.cmbBulan.BorderRadius = 12;
            this.cmbBulan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbBulan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBulan.FillColor = System.Drawing.Color.White;
            this.cmbBulan.FocusedColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbBulan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbBulan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBulan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbBulan.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.cmbBulan.ItemHeight = 30;
            this.cmbBulan.Location = new System.Drawing.Point(24, 188);
            this.cmbBulan.Name = "cmbBulan";
            this.cmbBulan.Size = new System.Drawing.Size(392, 36);
            this.cmbBulan.TabIndex = 8;
            // 
            // txtNominal
            // 
            this.txtNominal.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.txtNominal.BorderRadius = 12;
            this.txtNominal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNominal.DefaultText = "";
            this.txtNominal.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNominal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNominal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNominal.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNominal.FillColor = System.Drawing.Color.White;
            this.txtNominal.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNominal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNominal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtNominal.HoverState.BorderColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.txtNominal.Location = new System.Drawing.Point(24, 340);
            this.txtNominal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNominal.MaxLength = 12;
            this.txtNominal.Name = "txtNominal";
            this.txtNominal.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtNominal.PlaceholderText = "Contoh: 1500000";
            this.txtNominal.SelectedText = "";
            this.txtNominal.Size = new System.Drawing.Size(229, 48);
            this.txtNominal.TabIndex = 9;
            this.txtNominal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNominal_KeyPress);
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
            this.btnBatal.FillColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.White;
            this.btnBatal.HoverState.FillColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnBatal.Image = ((System.Drawing.Image)(resources.GetObject("btnBatal.Image")));
            this.btnBatal.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBatal.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnBatal.ImageSize = new System.Drawing.Size(16, 16);
            this.btnBatal.Location = new System.Drawing.Point(296, 414);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(120, 40);
            this.btnBatal.TabIndex = 14;
            this.btnBatal.Text = "Batal";
            this.btnBatal.TextOffset = new System.Drawing.Point(6, 0);
            this.btnBatal.UseTransparentBackground = true;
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
            this.btnSimpan.FillColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.btnSimpan.Image = ((System.Drawing.Image)(resources.GetObject("btnSimpan.Image")));
            this.btnSimpan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSimpan.ImageOffset = new System.Drawing.Point(14, 0);
            this.btnSimpan.ImageSize = new System.Drawing.Size(16, 16);
            this.btnSimpan.Location = new System.Drawing.Point(166, 414);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(120, 40);
            this.btnSimpan.TabIndex = 13;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.TextOffset = new System.Drawing.Point(6, 0);
            this.btnSimpan.UseTransparentBackground = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click_2);
            // 
            // FormTambahPembayaran
            // 
            this.AcceptButton = this.btnSimpan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnBatal;
            this.ClientSize = new System.Drawing.Size(499, 475);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.txtNominal);
            this.Controls.Add(this.cmbBulan);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbPenghuni);
            this.Controls.Add(this.lblBulan);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblNominal);
            this.Controls.Add(this.lblPenghuni);
            this.Controls.Add(this.guna2Panel1);
            this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTambahPembayaran";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form Tambah Pembayaran";
            this.Load += new System.EventHandler(this.FormTambahPembayaran_Load);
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
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPenghuni;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNominal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStatus;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBulan;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPenghuni;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbBulan;
        private Guna.UI2.WinForms.Guna2TextBox txtNominal;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private Guna.UI2.WinForms.Guna2Button btnSimpan;
    }
}