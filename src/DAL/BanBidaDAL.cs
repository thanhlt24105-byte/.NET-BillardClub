using System;
using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> LayTatCa()
        {
            var list = new List<BanBidaDTO>();
            foreach (DataRow r in DBConnection.Query("SELECT * FROM BanBida ORDER BY MaBan").Rows)
                list.Add(new BanBidaDTO
                {
                    MaBan = (int)r["MaBan"],
                    TenBan = (string)r["TenBan"],
                    LoaiBan = r["LoaiBan"] as string,
                    GiaTheoGio = (decimal)r["GiaTheoGio"],
                    TrangThai = (string)r["TrangThai"]
                });
            return list;
        }

        public void DoiTrangThai(int maBan, string tu, string sang)
        {
            DBConnection.InTransaction((cn, tran) =>
            {
                int n = DBConnection.Command(cn, tran,
                    "UPDATE BanBida SET TrangThai=@sang WHERE MaBan=@ma AND TrangThai=@tu",
                    DBConnection.P("@sang", sang), DBConnection.P("@tu", tu),
                    DBConnection.P("@ma", maBan)).ExecuteNonQuery();
                if (n != 1) throw new InvalidOperationException("Trạng thái bàn đã thay đổi, hãy làm mới.");
            });
        }
    }
}
