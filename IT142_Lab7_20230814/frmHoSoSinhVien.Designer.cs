namespace IT142_Lab7_20230814;

partial class frmHoSoSinhVien
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.lblMaSV = new System.Windows.Forms.Label();
        this.lblHoTen = new System.Windows.Forms.Label();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblGioiTinh = new System.Windows.Forms.Label();
        this.lblKyNang = new System.Windows.Forms.Label();
        this.lblAnhDaiDien = new System.Windows.Forms.Label();
        this.txtMaSV = new System.Windows.Forms.TextBox();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.rdoNam = new System.Windows.Forms.RadioButton();
        this.rdoNu = new System.Windows.Forms.RadioButton();
        this.chkCSharpp = new System.Windows.Forms.CheckBox();
        this.chkSQL = new System.Windows.Forms.CheckBox();
        this.chkWinForms = new System.Windows.Forms.CheckBox();
        this.picAnhDaiDien = new System.Windows.Forms.PictureBox();
        this.btnHienThi = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.picAnhDaiDien)).BeginInit();
        this.SuspendLayout();
        // 
        // lblMaSV
        // 
        this.lblMaSV.AutoSize = true;
        this.lblMaSV.Location = new System.Drawing.Point(30, 30);
        this.lblMaSV.Name = "lblMaSV";
        this.lblMaSV.Size = new System.Drawing.Size(72, 15);
        this.lblMaSV.TabIndex = 0;
        this.lblMaSV.Text = "Mã sinh viên:";
        // 
        // lblHoTen
        // 
        this.lblHoTen.AutoSize = true;
        this.lblHoTen.Location = new System.Drawing.Point(30, 65);
        this.lblHoTen.Name = "lblHoTen";
        this.lblHoTen.Size = new System.Drawing.Size(44, 15);
        this.lblHoTen.TabIndex = 1;
        this.lblHoTen.Text = "Họ tên:";
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(30, 100);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(36, 15);
        this.lblEmail.TabIndex = 2;
        this.lblEmail.Text = "Email:";
        // 
        // lblGioiTinh
        // 
        this.lblGioiTinh.AutoSize = true;
        this.lblGioiTinh.Location = new System.Drawing.Point(30, 135);
        this.lblGioiTinh.Name = "lblGioiTinh";
        this.lblGioiTinh.Size = new System.Drawing.Size(54, 15);
        this.lblGioiTinh.TabIndex = 3;
        this.lblGioiTinh.Text = "Giới tính:";
        // 
        // lblKyNang
        // 
        this.lblKyNang.AutoSize = true;
        this.lblKyNang.Location = new System.Drawing.Point(30, 170);
        this.lblKyNang.Name = "lblKyNang";
        this.lblKyNang.Size = new System.Drawing.Size(50, 15);
        this.lblKyNang.TabIndex = 4;
        this.lblKyNang.Text = "Kỹ năng:";
        // 
        // lblAnhDaiDien
        // 
        this.lblAnhDaiDien.AutoSize = true;
        this.lblAnhDaiDien.Location = new System.Drawing.Point(30, 220);
        this.lblAnhDaiDien.Name = "lblAnhDaiDien";
        this.lblAnhDaiDien.Size = new System.Drawing.Size(72, 15);
        this.lblAnhDaiDien.TabIndex = 5;
        this.lblAnhDaiDien.Text = "Ảnh đại diện:";
        // 
        // txtMaSV
        // 
        this.txtMaSV.Location = new System.Drawing.Point(120, 27);
        this.txtMaSV.Name = "txtMaSV";
        this.txtMaSV.Size = new System.Drawing.Size(250, 23);
        this.txtMaSV.TabIndex = 6;
        // 
        // txtHoTen
        // 
        this.txtHoTen.Location = new System.Drawing.Point(120, 62);
        this.txtHoTen.Name = "txtHoTen";
        this.txtHoTen.Size = new System.Drawing.Size(250, 23);
        this.txtHoTen.TabIndex = 7;
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(120, 97);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(250, 23);
        this.txtEmail.TabIndex = 8;
        // 
        // rdoNam
        // 
        this.rdoNam.AutoSize = true;
        this.rdoNam.Checked = true;
        this.rdoNam.Location = new System.Drawing.Point(120, 133);
        this.rdoNam.Name = "rdoNam";
        this.rdoNam.Size = new System.Drawing.Size(51, 19);
        this.rdoNam.TabIndex = 9;
        this.rdoNam.TabStop = true;
        this.rdoNam.Text = "Nam";
        this.rdoNam.UseVisualStyleBackColor = true;
        // 
        // rdoNu
        // 
        this.rdoNu.AutoSize = true;
        this.rdoNu.Location = new System.Drawing.Point(200, 133);
        this.rdoNu.Name = "rdoNu";
        this.rdoNu.Size = new System.Drawing.Size(41, 19);
        this.rdoNu.TabIndex = 10;
        this.rdoNu.TabStop = true;
        this.rdoNu.Text = "Nữ";
        this.rdoNu.UseVisualStyleBackColor = true;
        // 
        // chkCSharpp
        // 
        this.chkCSharpp.AutoSize = true;
        this.chkCSharpp.Location = new System.Drawing.Point(120, 168);
        this.chkCSharpp.Name = "chkCSharpp";
        this.chkCSharpp.Size = new System.Drawing.Size(44, 19);
        this.chkCSharpp.TabIndex = 11;
        this.chkCSharpp.Text = "C#";
        this.chkCSharpp.UseVisualStyleBackColor = true;
        // 
        // chkSQL
        // 
        this.chkSQL.AutoSize = true;
        this.chkSQL.Location = new System.Drawing.Point(180, 168);
        this.chkSQL.Name = "chkSQL";
        this.chkSQL.Size = new System.Drawing.Size(46, 19);
        this.chkSQL.TabIndex = 12;
        this.chkSQL.Text = "SQL";
        this.chkSQL.UseVisualStyleBackColor = true;
        // 
        // chkWinForms
        // 
        this.chkWinForms.AutoSize = true;
        this.chkWinForms.Location = new System.Drawing.Point(240, 168);
        this.chkWinForms.Name = "chkWinForms";
        this.chkWinForms.Size = new System.Drawing.Size(78, 19);
        this.chkWinForms.TabIndex = 13;
        this.chkWinForms.Text = "WinForms";
        this.chkWinForms.UseVisualStyleBackColor = true;
        // 
        // picAnhDaiDien
        // 
        this.picAnhDaiDien.BackColor = System.Drawing.Color.LightGray;
        this.picAnhDaiDien.Location = new System.Drawing.Point(120, 220);
        this.picAnhDaiDien.Name = "picAnhDaiDien";
        this.picAnhDaiDien.Size = new System.Drawing.Size(150, 150);
        this.picAnhDaiDien.TabIndex = 14;
        this.picAnhDaiDien.TabStop = false;
        // 
        // btnHienThi
        // 
        this.btnHienThi.Location = new System.Drawing.Point(30, 400);
        this.btnHienThi.Name = "btnHienThi";
        this.btnHienThi.Size = new System.Drawing.Size(150, 35);
        this.btnHienThi.TabIndex = 15;
        this.btnHienThi.Text = "Hiển thị thông tin";
        this.btnHienThi.UseVisualStyleBackColor = true;
        this.btnHienThi.Click += new System.EventHandler(this.btnHienThi_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(220, 400);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(150, 35);
        this.btnThoat.TabIndex = 16;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // frmHoSoSinhVien
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(400, 460);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnHienThi);
        this.Controls.Add(this.picAnhDaiDien);
        this.Controls.Add(this.chkWinForms);
        this.Controls.Add(this.chkSQL);
        this.Controls.Add(this.chkCSharpp);
        this.Controls.Add(this.rdoNu);
        this.Controls.Add(this.rdoNam);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.txtHoTen);
        this.Controls.Add(this.txtMaSV);
        this.Controls.Add(this.lblAnhDaiDien);
        this.Controls.Add(this.lblKyNang);
        this.Controls.Add(this.lblGioiTinh);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.lblHoTen);
        this.Controls.Add(this.lblMaSV);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmHoSoSinhVien";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 1: Hồ sơ sinh viên";
        ((System.ComponentModel.ISupportInitialize)(this.picAnhDaiDien)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblMaSV;
    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblGioiTinh;
    private System.Windows.Forms.Label lblKyNang;
    private System.Windows.Forms.Label lblAnhDaiDien;
    private System.Windows.Forms.TextBox txtMaSV;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.RadioButton rdoNam;
    private System.Windows.Forms.RadioButton rdoNu;
    private System.Windows.Forms.CheckBox chkCSharpp;
    private System.Windows.Forms.CheckBox chkSQL;
    private System.Windows.Forms.CheckBox chkWinForms;
    private System.Windows.Forms.PictureBox picAnhDaiDien;
    private System.Windows.Forms.Button btnHienThi;
    private System.Windows.Forms.Button btnThoat;
}
