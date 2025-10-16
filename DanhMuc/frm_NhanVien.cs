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
    public partial class frm_NhanVien : Form
    {
        Classes.DataProcesser dtbase = new Classes.DataProcesser();
        public frm_NhanVien()
        {
            InitializeComponent();
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            DataTable dtKhachHang = dtbase.DocBang("Select * from tblNhanvien");
            dgv_nhanvien.DataSource = dtKhachHang;
            dgv_nhanvien.Columns[0].HeaderText = "Mã Nhân Viên";
            dgv_nhanvien.Columns[1].HeaderText = "Tên Nhân Viên";
            dgv_nhanvien.Columns[2].HeaderText = "Giới tính";
            dgv_nhanvien.Columns[3].HeaderText = "Địa Chỉ";
            dgv_nhanvien.Columns[4].HeaderText = "Điện Thoại";
            dgv_nhanvien.Columns[5].HeaderText = "Ngày Sinh";

            dgv_nhanvien.Columns[0].Width = 200;
            dgv_nhanvien.Columns[1].Width = 150;
            dgv_nhanvien.Columns[2].Width = 150;
            dgv_nhanvien.Columns[3].Width = 200;
            dgv_nhanvien.Columns[4].Width = 150;
            dgv_nhanvien.Columns[5].Width = 200;

            dgv_nhanvien.BackgroundColor = Color.LightBlue;
            //dtSanPham.Dispose();

            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
        }
        void ResetValue()
        {
            tbox_manv.Text = "";
            tbox_tennv.Text = "";
            rbtn_nam.Checked = false;
            rbtn_nu.Checked = false;
            tbox_diachi.Text = "";
            tbox_dienthoai.Text = "";
            dtp_ngaysinh.Value = DateTime.Now;
        }
        private void btn_themmoi_Click(object sender, EventArgs e)
        {
            tbox_manv.Enabled = true;
            rbtn_nam.Enabled = true;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
            tbox_manv.Focus();
            ResetValue();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if(tbox_manv.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_manv.Focus();
                return;
            }
            if (tbox_tennv.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information );
                tbox_tennv.Focus();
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
            if (rbtn_nam.Checked == false && rbtn_nu.Checked == false)
            {
                MessageBox.Show("Bạn phải chọn giới tính", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rbtn_nam.Focus();
                return;
            }
            if (btn_themmoi.Enabled == true)
            {
                DataTable dtNV = dtbase.DocBang("Select MaNhanVien from tblNhanvien where MaNhanvien='" + tbox_manv.Text.Trim() + "'");
                if (dtNV.Rows.Count > 0)
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tbox_manv.Focus();
                    return;
                }
                string gioitinh = "";
                if (rbtn_nam.Checked == true)
                    gioitinh = "Nam";
                else 
                    gioitinh = "Nữ";
                DateTime ngaysinh = dtp_ngaysinh.Value;
                string sql = "Insert into tblNhanvien(MaNhanvien,TenNhanvien,Gioitinh,Diachi,Dienthoai,Ngaysinh) values('" + 
                    tbox_manv.Text.Trim() + "',N'" + tbox_tennv.Text.Trim() + "',N'" + 
                    gioitinh + "',N'" + tbox_diachi.Text.Trim() + "',N'" + 
                    tbox_dienthoai.Text.Trim() + "','" + ngaysinh.ToString("yyyy-MM-dd") + "')";
                dtbase.CapNhatDuLieu(sql);
                ResetValue();
            }
            if (btn_sua.Enabled == true)
            {
                string gioitinh = "";
                if (rbtn_nam.Checked == true)
                    gioitinh = "Nam";
                else
                    gioitinh = "Nữ";
                DateTime ngaysinh = dtp_ngaysinh.Value;
                string sql = "Update tblNhanvien set TenNhanvien=N'" + 
                    tbox_tennv.Text.Trim() + "',Gioitinh=N'" + gioitinh + "',Diachi=N'" + 
                    tbox_diachi.Text.Trim() + "',Dienthoai=N'" + tbox_dienthoai.Text.Trim() + "',Ngaysinh='" +
                    ngaysinh.ToString("yyyy-MM-dd") + "' where MaNhanvien='" + tbox_manv.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sql);
                ResetValue();
            }
            DataTable dtNhanVien = dtbase.DocBang("Select * from tblNhanvien");
            dgv_nhanvien.DataSource = dtNhanVien;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            ResetValue();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            tbox_manv.Enabled = false;
            btn_themmoi.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "Delete tblNhanvien where MaNhanvien='" + tbox_manv.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sql);
                DataTable dtNhanVien = dtbase.DocBang("Select * from tblNhanvien");
                dgv_nhanvien.DataSource = dtNhanVien;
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

        private void dgv_nhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tbox_manv.Enabled = false;
            btn_sua.Enabled = true;
            btn_xoa.Enabled = true;
            btn_themmoi.Enabled = true;
            btn_boqua.Enabled = true;
            btn_luu.Enabled = false;

            tbox_manv.Text = dgv_nhanvien.CurrentRow.Cells[0].Value.ToString();
            tbox_tennv.Text = dgv_nhanvien.CurrentRow.Cells[1].Value.ToString();
            if (dgv_nhanvien.CurrentRow.Cells[2].Value.ToString() == "Nam")
                rbtn_nam.Checked = true;
            else
                rbtn_nu.Checked = true;
            tbox_diachi.Text = dgv_nhanvien.CurrentRow.Cells[3].Value.ToString();
            tbox_dienthoai.Text = dgv_nhanvien.CurrentRow.Cells[4].Value.ToString();
            DateTime ngaysinh;
            if (DateTime.TryParse(dgv_nhanvien.CurrentRow.Cells[5].Value.ToString(), out ngaysinh))
            {
                dtp_ngaysinh.Value = ngaysinh;
            }
            else
            {
                dtp_ngaysinh.Value = DateTime.Now;
            }
        }
    }
}
