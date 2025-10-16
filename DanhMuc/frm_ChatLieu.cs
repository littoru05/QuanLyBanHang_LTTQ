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
    public partial class frm_ChatLieu : Form
    {
        Classes.DataProcesser dtbase = new Classes.DataProcesser();
        Classes.Function fun = new Classes.Function();
        public frm_ChatLieu()
        {
            InitializeComponent();
        }

        private void frm_ChatLieu_Load(object sender, EventArgs e)
        {
            DataTable dtChatLieu = dtbase.DocBang("select * from tblChatlieu");
            dgv_chatlieu.DataSource = dtChatLieu;
            //Định dạng dataGrid
            dgv_chatlieu.Columns[0].HeaderText = "Mã chất liệu";
            dgv_chatlieu.Columns[1].HeaderText = "Tên chất liệu";
            dgv_chatlieu.Columns[0].Width = 150;
            dgv_chatlieu.Columns[1].Width = 250;
            dgv_chatlieu.BackgroundColor = Color.LightBlue;

            btn_xoa.Enabled = false;
            btn_sua.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            btn_them.Enabled = true;
        }

        private void dgv_chatlieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tbox_macl.Text = dgv_chatlieu.CurrentRow.Cells[0].Value.ToString();
            tbox_tencl.Text = dgv_chatlieu.CurrentRow.Cells[1].Value.ToString();

            tbox_macl.Enabled = false;
            btn_sua.Enabled = true;
            btn_xoa.Enabled = true;
            btn_them.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = true;
        }

        void ResetValue()
        {
            tbox_macl.Text = "";
            tbox_tencl.Text = "";
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (tbox_macl.Text == "")
            {
                MessageBox.Show("Bạn phải chọn chất liệu để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            tbox_macl.Enabled = false;   
            tbox_tencl.Enabled = true;   

            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
            btn_them.Enabled = false;
            btn_xoa.Enabled = false;
            btn_sua.Enabled = true;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            ResetValue();
            tbox_macl.Enabled = true;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = true;
            btn_boqua.Enabled = true;
            btn_them.Enabled = false;
            tbox_macl.Focus();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if (tbox_macl.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã chất liệu!");
                tbox_macl.Focus();
                return;
            }
            if (tbox_tencl.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên chất liệu!");
                tbox_tencl.Focus();
                return;
            }
            if (btn_them.Enabled == false && btn_sua.Enabled == false)
            {
                DataTable dt = dtbase.DocBang("Select * from tblChatlieu where MaChatlieu='" + tbox_macl.Text.Trim() + "'");
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã chất liệu này đã có, hãy nhập mã khác!");
                    return;
                }

                string sqlInsert = "Insert into tblChatlieu values('" + tbox_macl.Text.Trim() + "', N'" + tbox_tencl.Text.Trim() + "')";
                dtbase.CapNhatDuLieu(sqlInsert);
                MessageBox.Show("Thêm chất liệu mới thành công!");
            }
            else 
            {
                string sqlUpdate = "Update tblChatlieu set TenChatlieu = N'" + tbox_tencl.Text.Trim() +
                                   "' where MaChatlieu = '" + tbox_macl.Text.Trim() + "'";
                dtbase.CapNhatDuLieu(sqlUpdate);
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            dgv_chatlieu.DataSource = dtbase.DocBang("Select * from tblChatlieu");
            ResetValue();

            btn_them.Enabled = true;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;
            tbox_macl.Enabled = false;
            tbox_tencl.Enabled = false;
        }

        private void btn_boqua_Click(object sender, EventArgs e)
        {
            btn_boqua.Enabled = false;
            btn_luu.Enabled = false;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_them.Enabled = true;
            ResetValue();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chất liệu này không?", "Thông báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                dtbase.CapNhatDuLieu("delete tblChatlieu where MaChatlieu='" + tbox_macl.Text + "'");
                dgv_chatlieu.DataSource = dtbase.DocBang("select * from tblChatlieu");
                ResetValue();
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                btn_luu.Enabled = true;
                btn_boqua.Enabled = false;
                btn_them.Enabled = true;
            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK) this.Close();
        }

    }  
}
