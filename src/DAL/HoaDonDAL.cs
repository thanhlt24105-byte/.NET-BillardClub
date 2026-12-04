using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        private static SqlParameter P(string n, object v) { return DBConnection.P(n, v); }

        private static SqlCommand Cmd(SqlConnection cn, SqlTransaction t, string sql, params SqlParameter[] ps)
        {
            return DBConnection.Command(cn, t, sql, ps);
        }

        public DateTime GioMayChu()
        {
            return (DateTime)DBConnection.Query("SELECT GETDATE()").Rows[0][0];
        }

        public List<HoaDonDTO> LayHoaDonDangMo()
        {
            var list = new List<HoaDonDTO>();
            foreach (DataRow r in DBConnection.Query("SELECT MaHD, MaBan, GioBatDau FROM HoaDon WHERE TrangThai=0").Rows)
                list.Add(new HoaDonDTO { MaHD = (int)r["MaHD"], MaBan = (int)r["MaBan"], GioBatDau = (DateTime)r["GioBatDau"] });
            return list;
        }

        public DataTable LayChiTiet(int maHD)
        {
            return DBConnection.Query(
                @"SELECT c.MaDV, m.TenDV, c.SoLuong, c.DonGia, c.SoLuong*c.DonGia AS ThanhTien
                  FROM ChiTietHoaDon c JOIN MenuDichVu m ON m.MaDV=c.MaDV
                  WHERE c.MaHD=@hd ORDER BY m.TenDV", P("@hd", maHD));
        }

        public void MoBan(int maBan)
        {
            DBConnection.InTransaction((cn, t) =>
            {
                int n = Cmd(cn, t, "UPDATE BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@ban AND TrangThai=N'Trống'",
                    P("@ban", maBan)).ExecuteNonQuery();
                if (n != 1) throw new InvalidOperationException("Chỉ mở được bàn đang trống.");
                Cmd(cn, t, "INSERT INTO HoaDon(MaBan, GioBatDau, TrangThai) VALUES(@ban, GETDATE(), 0)",
                    P("@ban", maBan)).ExecuteNonQuery();
            });
        }

        public void ChuyenBan(int maHD, int banCu, int banMoi)
        {
            DBConnection.InTransaction((cn, t) =>
            {
                if (Cmd(cn, t, "UPDATE BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@moi AND TrangThai=N'Trống'",
                        P("@moi", banMoi)).ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Bàn đích không còn trống.");
                if (Cmd(cn, t, "UPDATE HoaDon SET MaBan=@moi WHERE MaHD=@hd AND MaBan=@cu AND TrangThai=0",
                        P("@moi", banMoi), P("@hd", maHD), P("@cu", banCu)).ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Hóa đơn đã thay đổi, hãy làm mới.");
                Cmd(cn, t, "UPDATE BanBida SET TrangThai=N'Trống' WHERE MaBan=@cu", P("@cu", banCu)).ExecuteNonQuery();
            });
        }

        private static void KiemTraDangMo(SqlConnection cn, SqlTransaction t, int maHD)
        {
            var n = (int)Cmd(cn, t, "SELECT COUNT(*) FROM HoaDon WHERE MaHD=@hd AND TrangThai=0", P("@hd", maHD)).ExecuteScalar();
            if (n != 1) throw new InvalidOperationException("Hóa đơn không còn mở.");
        }

        public void ThemMon(ChiTietHoaDonDTO ct)
        {
            DBConnection.InTransaction((cn, t) =>
            {
                KiemTraDangMo(cn, t, ct.MaHD);

                string loai;
                int tonKho;
                decimal donGia;
                using (var r = Cmd(cn, t, "SELECT LoaiDV, TonKho, DonGia FROM MenuDichVu WHERE MaDV=@dv",
                           P("@dv", ct.MaDV)).ExecuteReader())
                {
                    if (!r.Read()) throw new InvalidOperationException("Không tìm thấy dịch vụ.");
                    loai = r["LoaiDV"] as string;
                    tonKho = (int)r["TonKho"];
                    donGia = (decimal)r["DonGia"];
                }

                if (loai == "Đồ ăn" || loai == "Đồ uống")
                {
                    // Tính cả số lượng đang nằm trong các hóa đơn chưa thanh toán (chưa trừ kho)
                    var dangGiu = (int)Cmd(cn, t,
                        @"SELECT ISNULL(SUM(c.SoLuong),0) FROM ChiTietHoaDon c
                          JOIN HoaDon h ON h.MaHD=c.MaHD WHERE h.TrangThai=0 AND c.MaDV=@dv",
                        P("@dv", ct.MaDV)).ExecuteScalar();
                    if ((long)dangGiu + ct.SoLuong > tonKho)
                        throw new InvalidOperationException("Vượt quá tồn kho. Còn có thể gọi: " + Math.Max(0, tonKho - dangGiu));
                }

                // Có rồi thì cộng dồn, chưa có thì thêm mới
                int n = Cmd(cn, t, "UPDATE ChiTietHoaDon SET SoLuong=SoLuong+@sl WHERE MaHD=@hd AND MaDV=@dv",
                    P("@sl", ct.SoLuong), P("@hd", ct.MaHD), P("@dv", ct.MaDV)).ExecuteNonQuery();
                if (n == 0)
                    Cmd(cn, t, "INSERT INTO ChiTietHoaDon(MaHD, MaDV, SoLuong, DonGia) VALUES(@hd, @dv, @sl, @gia)",
                        P("@hd", ct.MaHD), P("@dv", ct.MaDV), P("@sl", ct.SoLuong), P("@gia", donGia)).ExecuteNonQuery();
            });
        }

        public void GiamMon(int maHD, int maDV, int soLuong)
        {
            DBConnection.InTransaction((cn, t) =>
            {
                KiemTraDangMo(cn, t, maHD);
                int n = Cmd(cn, t, "DELETE FROM ChiTietHoaDon WHERE MaHD=@hd AND MaDV=@dv AND SoLuong<=@sl",
                    P("@hd", maHD), P("@dv", maDV), P("@sl", soLuong)).ExecuteNonQuery();
                if (n == 0)
                    Cmd(cn, t, "UPDATE ChiTietHoaDon SET SoLuong=SoLuong-@sl WHERE MaHD=@hd AND MaDV=@dv",
                        P("@hd", maHD), P("@dv", maDV), P("@sl", soLuong)).ExecuteNonQuery();
            });
        }

        public void ThanhToan(HoaDonDTO hd)
        {
            DBConnection.InTransaction((cn, t) =>
            {
                var tienDV = (decimal)Cmd(cn, t,
                    "SELECT CAST(ISNULL(SUM(SoLuong*DonGia),0) AS decimal(18,2)) FROM ChiTietHoaDon WHERE MaHD=@hd",
                    P("@hd", hd.MaHD)).ExecuteScalar();
                if (tienDV != hd.TienDichVu)
                    throw new InvalidOperationException("Dịch vụ đã thay đổi, hãy tính tiền lại.");

                // 1. Chốt hóa đơn
                if (Cmd(cn, t, @"UPDATE HoaDon SET GioKetThuc=@kt, TienGioChoi=@gio, TienDichVu=@dv,
                                 GiamGia=@giam, TrangThai=1 WHERE MaHD=@hd AND MaBan=@ban AND TrangThai=0",
                        P("@kt", hd.GioKetThuc.Value), P("@gio", hd.TienGioChoi), P("@dv", hd.TienDichVu),
                        P("@giam", hd.GiamGia), P("@hd", hd.MaHD), P("@ban", hd.MaBan)).ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Hóa đơn đã thanh toán hoặc đã chuyển bàn.");

                // 2. Trừ tồn kho, bỏ qua Phụ kiện
                var mon = new List<ChiTietHoaDonDTO>();
                using (var r = Cmd(cn, t, @"SELECT c.MaDV, c.SoLuong FROM ChiTietHoaDon c
                           JOIN MenuDichVu m ON m.MaDV=c.MaDV
                           WHERE c.MaHD=@hd AND ISNULL(m.LoaiDV,N'')<>N'Phụ kiện'", P("@hd", hd.MaHD)).ExecuteReader())
                {
                    while (r.Read())
                        mon.Add(new ChiTietHoaDonDTO { MaDV = (int)r["MaDV"], SoLuong = (int)r["SoLuong"] });
                }
                foreach (var m in mon)
                    if (Cmd(cn, t, "UPDATE MenuDichVu SET TonKho=TonKho-@sl WHERE MaDV=@dv AND TonKho>=@sl",
                            P("@sl", m.SoLuong), P("@dv", m.MaDV)).ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Không đủ tồn kho cho dịch vụ mã " + m.MaDV);

                // 3. Trả bàn. Bước 4 (Commit/Rollback) nằm trong DBConnection.InTransaction
                Cmd(cn, t, "UPDATE BanBida SET TrangThai=N'Trống' WHERE MaBan=@ban", P("@ban", hd.MaBan)).ExecuteNonQuery();
            });
        }
    }
}
