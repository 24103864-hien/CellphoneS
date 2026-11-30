namespace Baocaocuoiki
{
    partial class DangNhap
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.Tieude = new System.Windows.Forms.Label();
            this.labelTaikhoan = new System.Windows.Forms.Label();
            this.btnMatKhau = new System.Windows.Forms.Label();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.checkBoxHienMatKhau = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnQuenMatKhau = new System.Windows.Forms.Button();
            this.labelDangKy = new System.Windows.Forms.Label();
            this.btnDangKy = new System.Windows.Forms.Button();
            this.labelPhanQuyen = new System.Windows.Forms.Label();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.Tieude);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 90);
            this.panel1.TabIndex = 0;
            // 
            // Tieude
            // 
            this.Tieude.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Tieude.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tieude.ForeColor = System.Drawing.Color.White;
            this.Tieude.Location = new System.Drawing.Point(0, 0);
            this.Tieude.Name = "Tieude";
            this.Tieude.Size = new System.Drawing.Size(800, 90);
            this.Tieude.TabIndex = 0;
            this.Tieude.Text = "CellphoneS";
            this.Tieude.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelTaikhoan
            // 
            this.labelTaikhoan.AutoSize = true;
            this.labelTaikhoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTaikhoan.Location = new System.Drawing.Point(31, 116);
            this.labelTaikhoan.Name = "labelTaikhoan";
            this.labelTaikhoan.Size = new System.Drawing.Size(90, 22);
            this.labelTaikhoan.TabIndex = 1;
            this.labelTaikhoan.Text = "Tài khoản";
            // 
            // btnMatKhau
            // 
            this.btnMatKhau.AutoSize = true;
            this.btnMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMatKhau.Location = new System.Drawing.Point(31, 157);
            this.btnMatKhau.Name = "btnMatKhau";
            this.btnMatKhau.Size = new System.Drawing.Size(83, 22);
            this.btnMatKhau.TabIndex = 2;
            this.btnMatKhau.Text = "Mật khẩu";
            // 
            // txtTaiKhoan
            // 
            this.txtTaiKhoan.Location = new System.Drawing.Point(140, 112);
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Size = new System.Drawing.Size(211, 26);
            this.txtTaiKhoan.TabIndex = 3;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(140, 156);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PasswordChar = '*';
            this.txtMatKhau.Size = new System.Drawing.Size(211, 26);
            this.txtMatKhau.TabIndex = 4;
            // 
            // checkBoxHienMatKhau
            // 
            this.checkBoxHienMatKhau.AutoSize = true;
            this.checkBoxHienMatKhau.Location = new System.Drawing.Point(35, 194);
            this.checkBoxHienMatKhau.Name = "checkBoxHienMatKhau";
            this.checkBoxHienMatKhau.Size = new System.Drawing.Size(138, 24);
            this.checkBoxHienMatKhau.TabIndex = 5;
            this.checkBoxHienMatKhau.Text = "Hiện mật khẩu";
            this.checkBoxHienMatKhau.UseVisualStyleBackColor = true;
            this.checkBoxHienMatKhau.CheckedChanged += new System.EventHandler(this.checkBoxHienMatKhau_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Controls.Add(this.btnQuenMatKhau);
            this.panel2.Controls.Add(this.labelDangKy);
            this.panel2.Controls.Add(this.btnDangKy);
            this.panel2.Controls.Add(this.labelPhanQuyen);
            this.panel2.Location = new System.Drawing.Point(422, 90);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(378, 365);
            this.panel2.TabIndex = 6;
            // 
            // btnQuenMatKhau
            // 
            this.btnQuenMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnQuenMatKhau.Location = new System.Drawing.Point(53, 192);
            this.btnQuenMatKhau.Name = "btnQuenMatKhau";
            this.btnQuenMatKhau.Size = new System.Drawing.Size(275, 65);
            this.btnQuenMatKhau.TabIndex = 5;
            this.btnQuenMatKhau.Text = "Quên mật khẩu";
            this.btnQuenMatKhau.UseVisualStyleBackColor = true;
            this.btnQuenMatKhau.Click += new System.EventHandler(this.btnQuenMatKhau_Click);
            // 
            // labelDangKy
            // 
            this.labelDangKy.AutoSize = true;
            this.labelDangKy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDangKy.ForeColor = System.Drawing.Color.White;
            this.labelDangKy.Location = new System.Drawing.Point(49, 146);
            this.labelDangKy.Name = "labelDangKy";
            this.labelDangKy.Size = new System.Drawing.Size(182, 25);
            this.labelDangKy.TabIndex = 4;
            this.labelDangKy.Text = "Nếu quên mật khẩu";
            // 
            // btnDangKy
            // 
            this.btnDangKy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnDangKy.Location = new System.Drawing.Point(53, 63);
            this.btnDangKy.Name = "btnDangKy";
            this.btnDangKy.Size = new System.Drawing.Size(275, 65);
            this.btnDangKy.TabIndex = 3;
            this.btnDangKy.Text = "Đăng ký";
            this.btnDangKy.UseVisualStyleBackColor = true;
            this.btnDangKy.Click += new System.EventHandler(this.btnDangKy_Click);
            // 
            // labelPhanQuyen
            // 
            this.labelPhanQuyen.AutoSize = true;
            this.labelPhanQuyen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelPhanQuyen.ForeColor = System.Drawing.Color.White;
            this.labelPhanQuyen.Location = new System.Drawing.Point(49, 22);
            this.labelPhanQuyen.Name = "labelPhanQuyen";
            this.labelPhanQuyen.Size = new System.Drawing.Size(216, 25);
            this.labelPhanQuyen.TabIndex = 2;
            this.labelPhanQuyen.Text = "Bạn chưa có tài khoản?";
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDangNhap.Location = new System.Drawing.Point(35, 236);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(316, 45);
            this.btnDangNhap.TabIndex = 7;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = true;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnThoat.Location = new System.Drawing.Point(35, 295);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(316, 45);
            this.btnThoat.TabIndex = 8;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.ForeColor = System.Drawing.Color.Red;
            this.lblThongBao.Location = new System.Drawing.Point(35, 358);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(17, 20);
            this.lblThongBao.TabIndex = 9;
            this.lblThongBao.Text = "  ";
            // 
            // DangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.checkBoxHienMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.txtTaiKhoan);
            this.Controls.Add(this.btnMatKhau);
            this.Controls.Add(this.labelTaikhoan);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.Name = "DangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DangNhap_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Tieude;
        private System.Windows.Forms.Label labelTaikhoan;
        private System.Windows.Forms.Label btnMatKhau;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox checkBoxHienMatKhau;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelPhanQuyen;
        private System.Windows.Forms.Button btnDangKy;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label labelDangKy;
        private System.Windows.Forms.Button btnQuenMatKhau;
        private System.Windows.Forms.Label lblThongBao;
    }
}

