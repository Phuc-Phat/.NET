namespace IT142_Lab7_20230814;

partial class frmThayDoiGiaoDien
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
        this.chkHienAnh = new System.Windows.Forms.CheckBox();
        this.lblMauNen = new System.Windows.Forms.Label();
        this.rdoXanhDuong = new System.Windows.Forms.RadioButton();
        this.rdoDo = new System.Windows.Forms.RadioButton();
        this.rdoVang = new System.Windows.Forms.RadioButton();
        this.rdoTrang = new System.Windows.Forms.RadioButton();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.linklblWebsite = new System.Windows.Forms.LinkLabel();
        this.lblGioiThieu = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.SuspendLayout();
        // 
        // chkHienAnh
        // 
        this.chkHienAnh.AutoSize = true;
        this.chkHienAnh.Checked = true;
        this.chkHienAnh.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkHienAnh.Location = new System.Drawing.Point(30, 30);
        this.chkHienAnh.Name = "chkHienAnh";
        this.chkHienAnh.Size = new System.Drawing.Size(108, 19);
        this.chkHienAnh.TabIndex = 0;
        this.chkHienAnh.Text = "Hiển thị ảnh minh họa";
        this.chkHienAnh.UseVisualStyleBackColor = true;
        this.chkHienAnh.CheckedChanged += new System.EventHandler(this.chkHienAnh_CheckedChanged);
        // 
        // lblMauNen
        // 
        this.lblMauNen.AutoSize = true;
        this.lblMauNen.Location = new System.Drawing.Point(30, 70);
        this.lblMauNen.Name = "lblMauNen";
        this.lblMauNen.Size = new System.Drawing.Size(58, 15);
        this.lblMauNen.TabIndex = 1;
        this.lblMauNen.Text = "Màu nền:";
        // 
        // rdoXanhDuong
        // 
        this.rdoXanhDuong.AutoSize = true;
        this.rdoXanhDuong.Location = new System.Drawing.Point(100, 68);
        this.rdoXanhDuong.Name = "rdoXanhDuong";
        this.rdoXanhDuong.Size = new System.Drawing.Size(80, 19);
        this.rdoXanhDuong.TabIndex = 2;
        this.rdoXanhDuong.Text = "Xanh dương";
        this.rdoXanhDuong.UseVisualStyleBackColor = true;
        this.rdoXanhDuong.CheckedChanged += new System.EventHandler(this.rdoMauNen_CheckedChanged);
        // 
        // rdoDo
        // 
        this.rdoDo.AutoSize = true;
        this.rdoDo.Location = new System.Drawing.Point(190, 68);
        this.rdoDo.Name = "rdoDo";
        this.rdoDo.Size = new System.Drawing.Size(39, 19);
        this.rdoDo.TabIndex = 3;
        this.rdoDo.Text = "Đỏ";
        this.rdoDo.UseVisualStyleBackColor = true;
        this.rdoDo.CheckedChanged += new System.EventHandler(this.rdoMauNen_CheckedChanged);
        // 
        // rdoVang
        // 
        this.rdoVang.AutoSize = true;
        this.rdoVang.Location = new System.Drawing.Point(240, 68);
        this.rdoVang.Name = "rdoVang";
        this.rdoVang.Size = new System.Drawing.Size(44, 19);
        this.rdoVang.TabIndex = 4;
        this.rdoVang.Text = "Vàng";
        this.rdoVang.UseVisualStyleBackColor = true;
        this.rdoVang.CheckedChanged += new System.EventHandler(this.rdoMauNen_CheckedChanged);
        // 
        // rdoTrang
        // 
        this.rdoTrang.AutoSize = true;
        this.rdoTrang.Checked = true;
        this.rdoTrang.Location = new System.Drawing.Point(300, 68);
        this.rdoTrang.Name = "rdoTrang";
        this.rdoTrang.Size = new System.Drawing.Size(45, 19);
        this.rdoTrang.TabIndex = 5;
        this.rdoTrang.TabStop = true;
        this.rdoTrang.Text = "Trắng";
        this.rdoTrang.UseVisualStyleBackColor = true;
        this.rdoTrang.CheckedChanged += new System.EventHandler(this.rdoMauNen_CheckedChanged);
        // 
        // picLogo
        // 
        this.picLogo.BackColor = System.Drawing.Color.LightGray;
        this.picLogo.Location = new System.Drawing.Point(30, 110);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(200, 200);
        this.picLogo.TabIndex = 6;
        this.picLogo.TabStop = false;
        // 
        // linklblWebsite
        // 
        this.linklblWebsite.AutoSize = true;
        this.linklblWebsite.Location = new System.Drawing.Point(30, 330);
        this.linklblWebsite.Name = "linklblWebsite";
        this.linklblWebsite.Size = new System.Drawing.Size(128, 15);
        this.linklblWebsite.TabIndex = 7;
        this.linklblWebsite.TabStop = true;
        this.linklblWebsite.Text = "Truy cập website của tôi";
        this.linklblWebsite.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklblWebsite_LinkClicked);
        // 
        // lblGioiThieu
        // 
        this.lblGioiThieu.AutoSize = true;
        this.lblGioiThieu.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblGioiThieu.Location = new System.Drawing.Point(30, 360);
        this.lblGioiThieu.Name = "lblGioiThieu";
        this.lblGioiThieu.Size = new System.Drawing.Size(280, 25);
        this.lblGioiThieu.TabIndex = 8;
        this.lblGioiThieu.Text = "Chào mừng bạn đến với Lab7!";
        // 
        // frmThayDoiGiaoDien
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(380, 420);
        this.Controls.Add(this.lblGioiThieu);
        this.Controls.Add(this.linklblWebsite);
        this.Controls.Add(this.picLogo);
        this.Controls.Add(this.rdoTrang);
        this.Controls.Add(this.rdoVang);
        this.Controls.Add(this.rdoDo);
        this.Controls.Add(this.rdoXanhDuong);
        this.Controls.Add(this.lblMauNen);
        this.Controls.Add(this.chkHienAnh);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmThayDoiGiaoDien";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Bài 4: Thay đổi giao diện";
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.CheckBox chkHienAnh;
    private System.Windows.Forms.Label lblMauNen;
    private System.Windows.Forms.RadioButton rdoXanhDuong;
    private System.Windows.Forms.RadioButton rdoDo;
    private System.Windows.Forms.RadioButton rdoVang;
    private System.Windows.Forms.RadioButton rdoTrang;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.LinkLabel linklblWebsite;
    private System.Windows.Forms.Label lblGioiThieu;
}
