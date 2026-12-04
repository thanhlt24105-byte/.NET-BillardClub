namespace DTO
{
    public static class TrangThaiBan
    {
        public const string Trong = "Trống";
        public const string DangChoi = "Đang chơi";
        public const string BaoTri = "Bảo trì";
    }

    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }
        public override string ToString() { return TenBan; }
    }
}
