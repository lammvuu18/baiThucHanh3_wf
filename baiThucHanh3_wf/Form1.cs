namespace baiThucHanh3_wf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnCapNhat;
            this.CancelButton = btnThoat;
        }

        //kiểm tra số nguyên dương và parse
        private bool TryParsePositiveInt(string s, out int value)
        {
            value = 0;
            if (int.TryParse(s, out int n))
            {
                if (n > 0)
                {
                    value = n;
                    return true;
                }
            }
            return false;
        }

        //kiểm tra số nguyên tố (đơn giản, đúng cho n >= 2)
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if (n % 2 == 0) return false;
            int r = (int)Math.Sqrt(n);
            for (int i = 3; i <= r; i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (lstUocSo.Items.Count == 0)
            {
                MessageBox.Show("Danh sách ước số trống. Hãy chọn một số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cnt = 0;
            foreach (var item in lstUocSo.Items)
            {
                if (int.TryParse(item.ToString(), out int v) && IsPrime(v)) cnt++;
            }

            MessageBox.Show("Số lượng các ước số nguyên tố là: " + cnt.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboSo.Items.Clear();
            lstUocSo.Items.Clear();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string input = txtSo.Text.Trim();

            if (!TryParsePositiveInt(input, out int n))
            {
                MessageBox.Show("Vui lòng nhập một số nguyên dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo.Focus();
                return;
            }

            // Không thêm trùng lặp nếu đã có
            string key = n.ToString();
            if (!cboSo.Items.Contains(key))
            {
                cboSo.Items.Add(key);
            }
            else
            {
                // Nếu đã có, có thể chọn mục đó
                cboSo.SelectedItem = key;
            }

            // Xoá textbox và đặt con trỏ
            txtSo.Clear();
            txtSo.Focus();
        }

        private void cboSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xoá danh sách cũ
            lstUocSo.Items.Clear();

            // Lấy SelectedItem an toàn dưới dạng string
            string? sel = cboSo.SelectedItem as string;
            if (string.IsNullOrEmpty(sel))
            {
                // Nếu không có mục đang chọn (hoặc chuỗi rỗng) thì dừng
                return;
            }

            // Kiểm tra và chuyển sang số nguyên dương
            if (!TryParsePositiveInt(sel, out int n))
            {
                MessageBox.Show("Giá trị chọn không phải số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tìm các ước số dương của n và hiển thị trong lstUocSo
            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    lstUocSo.Items.Add(i);
                }
            }
        }


        private void btnTongUoc_Click(object sender, EventArgs e)
        {
            if (lstUocSo.Items.Count == 0)
            {
                MessageBox.Show("Danh sách ước số trống. Hãy chọn một số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long sum = 0;
            foreach (var item in lstUocSo.Items)
            {
                if (int.TryParse(item.ToString(), out int v)) sum += v;
            }

            MessageBox.Show("Tổng các ước số là: " + sum.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSoLuongUocChan_Click(object sender, EventArgs e)
        {
            if (lstUocSo.Items.Count == 0)
            {
                MessageBox.Show("Danh sách ước số trống. Hãy chọn một số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cnt = 0;
            foreach (var item in lstUocSo.Items)
            {
                if (int.TryParse(item.ToString(), out int v) && v % 2 == 0) cnt++;
            }

            MessageBox.Show("Số lượng các ước số chẵn là: " + cnt.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var kq = MessageBox.Show("Bạn có muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
