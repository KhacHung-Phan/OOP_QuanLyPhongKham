using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyPhongKham.GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            CauHinhGiaoDienCoGian();
        }

        private void CauHinhGiaoDienCoGian()
        {
            MinimumSize = new Size(700, 470);
            Resize += (sender, args) => CanhGiuaMenu();
            CanhGiuaMenu();
        }

        private void CanhGiuaMenu()
        {
            int buttonWidth = 250;
            int buttonHeight = 45;
            int gap = 15;
            int totalHeight = lblTieuDe.Height + 30 + buttonHeight * 5 + gap * 4;
            int top = Math.Max(30, (ClientSize.Height - totalHeight) / 2);
            int buttonLeft = Math.Max(20, (ClientSize.Width - buttonWidth) / 2);

            lblTieuDe.Location = new Point(
                Math.Max(20, (ClientSize.Width - lblTieuDe.Width) / 2),
                top);

            int firstButtonTop = lblTieuDe.Bottom + 30;
            btnBenhNhan.Location = new Point(buttonLeft, firstButtonTop);
            btnBacSi.Location = new Point(buttonLeft, firstButtonTop + (buttonHeight + gap));
            btnDatLich.Location = new Point(buttonLeft, firstButtonTop + (buttonHeight + gap) * 2);
            btnPhieuKham.Location = new Point(buttonLeft, firstButtonTop + (buttonHeight + gap) * 3);
            btnTimKiem.Location = new Point(buttonLeft, firstButtonTop + (buttonHeight + gap) * 4);

            btnBenhNhan.Size = new Size(buttonWidth, buttonHeight);
            btnBacSi.Size = new Size(buttonWidth, buttonHeight);
            btnDatLich.Size = new Size(buttonWidth, buttonHeight);
            btnPhieuKham.Size = new Size(buttonWidth, buttonHeight);
            btnTimKiem.Size = new Size(buttonWidth, buttonHeight);
        }

        private void btnBenhNhan_Click(object sender, EventArgs e)
        {
            BenhNhanForm form = new BenhNhanForm();
            form.ShowDialog();
        }

        private void btnBacSi_Click(object sender, EventArgs e)
        {
            BacSiForm form = new BacSiForm();
            form.ShowDialog();
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            DatLichForm form = new DatLichForm();
            form.ShowDialog();
        }

        private void btnPhieuKham_Click(object sender, EventArgs e)
        {
            PhieuKhamForm form = new PhieuKhamForm();
            form.ShowDialog();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemForm form = new TimKiemForm();
            form.ShowDialog();
        }
    }
}
