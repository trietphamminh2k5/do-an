using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace do_an.DTO
{
    internal class CHocVien
    {
        private string m_maHV;
        private string m_hoTen;
        private DateTime m_ngaySinh;
        private string m_gioiTinh;
        private string m_sdt;
        private string m_diaChi;

        public string MaHV
        {
            get { return m_maHV; }
            set { m_maHV = value; }
        }

        public string TenHV
        {
            get { return m_hoTen; }
            set { m_hoTen = value; }
        }

        public DateTime NgaySinh
        {
            get { return m_ngaySinh; }
            set { m_ngaySinh = value; }
        }

        public string GioiTinh
        {
            get { return m_gioiTinh; }
            set { m_gioiTinh = value; }
        }

        public string SDT
        {
            get { return m_sdt; }
            set { m_sdt = value; }
        }

        public string DiaChi
        {
            get { return m_diaChi; }
            set { m_diaChi = value; }
        }
        public CHocVien() 
        {
            m_diaChi = "";
            m_gioiTinh = "";
            m_hoTen = "";
            m_maHV = "";
            m_sdt = "";
            m_ngaySinh = DateTime.Now;
        }
        public CHocVien(string maHV, string hoTen, DateTime ngaySinh, string gioiTinh, string sdt, string diaChi)
        {
            m_maHV = maHV;
            m_hoTen = hoTen;
            m_ngaySinh = ngaySinh;
            m_gioiTinh = gioiTinh;
            m_sdt = sdt;
            m_diaChi = diaChi;
        }
    }
}
