using System.Text;
using System.Text.RegularExpressions;

namespace IT142_Lab7_20230814;

public partial class frmChuanHoaThongTin : Form
{
    public frmChuanHoaThongTin()
    {
        InitializeComponent();
    }

    private void btnChuanHoa_Click(object sender, EventArgs e)
    {
        StringBuilder ketQua = new StringBuilder();
        ketQua.AppendLine("Kết quả:");

        // Chuẩn hóa họ tên
        string hoTen = txtHoTen.Text.Trim();
        if (string.IsNullOrWhiteSpace(hoTen))
        {
            ketQua.AppendLine("- Họ tên không được để trống!");
        }
        else
        {
            string hoTenChuanHoa = ChuanHoaHoTen(hoTen);
            txtHoTen.Text = hoTenChuanHoa;
            ketQua.AppendLine($"- Họ tên đã chuẩn hóa: {hoTenChuanHoa}");
        }

        // Kiểm tra email
        string email = txtEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(email))
        {
            ketQua.AppendLine("- Email không được để trống!");
        }
        else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ketQua.AppendLine("- Email không hợp lệ (thiếu ký tự @ hoặc sai định dạng)!");
        }
        else
        {
            ketQua.AppendLine("- Email hợp lệ!");
        }

        // Kiểm tra số điện thoại
        string sdt = txtSoDienThoai.Text.Trim();
        if (string.IsNullOrWhiteSpace(sdt))
        {
            ketQua.AppendLine("- Số điện thoại không được để trống!");
        }
        else if (!Regex.IsMatch(sdt, @"^0\d{9,10}$"))
        {
            ketQua.AppendLine("- Số điện thoại không hợp lệ (phải bắt đầu bằng 0 và có 10-11 số)!");
        }
        else
        {
            ketQua.AppendLine("- Số điện thoại hợp lệ!");
        }

        lblKetQua.Text = ketQua.ToString();
    }

    private string ChuanHoaHoTen(string input)
    {
        // Xóa khoảng trắng thừa
        input = Regex.Replace(input, @"\s+", " ").Trim();
        // Viết hoa chữ cái đầu mỗi từ
        string[] words = input.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }
        }
        return string.Join(" ", words);
    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
