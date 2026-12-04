using System;
using System.Data;
using System.IO;
using System.Text;
using DAL;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        private static void KiemTra(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date) throw new ArgumentException("'Từ ngày' phải trước hoặc bằng 'Đến ngày'.");
        }

        public DataTable DoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            KiemTra(tu, den);
            return dal.DoanhThuTheoNgay(tu.Date, den.Date.AddDays(1));
        }

        public DataTable HieuSuatBan(DateTime tu, DateTime den) { return dal.HieuSuatBan(tu.Date, den.Date.AddDays(1)); }
        public DataTable KhungGio(DateTime tu, DateTime den) { return dal.KhungGio(tu.Date, den.Date.AddDays(1)); }
        public DataTable TopDichVu(DateTime tu, DateTime den) { return dal.TopDichVu(tu.Date, den.Date.AddDays(1)); }
        public DataTable SapHetHang() { return dal.SapHetHang(); }

        public void XuatCsvNhapHang(DataTable dt, string path)
        {
            var sb = new StringBuilder("Mã DV,Tên dịch vụ,Loại,Tồn kho\r\n");
            foreach (DataRow r in dt.Rows)
                sb.AppendFormat("{0},\"{1}\",\"{2}\",{3}\r\n", r["MaDV"],
                    r["TenDV"].ToString().Replace("\"", "\"\""), r["LoaiDV"], r["TonKho"]);
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true)); // BOM để Excel đọc đúng tiếng Việt
        }
    }
}
