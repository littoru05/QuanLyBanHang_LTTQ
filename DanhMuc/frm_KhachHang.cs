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
    public partial class frm_KhachHang : Form
    {
        Classes.DataProcesser dtbase = new Classes.DataProcesser();
        public frm_KhachHang()
        {
            InitializeComponent();
        }

        private void frm_KhachHang_Load(object sender, EventArgs e)
        {
            DataTable dtKhachHang = dtbase.DocBang("Select * from tblKhach");
            dgv_khachhang.DataSource = dtKhachHang;
            dgv_khachhang.Columns[0].HeaderText = "Mã Khách Hàng";
            dgv_khachhang.Columns[1].HeaderText = "Tên Khách Hàng";
            dgv_khachhang.Columns[2].HeaderText = "Địa Chỉ";
            dgv_khachhang.Columns[3].HeaderText = "Điện Thoại";

            dgv_khachhang.Columns[0].Width = 400;
            dgv_khachhang.Columns[1].Width = 450;
            dgv_khachhang.Columns[2].Width = 450;
            dgv_khachhang.Columns[3].Width = 400;

            dgv_khachhang.BackgroundColor = Color.LightBlue;
            //dtSanPham.Dispose();

            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
        }
        void ResetValue()
        {
            tbox_makh.Text = "";
            tbox_tenkh.Text = "";
            tbox_diachi.Text = "";
            tbox_dienthoai.Text = "";
        }
        private void btn_themmoi_Click(object sender, EventArgs e)
        {
            tbox_makh.Enabled = true;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
            ResetValue();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if(tbox_makh.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải nhập mã khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_makh.Focus();
                return;
            }
            if (tbox_tenkh.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_tenkh.Focus();
                return;
            }
            if (tbox_diachi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_diachi.Focus();
                return;
            }
            if (tbox_dienthoai.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_dienthoai.Focus();
                return;
            }
            if (btn_themmoi.Enabled == true)
            {
                DataTable dtKH = dtbase.DocBang("Select MaKhach from tblKhach where MaKhach='" + tbox_makh.Text.Trim() + "'");
                if (dtKH.Rows.Count > 0)
                {
                    MessageBox.Show("Mã khách hàng này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tbox_makh.Focus();
                    return;
                }
                else
                {
                    string sql = "Insert into tblKhach(MaKhach,TenKhach,Diachi,Dienthoai) values('" + tbox_makh.Text.Trim() + "','" + tbox_tenkh.Text.Trim() + "',N'" + tbox_diachi.Text.Trim() + "',N'" + tbox_dienthoai.Text.Trim() + "')";
                    dtbase.CapNhatDuLieu(sql);
                    ResetValue();
                }
            }
            if(btn_sua.Enabled == true)
            {
                string sql = "Update tblKhach set TenKhach=N'" + 
                    tbox_tenkh.Text.Trim() + "',Diachi=N'" + tbox_diachi.Text.Trim() + "',Dienthoai='" + 
                    tbox_dienthoai.Text.Trim() + "' where MaKhach='" + tbox_makh.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sql);
                ResetValue();
            }
            DataTable dtKhachHang = dtbase.DocBang("Select * from tblKhach");
            dgv_khachhang.DataSource = dtKhachHang;

            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;

            //ResetValue();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            tbox_makh.Enabled = false;
            btn_themmoi.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                string sql = "Delete tblKhach where MaKhach='" + tbox_makh.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sql);
                DataTable dtKhachHang = dtbase.DocBang("Select * from tblKhach");
                dgv_khachhang.DataSource = dtKhachHang;
            }
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            ResetValue();
        }

        private void btn_boqua_Click(object sender, EventArgs e)
        {
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            ResetValue();
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
                this.Close();
        }

        private void dgv_khachhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tbox_makh.Enabled = false;
            btn_sua.Enabled = true;
            btn_xoa.Enabled = true;
            btn_themmoi.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = true;

            tbox_makh.Text = dgv_khachhang.CurrentRow.Cells[0].Value.ToString();
            tbox_tenkh.Text = dgv_khachhang.CurrentRow.Cells[1].Value.ToString();
            tbox_diachi.Text = dgv_khachhang.CurrentRow.Cells[2].Value.ToString();
            tbox_dienthoai.Text = dgv_khachhang.CurrentRow.Cells[3].Value.ToString();
        }
    }
}
