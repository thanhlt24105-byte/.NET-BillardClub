using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    internal static class UI
    {
        public static void Chay(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static Button Nut(string text, EventHandler click)
        {
            var b = new Button { Text = text, AutoSize = true, MinimumSize = new Size(90, 32) };
            b.Click += click;
            return b;
        }

        public static DataGridView Luoi()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AutoGenerateColumns = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
            };
        }

        public static void Cot(DataGridView g, string field, string header, string format = null)
        {
            var c = new DataGridViewTextBoxColumn { Name = field, DataPropertyName = field, HeaderText = header };
            if (format != null) c.DefaultCellStyle.Format = format;
            g.Columns.Add(c);
        }

        public static FlowLayoutPanel Hang(DockStyle dock, params Control[] controls)
        {
            var p = new FlowLayoutPanel { Dock = dock, AutoSize = true, Padding = new Padding(4) };
            p.Controls.AddRange(controls);
            return p;
        }

        public static Label Nhan(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(6, 8, 3, 3) };
        }
    }
}
