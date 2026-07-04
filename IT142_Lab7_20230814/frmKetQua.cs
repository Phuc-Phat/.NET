namespace IT142_Lab7_20230814;

public partial class frmKetQua : Form
{
    public frmKetQua(string hoTen, string ngaySinh, string diem)
    {
        InitializeComponent();
        lblHoTenValue.Text = hoTen;
        lblNgaySinhValue.Text = ngaySinh;
        lblDiemValue.Text = diem;
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
