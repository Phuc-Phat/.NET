namespace IT142_Lab7_20230814;

partial class frmTinhTienDien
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
        this.lblSoKWh = new System.Windows.Forms.Label();
        this.lblTienDien = new System.Windows.Forms.Label();
        this.txtSoKWh = new System.Windows.Forms.TextBox();
        this.txtTienDien = new System.Windows.Forms.TextBox();
        this.btnTinh = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.lblGiaBac = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblSoKWh
        // 
        this.lblSoKWh.AutoSize = true;
        this.lblSoKWh.Location = new System.Drawing.Point(30, 30);
        this.lblSoKWh.Name = "lblSoKWh";
        this.lblSoKWh.Size = new System.Drawing.Size(67, 15);
        this.lblSoKWh.TabIndex = 0;
        this.lblSoKWh.Text = "Số kWh tiêu thụ:";
        // 
        // lblTienDien
        // 
        this.lblTienDien.AutoSize = true;
        this.lblTienDien.Location = new System.Drawing.Point(30, 150);
        this.lblTienDien.Name = "lblTienDien";
        this.lblTienDien.Size = new System.Drawing.Size(52, 15);
        this.lblTienDien.TabIndex = 1;
        this.lblTienDien.Text = "Tiền điện:";
        // 
        // txtSoKWh
        // 
        this.txtSoKWh.Location = new System.Drawing.Point(120, 27);
        this.txtSoKWh.Name = "txtSoKWh";
        this.txtSoKWh.Size = new System.Drawing.Size(200, 23);
        this.txtSoKWh.TabIndex = 2;
        // 
        // txtTienDien
        // 
        this.txtTienDien.ReadOnly = true;
        this.txtTienDien.Location = new System.Drawing.Point(120, 147);
        this.txtTienDien.Name = "txtTienDien";
        this.txtTienDien.Size = new System.Drawing.Size(200, 23);
        this.txtTienDien.TabIndex = 3;
        // 
        // btnTinh
        // 
        this.btnTinh.Location = new System.Drawing.Point(30, 200);
        this.btnTinh.Name = "btnTinh";
        this.btnTinh.Size = new System.Drawing.Size(130, 35);
        this.btnTinh.TabIndex = 4;
        this.btnTinh.Text = "Tính tiền";
        this.btnTinh.UseVisualStyleBackColor = true;
        this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(190, 200);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(130, 35);
        this.btnThoat.TabIndex = 5;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // lblGiaBac
        // 
        this.lblGiaBac.AutoSize = true;
        this.lblGiaBac.Location = new System.Drawing.Point(30, 70);
        this.lblGiaBac.Name = "lblGiaBac";
        this.lblGiaBac.Size = new System.Drawing.Size(280, 60);
        this.lblGiaBac.TabIndex = 6;
        this.lblGiaBac.Text = "Biểu giá:\n- 0-50 kWh: 1.500 VNĐ/kWh\n- 51-100 kWh: 2.000 VNĐ/kWh\n- Trên 100 kWh: 2.500 VNĐ/kWh";
        // 
        // frmTinhTienDien
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(360, 260);
        this.Controls.Add(this.lblGiaBac);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnTinh);
        this.Controls.Add(this.txtTienDien);
        this.Controls.Add(this.txtSoKWh);
        this.Controls.Add(this.lblTienDien);
        this.Controls.Add(this.lblSoKWh);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmTinhTienDien";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 7: Tính tiền điện";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblSoKWh;
    private System.Windows.Forms.Label lblTienDien;
    private System.Windows.Forms.TextBox txtSoKWh;
    private System.Windows.Forms.TextBox txtTienDien;
    private System.Windows.Forms.Button btnTinh;
    private System.Windows.Forms.Button btnThoat;
    private System.Windows.Forms.Label lblGiaBac;
}
