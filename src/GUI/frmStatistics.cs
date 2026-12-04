using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;

namespace GUI
{
    public class frmStatistics : Form
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();
        private readonly DateTimePicker tu = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120, Value = DateTime.Today.AddDays(-7) };
        private readonly DateTimePicker den = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly Label kpiTong = Kpi(Color.SeaGreen), kpiGio = Kpi(Color.SteelBlue), kpiDV = Kpi(Color.DarkOrange), kpiLuot = Kpi(Color.SlateGray);
        private readonly DataGridView gNgay = UI.Luoi(), gBan = UI.Luoi(), gKhung = UI.Luoi(), gTop = UI.Luoi(), gKho = UI.Luoi();
        private readonly Chart cot = TaoChart("Doanh thu theo ngày"), tron = TaoChart("Cơ cấu doanh thu (trước giảm giá)");
        private DataTable sapHet;

        public frmStatistics()
        {
            Text = "Báo cáo - Thống kê";
            Font = new Font("Segoe UI", 9.5f);
            Size = new Size(1150, 700);
            StartPosition = FormStartPosition.CenterParent;

            UI.Cot(gNgay, "Ngay", "Ngày", "dd/MM/yyyy");
            UI.Cot(gNgay, "SoHoaDon", "Số HĐ");
            UI.Cot(gNgay, "TienGio", "Tiền giờ", "N0");
            UI.Cot(gNgay, "TienDichVu", "Tiền dịch vụ", "N0");
            UI.Cot(gNgay, "GiamGia", "Giảm giá", "N0");
            UI.Cot(gNgay, "TongDoanhThu", "Tổng", "N0");

            UI.Cot(gBan, "MaBan", "Mã bàn");
            UI.Cot(gBan, "TenBan", "Tên bàn");
            UI.Cot(gBan, "LoaiBan", "Loại bàn");
            UI.Cot(gBan, "TongGio", "Tổng giờ chơi", "N2");
            UI.Cot(gBan, "DoanhThu", "Doanh thu", "N0");

            UI.Cot(gKhung, "KhungGio", "Khung giờ");
            UI.Cot(gKhung, "SoHoaDon", "Số hóa đơn mở");

            UI.Cot(gTop, "TenDV", "Top 5 dịch vụ");
            UI.Cot(gTop, "SoLuongBan", "Số lượng bán");
            UI.Cot(gTop, "DoanhThu", "Doanh thu", "N0");

            UI.Cot(gKho, "MaDV", "Mã");
            UI.Cot(gKho, "TenDV", "Sắp hết hàng");
            UI.Cot(gKho, "LoaiDV", "Loại");
            UI.Cot(gKho, "TonKho", "Tồn kho");
            gKho.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                e.CellStyle.BackColor = Color.Red;
                e.CellStyle.ForeColor = Color.White;
            };

            var tabs = new TabControl { Dock = DockStyle.Fill };

            var bieuDo = Chia(Orientation.Vertical, cot, tron);
            var doanhThu = new Panel { Dock = DockStyle.Fill };
            doanhThu.Controls.Add(Chia(Orientation.Horizontal, gNgay, bieuDo));
            var the = new TableLayoutPanel { Dock = DockStyle.Top, Height = 80, ColumnCount = 4, RowCount = 1 };
            foreach (var l in new[] { kpiTong, kpiGio, kpiDV, kpiLuot })
            {
                the.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                the.Controls.Add(l);
            }
            doanhThu.Controls.Add(the);

            var kho = new Panel { Dock = DockStyle.Fill };
            kho.Controls.Add(Chia(Orientation.Vertical, gTop, gKho));
            kho.Controls.Add(UI.Hang(DockStyle.Bottom, UI.Nut("Xuất báo cáo nhập hàng (CSV)", (s, e) => XuatCsv())));

            ThemTab(tabs, "Cơ cấu doanh thu", doanhThu);
            ThemTab(tabs, "Hiệu suất bàn & Khung giờ", Chia(Orientation.Vertical, gBan, gKhung));
            ThemTab(tabs, "Top dịch vụ & Tồn kho", kho);

            Controls.Add(tabs);
            Controls.Add(UI.Hang(DockStyle.Top, UI.Nhan("Từ ngày:"), tu, UI.Nhan("Đến ngày:"), den,
                UI.Nut("Xem báo cáo", (s, e) => UI.Chay(Tai))));
            Load += (s, e) => UI.Chay(Tai);
        }

        private static void ThemTab(TabControl tabs, string ten, Control noiDung)
        {
            var page = new TabPage(ten);
            page.Controls.Add(noiDung);
            tabs.TabPages.Add(page);
        }

        private static SplitContainer Chia(Orientation huong, Control a, Control b)
        {
            var s = new SplitContainer { Dock = DockStyle.Fill, Orientation = huong };
            a.Dock = DockStyle.Fill;
            b.Dock = DockStyle.Fill;
            s.Panel1.Controls.Add(a);
            s.Panel2.Controls.Add(b);
            return s;
        }

        private static Label Kpi(Color mau)
        {
            return new Label { Dock = DockStyle.Fill, BackColor = mau, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), Margin = new Padding(6) };
        }

        private static Chart TaoChart(string tieuDe)
        {
            var c = new Chart();
            c.ChartAreas.Add(new ChartArea());
            c.Legends.Add(new Legend { Docking = Docking.Bottom });
            c.Titles.Add(tieuDe);
            return c;
        }

        private void Tai()
        {
            var ngay = bus.DoanhThuTheoNgay(tu.Value, den.Value);
            gNgay.DataSource = ngay;
            var rows = ngay.Rows.Cast<DataRow>().ToList();
            decimal gio = rows.Sum(r => (decimal)r["TienGio"]);
            decimal dv = rows.Sum(r => (decimal)r["TienDichVu"]);

            kpiTong.Text = "TỔNG DOANH THU\n" + rows.Sum(r => (decimal)r["TongDoanhThu"]).ToString("N0") + " đ";
            kpiGio.Text = "TIỀN GIỜ CHƠI\n" + gio.ToString("N0") + " đ";
            kpiDV.Text = "TIỀN DỊCH VỤ\n" + dv.ToString("N0") + " đ";
            kpiLuot.Text = "SỐ LƯỢT KHÁCH\n" + rows.Sum(r => (int)r["SoHoaDon"]);

            cot.Series.Clear();
            var sGio = cot.Series.Add("Tiền giờ");
            var sDV = cot.Series.Add("Dịch vụ");
            foreach (var r in rows)
            {
                string nhan = ((DateTime)r["Ngay"]).ToString("dd/MM");
                sGio.Points.AddXY(nhan, (decimal)r["TienGio"]);
                sDV.Points.AddXY(nhan, (decimal)r["TienDichVu"]);
            }
            cot.ChartAreas[0].AxisX.Interval = 1;
            cot.ChartAreas[0].AxisY.LabelStyle.Format = "N0";

            tron.Series.Clear();
            if (gio + dv > 0)
            {
                var s = tron.Series.Add("CoCau");
                s.ChartType = SeriesChartType.Pie;
                s.Points.AddXY("Tiền giờ", gio);
                s.Points.AddXY("Dịch vụ", dv);
                s.Label = "#PERCENT{P1}";
                s.LegendText = "#VALX";
            }

            gBan.DataSource = bus.HieuSuatBan(tu.Value, den.Value);
            gKhung.DataSource = bus.KhungGio(tu.Value, den.Value);
            gTop.DataSource = bus.TopDichVu(tu.Value, den.Value);
            sapHet = bus.SapHetHang();
            gKho.DataSource = sapHet;
        }

        private void XuatCsv()
        {
            UI.Chay(() =>
            {
                if (sapHet == null || sapHet.Rows.Count == 0) throw new InvalidOperationException("Không có mặt hàng cần nhập.");
                using (var d = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "NhapHang_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" })
                {
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    bus.XuatCsvNhapHang(sapHet, d.FileName);
                    MessageBox.Show("Đã xuất: " + d.FileName);
                }
            });
        }
    }
}
