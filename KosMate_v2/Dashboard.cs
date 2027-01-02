using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Guna.UI2.WinForms;

namespace KosMate_v2
{
    public partial class Dashboard : Form
    {
        private readonly Color _normalForeColor = Color.White;
        private readonly Color _activeFillColor = Color.FromArgb(186, 230, 253);
        private readonly Color _activeForeColor = Color.FromArgb(15, 23, 42);

        public Dashboard()
        {
            InitializeComponent();
            dgvTerbaru.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            pnlDashboard.SizeChanged += (s, e) => LayoutDashboard();
            this.Load += (s, e) => LayoutDashboard();
            this.Shown += (s, e) => LayoutDashboard();
        }
        private void LayoutDashboard()
        {
            if (pnlDashboard.ClientSize.Width < 200 || pnlDashboard.ClientSize.Height < 200) return;

            SuspendLayout();

            const int padX = 24;     // margin kiri/kanan/bawah
            const int gap = 14;     // jarak antar panel
            const int cardH = 90;    // tinggi kartu ringkasan

            int totalW = pnlDashboard.ClientSize.Width;
            int totalH = pnlDashboard.ClientSize.Height;
            int w = totalW - padX * 2;

            // ===== Header: tanggal nempel kanan =====
            lbltanggalDash.Left = totalW - lbltanggalDash.Width - padX;

            // ===== Baris 1: 4 kartu sama lebar =====
            int top1 = pnlHeaderDash.Bottom + 6;
            int cardW = (w - gap * 3) / 4;
            Panel[] cards = { pnlPendapatan, pnlkosong, pnlAktif, pnlBelumLunas };
            for (int i = 0; i < cards.Length; i++)
                cards[i].SetBounds(padX + i * (cardW + gap), top1, cardW, cardH);

            // ===== Baris 2 & 3: bagi sisa tinggi =====
            int top2 = top1 + cardH + gap;
            int rowH = (totalH - top2 - padX - gap) / 2;
            int top3 = top2 + rowH + gap;

            int leftW = (int)((w - gap) * 0.60);   // kolom kiri 60%
            int rightW = w - gap - leftW;           // kolom kanan 40%
            int rightX = padX + leftW + gap;

            pnlGrafikBar.SetBounds(padX, top2, leftW, rowH);   // Pendapatan 6 bulan
            pnlGrafikKamara.SetBounds(rightX, top2, rightW, rowH); // Status Kamar
            pnlTabelBayar.SetBounds(padX, top3, leftW, rowH);   // Pembayaran terbaru
            pnlGrafikTagihan.SetBounds(rightX, top3, rightW, rowH); // Status Tagihan

            // ===== Isi panel: chart & tabel ikut melebar =====
            FitInside(chartPendapatan, pnlGrafikBar);
            FitInside(chartKamar, pnlGrafikKamara);
            FitInside(chartTagihan, pnlGrafikTagihan);
            FitInside(dgvTerbaru, pnlTabelBayar);

            ResumeLayout();
        }

