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
    public partial class frm_SanPham : Form
    {
        Classes.DataProcesser dtbase = new Classes.DataProcesser();
        Classes.Function fun = new Classes.Function();
        string file_anh = "";
        public frm_SanPham()
        {
            InitializeComponent();
        }

        private void frm_SanPham_Load(object sender, EventArgs e)
        {
            DataTable dtChatLieu = dtbase.DocBang("Select * from tblChatlieu");
            fun.FillComboBox(cbox_chatlieu, dtChatLieu, "TenChatlieu", "MaChatlieu");
            cbox_chatlieu.SelectedIndex = -1;

            DataTable dtSanPham = dtbase.DocBang("Select * from tblHang");
            dgv_hang.DataSource = dtSanPham;
            dgv_hang.Columns[0].HeaderText = "Mã Hàng";
            dgv_hang.Columns[1].HeaderText = "Tên Hàng";
            dgv_hang.Columns[2].HeaderText = "Mã Chất Liệu";
            dgv_hang.Columns[3].HeaderText = "Số Lượng";
            dgv_hang.Columns[4].HeaderText = "Đơn Giá Nhập";
            dgv_hang.Columns[5].HeaderText = "Đơn Giá Bán";
            dgv_hang.Columns[6].HeaderText = "Ảnh";
            dgv_hang.Columns[7].HeaderText = "Ghi chú";

            dgv_hang.Columns[0].Width = 150;
            dgv_hang.Columns[1].Width = 200;
            dgv_hang.Columns[2].Width = 150;
            dgv_hang.Columns[3].Width = 100;
            dgv_hang.Columns[4].Width = 150;
            dgv_hang.Columns[5].Width = 150;
            dgv_hang.Columns[6].Width = 200;
            dgv_hang.Columns[7].Width = 250;

            dgv_hang.BackgroundColor = Color.LightBlue;
            //dtSanPham.Dispose();

            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
        }

        private void btn_anh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlgOpen = new OpenFileDialog();
            dlgOpen.Filter = "Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg|GIF(*.gif)|*.gif|All files(*.*)|*.*";
            dlgOpen.FilterIndex = 3;
            dlgOpen.InitialDirectory = Application.StartupPath;
            dlgOpen.Title = "Chọn hình ảnh cho sản phẩm";
            if (dlgOpen.ShowDialog() == DialogResult.OK)
            {
                pbox_anh.Image = Image.FromFile(dlgOpen.FileName);
                string[] strings = dlgOpen.FileName.Split('\\');
                file_anh = strings[strings.Length - 1].ToString();
            }
        }
        void ResetValue()
        {
            tbox_mahang.Text = "";
            tbox_tenhang.Text = "";
            cbox_chatlieu.Text = "";
            tbox_slg.Text = "";
            tbox_dgnhap.Text = "";
            tbox_dgban.Text = "";
            pbox_anh.Image = null;
            tbox_ghichu.Text = "";
            tbox_mahang.Focus();
        }

        private void btn_themmoi_Click(object sender, EventArgs e)
        {
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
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

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if(tbox_mahang.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải nhập mã hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_mahang.Focus();
                return;
            }
            if (tbox_tenhang.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_tenhang.Focus();
                return;
            }
            if (cbox_chatlieu.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải chọn chất liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbox_chatlieu.Focus();
                return;
            }
            if (tbox_slg.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_slg.Focus();
                return;
            }
            if (tbox_dgnhap.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập đơn giá nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_dgnhap.Focus();
                return;
            }
            if (tbox_dgban.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập đơn giá bán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_dgban.Focus();
                return;
            }
            if(btn_themmoi.Enabled == true)
            {
                DataTable dtSP = dtbase.DocBang("Select MaHang from tblHang where MaHang='" + tbox_mahang.Text.Trim() + "'");
                if (dtSP.Rows.Count > 0)
                {
                    MessageBox.Show("Mã hàng này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tbox_mahang.Focus();
                    dtSP.Dispose();
                    return;
                }
                string sqlInsert = "Insert into tblHang(MaHang,TenHang,MaChatlieu,SoLuong,DonGiaNhap,DonGiaBan,Anh,GhiChu) values('" + tbox_mahang.Text.Trim() + "',N'" + tbox_tenhang.Text.Trim() + "','" + cbox_chatlieu.SelectedValue.ToString() + "'," + tbox_slg.Text.Trim() + "," + tbox_dgnhap.Text.Trim() + "," + tbox_dgban.Text.Trim() + ",'" + file_anh + "',N'" + tbox_ghichu.Text.Trim() + "')";
                dtbase.CapNhatDuLieu(sqlInsert);
            }
            if(btn_sua.Enabled == true)
            {
                string sqlUpdate = "Update tblHang set TenHang=N'" + tbox_tenhang.Text.Trim()
                                + "',MaChatlieu='" + cbox_chatlieu.SelectedValue.ToString()
                                + "',SoLuong=" + tbox_slg.Text.Trim()
                                + ",DonGiaNhap=" + tbox_dgnhap.Text.Trim()
                                + ",DonGiaBan=" + tbox_dgban.Text.Trim()
                                + ",Anh='" + file_anh + "',GhiChu=N'" + tbox_ghichu.Text.Trim()
                                + "' where MaHang='" + tbox_mahang.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sqlUpdate);
            }
            DataTable dtSanPham = dtbase.DocBang("Select * from tblHang");
            dgv_hang.DataSource = dtSanPham;
            
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_themmoi.Enabled = true;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;

            ResetValue();
        }

        private void dgv_hang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_sua.Enabled = true;
            btn_xoa.Enabled = true;
            btn_themmoi.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = true;

            tbox_mahang.Text = dgv_hang.CurrentRow.Cells[0].Value.ToString();
            tbox_tenhang.Text = dgv_hang.CurrentRow.Cells[1].Value.ToString();
            cbox_chatlieu.SelectedValue = dgv_hang.CurrentRow.Cells[2].Value.ToString();
            tbox_slg.Text = dgv_hang.CurrentRow.Cells[3].Value.ToString();
            tbox_dgnhap.Text = dgv_hang.CurrentRow.Cells[4].Value.ToString();
            tbox_dgban.Text = dgv_hang.CurrentRow.Cells[5].Value.ToString();
            try
            {
                pbox_anh.Image = Image.FromFile("Images\\Hang\\" + dgv_hang.CurrentRow.Cells[6].Value.ToString());
            }
            catch
            {
                pbox_anh.Image = null;
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            btn_themmoi.Enabled = false;   
            btn_xoa.Enabled = false;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban có muốn xóa không?", "Xóa mặt hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dtbase.CapNhatDuLieu("Delete tblHang where MaHang='" + tbox_mahang.Text + "'");
                dgv_hang.DataSource = dtbase.DocBang("select * from tblHang");
            }
            //Đưa form về trạng thái ban đầu
            //Cấm click các nút sửa, xóa, lưu và bỏ qua. Click được nút Thêm mới
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            btn_themmoi.Enabled = true;

            ResetValue();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
