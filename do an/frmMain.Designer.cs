namespace do_an
{
    partial class frmMain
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
            this.btnQuanLyHocVien = new System.Windows.Forms.Button();
            this.btnQuanLyKhoaHoc = new System.Windows.Forms.Button();
            this.btnQuanLyLopHoc = new System.Windows.Forms.Button();
            this.btnQuanLyNhanVien = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnQuanLyHocVien
            // 
            this.btnQuanLyHocVien.Location = new System.Drawing.Point(151, 106);
            this.btnQuanLyHocVien.Name = "btnQuanLyHocVien";
            this.btnQuanLyHocVien.Size = new System.Drawing.Size(149, 42);
            this.btnQuanLyHocVien.TabIndex = 0;
            this.btnQuanLyHocVien.Text = "Quản Lý Học Viên";
            this.btnQuanLyHocVien.UseVisualStyleBackColor = true;
            this.btnQuanLyHocVien.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnQuanLyKhoaHoc
            // 
            this.btnQuanLyKhoaHoc.Location = new System.Drawing.Point(151, 184);
            this.btnQuanLyKhoaHoc.Name = "btnQuanLyKhoaHoc";
            this.btnQuanLyKhoaHoc.Size = new System.Drawing.Size(149, 42);
            this.btnQuanLyKhoaHoc.TabIndex = 1;
            this.btnQuanLyKhoaHoc.Text = "Quản Lý Khóa Học";
            this.btnQuanLyKhoaHoc.UseVisualStyleBackColor = true;
            this.btnQuanLyKhoaHoc.Click += new System.EventHandler(this.btnQuanLyKhoaHoc_Click);
            // 
            // btnQuanLyLopHoc
            // 
            this.btnQuanLyLopHoc.Location = new System.Drawing.Point(335, 106);
            this.btnQuanLyLopHoc.Name = "btnQuanLyLopHoc";
            this.btnQuanLyLopHoc.Size = new System.Drawing.Size(155, 42);
            this.btnQuanLyLopHoc.TabIndex = 2;
            this.btnQuanLyLopHoc.Text = "Quán Lý lớp Học";
            this.btnQuanLyLopHoc.UseVisualStyleBackColor = true;
            this.btnQuanLyLopHoc.Click += new System.EventHandler(this.btnQuanLyLopHoc_Click);
            // 
            // btnQuanLyNhanVien
            // 
            this.btnQuanLyNhanVien.Location = new System.Drawing.Point(335, 184);
            this.btnQuanLyNhanVien.Name = "btnQuanLyNhanVien";
            this.btnQuanLyNhanVien.Size = new System.Drawing.Size(155, 42);
            this.btnQuanLyNhanVien.TabIndex = 3;
            this.btnQuanLyNhanVien.Text = "Quản Lý Nhân Viên";
            this.btnQuanLyNhanVien.UseVisualStyleBackColor = true;
            this.btnQuanLyNhanVien.Click += new System.EventHandler(this.btnQuanLyNhanVien_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 379);
            this.Controls.Add(this.btnQuanLyNhanVien);
            this.Controls.Add(this.btnQuanLyLopHoc);
            this.Controls.Add(this.btnQuanLyKhoaHoc);
            this.Controls.Add(this.btnQuanLyHocVien);
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnQuanLyHocVien;
        private System.Windows.Forms.Button btnQuanLyKhoaHoc;
        private System.Windows.Forms.Button btnQuanLyLopHoc;
        private System.Windows.Forms.Button btnQuanLyNhanVien;
    }
}