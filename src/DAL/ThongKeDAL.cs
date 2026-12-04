using System;
using System.Data;

namespace DAL
{
    public class ThongKeDAL
    {
        // Khoảng thời gian: [tu, den)
        private static DataTable Q(string sql, DateTime tu, DateTime den)
        {
            return DBConnection.Query(sql, DBConnection.P("@tu", tu), DBConnection.P("@den", den));
        }

        public DataTable DoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            return Q(@"SELECT CAST(GioKetThuc AS date) AS Ngay, COUNT(*) AS SoHoaDon,
                         SUM(TienGioChoi) AS TienGio, SUM(TienDichVu) AS TienDichVu, SUM(GiamGia) AS GiamGia,
                         SUM(TienGioChoi+TienDichVu-GiamGia) AS TongDoanhThu
                       FROM HoaDon WHERE TrangThai=1 AND GioKetThuc>=@tu AND GioKetThuc<@den
                       GROUP BY CAST(GioKetThuc AS date) ORDER BY Ngay", tu, den);
        }

        public DataTable HieuSuatBan(DateTime tu, DateTime den)
        {
            return Q(@"SELECT b.MaBan, b.TenBan, b.LoaiBan,
                         CAST(ISNULL(SUM(DATEDIFF(MINUTE,h.GioBatDau,h.GioKetThuc)),0)/60.0 AS decimal(10,2)) AS TongGio,
                         ISNULL(SUM(h.TienGioChoi+h.TienDichVu-h.GiamGia),0) AS DoanhThu
                       FROM BanBida b LEFT JOIN HoaDon h
                         ON h.MaBan=b.MaBan AND h.TrangThai=1 AND h.GioKetThuc>=@tu AND h.GioKetThuc<@den
                       GROUP BY b.MaBan, b.TenBan, b.LoaiBan ORDER BY DoanhThu DESC", tu, den);
        }

        public DataTable KhungGio(DateTime tu, DateTime den)
        {
            return Q(@"SELECT k.KhungGio, COUNT(h.MaHD) AS SoHoaDon
                       FROM (VALUES (N'Sáng (08h-12h)',8,12), (N'Chiều (12h-18h)',12,18),
                                    (N'Tối (18h-24h)',18,24), (N'Khác (00h-08h)',0,8)) k(KhungGio,Dau,Cuoi)
                       LEFT JOIN HoaDon h ON DATEPART(HOUR,h.GioBatDau)>=k.Dau AND DATEPART(HOUR,h.GioBatDau)<k.Cuoi
                         AND h.GioBatDau>=@tu AND h.GioBatDau<@den
                       GROUP BY k.KhungGio, k.Dau
                       ORDER BY CASE WHEN k.Dau=0 THEN 99 ELSE k.Dau END", tu, den);
        }

        public DataTable TopDichVu(DateTime tu, DateTime den)
        {
            return Q(@"SELECT TOP 5 m.TenDV, SUM(c.SoLuong) AS SoLuongBan, SUM(c.SoLuong*c.DonGia) AS DoanhThu
                       FROM ChiTietHoaDon c JOIN HoaDon h ON h.MaHD=c.MaHD JOIN MenuDichVu m ON m.MaDV=c.MaDV
                       WHERE h.TrangThai=1 AND h.GioKetThuc>=@tu AND h.GioKetThuc<@den
                       GROUP BY m.MaDV, m.TenDV ORDER BY SoLuongBan DESC, DoanhThu DESC", tu, den);
        }

        public DataTable SapHetHang()
        {
            return DBConnection.Query(@"SELECT MaDV, TenDV, LoaiDV, TonKho FROM MenuDichVu
                       WHERE LoaiDV IN (N'Đồ ăn',N'Đồ uống') AND TonKho<=10 ORDER BY TonKho");
        }
    }
}
