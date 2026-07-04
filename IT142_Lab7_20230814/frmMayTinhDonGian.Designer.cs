namespace IT142_Lab7_20230814;

partial class frmMayTinhDonGian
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
        this.lblSoA = new System.Windows.Forms.Label();
        this.lblSoB = new System.Windows.Forms.Label();
        this.lblKetQua = new System.Windows.Forms.Label();
        this.lblPhepTinh = new System.Windows.Forms.Label();
        this.txtSoA = new System.Windows.Forms.TextBox();
        this.txtSoB = new System.Windows.Forms.TextBox();
        this.txtKetQua = new System.Windows.Forms.TextBox();
        this.rdoCong = new System.Windows.Forms.RadioButton();
        this.rdoTru = new System.Windows.Forms.RadioButton();
        this.rdoNhan = new System.Windows.Forms.RadioButton();
        this.rdoChia = new System.Windows.Forms.RadioButton();
        this.btnTinh = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblSoA
        // 
        this.lblSoA.AutoSize = true;
        this.lblSoA.Location = new System.Drawing.Point(30, 30);
        this.lblSoA.Name = "lblSoA";
        this.lblSoA.Size = new System.Drawing.Size(29, 15);
        this.lblSoA.TabIndex = 0;
        this.lblSoA.Text = "Số a:";
        // 
        // lblSoB
        // 
        this.lblSoB.AutoSize = true;
        this.lblSoB.Location = new System.Drawing.Point(30, 65);
        this.lblSoB.Name = "lblSoB";
        this.lblSoB.Size = new System.Drawing.Size(29, 15);
        this.lblSoB.TabIndex = 1;
        this.lblSoB.Text = "Số b:";
        // 
        // lblKetQua
        // 
        this.lblKetQua.AutoSize = true;
        this.lblKetQua.Location = new System.Drawing.Point(30, 150);
        this.lblKetQua.Name = "lblKetQua";
        this.lblKetQua.Size = new System.Drawing.Size(46, 15);
        this.lblKetQua.TabIndex = 2;
        this.lblKetQua.Text = "Kết quả:";
        // 
        // lblPhepTinh
        // 
        this.lblPhepTinh.AutoSize = true;
        this.lblPhepTinh.Location = new System.Drawing.Point(30, 100);
        this.lblPhepTinh.Name = "lblPhepTinh";
        this.lblPhepTinh.Size = new System.Drawing.Size(58, 15);
        this.lblPhepTinh.TabIndex = 3;
        this.lblPhepTinh.Text = "Phép tính:";
        // 
        // txtSoA
        // 
        this.txtSoA.Location = new System.Drawing.Point(100, 27);
        this.txtSoA.Name = "txtSoA";
        this.txtSoA.Size = new System.Drawing.Size(180, 23);
        this.txtSoA.TabIndex = 4;
        // 
        // txtSoB
        // 
        this.txtSoB.Location = new System.Drawing.Point(100, 62);
        this.txtSoB.Name = "txtSoB";
        this.txtSoB.Size = new System.Drawing.Size(180, 23);
        this.txtSoB.TabIndex = 5;
        // 
        // txtKetQua
        // 
        this.txtKetQua.ReadOnly = true;
        this.txtKetQua.Location = new System.Drawing.Point(100, 147);
        this.txtKetQua.Name = "txtKetQua";
        this.txtKetQua.Size = new System.Drawing.Size(180, 23);
        this.txtKetQua.TabIndex = 6;
        // 
        // rdoCong
        // 
        this.rdoCong.AutoSize = true;
        this.rdoCong.Checked = true;
        this.rdoCong.Location = new System.Drawing.Point(100, 98);
        this.rdoCong.Name = "rdoCong";
        this.rdoCong.Size = new System.Drawing.Size(44, 19);
        this.rdoCong.TabIndex = 7;
        this.rdoCong.TabStop = true;
        this.rdoCong.Text = "Cộng";
        this.rdoCong.UseVisualStyleBackColor = true;
        // 
        // rdoTru
        // 
        this.rdoTru.AutoSize = true;
        this.rdoTru.Location = new System.Drawing.Point(150, 98);
        this.rdoTru.Name = "rdoTru";
        this.rdoTru.Size = new System.Drawing.Size(38, 19);
        this.rdoTru.TabIndex = 8;
        this.rdoTru.TabStop = true;
        this.rdoTru.Text = "Trừ";
        this.rdoTru.UseVisualStyleBackColor = true;
        // 
        // rdoNhan
        // 
        this.rdoNhan.AutoSize = true;
        this.rdoNhan.Location = new System.Drawing.Point(200, 98);
        this.rdoNhan.Name = "rdoNhan";
        this.rdoNhan.Size = new System.Drawing.Size(47, 19);
        this.rdoNhan.TabIndex = 9;
        this.rdoNhan.TabStop = true;
        this.rdoNhan.Text = "Nhân";
        this.rdoNhan.UseVisualStyleBackColor = true;
        // 
        // rdoChia
        // 
        this.rdoChia.AutoSize = true;
        this.rdoChia.Location = new System.Drawing.Point(255, 98);
        this.rdoChia.Name = "rdoChia";
        this.rdoChia.Size = new System.Drawing.Size(39, 19);
        this.rdoChia.TabIndex = 10;
        this.rdoChia.TabStop = true;
        this.rdoChia.Text = "Chia";
        this.rdoChia.UseVisualStyleBackColor = true;
        // 
        // btnTinh
        // 
        this.btnTinh.Location = new System.Drawing.Point(30, 200);
        this.btnTinh.Name = "btnTinh";
        this.btnTinh.Size = new System.Drawing.Size(120, 35);
        this.btnTinh.TabIndex = 11;
        this.btnTinh.Text = "Tính";
        this.btnTinh.UseVisualStyleBackColor = true;
        this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(170, 200);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(120, 35);
        this.btnThoat.TabIndex = 12;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // frmMayTinhDonGian
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(330, 260);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnTinh);
        this.Controls.Add(this.rdoChia);
        this.Controls.Add(this.rdoNhan);
        this.Controls.Add(this.rdoTru);
        this.Controls.Add(this.rdoCong);
        this.Controls.Add(this.txtKetQua);
        this.Controls.Add(this.txtSoB);
        this.Controls.Add(this.txtSoA);
        this.Controls.Add(this.lblPhepTinh);
        this.Controls.Add(this.lblKetQua);
        this.Controls.Add(this.lblSoB);
        this.Controls.Add(this.lblSoA);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmMayTinhDonGian";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 3: Máy tính đơn giản";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblSoA;
    private System.Windows.Forms.Label lblSoB;
    private System.Windows.Forms.Label lblKetQua;
    private System.Windows.Forms.Label lblPhepTinh;
    private System.Windows.Forms.TextBox txtSoA;
    private System.Windows.Forms.TextBox txtSoB;
    private System.Windows.Forms.TextBox txtKetQua;
    private System.Windows.Forms.RadioButton rdoCong;
    private System.Windows.Forms.RadioButton rdoTru;
    private System.Windows.Forms.RadioButton rdoNhan;
    private System.Windows.Forms.RadioButton rdoChia;
    private System.Windows.Forms.Button btnTinh;
    private System.Windows.Forms.Button btnThoat;
}
