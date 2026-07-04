namespace IT142_Lab7_20230814;

public partial class frmTroChoiDoanSo : Form
{
    private int soBiMat;
    private int soLanDoan;
    private Random random = new Random();

    public frmTroChoiDoanSo()
    {
        InitializeComponent();
    }

    private void frmTroChoiDoanSo_Load(object sender, EventArgs e)
    {
        LamMoiTroChoi();
    }

    private void LamMoiTroChoi()
    {
        soBiMat = random.Next(1, 101);
        soLanDoan = 0;
        txtDoanSo.Text = "";
        lblThongBao.Text = "";
        lblSoLanDoan.Text = "Số lần đoán: 0";
        txtDoanSo.Focus();
    }

    private void btnDoan_Click(object sender, EventArgs e)
    {
        try
        {
            int soDoan = int.Parse(txtDoanSo.Text);
            soLanDoan++;
            lblSoLanDoan.Text = $"Số lần đoán: {soLanDoan}";

            if (soDoan < soBiMat)
            {
                lblThongBao.Text = "Quá nhỏ! Hãy thử lớn hơn!";
                lblThongBao.ForeColor = Color.Blue;
            }
            else if (soDoan > soBiMat)
            {
                lblThongBao.Text = "Quá lớn! Hãy thử nhỏ hơn!";
                lblThongBao.ForeColor = Color.Red;
            }
            else
            {
                lblThongBao.Text = $"Chính xác! Bạn đã đoán đúng sau {soLanDoan} lần!";
                lblThongBao.ForeColor = Color.Green;
                MessageBox.Show($"Chúc mừng! Số đó là {soBiMat}!\nBạn đã đoán đúng sau {soLanDoan} lần!", "Thắng!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            txtDoanSo.SelectAll();
            txtDoanSo.Focus();
        }
        catch
        {
            MessageBox.Show("Vui lòng nhập một số nguyên từ 1 đến 100!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtDoanSo.SelectAll();
            txtDoanSo.Focus();
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiTroChoi();
    }
}
