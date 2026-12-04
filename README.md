# Hệ thống quản lý CLB Bida (BilliardsClub) - Bài 6.8

Tên : Lê Trí Thành
MSSV: 24810310257

## Báo cáo tổng kết
- WinForms (.NET Framework 4.8), SQL Server, kiến trúc 3 tầng: DTO - DAL - BUS - GUI.
- Sơ đồ bàn động, đếm giờ bằng Timer; mở bàn, chuyển bàn, bảo trì.
- Gọi dịch vụ bằng SqlDataAdapter + DataTable, kiểm tra tồn kho.
- Thanh toán bằng SqlTransaction (chốt hóa đơn, trừ kho, trả bàn).
- Báo cáo doanh thu, hiệu suất bàn, khung giờ, top dịch vụ, cảnh báo tồn kho, xuất CSV.

Quy ước: giờ kết thúc lấy từ GETDATE() lúc mở hộp thoại thanh toán, để số tiền khách xem khớp số tiền lưu.

## Ảnh chụp màn hình

## Video demo

