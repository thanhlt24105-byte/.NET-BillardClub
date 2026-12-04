using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmMain : Form
    {
        private readonly BanBidaBUS banBUS = new BanBidaBUS();
        private readonly HoaDonBUS hdBUS = new HoaDonBUS();
        private readonly MenuDichVuBUS menuBUS = new MenuDichVuBUS();

        private readonly FlowLayoutPanel soDo = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };
        private readonly Label lblThongTin = new Label { Dock = DockStyle.Top, Height = 90, Font = new Font("Segoe UI", 11), Padding = new Padding(6) };
        private readonly Label lblTong = new Label { Dock = DockStyle.Bottom, Height = 34, Font = new Font("Segoe UI", 12, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
        private readonly ComboBox cboMon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
        private readonly NumericUpDown numSL = new NumericUpDown { Minimum = 1, Maximum = 1000, Value = 1, Width = 60 };
        private readonly DataGridView grid = UI.Luoi();
        private readonly Timer timer = new Timer { Interval = 1000 };
        private readonly Button btnMo, btnChuyen, btnBaoTri, btnThem, btnGiam, btnXoa, btnThanhToan;

        private List<BanBidaDTO> dsBan = new List<BanBidaDTO>();
        private Dictionary<int, HoaDonDTO> dsMo = new Dictionary<int, HoaDonDTO>();
        private TimeSpan lechGio; // giờ máy chủ SQL - giờ máy trạm
        private int maBanChon;

        public frmMain()
        {
            Text = "Quản lý CLB Bida";
            Font = new Font("Segoe UI", 9.5f);
            Size = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;

            UI.Cot(grid, "TenDV", "Dịch vụ");
            UI.Cot(grid, "SoLuong", "SL");
            UI.Cot(grid, "DonGia", "Đơn giá", "N0");
            UI.Cot(grid, "ThanhTien", "Thành tiền", "N0");

            btnMo = UI.Nut("Mở bàn", (s, e) => ThucHien(() => hdBUS.MoBan(BanChon().MaBan)));
            btnChuyen = UI.Nut("Chuyển bàn", (s, e) => ChuyenBan());
            btnBaoTri = UI.Nut("Bảo trì / Hết bảo trì", (s, e) => ThucHien(() => banBUS.DoiBaoTri(BanChon())));
            btnThem = UI.Nut("Thêm món", (s, e) => ThucHien(ThemMon));
            btnGiam = UI.Nut("Giảm số lượng", (s, e) => ThucHien(() => BotMon((int)numSL.Value)));
            btnXoa = UI.Nut("Xóa món", (s, e) => ThucHien(() => BotMon(int.MaxValue)));
            btnThanhToan = UI.Nut("Thanh toán", (s, e) => ThanhToan());
            btnThanhToan.Dock = DockStyle.Bottom;
            btnThanhToan.Height = 42;

            var phai = new Panel { Dock = DockStyle.Right, Width = 480, Padding = new Padding(6) };
            // Control Fill thêm trước; các control Dock thêm sau sẽ nằm ngoài
            phai.Controls.Add(grid);
            phai.Controls.Add(UI.Hang(DockStyle.Top, cboMon, numSL, btnThem));
            phai.Controls.Add(UI.Hang(DockStyle.Top, btnMo, btnChuyen, btnBaoTri));
            phai.Controls.Add(lblThongTin);
            phai.Controls.Add(UI.Hang(DockStyle.Bottom, btnGiam, btnXoa));
            phai.Controls.Add(lblTong);
            phai.Controls.Add(btnThanhToan);

            var tren = UI.Hang(DockStyle.Top,
                UI.Nut("Làm mới", (s, e) => UI.Chay(TaiLai)),
                UI.Nut("Quản lý menu", (s, e) => UI.Chay(() => { using (var f = new frmQuanLyMenu()) f.ShowDialog(this); TaiMenu(); TaiLai(); })),
                UI.Nut("Báo cáo - Thống kê", (s, e) => UI.Chay(() => { using (var f = new frmStatistics()) f.ShowDialog(this); })));

            Controls.Add(soDo);
            Controls.Add(phai);
            Controls.Add(tren);

            timer.Tick += (s, e) => CapNhatDongHo();
            Load += (s, e) => UI.Chay(() => { TaiMenu(); TaiLai(); timer.Start(); });
            FormClosed += (s, e) => timer.Dispose();
        }

        private BanBidaDTO BanChon()
        {
            var ban = dsBan.FirstOrDefault(b => b.MaBan == maBanChon);
            if (ban == null) throw new InvalidOperationException("Hãy chọn một bàn.");
            return ban;
        }

        private HoaDonDTO HoaDonChon()
        {
            HoaDonDTO hd;
            if (!dsMo.TryGetValue(BanChon().MaBan, out hd)) throw new InvalidOperationException("Bàn này chưa mở.");
            return hd;
        }

        private void ThucHien(Action action)
        {
            UI.Chay(action);
            UI.Chay(TaiLai);
        }

        private void TaiMenu()
        {
            var dt = menuBUS.LayTatCa();
            cboMon.DataSource = null;
            cboMon.DisplayMember = "TenDV";
            cboMon.ValueMember = "MaDV";
            cboMon.DataSource = dt;
        }

        private void TaiLai()
        {
            lechGio = hdBUS.GioMayChu() - DateTime.Now;
            dsBan = banBUS.LayTatCa();
            dsMo = hdBUS.LayHoaDonDangMo().ToDictionary(h => h.MaBan);
            VeSoDo();
            HienChiTiet();
        }

        // Sinh Button động theo bảng BanBida
        private void VeSoDo()
        {
            soDo.SuspendLayout();
            foreach (var c in soDo.Controls.Cast<Control>().ToList()) c.Dispose();
            soDo.Controls.Clear();
            foreach (var ban in dsBan)
            {
                var b = new Button
                {
                    Tag = ban, Size = new Size(190, 125), Margin = new Padding(8), FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = ColorTranslator.FromHtml(
                        ban.TrangThai == TrangThaiBan.DangChoi ? "#DC3545" :
                        ban.TrangThai == TrangThaiBan.BaoTri ? "#6C757D" : "#28A745")
                };
                b.FlatAppearance.BorderColor = Color.Black;
                b.FlatAppearance.BorderSize = ban.MaBan == maBanChon ? 4 : 0;
                b.Click += (s, e) =>
                {
                    maBanChon = ((BanBidaDTO)((Button)s).Tag).MaBan;
                    foreach (Button x in soDo.Controls)
                        x.FlatAppearance.BorderSize = ((BanBidaDTO)x.Tag).MaBan == maBanChon ? 4 : 0;
                    UI.Chay(HienChiTiet);
                };
                soDo.Controls.Add(b);
            }
            soDo.ResumeLayout();
            CapNhatDongHo();
        }

        private string ThoiGianChoi(HoaDonDTO hd)
        {
            var t = DateTime.Now + lechGio - hd.GioBatDau;
            if (t < TimeSpan.Zero) t = TimeSpan.Zero;
            return string.Format("{0:00}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);
        }

        private void CapNhatDongHo()
        {
            foreach (Button b in soDo.Controls)
            {
                var ban = (BanBidaDTO)b.Tag;
                HoaDonDTO hd;
                string them = dsMo.TryGetValue(ban.MaBan, out hd) ? "\n⏱ " + ThoiGianChoi(hd) : "";
                b.Text = ban.TenBan + "\n" + ban.TrangThai + "\n" + ban.GiaTheoGio.ToString("N0") + " đ/giờ" + them;
            }
        }

        private void HienChiTiet()
        {
            var ban = dsBan.FirstOrDefault(b => b.MaBan == maBanChon);
            HoaDonDTO hd = null;
            if (ban != null) dsMo.TryGetValue(ban.MaBan, out hd);

            btnMo.Enabled = ban != null && ban.TrangThai == TrangThaiBan.Trong;
            btnBaoTri.Enabled = ban != null && ban.TrangThai != TrangThaiBan.DangChoi;
            btnChuyen.Enabled = btnThem.Enabled = btnGiam.Enabled = btnXoa.Enabled = btnThanhToan.Enabled = hd != null;

            lblThongTin.Text = ban == null ? "Chọn một bàn trên sơ đồ."
                : ban.TenBan + " - " + ban.LoaiBan + "\nTrạng thái: " + ban.TrangThai
                  + (hd == null ? "" : "\nHĐ #" + hd.MaHD + " - Bắt đầu: " + hd.GioBatDau.ToString("HH:mm dd/MM"));

            var dt = hd == null ? null : hdBUS.LayChiTiet(hd.MaHD);
            grid.DataSource = dt;
            decimal tong = dt == null ? 0 : dt.Rows.Cast<DataRow>().Sum(r => (decimal)r["ThanhTien"]);
            lblTong.Text = "Tiền dịch vụ: " + tong.ToString("N0") + " đ";
        }

        private void ThemMon()
        {
            if (cboMon.SelectedValue == null) throw new InvalidOperationException("Hãy chọn dịch vụ.");
            hdBUS.ThemMon(HoaDonChon().MaHD, (int)cboMon.SelectedValue, (int)numSL.Value);
        }

        private void BotMon(int soLuong)
        {
            var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) throw new InvalidOperationException("Hãy chọn món trong bảng.");
            hdBUS.GiamMon(HoaDonChon().MaHD, (int)row["MaDV"], soLuong);
        }

        private void ChuyenBan()
        {
            ThucHien(() =>
            {
                var hd = HoaDonChon();
                var trong = dsBan.Where(b => b.TrangThai == TrangThaiBan.Trong).ToList();
                if (trong.Count == 0) throw new InvalidOperationException("Không còn bàn trống.");
                using (var f = new Form { Text = "Chuyển đến bàn", ClientSize = new Size(300, 100), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
                {
                    var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = trong, Left = 20, Top = 20, Width = 260 };
                    var ok = new Button { Text = "Chuyển", DialogResult = DialogResult.OK, Left = 190, Top = 60, Width = 90 };
                    f.Controls.Add(cbo);
                    f.Controls.Add(ok);
                    f.AcceptButton = ok;
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                    int moi = ((BanBidaDTO)cbo.SelectedItem).MaBan;
                    hdBUS.ChuyenBan(hd.MaHD, hd.MaBan, moi);
                    maBanChon = moi;
                }
            });
        }

        private void ThanhToan()
        {
            ThucHien(() =>
            {
                var ban = BanChon();
                var hd = hdBUS.TamTinh(HoaDonChon(), ban.GiaTheoGio);
                using (var f = new frmThanhToan(ban, hd, hdBUS.LayChiTiet(hd.MaHD)))
                    f.ShowDialog(this);
            });
        }
    }
}
