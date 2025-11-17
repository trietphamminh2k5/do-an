using do_an.BUS;
using do_an.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace do_an
{
    public partial class frmHocVien : Form
    {
        private BUS_HocVien busHV = new BUS_HocVien();
        public frmHocVien()
        {
            InitializeComponent();
            this.Load += frmHocVien_Load;
            dgvHocVien.CellClick += dgvHocVien_CellContentClick;
        }
        private void LoadDanhSachHocVien(List<CHocVien> ds = null)
        {
            dgvHocVien.DataSource = ds ?? busHV.LayDanhSachHocVien();
            if (dgvHocVien.Columns.Contains("MaHV")) dgvHocVien.Columns["MaHV"].HeaderText = "Mã HV";
            if (dgvHocVien.Columns.Contains("TenHV")) dgvHocVien.Columns["TenHV"].HeaderText = "Họ Tên";
            if (dgvHocVien.Columns.Contains("NgaySinh")) dgvHocVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            if (dgvHocVien.Columns.Contains("GioiTinh")) dgvHocVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
            if (dgvHocVien.Columns.Contains("SDT")) dgvHocVien.Columns["SDT"].HeaderText = "SĐT";
            if (dgvHocVien.Columns.Contains("DiaChi")) dgvHocVien.Columns["DiaChi"].HeaderText = "Địa Chỉ";
        }




        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }







        private void frmHocVien_Load(object sender, EventArgs e)
        {
            LoadDanhSachHocVien();
            if (cboGioiTinh.Items.Count == 0)
                cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
        }
        private CHocVien GetHocVienFromInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMaHV.Text) || string.IsNullOrWhiteSpace(txtTenHV.Text))
            {
                MessageBox.Show("Mã và Tên học viên không được để trống.", "Cảnh báo");
                return null;
            }
            if (cboGioiTinh.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Giới tính.", "Cảnh báo");
                return null;
            }

            return new CHocVien
            {
                MaHV = txtMaHV.Text,
                TenHV = txtTenHV.Text,
                DiaChi = txtDiaChi.Text,
                SDT = txtSDT.Text,
                GioiTinh = cboGioiTinh.SelectedItem.ToString(),
                NgaySinh = dtpNgaySinh.Value
            };
        }
        private void txtTenHV_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaHV_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvHocVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHocVien.Rows[e.RowIndex];

                txtMaHV.Text = row.Cells["MaHV"].Value?.ToString();
                txtTenHV.Text = row.Cells["TenHV"].Value?.ToString();
                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                if (DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out DateTime ngaySinh))
                    dtpNgaySinh.Value = ngaySinh;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CHocVien hvMoi = GetHocVienFromInputs();
            if (hvMoi == null) return;
            if (busHV.ThemHocVien(hvMoi))
            {
                MessageBox.Show("Thêm học viên thành công!", "Thông báo");
                LoadDanhSachHocVien();
            }
            else
                MessageBox.Show("Thêm thất bại. Mã HV có thể đã tồn tại.", "Lỗi");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CHocVien hvSua = GetHocVienFromInputs();
            if (hvSua == null) return;
            if (busHV.SuaHocVien(hvSua))
            {
                MessageBox.Show("Cập nhật thông tin học viên thành công!");
                LoadDanhSachHocVien();
            }
            else
                MessageBox.Show("Cập nhật thất bại. Không tìm thấy Mã HV.", "Lỗi");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHocVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học viên cần xóa.", "Cảnh báo");
                return;
            }

            string maHVCanXoa = dgvHocVien.SelectedRows[0].Cells["MaHV"].Value?.ToString();

            if (MessageBox.Show($"Xác nhận xóa học viên {maHVCanXoa}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (busHV.XoaHocVien(maHVCanXoa))
                {
                    MessageBox.Show("Xóa học viên thành công!");
                    LoadDanhSachHocVien();
                }
                else
                    MessageBox.Show("Xóa thất bại.", "Lỗi");
            }

        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaHV.Text; // Tìm bằng Mã học 
            LoadDanhSachHocVien(busHV.TimKiemHocVien(tuKhoa));
        }
    }
}
