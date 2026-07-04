using System.Diagnostics;

namespace IT142_Lab7_20230814;

public partial class frmThayDoiGiaoDien : Form
{
    public frmThayDoiGiaoDien()
    {
        InitializeComponent();
    }

    private void chkHienAnh_CheckedChanged(object sender, EventArgs e)
    {
        picLogo.Visible = chkHienAnh.Checked;
    }

    private void rdoMauNen_CheckedChanged(object sender, EventArgs e)
    {
        if (rdoXanhDuong.Checked)
            this.BackColor = Color.LightBlue;
        else if (rdoDo.Checked)
            this.BackColor = Color.LightCoral;
        else if (rdoVang.Checked)
            this.BackColor = Color.LightYellow;
        else if (rdoTrang.Checked)
            this.BackColor = Color.White;
    }

    private void linklblWebsite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://github.com") { UseShellExecute = true });
    }
}
