using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.GUI
{
    public partial class BenhNhanForm : Form
    {
        private readonly BenhNhanRepository benhNhanRepository = new BenhNhanRepository();

        private bool dangSua = false;

        public BenhNhanForm()
        {
            InitializeComponent();
            GanSuKien();
            CauHinhGiaoDienCoGian();
        }

        private void GanSuKien()
        {
            Load += BenhNhanForm_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
        }

        private void BenhNhanForm_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            CauHinhNgaySinh();
            CauHinhDataGridView();
            LoadDanhSachBenhNhan();
            LamMoiForm();
        }

        private void KhoiTaoComboBox()
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CauHinhDataGridView()
        {
            dgvBenhNhan.AutoGenerateColumns = true;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.AllowUserToResizeRows = false;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhan.BackgroundColor = SystemColors.Window;
            dgvBenhNhan.RowHeadersWidth = 36;
        }

        private void LoadDanhSachBenhNhan()
        {
            try
            {
                DataTable dataTable = benhNhanRepository.GetAll();
                dgvBenhNhan.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoaNhapLieu()
        {
            txtMaBN.ReadOnly = true;
            txtTen.ReadOnly = true;
            txtDiaChi.ReadOnly = true;
            txtSoDienThoai.ReadOnly = true;

            dtpNgaySinh.Enabled = false;
            cboGioiTinh.Enabled = false;
        }

        private void MoNhapLieu()
        {
            txtMaBN.ReadOnly = true; // Mã BN luôn khóa, không cho sửa
            txtTen.ReadOnly = false;
            txtDiaChi.ReadOnly = false;
            txtSoDienThoai.ReadOnly = false;

            dtpNgaySinh.Enabled = true;
            cboGioiTinh.Enabled = true;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân.");
                txtTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                txtSoDienThoai.Focus();
                return false;
            }

            if (dtpNgaySinh.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ngày sinh phải nhỏ hơn hoặc bằng thời điểm hiện tại.");
                dtpNgaySinh.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                int soDong = benhNhanRepository.Add(
                    txtTen.Text.Trim(),
                    dtpNgaySinh.Value.Date,
                    cboGioiTinh.Text,
                    txtDiaChi.Text.Trim(),
                    txtSoDienThoai.Text.Trim()
                );

                if (soDong > 0)
                {
                    MessageBox.Show("Thêm bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBN.Text))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần sửa.");
                return;
            }

            if (!dangSua)
            {
                dangSua = true;
                MoNhapLieu();
                btnSua.Text = "Lưu sửa";
                txtTen.Focus();
                return;
            }

            if (!KiemTraDuLieu()) return;

            try
            {
                int maBN = int.Parse(txtMaBN.Text);

                int soDong = benhNhanRepository.Update(
                    maBN,
                    txtTen.Text.Trim(),
                    dtpNgaySinh.Value.Date,
                    cboGioiTinh.Text,
                    txtDiaChi.Text.Trim(),
                    txtSoDienThoai.Text.Trim()
                );

                if (soDong > 0)
                {
                    MessageBox.Show("Sửa bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();

                    dangSua = false;
                    btnSua.Text = "Sửa";
                    KhoaNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBN.Text))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa bệnh nhân này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No) return;

            try
            {
                int maBN = int.Parse(txtMaBN.Text);
                int soDong = benhNhanRepository.Delete(maBN);

                if (soDong > 0)
                {
                    MessageBox.Show("Xóa bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvBenhNhan.Rows[e.RowIndex];

            txtMaBN.Text = row.Cells["MaBN"].Value?.ToString();
            txtTen.Text = row.Cells["Ten"].Value?.ToString();
            cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();

            object ngaySinh = row.Cells["NgaySinh"].Value;
            if (ngaySinh != null && ngaySinh != DBNull.Value)
            {
                GanNgaySinh(Convert.ToDateTime(ngaySinh));
            }
            else
            {
                GanNgaySinh(DateTime.Today);
            }

            dangSua = false;
            btnSua.Text = "Sửa";
            KhoaNhapLieu();
        }

        private void LamMoiForm()
        {
            txtMaBN.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();

            cboGioiTinh.SelectedIndex = -1;
            GanNgaySinh(DateTime.Today);

            dangSua = false;
            btnSua.Text = "Sửa";

            MoNhapLieu();
            txtTen.Focus();
        }

        private void CauHinhNgaySinh()
        {
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Value = DateTime.Today;
            dtpNgaySinh.MaxDate = DateTime.Today;
        }

        private void GanNgaySinh(DateTime ngaySinh)
        {
            DateTime today = DateTime.Today;
            DateTime value = ngaySinh.Date > today ? today : ngaySinh.Date;
            dtpNgaySinh.Value = value;

            if (dtpNgaySinh.MaxDate.Date != today)
            {
                dtpNgaySinh.MaxDate = today;
            }
        }

        private void CauHinhGiaoDienCoGian()
        {
            AutoSize = false;
            MinimumSize = new Size(820, 500);
            dgvBenhNhan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Resize += (sender, args) => SapXepGiaoDien();
            SapXepGiaoDien();
        }

        private void SapXepGiaoDien()
        {
            int margin = 24;
            int detailsHeight = 172;
            int detailsTop = Math.Max(margin + 140, ClientSize.Height - detailsHeight - margin);
            int gridHeight = Math.Max(120, detailsTop - margin - 18);

            dgvBenhNhan.Location = new Point(margin, margin);
            dgvBenhNhan.Size = new Size(
                Math.Max(300, ClientSize.Width - margin * 2),
                gridHeight);

            int panelWidth = Math.Min(720, Math.Max(620, ClientSize.Width - margin * 2));
            int panelLeft = Math.Max(margin, (ClientSize.Width - panelWidth) / 2);
            int labelWidth = 135;
            int controlLeft = panelLeft + labelWidth + 20;
            int buttonWidth = 100;
            int buttonLeft = panelLeft + panelWidth - buttonWidth;
            int controlWidth = Math.Max(180, buttonLeft - controlLeft - 28);
            int rowGap = 28;

            label1.Location = new Point(panelLeft, detailsTop + 3);
            txtMaBN.Location = new Point(controlLeft, detailsTop);
            txtMaBN.Size = new Size(Math.Min(180, controlWidth), txtMaBN.Height);

            label2.Location = new Point(panelLeft, detailsTop + rowGap + 3);
            txtTen.Location = new Point(controlLeft, detailsTop + rowGap);
            txtTen.Size = new Size(controlWidth, txtTen.Height);

            label3.Location = new Point(panelLeft, detailsTop + rowGap * 2 + 3);
            dtpNgaySinh.Location = new Point(controlLeft, detailsTop + rowGap * 2);
            dtpNgaySinh.Size = new Size(Math.Min(220, controlWidth), dtpNgaySinh.Height);

            label4.Location = new Point(panelLeft, detailsTop + rowGap * 3 + 3);
            cboGioiTinh.Location = new Point(controlLeft, detailsTop + rowGap * 3);
            cboGioiTinh.Size = new Size(Math.Min(160, controlWidth), cboGioiTinh.Height);

            label5.Location = new Point(panelLeft, detailsTop + rowGap * 4 + 3);
            txtDiaChi.Location = new Point(controlLeft, detailsTop + rowGap * 4);
            txtDiaChi.Size = new Size(controlWidth, txtDiaChi.Height);

            label6.Location = new Point(panelLeft, detailsTop + rowGap * 5 + 3);
            txtSoDienThoai.Location = new Point(controlLeft, detailsTop + rowGap * 5);
            txtSoDienThoai.Size = new Size(Math.Min(220, controlWidth), txtSoDienThoai.Height);

            btnThem.Location = new Point(buttonLeft, detailsTop + rowGap);
            btnSua.Location = new Point(buttonLeft, detailsTop + rowGap * 2);
            btnXoa.Location = new Point(buttonLeft, detailsTop + rowGap * 3);
            btnLamMoi.Location = new Point(buttonLeft, detailsTop + rowGap * 4);

            btnThem.Size = new Size(buttonWidth, 25);
            btnSua.Size = new Size(buttonWidth, 25);
            btnXoa.Size = new Size(buttonWidth, 25);
            btnLamMoi.Size = new Size(buttonWidth, 25);
        }

        // Event rỗng do Designer tự sinh, giữ lại để tránh lỗi build.
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
