namespace IT142_Lab7_20230814;

public partial class frmTinhDiemHocPhan : Form
{
    public frmTinhDiemHocPhan()
    {
        InitializeComponent();
    }

    private void btnTinhDiem_Click(object sender, EventArgs e)
    {
        try
        {
            double cc = double.Parse(txtDiemCC.Text);
            double gk = double.Parse(txtDiemGK.Text);
            double ck = double.Parse(txtDiemCK.Text);
            double tk = cc * 0.1 + gk * 0.3 + ck * 0.6;
            string xepLoai;

            if (tk >= 8.5)
                xepLoai = "A";
            else if (tk >= 7.0)
                xepLoai = "B";
            else if (tk >= 5.5)
                xepLoai = "C";
            else if (tk >= 4.0)
                xepLoai = "D";
            else
                xepLoai = "F";

            txtDiemTK.Text = tk.ToString("0.00");
            txtXepLoai.Text = xepLoai;
        }
        catch
        {
            MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi");
        }
    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
