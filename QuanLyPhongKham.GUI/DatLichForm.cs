using System;
using System.Data;
using System.Windows.Forms;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.GUI
{
    public partial class DatLichForm : Form
    {
        private readonly LichKhamRepository lichKhamRepository = new LichKhamRepository();

        public DatLichForm()
        {
            InitializeComponent();
        }

        private void DatLichForm_Load(object sender, EventArgs e)
        {
            LoadBenhNhan();
            LoadBacSi();
            LoadLichKham();

            txtTrangThai.Text = "Chờ khám";

            dtpNgayGioKham.Format = DateTimePickerFormat.Custom;
            dtpNgayGioKham.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayGioKham.ShowUpDown = true;
        }

        private void LoadBenhNhan()
        {
            DataTable dt = lichKhamRepository.GetAllBenhNhan();

            cboBenhNhan.DataSource = dt;
            cboBenhNhan.DisplayMember = "Ten";
            cboBenhNhan.ValueMember = "MaBN";
            cboBenhNhan.SelectedIndex = -1;
        }

        private void LoadBacSi()
        {
            DataTable dt = lichKhamRepository.GetAllBacSi();

            cboBacSi.DataSource = dt;
            cboBacSi.DisplayMember = "Ten";
            cboBacSi.ValueMember = "MaBS";
            cboBacSi.SelectedIndex = -1;
        }

        private void LoadLichKham()
        {
            dgvLichKham.DataSource = lichKhamRepository.GetAllLichKham();

            dgvLichKham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichKham.ReadOnly = true;
            dgvLichKham.AllowUserToAddRows = false;
            dgvLichKham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboBenhNhan.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân.");
                    return;
                }

                if (cboBacSi.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn bác sĩ.");
                    return;
                }

                int maBN = Convert.ToInt32(cboBenhNhan.SelectedValue);
                int maBS = Convert.ToInt32(cboBacSi.SelectedValue);

                DateTime ngayKham = dtpNgayGioKham.Value.Date;
                TimeSpan gioKham = dtpNgayGioKham.Value.TimeOfDay;

                string trangThai = txtTrangThai.Text.Trim();

                if (string.IsNullOrWhiteSpace(trangThai))
                {
                    trangThai = "Chờ khám";
                }

                bool biTrung = lichKhamRepository.IsTrungLich(maBS, ngayKham, gioKham);

                if (biTrung)
                {
                    MessageBox.Show("Bác sĩ đã có lịch khám vào thời gian này. Vui lòng chọn thời gian khác.");
                    return;
                }

                int result = lichKhamRepository.AddLichKham(maBN, maBS, ngayKham, gioKham, trangThai);

                if (result > 0)
                {
                    MessageBox.Show("Đặt lịch khám thành công.");
                    LoadLichKham();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Đặt lịch khám thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lịch khám: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            cboBenhNhan.SelectedIndex = -1;
            cboBacSi.SelectedIndex = -1;
            dtpNgayGioKham.Value = DateTime.Now;
            txtTrangThai.Text = "Chờ khám";
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Không cần xử lý gì ở đây
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không cần xử lý gì
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Không cần xử lý gì
        }

    }
}