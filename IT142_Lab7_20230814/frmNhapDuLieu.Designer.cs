namespace IT142_Lab7_20230814;

partial class frmNhapDuLieu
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
        this.lblHoTen = new System.Windows.Forms.Label();
        this.lblNgaySinh = new System.Windows.Forms.Label();
        this.lblDiem = new System.Windows.Forms.Label();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.txtNgaySinh = new System.Windows.Forms.TextBox();
        this.txtDiem = new System.Windows.Forms.TextBox();
        this.btnXemKetQua = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblHoTen
        // 
        this.lblHoTen.AutoSize = true;
        this.lblHoTen.Location = new System.Drawing.Point(30, 30);
        this.lblHoTen.Name = "lblHoTen";
        this.lblHoTen.Size = new System.Drawing.Size(44, 15);
        this.lblHoTen.TabIndex = 0;
        this.lblHoTen.Text = "Họ tên:";
        // 
        // lblNgaySinh
        // 
        this.lblNgaySinh.AutoSize = true;
        this.lblNgaySinh.Location = new System.Drawing.Point(30, 65);
        this.lblNgaySinh.Name = "lblNgaySinh";
        this.lblNgaySinh.Size = new System.Drawing.Size(61, 15);
        this.lblNgaySinh.TabIndex = 1;
        this.lblNgaySinh.Text = "Ngày sinh:";
        // 
        // lblDiem
        // 
        this.lblDiem.AutoSize = true;
        this.lblDiem.Location = new System.Drawing.Point(30, 100);
        this.lblDiem.Name = "lblDiem";
        this.lblDiem.Size = new System.Drawing.Size(33, 15);
        this.lblDiem.TabIndex = 2;
        this.lblDiem.Text = "Điểm:";
        // 
        // txtHoTen
        // 
        this.txtHoTen.Location = new System.Drawing.Point(120, 27);
        this.txtHoTen.Name = "txtHoTen";
        this.txtHoTen.Size = new System.Drawing.Size(220, 23);
        this.txtHoTen.TabIndex = 3;
        // 
        // txtNgaySinh
        // 
        this.txtNgaySinh.Location = new System.Drawing.Point(120, 62);
        this.txtNgaySinh.Name = "txtNgaySinh";
        this.txtNgaySinh.Size = new System.Drawing.Size(220, 23);
        this.txtNgaySinh.TabIndex = 4;
        // 
        // txtDiem
        // 
        this.txtDiem.Location = new System.Drawing.Point(120, 97);
        this.txtDiem.Name = "txtDiem";
        this.txtDiem.Size = new System.Drawing.Size(220, 23);
        this.txtDiem.TabIndex = 5;
        // 
        // btnXemKetQua
        // 
        this.btnXemKetQua.Location = new System.Drawing.Point(30, 150);
        this.btnXemKetQua.Name = "btnXemKetQua";
        this.btnXemKetQua.Size = new System.Drawing.Size(150, 35);
        this.btnXemKetQua.TabIndex = 6;
        this.btnXemKetQua.Text = "Xem kết quả";
        this.btnXemKetQua.UseVisualStyleBackColor = true;
        this.btnXemKetQua.Click += new System.EventHandler(this.btnXemKetQua_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(200, 150);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(140, 35);
        this.btnThoat.TabIndex = 7;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // frmNhapDuLieu
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(380, 210);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnXemKetQua);
        this.Controls.Add(this.txtDiem);
        this.Controls.Add(this.txtNgaySinh);
        this.Controls.Add(this.txtHoTen);
        this.Controls.Add(this.lblDiem);
        this.Controls.Add(this.lblNgaySinh);
        this.Controls.Add(this.lblHoTen);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmNhapDuLieu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 5: Nhập dữ liệu";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.Label lblNgaySinh;
    private System.Windows.Forms.Label lblDiem;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.TextBox txtNgaySinh;
    private System.Windows.Forms.TextBox txtDiem;
    private System.Windows.Forms.Button btnXemKetQua;
    private System.Windows.Forms.Button btnThoat;
}
