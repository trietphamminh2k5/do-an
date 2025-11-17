using do_an.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace do_an.BUS
{
    internal class BUSLopHoc
    {
        private const string FilePath = "lophoc.txt";
        private const char Separator = ',';
        private CLopHoc ParseLine(string line)
        {
            string[] parts = line.Split(Separator);
            // Dữ liệu: Mã lớp, Tên lớp, Số lượng tối đa
            if (parts.Length != 3) 
                return null;
            int soLuong;
            int.TryParse(parts[2].Trim(), out soLuong);
            return new CLopHoc
            {
                MaLop = parts[0].Trim(),
                TenLop = parts[1].Trim(),
                SoLuongToiDa = soLuong
            };
        }
        private string LopHocToLine(CLopHoc lh)
        {
            return $"{lh.MaLop}{Separator}{lh.TenLop}{Separator}{lh.SoLuongToiDa}";
        }
        private bool GhiLaiToanBoDanhSach(List<CLopHoc> danhSach)
        {
            try
            {
                List<string> linesToWrite = danhSach.Select(lh => LopHocToLine(lh)).ToList();
                File.WriteAllLines(FilePath, linesToWrite);
                return true;
            }
            catch (Exception) { return false; }
        }

        // CÁC CHỨC NĂNG CHÍNH 
        // 1. XemDanhSachLop
        public List<CLopHoc> XemDanhSachLop()
        {
            List<CLopHoc> danhSach = new List<CLopHoc>();
            if (!File.Exists(FilePath)) return danhSach;
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    CLopHoc lh = ParseLine(line);
                    if (lh != null) danhSach.Add(lh);
                }
            }
            catch (Exception) { return danhSach; }
            return danhSach;
        }
        // 2. ThemLopHoc
        public bool ThemLopHoc(CLopHoc lh)
        {
            try
            {
                if (XemDanhSachLop().Any(l => l.MaLop == lh.MaLop))
                    return false;
                File.AppendAllText(FilePath, LopHocToLine(lh) + Environment.NewLine);
                return true;
            }
            catch (Exception) { return false; }
        }
        // 3. SuaLopHoc
        public bool SuaLopHoc(CLopHoc lhMoi)
        {
            List<CLopHoc> danhSach = XemDanhSachLop();
            CLopHoc lhCanSua = danhSach.FirstOrDefault(lh => lh.MaLop == lhMoi.MaLop);
            if (lhCanSua == null) 
                return false;
            lhCanSua.TenLop = lhMoi.TenLop;
            lhCanSua.SoLuongToiDa = lhMoi.SoLuongToiDa;
            return GhiLaiToanBoDanhSach(danhSach);
        }

        // 4. XoaLopHoc
        public bool XoaLopHoc(string maLopCanXoa)
        {
            List<CLopHoc> danhSach = XemDanhSachLop();
            int countBefore = danhSach.Count;
            danhSach = danhSach.Where(lh => lh.MaLop != maLopCanXoa).ToList();
            if (danhSach.Count == countBefore)
                return false;
            return GhiLaiToanBoDanhSach(danhSach);
        }
        // 5. TimLopHocTheoTen 
        public List<CLopHoc> TimLopHocTheoTen(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return XemDanhSachLop();
            string searchKey = tuKhoa.Trim().ToLower();
            List<CLopHoc> danhSachGoc = XemDanhSachLop();
            return danhSachGoc.Where(lh =>
                lh.TenLop.ToLower().Contains(searchKey) ||
                lh.MaLop.ToLower().Contains(searchKey)).ToList();
        }
    }
}
