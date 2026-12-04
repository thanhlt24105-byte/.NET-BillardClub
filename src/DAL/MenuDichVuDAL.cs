using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class MenuDichVuDAL
    {
        private const string Sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu";

        public DataTable LayTatCa()
        {
            return DBConnection.Query(Sql + " ORDER BY MaDV");
        }

        // Ghi các dòng thêm/sửa/xóa trong DataTable xuống CSDL
        public void Luu(DataTable dt)
        {
            using (var cn = DBConnection.Create())
            using (var da = new SqlDataAdapter(Sql, cn))
            using (new SqlCommandBuilder(da))
            {
                da.Update(dt);
            }
        }
    }
}
