namespace IT142_Lab7_20230814;

partial class frmChuanHoaThongTin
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
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblSoDienThoai = new System.Windows.Forms.Label();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.txtSoDienThoai = new System.Windows.Forms.TextBox();
        this.btnChuanHoa = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.lblKetQua = new System.Windows.Forms.Label();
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
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(30, 65);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(36, 15);
        this.lblEmail.TabIndex = 1;
        this.lblEmail.Text = "Email:";
        // 
        // lblSoDienThoai
        // 
        this.lblSoDienThoai.AutoSize = true;
        this.lblSoDienThoai.Location = new System.Drawing.Point(30, 100);
        this.lblSoDienThoai.Name = "lblSoDienThoai";
        this.lblSoDienThoai.Size = new System.Drawing.Size(69, 15);
        this.lblSoDienThoai.TabIndex = 2;
        this.lblSoDienThoai.Text = "Số điện thoại:";
        // 
        // txtHoTen
        // 
        this.txtHoTen.Location = new System.Drawing.Point(120, 27);
        this.txtHoTen.Name = "txtHoTen";
        this.txtHoTen.Size = new System.Drawing.Size(230, 23);
        this.txtHoTen.TabIndex = 3;
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(120, 62);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(230, 23);
        this.txtEmail.TabIndex = 4;
        // 
        // txtSoDienThoai
        // 
        this.txtSoDienThoai.Location = new System.Drawing.Point(120, 97);
        this.txtSoDienThoai.Name = "txtSoDienThoai";
        this.txtSoDienThoai.Size = new System.Drawing.Size(230, 23);
        this.txtSoDienThoai.TabIndex = 5;
        // 
        // btnChuanHoa
        // 
        this.btnChuanHoa.Location = new System.Drawing.Point(30, 150);
        this.btnChuanHoa.Name = "btnChuanHoa";
        this.btnChuanHoa.Size = new System.Drawing.Size(150, 35);
        this.btnChuanHoa.TabIndex = 6;
        this.btnChuanHoa.Text = "Chuẩn hóa & Kiểm tra";
        this.btnChuanHoa.UseVisualStyleBackColor = true;
        this.btnChuanHoa.Click += new System.EventHandler(this.btnChuanHoa_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(200, 150);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(150, 35);
        this.btnThoat.TabIndex = 7;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // lblKetQua
        // 
        this.lblKetQua.AutoSize = true;
        this.lblKetQua.Location = new System.Drawing.Point(30, 210);
        this.lblKetQua.Name = "lblKetQua";
        this.lblKetQua.Size = new System.Drawing.Size(46, 15);
        this.lblKetQua.TabIndex = 8;
        this.lblKetQua.Text = "Kết quả:";
        // 
        // frmChuanHoaThongTin
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(390, 290);
        this.Controls.Add(this.lblKetQua);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnChuanHoa);
        this.Controls.Add(this.txtSoDienThoai);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.txtHoTen);
        this.Controls.Add(this.lblSoDienThoai);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.lblHoTen);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmChuanHoaThongTin";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 9: Chuẩn hóa thông tin";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblSoDienThoai;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.TextBox txtSoDienThoai;
    private System.Windows.Forms.Button btnChuanHoa;
    private System.Windows.Forms.Button btnThoat;
    private System.Windows.Forms.Label lblKetQua;
}
