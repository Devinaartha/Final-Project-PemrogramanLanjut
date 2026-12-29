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
        private readonly Color _normalForeColor = Color.Gainsboro;
        private readonly Color _activeFillColor = Color.Teal;
        private readonly Color _activeForeColor = Color.White;

        public Dashboard()
        {
            InitializeComponent();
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
        }

        private void LoadUserControl(UserControl uc, Guna2Button menuButton)
        {
            if (uc == null || pnlKonten == null)
                return;

            LepasUserControlSaja();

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
                new List<Color> { Color.FromArgb(52, 152, 219), Color.FromArgb(46, 204, 113) });
            IsiChartDoughnut(chartTagihan, "Status Tagihan",
                new List<string> { "Belum Lunas", "Lunas" },
                new List<double> { tagihanBelumLunas, tagihanLunas },
                new List<Color> { Color.FromArgb(231, 76, 60), Color.FromArgb(46, 204, 113) });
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
            area.AxisX.LabelStyle.ForeColor = Color.White;
            area.AxisY.LabelStyle.ForeColor = Color.White;
            area.AxisX.LineColor = Color.FromArgb(80, 255, 255, 255);
            area.AxisY.LineColor = Color.FromArgb(80, 255, 255, 255);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(40, 255, 255, 255);
            area.AxisY.LabelStyle.Format = "N0";
            chart.ChartAreas.Add(area);

            Series s = new Series("Pendapatan")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(0, 180, 160),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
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
                ForeColor = Color.White,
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var grid = sender as DataGridView;
            if (grid == null)
                return;

            string colName = grid.Columns[e.ColumnIndex].Name;

            if ((colName == "colNominal" || colName == "Nominal") &&
                e.Value != null && e.Value != DBNull.Value &&
                decimal.TryParse(e.Value.ToString(), out decimal nominal))
            {
                e.Value = Koneksi.Rupiah(nominal);
                e.FormattingApplied = true;
            }

            if ((colName == "colStatus" || colName == "Status") &&
                e.Value != null && e.Value != DBNull.Value)
            {
                string status = e.Value.ToString().Trim();
                if (status.Equals("Lunas", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.MediumSeaGreen;
                else if (status.Equals("Sebagian", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.Goldenrod;
                else if (status.Equals("Belum Lunas", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.IndianRed;
            }
        }

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            Program.Pindah(new FormLogin());
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UserControlLaporanKeuangan(), btnLaporan);
        }
    }
}