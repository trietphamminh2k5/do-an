using do_an.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace do_an.BUS
{
    internal class BUS_HocVien
    {
        //khai bao danh sach hoc vien 
        private const string FilePath = "hocvien.txt";
        private const char Separator = ',';
        private CHocVien ParseLine(string line)
        {
            // Dữ liệu: Mã HV, Tên HV, Ngày sinh, Giới tính, SĐT, Địa chỉ
            string[] parts = line.Split(Separator);
            if (parts.Length != 6)
                return null;
            DateTime ngaySinh;
            DateTime.TryParse(parts[2].Trim(), out ngaySinh);
            return new CHocVien
            {
                MaHV = parts[0].Trim(),      
                TenHV = parts[1].Trim(),     
                NgaySinh = ngaySinh,
                GioiTinh = parts[3].Trim(),
                SDT = parts[4].Trim(),
                DiaChi = parts[5].Trim()
            };
        }
        private string HocVienToLine(CHocVien hv)
        {
            return $"{hv.MaHV}{Separator}{hv.TenHV}{Separator}{hv.NgaySinh:yyyy/MM/dd}{Separator}{hv.GioiTinh}{Separator}{hv.SDT}{Separator}{hv.DiaChi}";
        }
        private bool GhiLaiToanBoDanhSach(List<CHocVien> danhSach)
        {
            try
            {
                List<string> linesToWrite = danhSach.Select(hv => HocVienToLine(hv)).ToList();
                File.WriteAllLines(FilePath, linesToWrite);
                return true;
            }
            catch (Exception) { return false; }
        }
        // CÁC CHỨC NĂNG CHÍNH
        // 1.Hiển thị toàn bộ danh sách học viên
        public List<CHocVien> LayDanhSachHocVien()
        {
            List<CHocVien> danhSach = new List<CHocVien>();
            if (!File.Exists(FilePath)) return danhSach;
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    CHocVien hv = ParseLine(line);
                    if (hv != null) danhSach.Add(hv);
                }
            }
            catch (Exception) { }//Xử lý lỗi đọc file  
            return danhSach;
        }
        //2.Thêm học viên mới //fix
        public bool ThemHocVien(CHocVien hv)
        {
            try
            {
                // Kiểm tra trùng Mã HV
                if (LayDanhSachHocVien().Any(h => h.MaHV == hv.MaHV))
                    return false;
                File.AppendAllText(FilePath, HocVienToLine(hv) + Environment.NewLine);
                return true;
            }
            catch (Exception) { return false; }
        }
        // 3.Sửa thông tin học viên
        public bool SuaHocVien(CHocVien hvMoi)//luu vao file 01
        {
            List<CHocVien> danhSach = LayDanhSachHocVien();
            CHocVien hvCanSua = danhSach.FirstOrDefault(hv => hv.MaHV == hvMoi.MaHV);
            if (hvCanSua == null) return false;
            hvCanSua.TenHV = hvMoi.TenHV; // Đã đổi thành TenHV
            hvCanSua.NgaySinh = hvMoi.NgaySinh;
            hvCanSua.GioiTinh = hvMoi.GioiTinh;
            hvCanSua.SDT = hvMoi.SDT;
            hvCanSua.DiaChi = hvMoi.DiaChi;
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 4.Xóa học viên 
        public bool XoaHocVien(string maHVCanXoa)
        {
            List<CHocVien> danhSach = LayDanhSachHocVien();
            int countBefore = danhSach.Count;
            danhSach = danhSach.Where(hv => hv.MaHV != maHVCanXoa).ToList();
            if (danhSach.Count == countBefore) 
                return false;
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 5.Tìm kiếm học viên (tên, mã, số điện thoại)
        public List<CHocVien> TimKiemHocVien(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return LayDanhSachHocVien();
            string searchKey = tuKhoa.Trim().ToLower();
            List<CHocVien> danhSachGoc = LayDanhSachHocVien();
            return danhSachGoc.Where
                (hv =>hv.MaHV.ToLower().Contains(searchKey) ||  
                hv.TenHV.ToLower().Contains(searchKey) || 
                hv.SDT.Contains(searchKey)).ToList();
        }
    }
}
