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
    public partial class frmLopHoc : Form
    {
        private BUSLopHoc busLH = new BUSLopHoc();
        public frmLopHoc()
        {
            InitializeComponent();
            this.Load += frmLopHoc_Load;
            dgvLopHoc.CellClick += dgvLopHoc_CellContentClick;
        }
        private void frmLopHoc_Load(object sender, EventArgs e)
        {
            LoadDanhSachLopHoc();
        }
        private void LoadDanhSachLopHoc(List<CLopHoc> ds = null)
        {
            dgvLopHoc.DataSource = ds ?? busLH.XemDanhSachLop();

            // Định dạng Header
            if (dgvLopHoc.Columns.Contains("MaLop")) dgvLopHoc.Columns["MaLop"].HeaderText = "Mã Lớp";
            if (dgvLopHoc.Columns.Contains("TenLop")) dgvLopHoc.Columns["TenLop"].HeaderText = "Tên Lớp";
            if (dgvLopHoc.Columns.Contains("SoLuongToiDa")) dgvLopHoc.Columns["SoLuongToiDa"].HeaderText = "SL Tối Đa";
        }
        private void dgvLopHoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];
                txtMaLop.Text = row.Cells["MaLop"].Value?.ToString();
                txtTenLop.Text = row.Cells["TenLop"].Value?.ToString();
                txtSoLuongToiDa.Text = row.Cells["SoLuongToiDa"].Value?.ToString();
            }
        }
        private CLopHoc GetLopHocFromInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Mã và Tên lớp không được để trống.", "Cảnh báo");
                return null;
            }
            // Kiểm tra Số lượng Tối đa (Phải là số nguyên int)
            if (!int.TryParse(txtSoLuongToiDa.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng tối đa phải là một số nguyên hợp lệ.", "Lỗi định dạng");
                return null;
            }
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng tối đa phải lớn hơn 0.", "Cảnh báo");
                return null;
            }
            return new CLopHoc
            {
                MaLop = txtMaLop.Text,
                TenLop = txtTenLop.Text,
                SoLuongToiDa = soLuong
            };
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            CLopHoc lhMoi = GetLopHocFromInputs();
            if (lhMoi == null) return;

            if (busLH.ThemLopHoc(lhMoi))
            {
                MessageBox.Show("Thêm lớp học thành công!", "Thông báo");
                LoadDanhSachLopHoc();
            }
            else
                MessageBox.Show("Thêm thất bại. Mã Lớp có thể đã tồn tại.", "Lỗi");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CLopHoc lhSua = GetLopHocFromInputs();
            if (lhSua == null) return;

            if (busLH.SuaLopHoc(lhSua))
            {
                MessageBox.Show("Cập nhật thông tin lớp học thành công!");
                LoadDanhSachLopHoc();
            }
            else
                MessageBox.Show("Cập nhật thất bại. Không tìm thấy Mã Lớp.", "Lỗi");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLopHoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp học cần xóa.", "Cảnh báo");
                return;
            }

            string maLopCanXoa = dgvLopHoc.SelectedRows[0].Cells["MaLop"].Value?.ToString();

            if (MessageBox.Show($"Xác nhận xóa lớp học {maLopCanXoa}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (busLH.XoaLopHoc(maLopCanXoa))
                {
                    MessageBox.Show("Xóa lớp học thành công!");
                    LoadDanhSachLopHoc();
                }
                else
                    MessageBox.Show("Xóa thất bại.", "Lỗi");
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaLop.Text;//Tìm kiếm bằng mã lớp 
            LoadDanhSachLopHoc(busLH.TimLopHocTheoTen(tuKhoa));
        }
    }
}
