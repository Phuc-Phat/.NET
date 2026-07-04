namespace IT142_Lab7_20230814;

partial class frmTinhDiemHocPhan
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
        this.lblDiemCC = new System.Windows.Forms.Label();
        this.lblDiemGK = new System.Windows.Forms.Label();
        this.lblDiemCK = new System.Windows.Forms.Label();
        this.lblDiemTK = new System.Windows.Forms.Label();
        this.lblXepLoai = new System.Windows.Forms.Label();
        this.txtDiemCC = new System.Windows.Forms.TextBox();
        this.txtDiemGK = new System.Windows.Forms.TextBox();
        this.txtDiemCK = new System.Windows.Forms.TextBox();
        this.txtDiemTK = new System.Windows.Forms.TextBox();
        this.txtXepLoai = new System.Windows.Forms.TextBox();
        this.btnTinhDiem = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblDiemCC
        // 
        this.lblDiemCC.AutoSize = true;
        this.lblDiemCC.Location = new System.Drawing.Point(30, 30);
        this.lblDiemCC.Name = "lblDiemCC";
        this.lblDiemCC.Size = new System.Drawing.Size(84, 15);
        this.lblDiemCC.TabIndex = 0;
        this.lblDiemCC.Text = "Điểm chuyên cần:";
        // 
        // lblDiemGK
        // 
        this.lblDiemGK.AutoSize = true;
        this.lblDiemGK.Location = new System.Drawing.Point(30, 65);
        this.lblDiemGK.Name = "lblDiemGK";
        this.lblDiemGK.Size = new System.Drawing.Size(61, 15);
        this.lblDiemGK.TabIndex = 1;
        this.lblDiemGK.Text = "Điểm giữa kỳ:";
        // 
        // lblDiemCK
        // 
        this.lblDiemCK.AutoSize = true;
        this.lblDiemCK.Location = new System.Drawing.Point(30, 100);
        this.lblDiemCK.Name = "lblDiemCK";
        this.lblDiemCK.Size = new System.Drawing.Size(59, 15);
        this.lblDiemCK.TabIndex = 2;
        this.lblDiemCK.Text = "Điểm cuối kỳ:";
        // 
        // lblDiemTK
        // 
        this.lblDiemTK.AutoSize = true;
        this.lblDiemTK.Location = new System.Drawing.Point(30, 135);
        this.lblDiemTK.Name = "lblDiemTK";
        this.lblDiemTK.Size = new System.Drawing.Size(69, 15);
        this.lblDiemTK.TabIndex = 3;
        this.lblDiemTK.Text = "Điểm tổng kết:";
        // 
        // lblXepLoai
        // 
        this.lblXepLoai.AutoSize = true;
        this.lblXepLoai.Location = new System.Drawing.Point(30, 170);
        this.lblXepLoai.Name = "lblXepLoai";
        this.lblXepLoai.Size = new System.Drawing.Size(49, 15);
        this.lblXepLoai.TabIndex = 4;
        this.lblXepLoai.Text = "Xếp loại:";
        // 
        // txtDiemCC
        // 
        this.txtDiemCC.Location = new System.Drawing.Point(130, 27);
        this.txtDiemCC.Name = "txtDiemCC";
        this.txtDiemCC.Size = new System.Drawing.Size(180, 23);
        this.txtDiemCC.TabIndex = 5;
        // 
        // txtDiemGK
        // 
        this.txtDiemGK.Location = new System.Drawing.Point(130, 62);
        this.txtDiemGK.Name = "txtDiemGK";
        this.txtDiemGK.Size = new System.Drawing.Size(180, 23);
        this.txtDiemGK.TabIndex = 6;
        // 
        // txtDiemCK
        // 
        this.txtDiemCK.Location = new System.Drawing.Point(130, 97);
        this.txtDiemCK.Name = "txtDiemCK";
        this.txtDiemCK.Size = new System.Drawing.Size(180, 23);
        this.txtDiemCK.TabIndex = 7;
        // 
        // txtDiemTK
        // 
        this.txtDiemTK.ReadOnly = true;
        this.txtDiemTK.Location = new System.Drawing.Point(130, 132);
        this.txtDiemTK.Name = "txtDiemTK";
        this.txtDiemTK.Size = new System.Drawing.Size(180, 23);
        this.txtDiemTK.TabIndex = 8;
        // 
        // txtXepLoai
        // 
        this.txtXepLoai.ReadOnly = true;
        this.txtXepLoai.Location = new System.Drawing.Point(130, 167);
        this.txtXepLoai.Name = "txtXepLoai";
        this.txtXepLoai.Size = new System.Drawing.Size(180, 23);
        this.txtXepLoai.TabIndex = 9;
        // 
        // btnTinhDiem
        // 
        this.btnTinhDiem.Location = new System.Drawing.Point(30, 220);
        this.btnTinhDiem.Name = "btnTinhDiem";
        this.btnTinhDiem.Size = new System.Drawing.Size(130, 35);
        this.btnTinhDiem.TabIndex = 10;
        this.btnTinhDiem.Text = "Tính điểm";
        this.btnTinhDiem.UseVisualStyleBackColor = true;
        this.btnTinhDiem.Click += new System.EventHandler(this.btnTinhDiem_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(180, 220);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(130, 35);
        this.btnThoat.TabIndex = 11;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // frmTinhDiemHocPhan
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(350, 280);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnTinhDiem);
        this.Controls.Add(this.txtXepLoai);
        this.Controls.Add(this.txtDiemTK);
        this.Controls.Add(this.txtDiemCK);
        this.Controls.Add(this.txtDiemGK);
        this.Controls.Add(this.txtDiemCC);
        this.Controls.Add(this.lblXepLoai);
        this.Controls.Add(this.lblDiemTK);
        this.Controls.Add(this.lblDiemCK);
        this.Controls.Add(this.lblDiemGK);
        this.Controls.Add(this.lblDiemCC);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmTinhDiemHocPhan";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 2: Tính điểm học phần";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblDiemCC;
    private System.Windows.Forms.Label lblDiemGK;
    private System.Windows.Forms.Label lblDiemCK;
    private System.Windows.Forms.Label lblDiemTK;
    private System.Windows.Forms.Label lblXepLoai;
    private System.Windows.Forms.TextBox txtDiemCC;
    private System.Windows.Forms.TextBox txtDiemGK;
    private System.Windows.Forms.TextBox txtDiemCK;
    private System.Windows.Forms.TextBox txtDiemTK;
    private System.Windows.Forms.TextBox txtXepLoai;
    private System.Windows.Forms.Button btnTinhDiem;
    private System.Windows.Forms.Button btnThoat;
}
