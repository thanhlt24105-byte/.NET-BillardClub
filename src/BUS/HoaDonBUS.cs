using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();

        public DateTime GioMayChu() { return dal.GioMayChu(); }
        public List<HoaDonDTO> LayHoaDonDangMo() { return dal.LayHoaDonDangMo(); }
        public DataTable LayChiTiet(int maHD) { return dal.LayChiTiet(maHD); }
        public void MoBan(int maBan) { dal.MoBan(maBan); }

        public void ChuyenBan(int maHD, int banCu, int banMoi)
        {
            if (banCu == banMoi) throw new ArgumentException("Hãy chọn bàn khác.");
            dal.ChuyenBan(maHD, banCu, banMoi);
        }

        public void ThemMon(int maHD, int maDV, int soLuong)
        {
            if (soLuong <= 0) throw new ArgumentException("Số lượng phải lớn hơn 0.");
            dal.ThemMon(new ChiTietHoaDonDTO { MaHD = maHD, MaDV = maDV, SoLuong = soLuong });
        }

        public void GiamMon(int maHD, int maDV, int soLuong)
        {
            if (soLuong <= 0) throw new ArgumentException("Số lượng phải lớn hơn 0.");
            dal.GiamMon(maHD, maDV, soLuong);
        }

        // App.config: CheDoTinhGio = "Block15" (mặc định) hoặc "Phut"
        public static decimal TinhSoGio(TimeSpan thoiGian)
        {
            double phut = Math.Max(0, thoiGian.TotalMinutes);
            if (ConfigurationManager.AppSettings["CheDoTinhGio"] == "Phut")
                return (decimal)Math.Ceiling(phut) / 60m;
            int block = Math.Max(1, (int)Math.Ceiling(phut / 15.0));
            return block * 0.25m;
        }

        public HoaDonDTO TamTinh(HoaDonDTO mo, decimal giaTheoGio)
        {
            DateTime ketThuc = dal.GioMayChu();
            decimal tienDV = 0;
            foreach (DataRow r in dal.LayChiTiet(mo.MaHD).Rows) tienDV += (decimal)r["ThanhTien"];
            return new HoaDonDTO
            {
                MaHD = mo.MaHD,
                MaBan = mo.MaBan,
                GioBatDau = mo.GioBatDau,
                GioKetThuc = ketThuc,
                TienGioChoi = Math.Round(TinhSoGio(ketThuc - mo.GioBatDau) * giaTheoGio, 0, MidpointRounding.AwayFromZero),
                TienDichVu = tienDV
            };
        }

        public void ThanhToan(HoaDonDTO hd)
        {
            if (hd.GioKetThuc == null) throw new ArgumentException("Thiếu giờ kết thúc.");
            if (hd.GiamGia < 0 || hd.TongTien < 0)
                throw new ArgumentException("Giảm giá không hợp lệ.");
            dal.ThanhToan(hd);
        }
    }
}
