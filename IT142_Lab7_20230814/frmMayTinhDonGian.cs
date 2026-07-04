namespace IT142_Lab7_20230814;

public partial class frmMayTinhDonGian : Form
{
    public frmMayTinhDonGian()
    {
        InitializeComponent();
    }

    private void btnTinh_Click(object sender, EventArgs e)
    {
        try
        {
            double a = double.Parse(txtSoA.Text);
            double b = double.Parse(txtSoB.Text);
            double kq = 0;

            if (rdoCong.Checked)
                kq = a + b;
            else if (rdoTru.Checked)
                kq = a - b;
            else if (rdoNhan.Checked)
                kq = a * b;
            else if (rdoChia.Checked)
            {
                if (b == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi");
                    return;
                }
                kq = a / b;
            }

            txtKetQua.Text = kq.ToString("0.##");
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
