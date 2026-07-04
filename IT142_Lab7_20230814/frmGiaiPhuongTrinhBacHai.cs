namespace IT142_Lab7_20230814;

public partial class frmGiaiPhuongTrinhBacHai : Form
{
    public frmGiaiPhuongTrinhBacHai()
    {
        InitializeComponent();
    }

    private void btnGiai_Click(object sender, EventArgs e)
    {
        try
        {
            double a = double.Parse(txtA.Text);
            double b = double.Parse(txtB.Text);
            double c = double.Parse(txtC.Text);
            string ketQua = "";

            if (a == 0)
            {
                if (b == 0)
                {
                    ketQua = c == 0 ? "Phương trình vô số nghiệm!" : "Phương trình vô nghiệm!";
                }
                else
                {
                    double x = -c / b;
                    ketQua = $"Phương trình có nghiệm x = {x:F2}";
                }
            }
            else
            {
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                {
                    ketQua = "Phương trình vô nghiệm!";
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    ketQua = $"Phương trình có nghiệm kép x = {x:F2}";
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    ketQua = $"Phương trình có 2 nghiệm:\nx1 = {x1:F2}\nx2 = {x2:F2}";
                }
            }

            txtKetQua.Text = ketQua;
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
