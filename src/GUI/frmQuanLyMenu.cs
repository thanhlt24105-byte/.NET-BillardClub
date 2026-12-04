using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;

namespace GUI
{
    public class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS bus = new MenuDichVuBUS();
        private readonly DataGridView grid = UI.Luoi();
        private DataTable data;

        public frmQuanLyMenu()
        {
            Text = "Quản lý menu dịch vụ (sửa trực tiếp trên bảng, chọn dòng + Delete để xóa)";
            Font = new Font("Segoe UI", 9.5f);
            Size = new Size(750, 500);
            StartPosition = FormStartPosition.CenterParent;

            grid.ReadOnly = false;
            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
            UI.Cot(grid, "MaDV", "Mã");
            grid.Columns["MaDV"].ReadOnly = true;
            UI.Cot(grid, "TenDV", "Tên dịch vụ");
            var loai = new DataGridViewComboBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Loại" };
            loai.Items.AddRange("Đồ uống", "Đồ ăn", "Phụ kiện");
            grid.Columns.Add(loai);
            UI.Cot(grid, "DonGia", "Đơn giá", "N0");
            UI.Cot(grid, "TonKho", "Tồn kho");
            grid.DataError += (s, e) => { MessageBox.Show("Giá trị nhập không hợp lệ."); e.ThrowException = false; };

            Controls.Add(grid);
            Controls.Add(UI.Hang(DockStyle.Bottom,
                UI.Nut("Lưu thay đổi", (s, e) => UI.Chay(() =>
                {
                    Validate();
                    grid.EndEdit();
                    BindingContext[data].EndCurrentEdit();
                    bus.Luu(data);
                    Tai();
                    MessageBox.Show("Đã lưu.");
                })),
                UI.Nut("Tải lại", (s, e) => UI.Chay(Tai))));
            Load += (s, e) => UI.Chay(Tai);
        }

        private void Tai()
        {
            data = bus.LayTatCa();
            data.Columns["TonKho"].DefaultValue = 0;
            data.Columns["LoaiDV"].DefaultValue = "Đồ uống";
            grid.DataSource = data;
        }
    }
}
