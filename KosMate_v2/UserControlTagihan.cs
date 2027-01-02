using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace KosMate_v2
{
    public partial class UserControlTagihan : UserControl
    {
        private static readonly CultureInfo Indonesia = new CultureInfo("id-ID");
        private bool _sudahLoad;
        private Control _btnUbah;
        private Bitmap _ikonPensil;

        public UserControlTagihan()
        {
            InitializeComponent();
            PastikanTabelBisaDipilih();
            SiapkanTombolUbah();

            if (txtCari != null)
            {
                txtCari.TextChanged -= txtCariTagihan_TextChanged;
                txtCari.TextChanged += txtCariTagihan_TextChanged;
            }
            if (cmbListStatus != null)
            {
                cmbListStatus.SelectedIndexChanged -= cmbFilterStatus_SelectedIndexChanged;
                cmbListStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
            }
            if (btnHapus != null)
            {
                btnHapus.Click -= btnHapusTagihan_Click;
                btnHapus.Click += btnHapusTagihan_Click;
            }

            this.Disposed += (s, e) => _ikonPensil?.Dispose();
            this.VisibleChanged += (s, e) =>
            {
                if (_sudahLoad && Visible && !Koneksi.ModeDesain) LoadDataTagihan();
            };
        }

        private void PastikanAktif(Control ctrl)
        {
            for (Control c = ctrl; c != null && c != this; c = c.Parent)
                c.Enabled = true;
        }

        private void PastikanTabelBisaDipilih()
        {
            if (dgvTagihan == null) return;
            PastikanAktif(dgvTagihan);
            dgvTagihan.ReadOnly = true;
            dgvTagihan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTagihan.MultiSelect = false;
            dgvTagihan.TabStop = true;
            dgvTagihan.CellFormatting -= dgvTagihan_CellFormatting;
            dgvTagihan.CellFormatting += dgvTagihan_CellFormatting;
            dgvTagihan.BringToFront();
        }

        private void SiapkanTombolUbah()
        {
            string[] nama = { "btnTandaiLunas", "btnLunas", "btnUbah", "btnUbahTagihan", "btnEdit", "btnEditTagihan" };
            string[] teks = { "Tandai Lunas", "Ubah" };

            _btnUbah = nama.SelectMany(n => Controls.Find(n, true)).FirstOrDefault()
                    ?? teks.Select(t => CariTombolDariTeks(this, t)).FirstOrDefault(c => c != null);
            if (_btnUbah == null) return;

            PastikanAktif(_btnUbah);
            if (_ikonPensil == null)
                _ikonPensil = FormUbahTagihan.BuatIkon(18, (g, p) => FormUbahTagihan.GambarPensil(g, p, 0, 0));

            if (_btnUbah is Guna2Button gb)
            {
                gb.Text = "Ubah";
                gb.Image = _ikonPensil;
            }
            else _btnUbah.Text = "Ubah";

            _btnUbah.Click -= btnUbahTagihan_Click;
            _btnUbah.Click += btnUbahTagihan_Click;
        }

        private Control CariTombolDariTeks(Control parent, string teks)
        {
            foreach (Control c in parent.Controls)
            {
                if ((c is ButtonBase || c is Guna2Button) &&
                    string.Equals(c.Text?.Trim(), teks, StringComparison.OrdinalIgnoreCase))
                    return c;
                if (c.HasChildren)
                {
                    Control nested = CariTombolDariTeks(c, teks);
                    if (nested != null) return nested;
                }
            }
            return null;
        }

        private void UserControlTagihan_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain) return;
            PastikanTabelBisaDipilih();
            if (_btnUbah == null) SiapkanTombolUbah();

            if (cmbListStatus != null && cmbListStatus.Items.Count == 0)
            {
                cmbListStatus.Items.AddRange(new object[] { "Semua tagihan", "Belum Lunas", "Sebagian", "Lunas" });
                cmbListStatus.SelectedIndex = 0;
            }

            LoadDataTagihan();
            _sudahLoad = true;
        }

        private void SinkronkanStatusOtomatis()
        {
            const string sum = "IFNULL((SELECT SUM(b.nominal_bayar) FROM tb_pembayaran b WHERE b.id_tagihan = tb_tagihan.id_tagihan), 0)";
            string expr = $"CASE WHEN IFNULL(jumlah_tagihan,0) > 0 AND {sum} >= jumlah_tagihan THEN 'Lunas' WHEN {sum} > 0 THEN 'Sebagian' ELSE 'Belum Lunas' END";
            Koneksi.Jalankan($"UPDATE tb_tagihan SET status_tagihan = {expr} WHERE IFNULL(status_tagihan, '') <> {expr};");
        }

        public void LoadDataTagihan()
        {
            if (Koneksi.ModeDesain) return;

            string keyword = txtCari?.Text.Trim() ?? string.Empty;
            string status = cmbListStatus?.SelectedItem?.ToString() ?? "Semua";
            string query = @"
                SELECT t.id_tagihan,
                       IFNULL(p.nama_penghuni, '-') AS [Nama Penghuni],
                       IFNULL(k.no_kamar, '-') AS [Kamar],
                       t.bulan_tagihan AS [Bulan],
                       t.jumlah_tagihan AS [Nominal],
                       t.status_tagihan AS [Status]
                FROM tb_tagihan t
                LEFT JOIN tb_penghuni p ON t.id_penghuni = p.id_penghuni
                LEFT JOIN tb_kamar k ON p.id_kamar = k.id_kamar
                WHERE (@Status = 'Semua' OR @Status = 'Semua tagihan' OR t.status_tagihan = @Status)
                  AND (@Keyword = '' OR IFNULL(p.nama_penghuni, '') LIKE @LikeKeyword
                       OR IFNULL(k.no_kamar, '') LIKE @LikeKeyword OR t.bulan_tagihan LIKE @LikeKeyword)
                ORDER BY t.id_tagihan DESC;";

            try
            {
                SinkronkanStatusOtomatis();
                DataTable dt = Koneksi.Tabel(query,
                    Koneksi.P("@Status", status),
                    Koneksi.P("@Keyword", keyword),
                    Koneksi.P("@LikeKeyword", "%" + keyword + "%"));

                if (dgvTagihan != null)
                {
                    dgvTagihan.Columns.Clear();
                    dgvTagihan.AutoGenerateColumns = true;
                    dgvTagihan.DataSource = dt;
                    if (dgvTagihan.Columns["id_tagihan"] != null) dgvTagihan.Columns["id_tagihan"].Visible = false;
                    if (dgvTagihan.Columns["Nominal"] != null) dgvTagihan.Columns["Nominal"].DefaultCellStyle.Format = "N0";
                }

                MuatRingkasanTagihan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data tagihan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatRingkasanTagihan()
        {
            int total = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan;"));
            int lunas = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan = 'Lunas';"));
            int belumLunas = Convert.ToInt32(Koneksi.Skalar("SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan <> 'Lunas';"));
            decimal totalRupiahBelumLunas = Convert.ToDecimal(Koneksi.Skalar(@"
                SELECT IFNULL(SUM(t.jumlah_tagihan - IFNULL((SELECT SUM(b.nominal_bayar) FROM tb_pembayaran b WHERE b.id_tagihan = t.id_tagihan), 0)), 0)
                FROM tb_tagihan t WHERE t.status_tagihan <> 'Lunas';"));

            if (lblTotalTagihanKos != null) lblTotalTagihanKos.Text = total.ToString();
            if (lblSudahLunasKos != null) lblSudahLunasKos.Text = lunas.ToString();
            if (lblBelumLunasKos != null) lblBelumLunasKos.Text = belumLunas.ToString();
            if (lblNominalTotal != null) lblNominalTotal.Text = Koneksi.Rupiah(totalRupiahBelumLunas);
        }

        private int? AmbilIdTerpilih()
        {
            if (dgvTagihan?.CurrentRow == null)
            {
                MessageBox.Show("Pilih data tagihan terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            if (!dgvTagihan.Columns.Contains("id_tagihan")) return null;
            object val = dgvTagihan.CurrentRow.Cells["id_tagihan"]?.Value;
            return val == null || val == DBNull.Value ? (int?)null : Convert.ToInt32(val);
        }

        private void txtCariTagihan_TextChanged(object sender, EventArgs e) => LoadDataTagihan();
        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e) => LoadDataTagihan();

        private void btnBuatTagihan_Click(object sender, EventArgs e)
        {
            using (var frm = new FormBuatTagihan())
                if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadDataTagihan();
        }

        private void btnUbahTagihan_Click(object sender, EventArgs e)
        {
            int? id = AmbilIdTerpilih();
            if (!id.HasValue) return;
            using (var frm = new FormUbahTagihan(id.Value))
                if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadDataTagihan();
        }

        private void btnHapusTagihan_Click(object sender, EventArgs e)
        {
            int? id = AmbilIdTerpilih();
            if (!id.HasValue) return;

            string nama = dgvTagihan.CurrentRow.Cells["Nama Penghuni"]?.Value?.ToString();
            string bulan = dgvTagihan.CurrentRow.Cells["Bulan"]?.Value?.ToString();
            if (MessageBox.Show($"Hapus tagihan {nama} untuk periode {bulan}?", "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Koneksi.Jalankan("DELETE FROM tb_tagihan WHERE id_tagihan = @Id;", Koneksi.P("@Id", id.Value));
                LoadDataTagihan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus tagihan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatBulan(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            string s = val.ToString().Trim();
            string[] fmt = { "yyyy-MM", "yyyy-M", "MMMM yyyy", "MMM yyyy", "yyyy-MM-dd", "dd/MM/yyyy" };
            if (DateTime.TryParseExact(s, fmt, Indonesia, DateTimeStyles.AllowWhiteSpaces, out DateTime d) ||
                DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out d))
                return Indonesia.TextInfo.ToTitleCase(d.ToString("MMMM yyyy", Indonesia));
            return s;
        }

        private void dgvTagihan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dgvTagihan.Columns[e.ColumnIndex].Name;

            if (col == "Bulan" || col == "colBulan")
            {
                e.Value = FormatBulan(e.Value);
                e.FormattingApplied = true;
                return;
            }

            if (e.Value == null || e.Value == DBNull.Value) return;

            if ((col == "Nominal" || col == "colNominal") && decimal.TryParse(e.Value.ToString(), out decimal nominal))
            {
                e.Value = "Rp " + nominal.ToString("N0", Indonesia);
                e.FormattingApplied = true;
            }
        }

        // Stub aman jika masih ada wiring lama di Designer
        private void label1_Click(object sender, EventArgs e) { }
        private void btnCari_Click(object sender, EventArgs e) => LoadDataTagihan();
        private void dgvTagihan_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnTambah_Click(object sender, EventArgs e) => btnBuatTagihan_Click(sender, e);
        private void btnUbah_Click(object sender, EventArgs e) => btnUbahTagihan_Click(sender, e);
    }

    internal class FormUbahTagihan : Form
    {
        private readonly int _idTagihan;
        private int? _idPenghuni;
        private string _bulanAwal = string.Empty;

        private Guna2Panel pnlNama, pnlJumlah;
        private TextBox txtNama, txtJumlah;
        private Guna2ComboBox cmbBulan;
        private Guna2Button btnSimpan, btnBatal;
        private Bitmap _ikonSimpan, _ikonBatal;

        public FormUbahTagihan(int idTagihan)
        {
            _idTagihan = idTagihan;
            BangunUI();
            IsiDaftarBulan();
            Load += (s, e) => { if (!MuatDataTagihan()) { DialogResult = DialogResult.Cancel; Close(); } };
        }

        private void BangunUI()
        {
            const int padX = 24, formW = 460, fieldW = formW - padX * 2;
            Color utama = Color.FromArgb(12, 74, 110), aksen = Color.FromArgb(14, 165, 233);
            Color badge = Color.FromArgb(186, 230, 253), teks = Color.FromArgb(15, 23, 42);
            Color border = Color.FromArgb(203, 213, 225), terkunci = Color.FromArgb(226, 232, 240);

            Text = "Form Ubah Tagihan";
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(241, 245, 249);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            Label BuatLabel(string t) => new Label { AutoSize = true, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), ForeColor = teks, Text = t };
            Guna2Panel BuatInput(Color bg, bool kunci, out TextBox tb)
            {
                var pnl = new Guna2Panel { BackColor = Color.Transparent, UseTransparentBackground = true, BorderRadius = 12, BorderThickness = 1, BorderColor = border, FillColor = bg, Size = new Size(fieldW, 40), Cursor = kunci ? Cursors.Default : Cursors.IBeam };
                var box = new TextBox { BorderStyle = BorderStyle.None, BackColor = bg, ForeColor = kunci ? Color.FromArgb(71, 85, 105) : teks, Font = new Font("Segoe UI", 9.5F), ReadOnly = kunci, TabStop = !kunci, Cursor = kunci ? Cursors.Default : Cursors.IBeam };
                if (!kunci)
                {
                    box.MaxLength = 12;
                    box.TabIndex = 1;
                    box.Enter += (s, e) => pnl.BorderColor = aksen;
                    box.Leave += (s, e) => pnl.BorderColor = border;
                    box.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
                    pnl.Click += (s, e) => box.Focus();
                }
                pnl.Controls.Add(box);
                tb = box;
                return pnl;
            }

            var pnlHeader = new Guna2Panel { Dock = DockStyle.Top, Height = 74, FillColor = utama };
            var pnlIcon = new Guna2Panel { BackColor = Color.Transparent, UseTransparentBackground = true, BorderRadius = 22, FillColor = badge, Size = new Size(44, 44) };
            pnlIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(utama, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    GambarPensil(e.Graphics, p, 13, 13);
            };
            var lblJudul = new Label { AutoSize = true, BackColor = Color.Transparent, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(80, 14), Text = "Ubah Tagihan" };
            var lblSub = new Label { AutoSize = true, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9F), ForeColor = badge, Text = "Perbarui bulan atau jumlah tagihan penghuni" };
            pnlHeader.Controls.AddRange(new Control[] { pnlIcon, lblJudul, lblSub });

            var lblNama = BuatLabel("Nama Penghuni");
            pnlNama = BuatInput(terkunci, true, out txtNama);

            var lblBulan = BuatLabel("Bulan tagihan");
            cmbBulan = new Guna2ComboBox { Width = fieldW, ItemHeight = 34, BorderRadius = 12, BorderColor = border, FillColor = Color.White, ForeColor = teks, Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 8, TabIndex = 0 };
            cmbBulan.FocusedState.BorderColor = cmbBulan.HoverState.BorderColor = aksen;
            cmbBulan.ItemsAppearance.BackColor = Color.White;
            cmbBulan.ItemsAppearance.ForeColor = teks;
            cmbBulan.ItemsAppearance.SelectedBackColor = Color.FromArgb(219, 234, 254);
            cmbBulan.ItemsAppearance.SelectedForeColor = utama;

            var lblJumlah = BuatLabel("Jumlah tagihan (Rp)");
            pnlJumlah = BuatInput(Color.White, false, out txtJumlah);

            _ikonSimpan = BuatIkon(16, (g, p) => g.DrawLines(p, new[] { new PointF(2.5f, 8.5f), new PointF(6f, 12f), new PointF(13.5f, 4f) }));
            _ikonBatal = BuatIkon(16, (g, p) => { g.DrawLine(p, 3.5f, 3.5f, 12.5f, 12.5f); g.DrawLine(p, 12.5f, 3.5f, 3.5f, 12.5f); });

            btnSimpan = new Guna2Button { Animated = true, BackColor = Color.Transparent, UseTransparentBackground = true, BorderRadius = 20, FillColor = utama, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.White, Image = _ikonSimpan, ImageAlign = HorizontalAlignment.Left, ImageOffset = new Point(14, 0), ImageSize = new Size(16, 16), Size = new Size(120, 40), TabIndex = 2, Text = "Simpan", TextOffset = new Point(6, 0) };
            btnSimpan.HoverState.FillColor = aksen;
            btnSimpan.Click += BtnSimpan_Click;

            btnBatal = new Guna2Button { Animated = true, BackColor = Color.Transparent, UseTransparentBackground = true, BorderRadius = 20, DialogResult = DialogResult.Cancel, FillColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.White, Image = _ikonBatal, ImageAlign = HorizontalAlignment.Left, ImageOffset = new Point(16, 0), ImageSize = new Size(16, 16), Size = new Size(120, 40), TabIndex = 3, Text = "Batal", TextOffset = new Point(6, 0) };
            btnBatal.HoverState.FillColor = Color.FromArgb(71, 85, 105);

            AcceptButton = btnSimpan;
            CancelButton = btnBatal;
            Controls.AddRange(new Control[] { pnlHeader, lblNama, pnlNama, lblBulan, cmbBulan, lblJumlah, pnlJumlah, btnSimpan, btnBatal });

            Action susun = () =>
            {
                lblSub.Location = new Point(80, lblJudul.Top + lblJudul.PreferredHeight + 2);
                pnlHeader.Height = Math.Max(74, lblSub.Top + lblSub.PreferredHeight + 14);
                pnlIcon.Location = new Point(padX, (pnlHeader.Height - pnlIcon.Height) / 2);

                int y = pnlHeader.Height + 18;
                lblNama.Location = new Point(padX, y); y += lblNama.PreferredHeight + 6;
                pnlNama.SetBounds(padX, y, fieldW, Math.Max(40, txtNama.PreferredHeight + 16));
                txtNama.SetBounds(14, (pnlNama.Height - txtNama.PreferredHeight) / 2, pnlNama.Width - 28, txtNama.PreferredHeight);
                y += pnlNama.Height + 14;

                lblBulan.Location = new Point(padX, y); y += lblBulan.PreferredHeight + 6;
                cmbBulan.Location = new Point(padX, y); cmbBulan.Width = fieldW;
                y += cmbBulan.Height + 14;

                lblJumlah.Location = new Point(padX, y); y += lblJumlah.PreferredHeight + 6;
                pnlJumlah.SetBounds(padX, y, fieldW, Math.Max(40, txtJumlah.PreferredHeight + 16));
                txtJumlah.SetBounds(14, (pnlJumlah.Height - txtJumlah.PreferredHeight) / 2, pnlJumlah.Width - 28, txtJumlah.PreferredHeight);
                y += pnlJumlah.Height + 24;

                btnBatal.Location = new Point(formW - padX - btnBatal.Width, y);
                btnSimpan.Location = new Point(btnBatal.Left - 12 - btnSimpan.Width, y);
                ClientSize = new Size(formW, btnBatal.Bottom + 22);
            };

            susun();
            Load += (s, e) => susun();
        }

        private void IsiDaftarBulan()
        {
            var id = new CultureInfo("id-ID");
            DateTime mulai = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-12);
            cmbBulan.Items.Clear();
            for (int i = 0; i <= 24; i++)
                cmbBulan.Items.Add(id.TextInfo.ToTitleCase(mulai.AddMonths(i).ToString("MMMM yyyy", id)));
        }

        private bool MuatDataTagihan()
        {
            try
            {
                DataRow row = Koneksi.Temukan(@"
                    SELECT t.id_penghuni, IFNULL(p.nama_penghuni, '-') AS nama_penghuni,
                           IFNULL(k.no_kamar, '-') AS no_kamar, t.bulan_tagihan, t.jumlah_tagihan
                    FROM tb_tagihan t
                    LEFT JOIN tb_penghuni p ON t.id_penghuni = p.id_penghuni
                    LEFT JOIN tb_kamar k ON p.id_kamar = k.id_kamar
                    WHERE t.id_tagihan = @Id;", Koneksi.P("@Id", _idTagihan));
                if (row == null)
                {
                    MessageBox.Show("Data tagihan tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                _idPenghuni = row["id_penghuni"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["id_penghuni"]);
                string nama = row["nama_penghuni"]?.ToString() ?? "-", kamar = row["no_kamar"]?.ToString() ?? "-";
                txtNama.Text = (kamar == "-" || string.IsNullOrWhiteSpace(kamar)) ? nama : $"{nama} ({kamar})";

                _bulanAwal = row["bulan_tagihan"]?.ToString() ?? string.Empty;
                int idx = cmbBulan.FindStringExact(_bulanAwal);
                if (idx >= 0) cmbBulan.SelectedIndex = idx;
                else if (!string.IsNullOrWhiteSpace(_bulanAwal)) { cmbBulan.Items.Insert(0, _bulanAwal); cmbBulan.SelectedIndex = 0; }

                if (row["jumlah_tagihan"] != DBNull.Value && decimal.TryParse(row["jumlah_tagihan"].ToString(), out decimal nominal))
                    txtJumlah.Text = nominal.ToString("0", CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data tagihan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            string bulanBaru = cmbBulan.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            string bersih = txtJumlah.Text.Replace(".", "").Replace(" ", "").Trim();

            if (string.IsNullOrWhiteSpace(bulanBaru)) { MessageBox.Show("Pilih bulan tagihan terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbBulan.Focus(); return; }
            if (!decimal.TryParse(bersih, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal jumlahBaru) || jumlahBaru <= 0)
            { MessageBox.Show("Jumlah tagihan harus berupa angka lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtJumlah.Focus(); return; }

            try
            {
                if (_idPenghuni.HasValue && !string.Equals(bulanBaru, _bulanAwal, StringComparison.OrdinalIgnoreCase))
                {
                    int ada = Convert.ToInt32(Koneksi.Skalar(
                        "SELECT COUNT(*) FROM tb_tagihan WHERE id_penghuni = @P AND bulan_tagihan = @B AND id_tagihan <> @Id;",
                        Koneksi.P("@P", _idPenghuni.Value), Koneksi.P("@B", bulanBaru), Koneksi.P("@Id", _idTagihan)));
                    if (ada > 0) { MessageBox.Show($"Tagihan bulan \"{bulanBaru}\" untuk penghuni ini sudah ada.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                }

                Koneksi.Jalankan("UPDATE tb_tagihan SET bulan_tagihan = @B, jumlah_tagihan = @J WHERE id_tagihan = @Id;",
                    Koneksi.P("@B", bulanBaru), Koneksi.P("@J", jumlahBaru), Koneksi.P("@Id", _idTagihan));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SQLiteException ex) { MessageBox.Show("Gagal memperbarui tagihan (SQLite): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (Exception ex) { MessageBox.Show("Gagal memperbarui tagihan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        internal static void GambarPensil(Graphics g, Pen p, float ox, float oy)
        {
            g.DrawLines(p, new[] { new PointF(ox + 8.5f, oy + 4), new PointF(ox + 4, oy + 4), new PointF(ox + 3, oy + 5), new PointF(ox + 3, oy + 14), new PointF(ox + 4, oy + 15), new PointF(ox + 13, oy + 15), new PointF(ox + 14, oy + 14), new PointF(ox + 14, oy + 9.5f) });
            g.DrawLine(p, ox + 7.5f, oy + 10.5f, ox + 14.5f, oy + 3.5f);
            g.DrawLine(p, ox + 12.2f, oy + 3.5f, ox + 14.5f, oy + 5.8f);
        }

        internal static Bitmap BuatIkon(int ukuran, Action<Graphics, Pen> gambar)
        {
            var bmp = new Bitmap(ukuran, ukuran);
            using (var g = Graphics.FromImage(bmp))
            using (var p = new Pen(Color.White, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                gambar(g, p);
            }
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _ikonSimpan?.Dispose(); _ikonBatal?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}