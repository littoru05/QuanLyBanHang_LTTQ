namespace BHLuuniem_6_5
{
    partial class frm_ChatLieu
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
            this.lbl_dscl = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_thoat = new System.Windows.Forms.Button();
            this.btn_boqua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_luu = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbox_tencl = new System.Windows.Forms.TextBox();
            this.tbox_macl = new System.Windows.Forms.TextBox();
            this.lbl_tencl = new System.Windows.Forms.Label();
            this.lbl_macl = new System.Windows.Forms.Label();
            this.dgv_chatlieu = new System.Windows.Forms.DataGridView();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_chatlieu)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbl_dscl);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2133, 215);
            this.panel3.TabIndex = 5;
            // 
            // lbl_dscl
            // 
            this.lbl_dscl.AutoSize = true;
            this.lbl_dscl.Font = new System.Drawing.Font("Monotype Corsiva", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dscl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_dscl.Location = new System.Drawing.Point(659, 68);
            this.lbl_dscl.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_dscl.Name = "lbl_dscl";
            this.lbl_dscl.Size = new System.Drawing.Size(787, 72);
            this.lbl_dscl.TabIndex = 2;
            this.lbl_dscl.Text = "DANH SÁCH CÁC CHẤT LIỆU";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_thoat);
            this.panel2.Controls.Add(this.btn_boqua);
            this.panel2.Controls.Add(this.btn_xoa);
            this.panel2.Controls.Add(this.btn_sua);
            this.panel2.Controls.Add(this.btn_luu);
            this.panel2.Controls.Add(this.btn_them);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1616, 215);
            this.panel2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(517, 1190);
            this.panel2.TabIndex = 6;
            // 
            // btn_thoat
            // 
            this.btn_thoat.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_thoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_thoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_thoat.Location = new System.Drawing.Point(144, 899);
            this.btn_thoat.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_thoat.Name = "btn_thoat";
            this.btn_thoat.Size = new System.Drawing.Size(259, 88);
            this.btn_thoat.TabIndex = 5;
            this.btn_thoat.Text = "Thoát";
            this.btn_thoat.UseVisualStyleBackColor = false;
            this.btn_thoat.Click += new System.EventHandler(this.btn_thoat_Click);
            // 
            // btn_boqua
            // 
            this.btn_boqua.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_boqua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_boqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_boqua.Location = new System.Drawing.Point(144, 732);
            this.btn_boqua.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_boqua.Name = "btn_boqua";
            this.btn_boqua.Size = new System.Drawing.Size(259, 88);
            this.btn_boqua.TabIndex = 4;
            this.btn_boqua.Text = "Bỏ qua";
            this.btn_boqua.UseVisualStyleBackColor = false;
            this.btn_boqua.Click += new System.EventHandler(this.btn_boqua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xoa.Location = new System.Drawing.Point(144, 575);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(259, 88);
            this.btn_xoa.TabIndex = 3;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_sua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sua.Location = new System.Drawing.Point(144, 415);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(259, 88);
            this.btn_sua.TabIndex = 2;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_luu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_luu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_luu.Location = new System.Drawing.Point(144, 250);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(259, 88);
            this.btn_luu.TabIndex = 1;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_them.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_them.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_them.Location = new System.Drawing.Point(144, 86);
            this.btn_them.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(259, 88);
            this.btn_them.TabIndex = 0;
            this.btn_them.Text = "Thêm";
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tbox_tencl);
            this.panel1.Controls.Add(this.tbox_macl);
            this.panel1.Controls.Add(this.lbl_tencl);
            this.panel1.Controls.Add(this.lbl_macl);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 215);
            this.panel1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1616, 489);
            this.panel1.TabIndex = 6;
            // 
            // tbox_tencl
            // 
            this.tbox_tencl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_tencl.Location = new System.Drawing.Point(432, 296);
            this.tbox_tencl.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_tencl.Name = "tbox_tencl";
            this.tbox_tencl.Size = new System.Drawing.Size(708, 44);
            this.tbox_tencl.TabIndex = 3;
            // 
            // tbox_macl
            // 
            this.tbox_macl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tbox_macl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbox_macl.Location = new System.Drawing.Point(432, 138);
            this.tbox_macl.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tbox_macl.Name = "tbox_macl";
            this.tbox_macl.Size = new System.Drawing.Size(708, 44);
            this.tbox_macl.TabIndex = 2;
            // 
            // lbl_tencl
            // 
            this.lbl_tencl.AutoSize = true;
            this.lbl_tencl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tencl.Location = new System.Drawing.Point(176, 303);
            this.lbl_tencl.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_tencl.Name = "lbl_tencl";
            this.lbl_tencl.Size = new System.Drawing.Size(212, 38);
            this.lbl_tencl.TabIndex = 1;
            this.lbl_tencl.Text = "Tên chất liệu:";
            // 
            // lbl_macl
            // 
            this.lbl_macl.AutoSize = true;
            this.lbl_macl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_macl.Location = new System.Drawing.Point(176, 145);
            this.lbl_macl.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lbl_macl.Name = "lbl_macl";
            this.lbl_macl.Size = new System.Drawing.Size(201, 38);
            this.lbl_macl.TabIndex = 0;
            this.lbl_macl.Text = "Mã chất liệu:";
            // 
            // dgv_chatlieu
            // 
            this.dgv_chatlieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_chatlieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_chatlieu.Location = new System.Drawing.Point(0, 704);
            this.dgv_chatlieu.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dgv_chatlieu.Name = "dgv_chatlieu";
            this.dgv_chatlieu.RowHeadersWidth = 102;
            this.dgv_chatlieu.Size = new System.Drawing.Size(1616, 701);
            this.dgv_chatlieu.TabIndex = 7;
            this.dgv_chatlieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_chatlieu_CellClick);
            // 
            // frm_ChatLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(2133, 1405);
            this.Controls.Add(this.dgv_chatlieu);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "frm_ChatLieu";
            this.Text = "frm_ChatLieu";
            this.Load += new System.EventHandler(this.frm_ChatLieu_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_chatlieu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_dscl;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_thoat;
        private System.Windows.Forms.Button btn_boqua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tbox_tencl;
        private System.Windows.Forms.TextBox tbox_macl;
        private System.Windows.Forms.Label lbl_tencl;
        private System.Windows.Forms.Label lbl_macl;
        private System.Windows.Forms.DataGridView dgv_chatlieu;
    }
}