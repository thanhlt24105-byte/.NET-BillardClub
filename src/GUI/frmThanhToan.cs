using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmThanhToan : Form
    {
        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hd, DataTable chiTiet)
        {
            Text = "Thanh toán - " + ban.TenBan;
            Font = new Font("Segoe UI", 10);
            ClientSize = new Size(520, 520);
            StartPosition = FormStartPosition.CenterParent;

            var grid = UI.Luoi();
            UI.Cot(grid, "TenDV", "Dịch vụ");
            UI.Cot(grid, "SoLuong", "SL");
            UI.Cot(grid, "DonGia", "Đơn giá", "N0");
            UI.Cot(grid, "ThanhTien", "Thành tiền", "N0");
            grid.DataSource = chiTiet;

            var thoiGian = hd.GioKetThuc.Value - hd.GioBatDau;
            var info = new Label
            {
                Dock = DockStyle.Top, Height = 150, Padding = new Padding(10),
                Text = string.Format(
                    "Hóa đơn #{0}\nBắt đầu: {1:dd/MM HH:mm:ss}\nKết thúc: {2:dd/MM HH:mm:ss}\n" +
                    "Thời gian: {3:N0} phút → tính {4:N2} giờ x {5:N0} đ\nTiền giờ: {6:N0} đ\nTiền dịch vụ: {7:N0} đ",
                    hd.MaHD, hd.GioBatDau, hd.GioKetThuc.Value, Math.Floor(thoiGian.TotalMinutes),
                    HoaDonBUS.TinhSoGio(thoiGian), ban.GiaTheoGio, hd.TienGioChoi, hd.TienDichVu)
            };

            var numGiam = new NumericUpDown
            {
                Maximum = hd.TienGioChoi + hd.TienDichVu, ThousandsSeparator = true, Increment = 5000, Width = 150
            };
            var lblTong = new Label { Dock = DockStyle.Bottom, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkRed, TextAlign = ContentAlignment.MiddleCenter };
            Action capNhat = () =>
            {
                hd.GiamGia = numGiam.Value;
                lblTong.Text = "TỔNG PHẢI TRẢ: " + hd.TongTien.ToString("N0") + " đ";
            };
            numGiam.ValueChanged += (s, e) => capNhat();
            capNhat();

            var ok = UI.Nut("Xác nhận thanh toán", (s, e) => UI.Chay(() =>
            {
                capNhat();
                new HoaDonBUS().ThanhToan(hd);
                MessageBox.Show("Thanh toán thành công.");
                DialogResult = DialogResult.OK;
            }));
            var huy = UI.Nut("Hủy", (s, e) => Close());

            Controls.Add(grid);
            Controls.Add(info);
            Controls.Add(UI.Hang(DockStyle.Bottom, UI.Nhan("Giảm giá (đ):"), numGiam));
            Controls.Add(lblTong);
            Controls.Add(UI.Hang(DockStyle.Bottom, ok, huy));
        }
    }
}
