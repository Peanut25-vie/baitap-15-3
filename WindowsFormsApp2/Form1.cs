using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // NHỚ ĐỔI CHUỖI KẾT NỐI NÀY SAO CHO KHỚP VỚI MÁY BẠN NHÉ
        string connectionString = @"Data Source=DESKTOP-8NMK0KK;Initial Catalog=SinhVien;Integrated Security=True";

        SinhVienDAL dal;

        // Khai báo controls
        Label lblMaSV, lblTenSV, lblGioiTinh, lblNgaySinh, lblLop;
        TextBox txtMaSV, txtTenSV, txtLop, txtTimKiem;
        ComboBox cboGioiTinh;
        DateTimePicker dtpNgaySinh;
        Button btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem;
        DataGridView dgvSinhVien;

        public Form1()
        {
           
            dal = new SinhVienDAL(connectionString);
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Sinh Viên";
            this.Size = new Size(800, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblMaSV = new Label { Text = "Mã SV:", Location = new Point(20, 20), Width = 70 };
            txtMaSV = new TextBox { Location = new Point(90, 20), Width = 150 };

            lblTenSV = new Label { Text = "Tên SV:", Location = new Point(20, 60), Width = 70 };
            txtTenSV = new TextBox { Location = new Point(90, 60), Width = 150 };

            lblGioiTinh = new Label { Text = "Giới tính:", Location = new Point(20, 100), Width = 70 };
            cboGioiTinh = new ComboBox { Location = new Point(90, 100), Width = 150 };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });

            lblNgaySinh = new Label { Text = "Ngày sinh:", Location = new Point(300, 20), Width = 80 };
            dtpNgaySinh = new DateTimePicker { Location = new Point(380, 20), Width = 200, Format = DateTimePickerFormat.Short };

            lblLop = new Label { Text = "Lớp:", Location = new Point(300, 60), Width = 80 };
            txtLop = new TextBox { Location = new Point(380, 60), Width = 200 };

            txtTimKiem = new TextBox { Location = new Point(380, 100), Width = 120 };
            btnTimKiem = new Button { Text = "Tìm kiếm", Location = new Point(510, 98), Width = 70 };
            btnTimKiem.Click += BtnTimKiem_Click;

            btnThem = new Button { Text = "Thêm", Location = new Point(20, 150), Width = 80 };
            btnThem.Click += BtnThem_Click;

            btnSua = new Button { Text = "Sửa", Location = new Point(110, 150), Width = 80 };
            btnSua.Click += BtnSua_Click;

            btnXoa = new Button { Text = "Xóa", Location = new Point(200, 150), Width = 80 };
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi = new Button { Text = "Làm Mới", Location = new Point(290, 150), Width = 80 };
            btnLamMoi.Click += BtnLamMoi_Click;

            dgvSinhVien = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(740, 280),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };
            dgvSinhVien.CellClick += DgvSinhVien_CellClick;

            this.Controls.AddRange(new Control[] {
                lblMaSV, txtMaSV, lblTenSV, txtTenSV, lblGioiTinh, cboGioiTinh,
                lblNgaySinh, dtpNgaySinh, lblLop, txtLop, txtTimKiem, btnTimKiem,
                btnThem, btnSua, btnXoa, btnLamMoi, dgvSinhVien
            });
        }

        private void LoadData()
        {
            try { dgvSinhVien.DataSource = dal.LayDanhSach(); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var sv = new SinhVien
                {
                    MaSV = txtMaSV.Text,
                    TênSV = txtTenSV.Text,
                    gtinh = cboGioiTinh.Text,
                    sinhnhat = dtpNgaySinh.Value,
                    Class = txtLop.Text
                };
                dal.ThemSinhVien(sv);
                LoadData();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                var sv = new SinhVien
                {
                    MaSV = txtMaSV.Text,
                    TênSV = txtTenSV.Text,
                    gtinh = cboGioiTinh.Text,
                    sinhnhat = dtpNgaySinh.Value,
                    Class = txtLop.Text
                };
                dal.SuaSinhVien(sv);
                LoadData();
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    dal.XoaSinhVien(txtMaSV.Text);
                    LoadData();
                    BtnLamMoi_Click(null, null);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource = dal.TimKiem(txtTimKiem.Text);
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSV.Clear(); txtTenSV.Clear(); txtLop.Clear(); txtTimKiem.Clear();
            cboGioiTinh.SelectedIndex = -1; dtpNgaySinh.Value = DateTime.Now;
            LoadData();
        }

        private void DgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();
                txtTenSV.Text = row.Cells["TênSV"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["gtinh"].Value?.ToString();
                if (row.Cells["sinhnhat"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["sinhnhat"].Value);
                txtLop.Text = row.Cells["Class"].Value?.ToString();
            }
        }
    }
}