        // isi panel, sisakan ruang untuk judul di atas
        private void FitInside(Control c, Control parent)
        {
            const int pad = 10, titleH = 40;
            c.SetBounds(pad, titleH, parent.Width - pad * 2, parent.Height - titleH - pad);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            if (Koneksi.ModeDesain || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            PasangEventMenu();
            lbltanggalDash.Text = DateTime.Today.ToString("dd MMMM yyyy", new CultureInfo("id-ID"));
            TampilkanDashboardUtama();
        }

        private void PasangEventMenu()
        {
            btnDashboard.Click -= btnDashboard_Click;
            btnDashboard.Click += btnDashboard_Click;

            btnKamar.Click -= btnKamar_Click;
            btnKamar.Click += btnKamar_Click;

            btnPenghuni.Click -= btnPenghuni_Click;
            btnPenghuni.Click += btnPenghuni_Click;

            btnTagihan.Click -= btnTagihan_Click;
            btnTagihan.Click += btnTagihan_Click;

            btnPembayaran.Click -= btnPembayaran_Click;
            btnPembayaran.Click += btnPembayaran_Click;

            btnKeluar.Click -= btnKeluar_Click;
            btnKeluar.Click += btnKeluar_Click;
        }

        private void TampilkanDashboardUtama()
        {
            LepasUserControlSaja();

            if (pnlDashboard != null)
            {
                pnlDashboard.Visible = true;
                pnlDashboard.BringToFront();
            }

            SetCheckedMenu(btnDashboard);
            MuatRingkasanDashboard();
            SinkronStatusKamar();
        }

        // Samakan status semua kamar dengan data penghuni aktif
        private void SinkronStatusKamar()
        {
            try
            {
                Koneksi.Jalankan(@"
            UPDATE tb_kamar
            SET status_kamar = CASE WHEN EXISTS (
                    SELECT 1 FROM tb_penghuni p
                    WHERE p.id_kamar = tb_kamar.id_kamar
                      AND p.status_penghuni = 'Aktif')
                THEN 'Terisi' ELSE 'Kosong' END;");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui status kamar: " + ex.Message);
            }
        }

        private void LoadUserControl(UserControl uc, Guna2Button menuButton)
        {
            if (uc == null || pnlKonten == null)
                return;

            LepasUserControlSaja();
            SinkronStatusKamar();

            if (pnlDashboard != null)
                pnlDashboard.Visible = false;

            uc.Dock = DockStyle.Fill;
            pnlKonten.Controls.Add(uc);
            uc.Visible = true;
            uc.BringToFront();

            SetCheckedMenu(menuButton);
        }

        private void LepasUserControlSaja()
        {
            if (pnlKonten == null)
                return;

            for (int i = pnlKonten.Controls.Count - 1; i >= 0; i--)
            {
                if (pnlKonten.Controls[i] is UserControl uc)
                {
                    pnlKonten.Controls.RemoveAt(i);
                    uc.Dispose();
                }
            }
        }

        private void SetCheckedMenu(Guna2Button aktif)
        {
            var semua = new[] { btnDashboard, btnKamar, btnPenghuni, btnTagihan, btnPembayaran };
            foreach (var btn in semua)
            {
                if (btn == null || btn.IsDisposed) continue;
                bool isAktif = ReferenceEquals(btn, aktif);
                btn.Checked = isAktif;
                btn.FillColor = isAktif ? _activeFillColor : Color.Transparent;
                btn.ForeColor = isAktif ? _activeForeColor : _normalForeColor;
            }
        }

        private void MuatRingkasanDashboard()
        {
            int kamarKosong = 0, kamarTerisi = 0;
            int penghuniAktif = 0;
            int tagihanBelumLunas = 0, tagihanLunas = 0;
            decimal pendapatanBulanIni = 0;

            var labels = Enumerable.Range(0, 6)
                .Select(i => DateTime.Today.AddMonths(-(5 - i)).ToString("MMM", new CultureInfo("id-ID")))
                .ToList();
            var values = Enumerable.Repeat(0.0, 6).ToList();

            try
            {
                using (SQLiteConnection conn = Koneksi.GetConnection())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    kamarKosong = Convert.ToInt32(SkalarAman(conn, "SELECT COUNT(*) FROM tb_kamar WHERE status_kamar = 'Kosong';"));
                    kamarTerisi = Convert.ToInt32(SkalarAman(conn, "SELECT COUNT(*) FROM tb_kamar WHERE status_kamar = 'Terisi';"));
                    penghuniAktif = Convert.ToInt32(SkalarAman(conn, "SELECT COUNT(*) FROM tb_penghuni WHERE status_penghuni = 'Aktif';"));
                    tagihanBelumLunas = Convert.ToInt32(SkalarAman(conn, "SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan <> 'Lunas';"));
                    tagihanLunas = Convert.ToInt32(SkalarAman(conn, "SELECT COUNT(*) FROM tb_tagihan WHERE status_tagihan = 'Lunas';"));

                    string bulanIni = DateTime.Today.ToString("yyyy-MM");
                    object pend = SkalarAman(conn,
                        "SELECT IFNULL(SUM(nominal_bayar), 0) FROM tb_pembayaran WHERE strftime('%Y-%m', tgl_bayar) = @b;",
                        new SQLiteParameter("@b", bulanIni));
                    if (pend != null && pend != DBNull.Value)
                        pendapatanBulanIni = Convert.ToDecimal(pend);

                    for (int i = 0; i < 6; i++)
                    {
                        DateTime dt = DateTime.Today.AddMonths(-(5 - i));
                        string ym = dt.ToString("yyyy-MM");
                        object v = SkalarAman(conn,
                            "SELECT IFNULL(SUM(nominal_bayar), 0) FROM tb_pembayaran WHERE strftime('%Y-%m', tgl_bayar) = @b;",
                            new SQLiteParameter("@b", ym));
                        values[i] = (v == null || v == DBNull.Value) ? 0.0 : Convert.ToDouble(v);
                    }

                    using (var da = new SQLiteDataAdapter(@"
                        SELECT p.nama_penghuni AS [Nama],
                               IFNULL(k.no_kamar, '-') AS [Kamar],
                               b.nominal_bayar AS [Nominal],
                               b.status_pembayaran AS [Status]
                        FROM tb_pembayaran b
                        LEFT JOIN tb_penghuni p ON p.id_penghuni = b.id_penghuni
                        LEFT JOIN tb_kamar k ON k.id_kamar = p.id_kamar
                        ORDER BY b.id_pembayaran DESC LIMIT 5;", conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dgvTerbaru != null)
                        {
                            dgvTerbaru.Columns.Clear();
                            dgvTerbaru.DataSource = dt;
                            dgvTerbaru.Columns["Nominal"].DefaultCellStyle.FormatProvider = new CultureInfo("id-ID");
                            dgvTerbaru.Columns["Nominal"].DefaultCellStyle.Format = "'Rp '#,##0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Dashboard: " + ex.Message);
            }

            lblNilaiKosong.Text = kamarKosong.ToString();
            lblNilaiAktif.Text = penghuniAktif.ToString();
            lblNilaiBlmLunas.Text = tagihanBelumLunas.ToString();
            lblNilaiPendapatan.Text = Koneksi.Rupiah(pendapatanBulanIni);

            IsiChartPendapatan(chartPendapatan, labels, values);
            IsiChartDoughnut(chartKamar, "Status Kamar",
                new List<string> { "Kosong", "Terisi" },
                new List<double> { kamarKosong, kamarTerisi },
                new List<Color> { Color.FromArgb(14, 165, 233), Color.FromArgb(22, 163, 74) });
            IsiChartDoughnut(chartTagihan, "Status Tagihan",
                new List<string> { "Belum Lunas", "Lunas" },
                new List<double> { tagihanBelumLunas, tagihanLunas },
                new List<Color> { Color.FromArgb(220, 38, 38), Color.FromArgb(22, 163, 74) });

            StyleDiagram();
        }

        private void StyleDiagram()
        {
            Color navy = Color.FromArgb(12, 74, 110);
            Color aksen = Color.FromArgb(14, 165, 233);
            Color teks = Color.FromArgb(15, 23, 42);

            // diagram batang
            var area = chartPendapatan.ChartAreas[0];
            area.AxisY.Enabled = AxisEnabled.False;
            area.AxisY.MajorGrid.Enabled = false;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(226, 232, 240);

            var batang = chartPendapatan.Series[0];
            batang.ChartType = SeriesChartType.Column;
            batang["PointWidth"] = "0.55";
            double maxVal = batang.Points.Count > 0 ? batang.Points.Max(p => p.YValues[0]) : 0;
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = maxVal > 0 ? maxVal * 1.3 : 1;
            batang.SmartLabelStyle.Enabled = false;

            var id = new CultureInfo("id-ID");
            for (int i = 0; i < batang.Points.Count; i++)
            {
                var p = batang.Points[i];
                p.Color = (i == batang.Points.Count - 1) ? navy : aksen;
                p.Label = (p.YValues[0] / 1000000).ToString("0.##", id) + " jt";
                p.LabelForeColor = teks;
            }

            // diagram lingkaran
            foreach (var chart in new[] { chartKamar, chartTagihan })
            {
                var s = chart.Series[0];
                s.ChartType = SeriesChartType.Doughnut;
                s["DoughnutRadius"] = "45";
                s["PieStartAngle"] = "270";
                chart.Legends[0].Docking = Docking.Bottom;
                chart.Legends[0].Alignment = StringAlignment.Center;

                foreach (var p in s.Points)
                {
                    string nama = p.AxisLabel + p.LegendText;
                    bool terang = nama.Contains("Kosong") || nama.Contains("Belum");
                    p.Color = terang ? aksen : navy;
                    p.LabelForeColor = terang ? teks : Color.White;
                }
            }
        }

        private object SkalarAman(SQLiteConnection conn, string sql, params SQLiteParameter[] prms)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                return cmd.ExecuteScalar();
            }
        }

        private void IsiChartPendapatan(Chart chart, List<string> labels, List<double> values)
        {
            if (chart == null) return;

            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.BackColor = Color.Transparent;

            ChartArea area = new ChartArea("AreaPendapatan");
            area.BackColor = Color.Transparent;
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(71, 85, 105);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(71, 85, 105);
            area.AxisX.LineColor = Color.FromArgb(220, 229, 238);
            area.AxisY.LineColor = Color.FromArgb(220, 229, 238);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(220, 229, 238);
            area.AxisY.LabelStyle.Format = "N0";
            chart.ChartAreas.Add(area);

            Series s = new Series("Pendapatan")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(14, 165, 233),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.FromArgb(15, 23, 42),
                LabelFormat = "N0"
            };

            for (int i = 0; i < labels.Count; i++)
                s.Points.AddXY(labels[i], values[i]);

            chart.Series.Add(s);
        }

