using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace do_an.DTO
{
    internal class CKhoaHoc
    {
        private string m_maKH;
        private string m_tenKhoaHoc;
        private DateTime m_ngayBatDau;
        public string MaKH
        {
            get { return m_maKH; }
            set { m_maKH = value; }
        }

        public string TenKhoaHoc
        {
            get { return m_tenKhoaHoc; }
            set { m_tenKhoaHoc = value; }
        }

        public DateTime NgayBatDau
        {
            get { return m_ngayBatDau; }
            set { m_ngayBatDau = value; }
        }
        public CKhoaHoc() 
        {
            m_maKH = "";
            m_tenKhoaHoc = "";
            m_ngayBatDau = DateTime.Now;
        }
        public CKhoaHoc(string maKH, string tenKhoaHoc, DateTime ngayBatDau)
        {
            m_maKH = maKH;
            m_tenKhoaHoc = tenKhoaHoc;
            m_ngayBatDau = ngayBatDau;
        
        }
    }
}
