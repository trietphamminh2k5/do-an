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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmHocVien f = new frmHocVien();
            f.ShowDialog();
        }

        private void btnQuanLyLopHoc_Click(object sender, EventArgs e)
        {
            frmLopHoc f = new frmLopHoc();
            f.ShowDialog();
        }

        private void btnQuanLyKhoaHoc_Click(object sender, EventArgs e)
        {
            frmKhoaHoc f = new frmKhoaHoc();
            f.ShowDialog();
        }

        private void btnQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.ShowDialog();
        }
    }
}
