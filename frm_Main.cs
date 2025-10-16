using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BHLuuniem_6_5
{
    public partial class frm_Main : Form
    {
        public frm_Main()
        {
            InitializeComponent();
        }

        private void frm_Main_Load(object sender, EventArgs e)
        {

        }

        private void mt_chatlieu_Click(object sender, EventArgs e)
        {
            frm_ChatLieu frm_ChatLieu = new frm_ChatLieu();
            frm_ChatLieu.ShowDialog();
        }

        private void mt_nv_Click(object sender, EventArgs e)
        {
            frm_NhanVien frm_NhanVien = new frm_NhanVien();
            frm_NhanVien.ShowDialog();
        }

        private void mt_kh_Click(object sender, EventArgs e)
        {
            frm_KhachHang frm_KhachHang = new frm_KhachHang();
            frm_KhachHang.ShowDialog();
        }

        private void mt_hh_Click(object sender, EventArgs e)
        {
            frm_SanPham frm_SanPham = new frm_SanPham();
            frm_SanPham.ShowDialog();
        }

        private void mt_hdon_Click(object sender, EventArgs e)
        {
            frm_HDBan frm_HDBan = new frm_HDBan();
            frm_HDBan.ShowDialog();
        }
    }
}
