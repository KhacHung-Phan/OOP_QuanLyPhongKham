using System;
using System.Windows.Forms;

namespace QuanLyPhongKham.GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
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