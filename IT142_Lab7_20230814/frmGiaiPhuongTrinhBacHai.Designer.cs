namespace IT142_Lab7_20230814;

partial class frmGiaiPhuongTrinhBacHai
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
        this.lblA = new System.Windows.Forms.Label();
        this.lblB = new System.Windows.Forms.Label();
        this.lblC = new System.Windows.Forms.Label();
        this.lblKetQua = new System.Windows.Forms.Label();
        this.txtA = new System.Windows.Forms.TextBox();
        this.txtB = new System.Windows.Forms.TextBox();
        this.txtC = new System.Windows.Forms.TextBox();
        this.txtKetQua = new System.Windows.Forms.TextBox();
        this.btnGiai = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblA
        // 
        this.lblA.AutoSize = true;
        this.lblA.Location = new System.Drawing.Point(30, 30);
        this.lblA.Name = "lblA";
        this.lblA.Size = new System.Drawing.Size(14, 15);
        this.lblA.TabIndex = 0;
        this.lblA.Text = "a:";
        // 
        // lblB
        // 
        this.lblB.AutoSize = true;
        this.lblB.Location = new System.Drawing.Point(30, 65);
        this.lblB.Name = "lblB";
        this.lblB.Size = new System.Drawing.Size(14, 15);
        this.lblB.TabIndex = 1;
        this.lblB.Text = "b:";
        // 
        // lblC
        // 
        this.lblC.AutoSize = true;
        this.lblC.Location = new System.Drawing.Point(30, 100);
        this.lblC.Name = "lblC";
        this.lblC.Size = new System.Drawing.Size(14, 15);
        this.lblC.TabIndex = 2;
        this.lblC.Text = "c:";
        // 
        // lblKetQua
        // 
        this.lblKetQua.AutoSize = true;
        this.lblKetQua.Location = new System.Drawing.Point(30, 135);
        this.lblKetQua.Name = "lblKetQua";
        this.lblKetQua.Size = new System.Drawing.Size(46, 15);
        this.lblKetQua.TabIndex = 3;
        this.lblKetQua.Text = "Kết quả:";
        // 
        // txtA
        // 
        this.txtA.Location = new System.Drawing.Point(70, 27);
        this.txtA.Name = "txtA";
        this.txtA.Size = new System.Drawing.Size(220, 23);
        this.txtA.TabIndex = 4;
        // 
        // txtB
        // 
        this.txtB.Location = new System.Drawing.Point(70, 62);
        this.txtB.Name = "txtB";
        this.txtB.Size = new System.Drawing.Size(220, 23);
        this.txtB.TabIndex = 5;
        // 
        // txtC
        // 
        this.txtC.Location = new System.Drawing.Point(70, 97);
        this.txtC.Name = "txtC";
        this.txtC.Size = new System.Drawing.Size(220, 23);
        this.txtC.TabIndex = 6;
        // 
        // txtKetQua
        // 
        this.txtKetQua.Multiline = true;
        this.txtKetQua.ReadOnly = true;
        this.txtKetQua.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtKetQua.Location = new System.Drawing.Point(70, 132);
        this.txtKetQua.Name = "txtKetQua";
        this.txtKetQua.Size = new System.Drawing.Size(220, 100);
        this.txtKetQua.TabIndex = 7;
        // 
        // btnGiai
        // 
        this.btnGiai.Location = new System.Drawing.Point(30, 250);
        this.btnGiai.Name = "btnGiai";
        this.btnGiai.Size = new System.Drawing.Size(120, 35);
        this.btnGiai.TabIndex = 8;
        this.btnGiai.Text = "Giải";
        this.btnGiai.UseVisualStyleBackColor = true;
        this.btnGiai.Click += new System.EventHandler(this.btnGiai_Click);
        // 
        // btnThoat
        // 
        this.btnThoat.Location = new System.Drawing.Point(170, 250);
        this.btnThoat.Name = "btnThoat";
        this.btnThoat.Size = new System.Drawing.Size(120, 35);
        this.btnThoat.TabIndex = 9;
        this.btnThoat.Text = "Thoát";
        this.btnThoat.UseVisualStyleBackColor = true;
        this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
        // 
        // frmGiaiPhuongTrinhBacHai
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(320, 310);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.btnGiai);
        this.Controls.Add(this.txtKetQua);
        this.Controls.Add(this.txtC);
        this.Controls.Add(this.txtB);
        this.Controls.Add(this.txtA);
        this.Controls.Add(this.lblKetQua);
        this.Controls.Add(this.lblC);
        this.Controls.Add(this.lblB);
        this.Controls.Add(this.lblA);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmGiaiPhuongTrinhBacHai";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 6: Giải PT bậc 2";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblA;
    private System.Windows.Forms.Label lblB;
    private System.Windows.Forms.Label lblC;
    private System.Windows.Forms.Label lblKetQua;
    private System.Windows.Forms.TextBox txtA;
    private System.Windows.Forms.TextBox txtB;
    private System.Windows.Forms.TextBox txtC;
    private System.Windows.Forms.TextBox txtKetQua;
    private System.Windows.Forms.Button btnGiai;
    private System.Windows.Forms.Button btnThoat;
}
