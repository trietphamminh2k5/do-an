using do_an.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace do_an.BUS
{
    internal class BUSKhoaHoc
    {
        private const string FilePath = "khoahoc.txt";
        private const char Separator = ',';
        private CKhoaHoc ParseLine(string line)
        {
            string[] parts = line.Split(Separator);
            // Dữ liệu: Mã KH, Tên khóa học, Ngày bắt đầu, Học phí, Thời lượng
            if (parts.Length != 5)
                return null;
            DateTime ngayBatDau;
            double hocPhi;
            int thoiLuong;
            DateTime.TryParse(parts[2].Trim(), out ngayBatDau);
            double.TryParse(parts[3].Trim(), out hocPhi);
            int.TryParse(parts[4].Trim(), out thoiLuong);
            return new CKhoaHoc
            {
                MaKH = parts[0].Trim(),
                TenKhoaHoc = parts[1].Trim(),
                NgayBatDau = ngayBatDau,
                HocPhi = hocPhi,
                ThoiLuong = thoiLuong
            };
        }
        private string KhoaHocToLine(CKhoaHoc kh)
        {
            return $"{kh.MaKH}{Separator}{kh.TenKhoaHoc}{Separator}{kh.NgayBatDau:yyyy/MM/dd}{Separator}{kh.HocPhi}{Separator}{kh.ThoiLuong}";
        }
        private bool GhiLaiToanBoDanhSach(List<CKhoaHoc> danhSach)
        {
            try
            {
                List<string> linesToWrite = danhSach.Select(kh => KhoaHocToLine(kh)).ToList();
                File.WriteAllLines(FilePath, linesToWrite);
                return true;
            }
            catch (Exception) { return false; }
        }

        // CÁC CHỨC NĂNG CHÍNH 

        // 1. Xem danh sách tất cả khóa học 
        public List<CKhoaHoc> LayDanhSachKhoaHoc()
        {
            List<CKhoaHoc> danhSach = new List<CKhoaHoc>();
            if (!File.Exists(FilePath)) return danhSach;
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    CKhoaHoc kh = ParseLine(line);
                    if (kh != null) danhSach.Add(kh);
                }
            }
            catch (Exception) {} // Xử lý lỗi đọc file 
            return danhSach;
        }

        // 2. Thêm khóa học mới
        public bool ThemKhoaHoc(CKhoaHoc kh)
        {
            try
            {
                if (LayDanhSachKhoaHoc().Any(k => k.MaKH == kh.MaKH))
                {
                    return false; 
                }
                File.AppendAllText(FilePath, KhoaHocToLine(kh) + Environment.NewLine);
                return true;
            }
            catch (Exception) { return false; }
        }

        // 3. Sửa thông tin khóa học 
        public bool SuaKhoaHoc(CKhoaHoc khMoi)
        {
            List<CKhoaHoc> danhSach = LayDanhSachKhoaHoc();
            // Tìm đối tượng cần sửa bằng Mã KH
            CKhoaHoc khCanSua = danhSach.FirstOrDefault(kh => kh.MaKH == khMoi.MaKH);
            if (khCanSua == null)
                return false; // Không tìm thấy để sửa
            // Cập nhật thông tin mới
            khCanSua.TenKhoaHoc = khMoi.TenKhoaHoc;
            khCanSua.NgayBatDau = khMoi.NgayBatDau;
            khCanSua.HocPhi = khMoi.HocPhi;
            khCanSua.ThoiLuong = khMoi.ThoiLuong;
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 4. Xóa thông tin khóa học (DELETE)
        public bool XoaKhoaHoc(string maKHCanXoa)
        {
            List<CKhoaHoc> danhSach = LayDanhSachKhoaHoc();
            int countBefore = danhSach.Count;
            // Lọc danh sách (loại bỏ khóa học cần xóa)
            danhSach = danhSach.Where(kh => kh.MaKH != maKHCanXoa).ToList();
            if (danhSach.Count == countBefore) 
                return false; // Không tìm thấy để xóa
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 5. Tìm kiếm khóa học theo tên hoặc mã (SEARCH)
        public List<CKhoaHoc> TimKiemKhoaHoc(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return LayDanhSachKhoaHoc();
            }
            string searchKey = tuKhoa.Trim().ToLower();
            List<CKhoaHoc> danhSachGoc = LayDanhSachKhoaHoc();
            // Dùng LINQ để lọc dữ liệu theo Mã KH hoặc Tên Khóa Học
            return danhSachGoc.Where(kh =>
                kh.MaKH.ToLower().Contains(searchKey) ||
                kh.TenKhoaHoc.ToLower().Contains(searchKey)).ToList();
        }
    }
}
