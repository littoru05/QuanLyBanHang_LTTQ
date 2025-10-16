namespace BHLuuniem_6_5
{
    partial class frm_Main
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mt_dmuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_chatlieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_nv = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_kh = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_hh = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_hdon = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_baocao = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_timkiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_trogiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mt_thoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mt_dmuc,
            this.mt_hdon,
            this.mt_baocao,
            this.mt_timkiem,
            this.mt_trogiup,
            this.mt_thoat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mt_dmuc
            // 
            this.mt_dmuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mt_chatlieu,
            this.mt_nv,
            this.mt_kh,
            this.mt_hh});
            this.mt_dmuc.Name = "mt_dmuc";
            this.mt_dmuc.Size = new System.Drawing.Size(74, 20);
            this.mt_dmuc.Text = "Danh mục";
            // 
            // mt_chatlieu
            // 
            this.mt_chatlieu.Name = "mt_chatlieu";
            this.mt_chatlieu.Size = new System.Drawing.Size(137, 22);
            this.mt_chatlieu.Text = "Chất liệu";
            this.mt_chatlieu.Click += new System.EventHandler(this.mt_chatlieu_Click);
            // 
            // mt_nv
            // 
            this.mt_nv.Name = "mt_nv";
            this.mt_nv.Size = new System.Drawing.Size(137, 22);
            this.mt_nv.Text = "Nhân viên";
            this.mt_nv.Click += new System.EventHandler(this.mt_nv_Click);
            // 
            // mt_kh
            // 
            this.mt_kh.Name = "mt_kh";
            this.mt_kh.Size = new System.Drawing.Size(137, 22);
            this.mt_kh.Text = "Khách hàng";
            this.mt_kh.Click += new System.EventHandler(this.mt_kh_Click);
            // 
            // mt_hh
            // 
            this.mt_hh.Name = "mt_hh";
            this.mt_hh.Size = new System.Drawing.Size(137, 22);
            this.mt_hh.Text = "Hàng hóa";
            this.mt_hh.Click += new System.EventHandler(this.mt_hh_Click);
            // 
            // mt_hdon
            // 
            this.mt_hdon.Name = "mt_hdon";
            this.mt_hdon.Size = new System.Drawing.Size(65, 20);
            this.mt_hdon.Text = "Hóa đơn";
            this.mt_hdon.Click += new System.EventHandler(this.mt_hdon_Click);
            // 
            // mt_baocao
            // 
            this.mt_baocao.Name = "mt_baocao";
            this.mt_baocao.Size = new System.Drawing.Size(61, 20);
            this.mt_baocao.Text = "Báo cáo";
            // 
            // mt_timkiem
            // 
            this.mt_timkiem.Name = "mt_timkiem";
            this.mt_timkiem.Size = new System.Drawing.Size(69, 20);
            this.mt_timkiem.Text = "Tìm kiếm";
            // 
            // mt_trogiup
            // 
            this.mt_trogiup.Name = "mt_trogiup";
            this.mt_trogiup.Size = new System.Drawing.Size(63, 20);
            this.mt_trogiup.Text = "Trợ giúp";
            // 
            // mt_thoat
            // 
            this.mt_thoat.Name = "mt_thoat";
            this.mt_thoat.Size = new System.Drawing.Size(50, 20);
            this.mt_thoat.Text = "Thoát";
            // 
            // frm_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 589);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.Name = "frm_Main";
            this.Text = "frm_banhang";
            this.Load += new System.EventHandler(this.frm_Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mt_dmuc;
        private System.Windows.Forms.ToolStripMenuItem mt_chatlieu;
        private System.Windows.Forms.ToolStripMenuItem mt_nv;
        private System.Windows.Forms.ToolStripMenuItem mt_kh;
        private System.Windows.Forms.ToolStripMenuItem mt_hh;
        private System.Windows.Forms.ToolStripMenuItem mt_hdon;
        private System.Windows.Forms.ToolStripMenuItem mt_baocao;
        private System.Windows.Forms.ToolStripMenuItem mt_timkiem;
        private System.Windows.Forms.ToolStripMenuItem mt_trogiup;
        private System.Windows.Forms.ToolStripMenuItem mt_thoat;
    }
}

