namespace IT142_Lab7_20230814;

public partial class frmMain : Form
{
    public frmMain()
    {
        InitializeComponent();
    }

    private void btnExercise1_Click(object sender, EventArgs e)
    {
        frmHoSoSinhVien frm = new frmHoSoSinhVien();
        frm.ShowDialog();
    }

    private void btnExercise2_Click(object sender, EventArgs e)
    {
        frmTinhDiemHocPhan frm = new frmTinhDiemHocPhan();
        frm.ShowDialog();
    }

    private void btnExercise3_Click(object sender, EventArgs e)
    {
        frmMayTinhDonGian frm = new frmMayTinhDonGian();
        frm.ShowDialog();
    }

    private void btnExercise4_Click(object sender, EventArgs e)
    {
        frmThayDoiGiaoDien frm = new frmThayDoiGiaoDien();
        frm.ShowDialog();
    }

    private void btnExercise5_Click(object sender, EventArgs e)
    {
        frmNhapDuLieu frm = new frmNhapDuLieu();
        frm.ShowDialog();
    }

    private void btnExercise6_Click(object sender, EventArgs e)
    {
        frmGiaiPhuongTrinhBacHai frm = new frmGiaiPhuongTrinhBacHai();
        frm.ShowDialog();
    }

    private void btnExercise7_Click(object sender, EventArgs e)
    {
        frmTinhTienDien frm = new frmTinhTienDien();
        frm.ShowDialog();
    }

    private void btnExercise8_Click(object sender, EventArgs e)
    {
        frmTracNghiemMini frm = new frmTracNghiemMini();
        frm.ShowDialog();
    }

    private void btnExercise9_Click(object sender, EventArgs e)
    {
        frmChuanHoaThongTin frm = new frmChuanHoaThongTin();
        frm.ShowDialog();
    }

    private void btnExercise10_Click(object sender, EventArgs e)
    {
        frmTroChoiDoanSo frm = new frmTroChoiDoanSo();
        frm.ShowDialog();
    }
}
