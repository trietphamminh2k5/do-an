using do_an.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace do_an.BUS
{
    internal class BUSNhanVien
    {
        private const string FilePath = "nhanvien.txt";
        private const char Separator = ',';
        private CNhanVien ParseLine(string line)
        {
            string[] parts = line.Split(Separator);
            // Dữ liệu: Mã NV, Tên NV, Chức vụ, SĐT
            if (parts.Length != 4) 
                return null;
            return new CNhanVien
            {
                MaNV = parts[0].Trim(),
                TenNV = parts[1].Trim(),
                ChucVu = parts[2].Trim(),
                SDT = parts[3].Trim()
            };
        }
        private string NhanVienToLine(CNhanVien nv)
        {
            return $"{nv.MaNV}{Separator}{nv.TenNV}{Separator}{nv.ChucVu}{Separator}{nv.SDT}";
        }
        private bool GhiLaiToanBoDanhSach(List<CNhanVien> danhSach)
        {
            try
            {
                List<string> linesToWrite = danhSach.Select(nv => NhanVienToLine(nv)).ToList();
                File.WriteAllLines(FilePath, linesToWrite);
                return true;
            }
            catch (Exception) { return false; }
        }

        // CÁC CHỨC NĂNG CHÍNH 
        // 1. XemDanhSachNhanVien 
        public List<CNhanVien> XemDanhSachNhanVien()
        {
            List<CNhanVien> danhSach = new List<CNhanVien>();
            if (!File.Exists(FilePath)) return danhSach;
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    CNhanVien nv = ParseLine(line);
                    if (nv != null) danhSach.Add(nv);
                }
            }
            catch (Exception) { return danhSach; }
            return danhSach;
        }
        // 2. ThemNhanVien
        public bool ThemNhanVien(CNhanVien nv)
        {
            try
            {
                if (XemDanhSachNhanVien().Any(n => n.MaNV == nv.MaNV))
                    return false;

                File.AppendAllText(FilePath, NhanVienToLine(nv) + Environment.NewLine);
                return true;
            }
            catch (Exception) { return false; }
        }
        // 3. SuaNhanVien 
        public bool SuaNhanVien(CNhanVien nvMoi)
        {
            List<CNhanVien> danhSach = XemDanhSachNhanVien();
            CNhanVien nvCanSua = danhSach.FirstOrDefault(nv => nv.MaNV == nvMoi.MaNV);
            if (nvCanSua == null) 
                return false;
            nvCanSua.TenNV = nvMoi.TenNV;
            nvCanSua.ChucVu = nvMoi.ChucVu;
            nvCanSua.SDT = nvMoi.SDT;
            return GhiLaiToanBoDanhSach(danhSach);
        }

        // 4. XoaNhanVien 
        public bool XoaNhanVien(string maNVCanXoa)
        {
            List<CNhanVien> danhSach = XemDanhSachNhanVien();
            int countBefore = danhSach.Count;
            danhSach = danhSach.Where(nv => nv.MaNV != maNVCanXoa).ToList();
            if (danhSach.Count == countBefore) 
                return false;
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 5. TimNhanVienTheoTen
        public List<CNhanVien> TimNhanVienTheoTen(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return XemDanhSachNhanVien();
            string searchKey = tuKhoa.Trim().ToLower();
            List<CNhanVien> danhSachGoc = XemDanhSachNhanVien();
            return danhSachGoc.Where(nv =>
                nv.TenNV.ToLower().Contains(searchKey) ||
                nv.MaNV.ToLower().Contains(searchKey) ||
                nv.SDT.Contains(searchKey)).ToList();
        }
    }
}
