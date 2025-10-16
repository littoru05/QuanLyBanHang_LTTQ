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
    public partial class frm_HDBan : Form
    {
        Classes.DataProcesser db = new Classes.DataProcesser();
        Classes.Function fun = new Classes.Function();
        bool isLoading = false;
        bool isAdding = false;
        public frm_HDBan()
        {
            InitializeComponent();
        }
        private void frm_HDBan_Load(object sender, EventArgs e)
        {
            isLoading = true;

            DataTable dtNV = db.DocBang("SELECT * FROM tblNhanvien");
            fun.FillComboBox(cbox_manv, dtNV, "MaNhanvien", "MaNhanvien"); // hiển thị mã NV
            cbox_manv.SelectedIndex = -1;

            DataTable dtKH = db.DocBang("SELECT * FROM tblKhach");
            fun.FillComboBox(cbox_makh, dtKH, "MaKhach", "MaKhach"); // hiển thị mã KH
            cbox_makh.SelectedIndex = -1;

            DataTable dtHang = db.DocBang("SELECT * FROM tblHang");
            fun.FillComboBox(cbox_mahang, dtHang, "MaHang", "MaHang"); // hiển thị mã hàng
            cbox_mahang.SelectedIndex = -1; dgv_hoadon.DataSource = db.DocBang("Select * from tblHDBan");

            isLoading = false;

            DataTable dtHDBan = db.DocBang("Select * from tblHDBan");
            dgv_hoadon.DataSource = dtHDBan;
            dgv_hoadon.Columns[0].HeaderText = "Mã Hóa Đơn Bán";
            dgv_hoadon.Columns[1].HeaderText = "Mã Nhân Viên";
            dgv_hoadon.Columns[2].HeaderText = "Ngày Bán";
            dgv_hoadon.Columns[3].HeaderText = "Mã Khách Hàng";
            dgv_hoadon.Columns[4].HeaderText = "Mã Hàng";
            dgv_hoadon.Columns[5].HeaderText = "Số Lượng";
            dgv_hoadon.Columns[6].HeaderText = "Giảm Giá";
            dgv_hoadon.Columns[7].HeaderText = "Thành Tiền";

            dgv_hoadon.Columns[0].Width = 150;
            dgv_hoadon.Columns[1].Width = 200;
            dgv_hoadon.Columns[2].Width = 150;
            dgv_hoadon.Columns[3].Width = 100;
            dgv_hoadon.Columns[4].Width = 150;
            dgv_hoadon.Columns[5].Width = 150;
            dgv_hoadon.Columns[6].Width = 200;
            dgv_hoadon.Columns[7].Width = 250;

            dgv_hoadon.BackgroundColor = Color.LightBlue;

            btn_dong.Enabled = true;
            btn_luu.Enabled = false;
            btn_them.Enabled = true;
            btn_inhd.Enabled = false;
            btn_huy.Enabled = false;

            TinhTongTien();
        }
        void ResetValue()
        {
            tbox_mahd.Text = "";
            cbox_manv.Text = "";
            dtp_ngayban.Value = DateTime.Now;
            cbox_makh.Text = "";
            cbox_mahang.Text = "";
            tbox_slg.Text = "";
            tbox_dongia.Text = "";
            tbox_giamgia.Text = "";
            tbox_thanhtien.Text = "";
        }
        private string TaoMaHDBanMoi()
        {
            string sql = "SELECT TOP 1 MaHDBan FROM tblHDBan ORDER BY MaHDBan DESC";
            DataTable dt = db.DocBang(sql);

            string maMoi = "HD01";
            if (dt.Rows.Count > 0)
            {
                string maCu = dt.Rows[0]["MaHDBan"].ToString().Trim();
                if (maCu.Length >= 3)
                {
                    int so = int.Parse(maCu.Substring(2));
                    so++;
                    maMoi = "HD" + so.ToString("D2");
                }
            }

            return maMoi;
        }
        void TinhThanhTien()
        {
            double sl, dg, gg, tt;
            double.TryParse(tbox_slg.Text, out sl);
            double.TryParse(tbox_dongia.Text, out dg);
            double.TryParse(tbox_giamgia.Text, out gg);
            tt = sl * dg - sl * dg * gg / 100;
            tbox_thanhtien.Text = tt.ToString("N0");
        }
        private void TinhTongTien()
        {
            string sql = "SELECT ISNULL(SUM(Thanhtien), 0) AS TongTien FROM tblHDBan";
            DataTable dt = db.DocBang(sql);
            if (dt.Rows.Count > 0)
            {
                double tong = Convert.ToDouble(dt.Rows[0]["TongTien"]);
                tbox_tongtien.Text = tong.ToString("N0"); 
            }
        }

        private void cbox_manv_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cbox_manv.SelectedValue == null) return;

            string maNV = cbox_manv.SelectedValue.ToString();
            string sql = "SELECT TenNhanvien FROM tblNhanvien WHERE MaNhanvien = N'" + maNV + "'";
            DataTable dt = db.DocBang(sql);

            if (dt.Rows.Count > 0)
            {
                tbox_tennv.Text = dt.Rows[0]["TenNhanvien"].ToString();
            }
            else
            {
                MessageBox.Show("Mã nhân viên không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbox_tennv.Clear();
                cbox_manv.Focus();
            }
        }

        private void cbox_makh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cbox_makh.SelectedValue == null) return;

            string maKH = cbox_makh.SelectedValue.ToString();
            string sql = "SELECT TenKhach, Diachi, Dienthoai FROM tblKhach WHERE MaKhach = N'" + maKH + "'";
            DataTable dt = db.DocBang(sql);

            if (dt.Rows.Count > 0)
            {
                tbox_tenkh.Text = dt.Rows[0]["TenKhach"].ToString();
                tbox_diachi.Text = dt.Rows[0]["Diachi"].ToString();
                tbox_dienthoai.Text = dt.Rows[0]["Dienthoai"].ToString();
            }
            else
            {
                MessageBox.Show("Mã khách hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbox_tenkh.Clear();
                tbox_diachi.Clear();
                tbox_dienthoai.Clear();
                cbox_makh.Focus();
            }
        }

        private void cbox_mahang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cbox_mahang.SelectedValue == null) return;

            string maHang = cbox_mahang.SelectedValue.ToString();
            string sql = "SELECT TenHang, DonGiaBan FROM tblHang WHERE MaHang = N'" + maHang + "'";
            DataTable dt = db.DocBang(sql);

            if (dt.Rows.Count > 0)
            {
                tbox_tenhang.Text = dt.Rows[0]["TenHang"].ToString();
                tbox_dongia.Text = dt.Rows[0]["DonGiaBan"].ToString();
                TinhThanhTien();
            }
            else
            {
                MessageBox.Show("Mã hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbox_tenhang.Clear();
                tbox_dongia.Clear();
                cbox_mahang.Focus();
            }
        }


        private void btn_them_Click(object sender, EventArgs e)
        {
            ResetValue();  
            tbox_mahd.Text = TaoMaHDBanMoi(); 
            isAdding = true;
            btn_dong.Enabled = false;
            btn_luu.Enabled = true;
            btn_inhd.Enabled = false;
            btn_huy.Enabled = false;
        }

        private void tbox_slg_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if(tbox_mahd.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải nhập mã hóa đơn bán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_mahd.Focus();
                return;
            }
            if(cbox_manv.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải chọn mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbox_manv.Focus();
                return;
            }
            if(cbox_makh.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải chọn mã khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbox_makh.Focus();
                return;
            }
            if(cbox_mahang.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải chọn mã hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbox_mahang.Focus();
                return;
            }
            if(tbox_slg.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_slg.Focus();
                return;
            }
            if(tbox_giamgia.Text.Trim()=="")
            {
                MessageBox.Show("Bạn phải nhập giảm giá", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbox_giamgia.Focus();
                return;
            }
            string maNV = cbox_manv.SelectedValue.ToString();
            string maKH = cbox_makh.SelectedValue.ToString();
            string maHang = cbox_mahang.SelectedValue.ToString();

            DataTable dtDG = db.DocBang($"SELECT DonGiaBan FROM tblHang WHERE MaHang = N'{maHang}'");
            double dg = Convert.ToDouble(dtDG.Rows[0]["DonGiaBan"]);
            double sl = Convert.ToDouble(tbox_slg.Text);
            double gg = Convert.ToDouble(tbox_giamgia.Text);
            double tt = sl * dg - sl * dg * gg / 100;

            if (isAdding)
            {
                string sqlInsert =
                    "INSERT INTO tblHDBan (MaHDBan, MaNhanvien, Ngayban, MaKhach, MaHang, Soluong, Giamgia, Thanhtien) " +
                    $"VALUES (N'{tbox_mahd.Text.Trim()}', N'{maNV}', '{dtp_ngayban.Value:yyyy-MM-dd}', " +
                    $"N'{maKH}', N'{maHang}', {sl}, {gg}, {tt})";

                db.CapNhatDuLieu(sqlInsert);

                dgv_hoadon.DataSource = db.DocBang("SELECT * FROM tblHDBan");
                MessageBox.Show("Đã lưu hóa đơn mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetValue();
                isAdding = false;
                btn_luu.Enabled = false;
                btn_them.Enabled = true;
                btn_dong.Enabled = true;
                btn_inhd.Enabled = true;
                btn_huy.Enabled = false;

                TinhTongTien();
            }

        }

        private void btn_huy_Click(object sender, EventArgs e)
        {

        }

        private void btn_inhd_Click(object sender, EventArgs e)
        {

        }

        private void btn_dong_Click(object sender, EventArgs e)
        {

        }

        private void dgv_hoadon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_hoadon_DoubleClick(object sender, EventArgs e)
        {
            if (dgv_hoadon.CurrentRow == null) return;

            string maHDBan = dgv_hoadon.CurrentRow.Cells["MaHDBan"].Value.ToString();
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn " + maHDBan + " không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string sqlDelete = "DELETE FROM tblHDBan WHERE MaHDBan = N'" + maHDBan + "'";
                db.CapNhatDuLieu(sqlDelete);
                dgv_hoadon.DataSource = db.DocBang("SELECT * FROM tblHDBan");
                TinhTongTien();
            }
        }
    }
}
