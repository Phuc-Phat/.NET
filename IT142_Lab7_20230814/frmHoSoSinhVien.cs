namespace IT142_Lab7_20230814;

public partial class frmHoSoSinhVien : Form
{
    public frmHoSoSinhVien()
    {
        InitializeComponent();
    }

    private void btnHienThi_Click(object sender, EventArgs e)
    {
        string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
        string kyNang = "";
        if (chkCSharpp.Checked) kyNang += "C# ";
        if (chkSQL.Checked) kyNang += "SQL ";
        if (chkWinForms.Checked) kyNang += "WinForms ";

        string thongTin = $"Mã SV: {txtMaSV.Text}\n" +
                          $"Họ tên: {txtHoTen.Text}\n" +
                          $"Email: {txtEmail.Text}\n" +
                          $"Giới tính: {gioiTinh}\n" +
                          $"Kỹ năng: {kyNang}";
        MessageBox.Show(thongTin, "Thông tin sinh viên");
    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
