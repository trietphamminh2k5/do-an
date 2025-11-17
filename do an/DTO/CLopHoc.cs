using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace do_an.DTO
{
    internal class CLopHoc
    {
        private string m_maLop;
        private string m_tenLop;
        public string MaLop
        {
            get { return m_maLop; }
            set { m_maLop = value; }
        }

        public string TenLop
        {
            get { return m_tenLop; }
            set { m_tenLop = value; }
        }
      
        public CLopHoc() 
        {
            m_maLop = "";
            m_tenLop = "";
        }
        public CLopHoc(string maLop, string tenLop)
        {
            m_maLop = maLop;
            m_tenLop = tenLop;
        }
    }
}
