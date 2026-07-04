namespace IT142_Lab7_20230814;

public partial class frmNhapDuLieu : Form
{
    public frmNhapDuLieu()
    {
        InitializeComponent();
    }

    private void btnXemKetQua_Click(object sender, EventArgs e)
    {
        frmKetQua frm = new frmKetQua(txtHoTen.Text, txtNgaySinh.Text, txtDiem.Text);
        frm.ShowDialog();
    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
