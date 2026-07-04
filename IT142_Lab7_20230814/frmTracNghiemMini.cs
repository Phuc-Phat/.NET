namespace IT142_Lab7_20230814;

public partial class frmTracNghiemMini : Form
{
    public frmTracNghiemMini()
    {
        InitializeComponent();
    }

    private void btnNopBai_Click(object sender, EventArgs e)
    {
        int soCauDung = 0;

        if (rdoCau1B.Checked)
            soCauDung++;
        if (rdoCau2C.Checked)
            soCauDung++;
        if (rdoCau3B.Checked)
            soCauDung++;

        lblKetQua.Text = $"Kết quả: {soCauDung}/3 câu đúng!";
    }

    private void btnLamLai_Click(object sender, EventArgs e)
    {
        rdoCau1A.Checked = false;
        rdoCau1B.Checked = false;
        rdoCau1C.Checked = false;
        rdoCau1D.Checked = false;
        rdoCau2A.Checked = false;
        rdoCau2B.Checked = false;
        rdoCau2C.Checked = false;
        rdoCau2D.Checked = false;
        rdoCau3A.Checked = false;
        rdoCau3B.Checked = false;
        rdoCau3C.Checked = false;
        rdoCau3D.Checked = false;
        lblKetQua.Text = "Kết quả:";
    }
}