        private void IsiChartDoughnut(Chart chart, string seriesName, List<string> labels, List<double> values, List<Color> colors)
        {
            if (chart == null) return;

            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.BackColor = Color.Transparent;

            ChartArea area = new ChartArea("Area" + seriesName);
            area.BackColor = Color.Transparent;
            chart.ChartAreas.Add(area);

            Legend legend = new Legend("Legend" + seriesName)
            {
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(71, 85, 105),
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center
            };
            chart.Legends.Add(legend);

            Series s = new Series(seriesName)
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White
            };

            for (int i = 0; i < labels.Count; i++)
            {
                int idx = s.Points.AddXY(labels[i], values[i]);
                if (i < colors.Count)
                    s.Points[idx].Color = colors[i];
            }

            chart.Series.Add(s);
        }

        private void btnDashboard_Click(object sender, EventArgs e) => TampilkanDashboardUtama();
        private void btnKamar_Click(object sender, EventArgs e) => LoadUserControl(new UserControlKamar(), btnKamar);
        private void btnPenghuni_Click(object sender, EventArgs e) => LoadUserControl(new UserControlPenghuni(), btnPenghuni);
        private void btnTagihan_Click(object sender, EventArgs e) => LoadUserControl(new UserControlTagihan(), btnTagihan);
        private void btnPembayaran_Click(object sender, EventArgs e) => LoadUserControl(new UserControlPembayaran(), btnPembayaran);
        private void btnKeluar_Click(object sender, EventArgs e) => Close();

        private void dgvTerbaru_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (dgvTerbaru.Columns[e.ColumnIndex].Name != "colStatus") return;

            string status = e.Value.ToString();
            Color back = Color.White;
            Color fore = Color.FromArgb(15, 23, 42);

            if (status == "Lunas") { back = Color.FromArgb(220, 252, 231); fore = Color.FromArgb(22, 101, 52); }
            else if (status == "Cicil" || status == "Sebagian") { back = Color.FromArgb(254, 243, 199); fore = Color.FromArgb(146, 64, 14); }
            else if (status == "Belum bayar" || status == "Belum Lunas") { back = Color.FromArgb(254, 226, 226); fore = Color.FromArgb(153, 27, 27); }

            e.CellStyle.BackColor = back;
            e.CellStyle.ForeColor = fore;
            e.CellStyle.SelectionBackColor = back;
            e.CellStyle.SelectionForeColor = fore;
        }

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            Program.Pindah(new FormLogin());
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UserControlLaporanKeuangan(), btnLaporan);
        }

        private void btnKamar_Click_1(object sender, EventArgs e)
        {

        }
    }
}