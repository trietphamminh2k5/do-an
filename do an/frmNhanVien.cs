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
    public partial class frmNhanVien : Form
    {
        private BUSNhanVien busNV = new BUSNhanVien();
        public frmNhanVien()
        {
            InitializeComponent();
            this.Load += frmNhanVien_Load;
            dgvNhanVien.CellClick += dataGridView1_CellContentClick;
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDanhSachNhanVien();
        }
        private void LoadDanhSachNhanVien(List<CNhanVien> ds = null)
        {
            // Tải dữ liệu từ BUS (sử dụng ds nếu là kết quả tìm kiếm)
            dgvNhanVien.DataSource = ds ?? busNV.XemDanhSachNhanVien();
            if (dgvNhanVien.Columns.Contains("MaNV")) dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvNhanVien.Columns.Contains("TenNV")) dgvNhanVien.Columns["TenNV"].HeaderText = "Họ Tên";
            if (dgvNhanVien.Columns.Contains("ChucVu")) dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức Vụ";
            if (dgvNhanVien.Columns.Contains("SDT")) dgvNhanVien.Columns["SDT"].HeaderText = "SĐT";
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value?.ToString();
                txtChucVu.Text = row.Cells["ChucVu"].Value?.ToString();
                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Mã nhân viên không được để trống.", "Cảnh báo");
                return;
            }

            CNhanVien nvMoi = new CNhanVien
            {
                MaNV = txtMaNV.Text,
                TenNV = txtTenNV.Text,
                ChucVu = txtChucVu.Text,
                SDT = txtSDT.Text
            };
            if (busNV.ThemNhanVien(nvMoi))
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo");
                LoadDanhSachNhanVien();
            }
            else
                MessageBox.Show("Thêm thất bại. Mã NV có thể đã tồn tại.", "Lỗi");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã NV để sửa.", "Cảnh báo");
                return;
            }
            CNhanVien nvSua = new CNhanVien
            {
                MaNV = txtMaNV.Text,
                TenNV = txtTenNV.Text,
                ChucVu = txtChucVu.Text,
                SDT = txtSDT.Text
            };
            if (busNV.SuaNhanVien(nvSua))  
            {
                MessageBox.Show("Cập nhật thông tin nhân viên thành công!");
                LoadDanhSachNhanVien();
            }
            else
                MessageBox.Show("Cập nhật thất bại. Không tìm thấy Mã NV.", "Lỗi");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Cảnh báo");
                return;
            }
            string maNVCanXoa = dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value?.ToString();
            if (MessageBox.Show($"Xác nhận xóa nhân viên {maNVCanXoa}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (busNV.XoaNhanVien(maNVCanXoa))
                {
                    MessageBox.Show("Xóa nhân viên thành công!");
                    LoadDanhSachNhanVien();
                }
                else
                    MessageBox.Show("Xóa thất bại.", "Lỗi");
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            string find = txtMaNV.Text;
            LoadDanhSachNhanVien(busNV.TimNhanVienTheoTen(find));
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
