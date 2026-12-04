using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL dal = new BanBidaDAL();

        public List<BanBidaDTO> LayTatCa() { return dal.LayTatCa(); }

        public void DoiBaoTri(BanBidaDTO ban)
        {
            if (ban.TrangThai == TrangThaiBan.DangChoi)
                throw new InvalidOperationException("Bàn đang chơi, không thể chuyển bảo trì.");
            string sang = ban.TrangThai == TrangThaiBan.BaoTri ? TrangThaiBan.Trong : TrangThaiBan.BaoTri;
            dal.DoiTrangThai(ban.MaBan, ban.TrangThai, sang);
        }
    }
}
