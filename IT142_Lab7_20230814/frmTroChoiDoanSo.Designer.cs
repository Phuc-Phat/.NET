namespace IT142_Lab7_20230814;

partial class frmTroChoiDoanSo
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
        this.lblHuongDan = new System.Windows.Forms.Label();
        this.txtDoanSo = new System.Windows.Forms.TextBox();
        this.btnDoan = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();
        this.lblThongBao = new System.Windows.Forms.Label();
        this.lblSoLanDoan = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblHuongDan
        // 
        this.lblHuongDan.AutoSize = true;
        this.lblHuongDan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblHuongDan.Location = new System.Drawing.Point(30, 30);
        this.lblHuongDan.Name = "lblHuongDan";
        this.lblHuongDan.Size = new System.Drawing.Size(280, 21);
        this.lblHuongDan.TabIndex = 0;
        this.lblHuongDan.Text = "Tôi đang nghĩ một số từ 1 đến 100! Hãy đoán!";
        // 
        // txtDoanSo
        // 
        this.txtDoanSo.Location = new System.Drawing.Point(30, 80);
        this.txtDoanSo.Name = "txtDoanSo";
        this.txtDoanSo.Size = new System.Drawing.Size(200, 23);
        this.txtDoanSo.TabIndex = 1;
        // 
        // btnDoan
        // 
        this.btnDoan.Location = new System.Drawing.Point(250, 78);
        this.btnDoan.Name = "btnDoan";
        this.btnDoan.Size = new System.Drawing.Size(100, 30);
        this.btnDoan.TabIndex = 2;
        this.btnDoan.Text = "Đoán!";
        this.btnDoan.UseVisualStyleBackColor = true;
        this.btnDoan.Click += new System.EventHandler(this.btnDoan_Click);
        // 
        // btnLamMoi
        // 
        this.btnLamMoi.Location = new System.Drawing.Point(30, 180);
        this.btnLamMoi.Name = "btnLamMoi";
        this.btnLamMoi.Size = new System.Drawing.Size(150, 35);
        this.btnLamMoi.TabIndex = 3;
        this.btnLamMoi.Text = "Chơi lại!";
        this.btnLamMoi.UseVisualStyleBackColor = true;
        this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
        // 
        // lblThongBao
        // 
        this.lblThongBao.AutoSize = true;
        this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblThongBao.Location = new System.Drawing.Point(30, 130);
        this.lblThongBao.Name = "lblThongBao";
        this.lblThongBao.Size = new System.Drawing.Size(0, 21);
        this.lblThongBao.TabIndex = 4;
        // 
        // lblSoLanDoan
        // 
        this.lblSoLanDoan.AutoSize = true;
        this.lblSoLanDoan.Location = new System.Drawing.Point(30, 230);
        this.lblSoLanDoan.Name = "lblSoLanDoan";
        this.lblSoLanDoan.Size = new System.Drawing.Size(80, 15);
        this.lblSoLanDoan.TabIndex = 5;
        this.lblSoLanDoan.Text = "Số lần đoán: 0";
        // 
        // frmTroChoiDoanSo
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(380, 280);
        this.Controls.Add(this.lblSoLanDoan);
        this.Controls.Add(this.lblThongBao);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.btnDoan);
        this.Controls.Add(this.txtDoanSo);
        this.Controls.Add(this.lblHuongDan);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmTroChoiDoanSo";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 10: Đoán số";
        this.Load += new System.EventHandler(this.frmTroChoiDoanSo_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblHuongDan;
    private System.Windows.Forms.TextBox txtDoanSo;
    private System.Windows.Forms.Button btnDoan;
    private System.Windows.Forms.Button btnLamMoi;
    private System.Windows.Forms.Label lblThongBao;
    private System.Windows.Forms.Label lblSoLanDoan;
}
