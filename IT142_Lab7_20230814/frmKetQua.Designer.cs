namespace IT142_Lab7_20230814;

partial class frmKetQua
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
        this.lblTieuDe = new System.Windows.Forms.Label();
        this.lblHoTen = new System.Windows.Forms.Label();
        this.lblNgaySinh = new System.Windows.Forms.Label();
        this.lblDiem = new System.Windows.Forms.Label();
        this.lblHoTenValue = new System.Windows.Forms.Label();
        this.lblNgaySinhValue = new System.Windows.Forms.Label();
        this.lblDiemValue = new System.Windows.Forms.Label();
        this.btnDong = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblTieuDe
        // 
        this.lblTieuDe.AutoSize = true;
        this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTieuDe.Location = new System.Drawing.Point(70, 20);
        this.lblTieuDe.Name = "lblTieuDe";
        this.lblTieuDe.Size = new System.Drawing.Size(180, 25);
        this.lblTieuDe.TabIndex = 0;
        this.lblTieuDe.Text = "Thông tin bạn đã nhập";
        // 
        // lblHoTen
        // 
        this.lblHoTen.AutoSize = true;
        this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblHoTen.Location = new System.Drawing.Point(30, 70);
        this.lblHoTen.Name = "lblHoTen";
        this.lblHoTen.Size = new System.Drawing.Size(54, 19);
        this.lblHoTen.TabIndex = 1;
        this.lblHoTen.Text = "Họ tên:";
        // 
        // lblNgaySinh
        // 
        this.lblNgaySinh.AutoSize = true;
        this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblNgaySinh.Location = new System.Drawing.Point(30, 110);
        this.lblNgaySinh.Name = "lblNgaySinh";
        this.lblNgaySinh.Size = new System.Drawing.Size(73, 19);
        this.lblNgaySinh.TabIndex = 2;
        this.lblNgaySinh.Text = "Ngày sinh:";
        // 
        // lblDiem
        // 
        this.lblDiem.AutoSize = true;
        this.lblDiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDiem.Location = new System.Drawing.Point(30, 150);
        this.lblDiem.Name = "lblDiem";
        this.lblDiem.Size = new System.Drawing.Size(41, 19);
        this.lblDiem.TabIndex = 3;
        this.lblDiem.Text = "Điểm:";
        // 
        // lblHoTenValue
        // 
        this.lblHoTenValue.AutoSize = true;
        this.lblHoTenValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHoTenValue.Location = new System.Drawing.Point(120, 70);
        this.lblHoTenValue.Name = "lblHoTenValue";
        this.lblHoTenValue.Size = new System.Drawing.Size(48, 19);
        this.lblHoTenValue.TabIndex = 4;
        this.lblHoTenValue.Text = "(trống)";
        // 
        // lblNgaySinhValue
        // 
        this.lblNgaySinhValue.AutoSize = true;
        this.lblNgaySinhValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblNgaySinhValue.Location = new System.Drawing.Point(120, 110);
        this.lblNgaySinhValue.Name = "lblNgaySinhValue";
        this.lblNgaySinhValue.Size = new System.Drawing.Size(48, 19);
        this.lblNgaySinhValue.TabIndex = 5;
        this.lblNgaySinhValue.Text = "(trống)";
        // 
        // lblDiemValue
        // 
        this.lblDiemValue.AutoSize = true;
        this.lblDiemValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblDiemValue.Location = new System.Drawing.Point(120, 150);
        this.lblDiemValue.Name = "lblDiemValue";
        this.lblDiemValue.Size = new System.Drawing.Size(48, 19);
        this.lblDiemValue.TabIndex = 6;
        this.lblDiemValue.Text = "(trống)";
        // 
        // btnDong
        // 
        this.btnDong.Location = new System.Drawing.Point(110, 200);
        this.btnDong.Name = "btnDong";
        this.btnDong.Size = new System.Drawing.Size(100, 35);
        this.btnDong.TabIndex = 7;
        this.btnDong.Text = "Đóng";
        this.btnDong.UseVisualStyleBackColor = true;
        this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
        // 
        // frmKetQua
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(320, 260);
        this.Controls.Add(this.btnDong);
        this.Controls.Add(this.lblDiemValue);
        this.Controls.Add(this.lblNgaySinhValue);
        this.Controls.Add(this.lblHoTenValue);
        this.Controls.Add(this.lblDiem);
        this.Controls.Add(this.lblNgaySinh);
        this.Controls.Add(this.lblHoTen);
        this.Controls.Add(this.lblTieuDe);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmKetQua";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Kết quả";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.Label lblNgaySinh;
    private System.Windows.Forms.Label lblDiem;
    private System.Windows.Forms.Label lblHoTenValue;
    private System.Windows.Forms.Label lblNgaySinhValue;
    private System.Windows.Forms.Label lblDiemValue;
    private System.Windows.Forms.Button btnDong;
}
