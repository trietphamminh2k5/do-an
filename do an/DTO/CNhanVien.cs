using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace do_an.DTO
{
    internal class CNhanVien
    {
        private string m_maNV;
        private string m_hoTen;
        private string m_chucVu;
        private string m_sdt;
        public string MaNV
        {
            get { return m_maNV; }
            set { m_maNV = value; }
        }
        public string TenNV
        {
            get { return m_hoTen; }
            set { m_hoTen = value; }
        }
        public string ChucVu
        {
            get { return m_chucVu; }
            set { m_chucVu = value; }
        }
        public string SDT
        {
            get { return m_sdt; }
            set { m_sdt = value; }
        }
        public CNhanVien() 
        {
            m_chucVu = "";
            m_hoTen = "";
            m_maNV = "";
            m_sdt = "";
        }
        public CNhanVien(string maNV, string hoTen, string chucVu, string sdt)
        {
            m_maNV = maNV;
            m_hoTen = hoTen;
            m_chucVu = chucVu;
            m_sdt = sdt;
        }
    }
}
