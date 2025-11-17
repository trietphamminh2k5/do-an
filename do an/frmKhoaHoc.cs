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
    public partial class frmKhoaHoc : Form
    {
        private BUSKhoaHoc busKH = new BUSKhoaHoc();
        public frmKhoaHoc()
        {
            InitializeComponent();
            this.Load += frmKhoaHoc_Load;
            dgvKhoaHoc.CellClick += dgvKhoaHoc_CellContentClick;
        }
        private void frmKhoaHoc_Load(object sender, EventArgs e)
        {
            LoadDanhSachKhoaHoc();
        }
        private void LoadDanhSachKhoaHoc(List<CKhoaHoc> ds = null)
        {
            dgvKhoaHoc.DataSource = ds ?? busKH.LayDanhSachKhoaHoc();
            if (dgvKhoaHoc.Columns.Contains("MaKH")) dgvKhoaHoc.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgvKhoaHoc.Columns.Contains("TenKhoaHoc")) dgvKhoaHoc.Columns["TenKhoaHoc"].HeaderText = "Tên Khóa Học";
            if (dgvKhoaHoc.Columns.Contains("NgayBatDau")) dgvKhoaHoc.Columns["NgayBatDau"].HeaderText = "Ngày BĐ";
            if (dgvKhoaHoc.Columns.Contains("HocPhi")) dgvKhoaHoc.Columns["HocPhi"].HeaderText = "Học Phí";
            if (dgvKhoaHoc.Columns.Contains("ThoiLuong")) dgvKhoaHoc.Columns["ThoiLuong"].HeaderText = "Thời Lượng (tháng)";
        }

        private void dgvKhoaHoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhoaHoc.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString();
                txtTenKH.Text = row.Cells["TenKhoaHoc"].Value?.ToString();
                txtHocPhi.Text = row.Cells["HocPhi"].Value?.ToString();
                txtThoiLuong.Text = row.Cells["ThoiLuong"].Value?.ToString();
               
                if (DateTime.TryParse(row.Cells["NgayBatDau"].Value?.ToString(), out DateTime ngayBD))
                    dtpNgayBatDau.Value = ngayBD;
            }
        }
        private CKhoaHoc GetKhoaHocFrom()
        {
            // 1. Kiểm tra Mã KH
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Mã khóa học không được để trống.", "Cảnh báo");
                return null;
            }
            // 2. Kiểm tra Học Phí (Phải là số double)
            if (!double.TryParse(txtHocPhi.Text, out double hocPhi))
            {
                MessageBox.Show("Học phí phải là một số hợp lệ.", "Lỗi định dạng");
                return null;
            }
            // 3. Kiểm tra Thời Lượng (Phải là số nguyên int)
            if (!int.TryParse(txtThoiLuong.Text, out int thoiLuong))
            {
                MessageBox.Show("Thời lượng phải là một số nguyên hợp lệ.", "Lỗi định dạng");
                return null;
            }
            return new CKhoaHoc
            {
                MaKH = txtMaKH.Text,
                TenKhoaHoc = txtTenKH.Text,
                NgayBatDau = dtpNgayBatDau.Value, 
                HocPhi = hocPhi,
                ThoiLuong = thoiLuong
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CKhoaHoc khMoi = GetKhoaHocFrom();
            if (khMoi == null) return;

            if (busKH.ThemKhoaHoc(khMoi))
            {
                MessageBox.Show("Thêm khóa học thành công!", "Thông báo");
                LoadDanhSachKhoaHoc();
            }
            else
            {
                MessageBox.Show("Thêm thất bại. Mã KH có thể đã tồn tại.", "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CKhoaHoc khSua = GetKhoaHocFrom();
            if (khSua == null) return;

            if (busKH.SuaKhoaHoc(khSua))
            {
                MessageBox.Show("Cập nhật khóa học thành công!");
                LoadDanhSachKhoaHoc();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại. Không tìm thấy Mã KH.", "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhoaHoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khóa học cần xóa.", "Cảnh báo");
                return;
            }
            string maKHCanXoa = dgvKhoaHoc.SelectedRows[0].Cells["MaKH"].Value?.ToString();

            if (MessageBox.Show($"Xác nhận xóa khóa học {maKHCanXoa}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (busKH.XoaKhoaHoc(maKHCanXoa))
                {
                    MessageBox.Show("Xóa khóa học thành công!");
                    LoadDanhSachKhoaHoc();
                }
                else
                    MessageBox.Show("Xóa thất bại.", "Lỗi");
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaKH.Text;
            LoadDanhSachKhoaHoc(busKH.TimKiemKhoaHoc(tuKhoa));
        }
    }
}
