namespace IT142_Lab7_20230814;

public partial class frmTinhTienDien : Form
{
    public frmTinhTienDien()
    {
        InitializeComponent();
    }

    private void btnTinh_Click(object sender, EventArgs e)
    {
        try
        {
            double soKWh = double.Parse(txtSoKWh.Text);
            double tienDien = 0;

            if (soKWh <= 50)
                tienDien = soKWh * 1500;
            else if (soKWh <= 100)
                tienDien = 50 * 1500 + (soKWh - 50) * 2000;
            else
                tienDien = 50 * 1500 + 50 * 2000 + (soKWh - 100) * 2500;

            txtTienDien.Text = tienDien.ToString("N0") + " VNĐ";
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
