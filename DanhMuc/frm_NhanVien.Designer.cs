namespace BHLuuniem_6_5
{
    partial class frm_NhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_dsnv = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtn_nu = new System.Windows.Forms.RadioButton();
            this.rbtn_nam = new System.Windows.Forms.RadioButton();
            this.lbl_gioitinh = new System.Windows.Forms.Label();
            this.lbl_ngaysinh = new System.Windows.Forms.Label();
            this.tbox_dienthoai = new System.Windows.Forms.TextBox();
            this.tbox_diachi = new System.Windows.Forms.TextBox();
            this.lbl_dienthoai = new System.Windows.Forms.Label();
            this.lbl_diachi = new System.Windows.Forms.Label();
            this.tbox_tennv = new System.Windows.Forms.TextBox();
            this.tbox_manv = new System.Windows.Forms.TextBox();
            this.lbl_tennv = new System.Windows.Forms.Label();
            this.lbl_manv = new System.Windows.Forms.Label();
            this.dgv_nhanvien = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_thoat = new System.Windows.Forms.Button();
            this.btn_boqua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_luu = new System.Windows.Forms.Button();
            this.btn_themmoi = new System.Windows.Forms.Button();
            this.dtp_ngaysinh = new System.Windows.Forms.DateTimePicker();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_nhanvien)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbl_dsnv);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2133, 107);
            this.panel3.TabIndex = 14;
            // 
            // lbl_dsnv
            // 
            this.lbl_dsnv.AutoSize = true;
            this.lbl_dsnv.Font = new System.Drawing.Font("Monotype Corsiva", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dsnv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_dsnv.Location = new System.Drawing.Point(664, 19);
            this.lbl_dsnv.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_dsnv.Name = "lbl_dsnv";
            this.lbl_dsnv.Size = new System.Drawing.Size(805, 72);
            this.lbl_dsnv.TabIndex = 11;
            this.lbl_dsnv.Text = "DANH SÁCH CÁC NHÂN VIÊN";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtp_ngaysinh);
            this.panel1.Controls.Add(this.rbtn_nu);
            this.panel1.Controls.Add(this.rbtn_nam);
            this.panel1.Controls.Add(this.lbl_gioitinh);
            this.panel1.Controls.Add(this.lbl_ngaysinh);
            this.panel1.Controls.Add(this.tbox_dienthoai);
            this.panel1.Controls.Add(this.tbox_diachi);
            this.panel1.Controls.Add(this.lbl_dienthoai);
            this.panel1.Controls.Add(this.lbl_diachi);
            this.panel1.Controls.Add(this.tbox_tennv);
            this.panel1.Controls.Add(this.tbox_manv);
            this.panel1.Controls.Add(this.lbl_tennv);
            this.panel1.Controls.Add(this.lbl_manv);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 107);
            this.panel1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2133, 501);
            this.panel1.TabIndex = 15;
            // 
            // rbtn_nu
            // 
            this.rbtn_nu.AutoSize = true;
            this.rbtn_nu.Location = new System.Drawing.Point(699, 410);
            this.rbtn_nu.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtn_nu.Name = "rbtn_nu";
            this.rbtn_nu.Size = new System.Drawing.Size(87, 36);
            this.rbtn_nu.TabIndex = 12;
            this.rbtn_nu.TabStop = true;
            this.rbtn_nu.Text = "Nữ";
            this.rbtn_nu.UseVisualStyleBackColor = true;
            // 
            // rbtn_nam
            // 
            this.rbtn_nam.AutoSize = true;
            this.rbtn_nam.Location = new System.Drawing.Point(309, 410);
            this.rbtn_nam.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.rbtn_nam.Name = "rbtn_nam";
            this.rbtn_nam.Size = new System.Drawing.Size(110, 36);
            this.rbtn_nam.TabIndex = 11;
            this.rbtn_nam.TabStop = true;
            this.rbtn_nam.Text = "Nam";
            this.rbtn_nam.UseVisualStyleBackColor = true;
            // 
            // lbl_gioitinh
            // 
            this.lbl_gioitinh.AutoSize = true;
            this.lbl_gioitinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gioitinh.Location = new System.Drawing.Point(67, 415);
            this.lbl_gioitinh.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_gioitinh.Name = "lbl_gioitinh";
            this.lbl_gioitinh.Size = new System.Drawing.Size(128, 32);
            this.lbl_gioitinh.TabIndex = 10;
            this.lbl_gioitinh.Text = "Giới tính:";
            // 
            // lbl_ngaysinh
            // 
            this.lbl_ngaysinh.AutoSize = true;
            this.lbl_ngaysinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ngaysinh.Location = new System.Drawing.Point(53, 279);
            this.lbl_ngaysinh.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_ngaysinh.Name = "lbl_ngaysinh";
            this.lbl_ngaysinh.Size = new System.Drawing.Size(148, 32);
            this.lbl_ngaysinh.TabIndex = 8;
            this.lbl_ngaysinh.Text = "Ngày sinh:";
            // 
            // tbox_dienthoai
            // 
            this.tbox_dienthoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_dienthoai.Location = new System.Drawing.Point(1293, 272);
            this.tbox_dienthoai.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_dienthoai.MaxLength = 10;
            this.tbox_dienthoai.Name = "tbox_dienthoai";
            this.tbox_dienthoai.Size = new System.Drawing.Size(609, 39);
            this.tbox_dienthoai.TabIndex = 7;
            // 
            // tbox_diachi
            // 
            this.tbox_diachi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_diachi.Location = new System.Drawing.Point(1293, 60);
            this.tbox_diachi.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_diachi.Multiline = true;
            this.tbox_diachi.Name = "tbox_diachi";
            this.tbox_diachi.Size = new System.Drawing.Size(609, 161);
            this.tbox_diachi.TabIndex = 6;
            // 
            // lbl_dienthoai
            // 
            this.lbl_dienthoai.AutoSize = true;
            this.lbl_dienthoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dienthoai.Location = new System.Drawing.Point(1037, 279);
            this.lbl_dienthoai.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_dienthoai.Name = "lbl_dienthoai";
            this.lbl_dienthoai.Size = new System.Drawing.Size(151, 32);
            this.lbl_dienthoai.TabIndex = 5;
            this.lbl_dienthoai.Text = "Điện thoại:";
            // 
            // lbl_diachi
            // 
            this.lbl_diachi.AutoSize = true;
            this.lbl_diachi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_diachi.Location = new System.Drawing.Point(1037, 67);
            this.lbl_diachi.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_diachi.Name = "lbl_diachi";
            this.lbl_diachi.Size = new System.Drawing.Size(109, 32);
            this.lbl_diachi.TabIndex = 4;
            this.lbl_diachi.Text = "Địa chỉ:";
            // 
            // tbox_tennv
            // 
            this.tbox_tennv.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_tennv.Location = new System.Drawing.Point(309, 165);
            this.tbox_tennv.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_tennv.Name = "tbox_tennv";
            this.tbox_tennv.Size = new System.Drawing.Size(609, 39);
            this.tbox_tennv.TabIndex = 3;
            // 
            // tbox_manv
            // 
            this.tbox_manv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tbox_manv.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_manv.Location = new System.Drawing.Point(309, 60);
            this.tbox_manv.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_manv.Name = "tbox_manv";
            this.tbox_manv.Size = new System.Drawing.Size(609, 39);
            this.tbox_manv.TabIndex = 2;
            // 
            // lbl_tennv
            // 
            this.lbl_tennv.AutoSize = true;
            this.lbl_tennv.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tennv.Location = new System.Drawing.Point(53, 172);
            this.lbl_tennv.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_tennv.Name = "lbl_tennv";
            this.lbl_tennv.Size = new System.Drawing.Size(202, 32);
            this.lbl_tennv.TabIndex = 1;
            this.lbl_tennv.Text = "Tên nhân viên:";
            // 
            // lbl_manv
            // 
            this.lbl_manv.AutoSize = true;
            this.lbl_manv.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_manv.Location = new System.Drawing.Point(53, 67);
            this.lbl_manv.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_manv.Name = "lbl_manv";
            this.lbl_manv.Size = new System.Drawing.Size(192, 32);
            this.lbl_manv.TabIndex = 0;
            this.lbl_manv.Text = "Mã nhân viên:";
            // 
            // dgv_nhanvien
            // 
            this.dgv_nhanvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_nhanvien.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgv_nhanvien.Location = new System.Drawing.Point(0, 608);
            this.dgv_nhanvien.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dgv_nhanvien.Name = "dgv_nhanvien";
            this.dgv_nhanvien.RowHeadersWidth = 102;
            this.dgv_nhanvien.Size = new System.Drawing.Size(2133, 477);
            this.dgv_nhanvien.TabIndex = 16;
            this.dgv_nhanvien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_nhanvien_CellClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_thoat);
            this.panel2.Controls.Add(this.btn_boqua);
            this.panel2.Controls.Add(this.btn_xoa);
            this.panel2.Controls.Add(this.btn_sua);
            this.panel2.Controls.Add(this.btn_luu);
            this.panel2.Controls.Add(this.btn_themmoi);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 1085);
            this.panel2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2133, 320);
            this.panel2.TabIndex = 17;
            // 
            // btn_thoat
            // 
            this.btn_thoat.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_thoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_thoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_thoat.Location = new System.Drawing.Point(1784, 122);
            this.btn_thoat.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_thoat.Name = "btn_thoat";
            this.btn_thoat.Size = new System.Drawing.Size(213, 81);
            this.btn_thoat.TabIndex = 29;
            this.btn_thoat.Text = "Thoát";
            this.btn_thoat.UseVisualStyleBackColor = false;
            this.btn_thoat.Click += new System.EventHandler(this.btn_thoat_Click);
            // 
            // btn_boqua
            // 
            this.btn_boqua.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_boqua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_boqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_boqua.Location = new System.Drawing.Point(1472, 122);
            this.btn_boqua.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_boqua.Name = "btn_boqua";
            this.btn_boqua.Size = new System.Drawing.Size(213, 81);
            this.btn_boqua.TabIndex = 28;
            this.btn_boqua.Text = "Bỏ qua";
            this.btn_boqua.UseVisualStyleBackColor = false;
            this.btn_boqua.Click += new System.EventHandler(this.btn_boqua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xoa.Location = new System.Drawing.Point(1144, 122);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(213, 81);
            this.btn_xoa.TabIndex = 27;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_sua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sua.Location = new System.Drawing.Point(811, 122);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(213, 81);
            this.btn_sua.TabIndex = 26;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_luu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_luu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_luu.Location = new System.Drawing.Point(461, 122);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(213, 81);
            this.btn_luu.TabIndex = 25;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // btn_themmoi
            // 
            this.btn_themmoi.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_themmoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_themmoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_themmoi.Location = new System.Drawing.Point(133, 122);
            this.btn_themmoi.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_themmoi.Name = "btn_themmoi";
            this.btn_themmoi.Size = new System.Drawing.Size(213, 81);
            this.btn_themmoi.TabIndex = 24;
            this.btn_themmoi.Text = "Thêm mới";
            this.btn_themmoi.UseVisualStyleBackColor = false;
            this.btn_themmoi.Click += new System.EventHandler(this.btn_themmoi_Click);
            // 
            // dtp_ngaysinh
            // 
            this.dtp_ngaysinh.CustomFormat = "";
            this.dtp_ngaysinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_ngaysinh.Location = new System.Drawing.Point(309, 273);
            this.dtp_ngaysinh.Name = "dtp_ngaysinh";
            this.dtp_ngaysinh.Size = new System.Drawing.Size(365, 38);
            this.dtp_ngaysinh.TabIndex = 13;
            // 
            // frm_NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(2133, 1405);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgv_nhanvien);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "frm_NhanVien";
            this.Text = "frm_NhanVien";
            this.Load += new System.EventHandler(this.frm_NhanVien_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_nhanvien)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_dsnv;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtn_nu;
        private System.Windows.Forms.RadioButton rbtn_nam;
        private System.Windows.Forms.Label lbl_gioitinh;
        private System.Windows.Forms.Label lbl_ngaysinh;
        private System.Windows.Forms.TextBox tbox_dienthoai;
        private System.Windows.Forms.TextBox tbox_diachi;
        private System.Windows.Forms.Label lbl_dienthoai;
        private System.Windows.Forms.Label lbl_diachi;
        private System.Windows.Forms.TextBox tbox_tennv;
        private System.Windows.Forms.TextBox tbox_manv;
        private System.Windows.Forms.Label lbl_tennv;
        private System.Windows.Forms.Label lbl_manv;
        private System.Windows.Forms.DataGridView dgv_nhanvien;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_thoat;
        private System.Windows.Forms.Button btn_boqua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Button btn_themmoi;
        private System.Windows.Forms.DateTimePicker dtp_ngaysinh;
    }
}