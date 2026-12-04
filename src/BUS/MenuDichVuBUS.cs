using System;
using System.Data;
using DAL;

namespace BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL dal = new MenuDichVuDAL();

        public DataTable LayTatCa() { return dal.LayTatCa(); }

        public void Luu(DataTable dt)
        {
            foreach (DataRow r in dt.Rows)
            {
                if (r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) continue;
                if (string.IsNullOrWhiteSpace(r["TenDV"] as string))
                    throw new ArgumentException("Tên dịch vụ không được để trống.");
                if (r["DonGia"] == DBNull.Value || (decimal)r["DonGia"] < 0)
                    throw new ArgumentException("Đơn giá phải từ 0 trở lên.");
                if (r["TonKho"] == DBNull.Value || (int)r["TonKho"] < 0)
                    throw new ArgumentException("Tồn kho phải từ 0 trở lên.");
            }
            dal.Luu(dt);
        }
    }
}
