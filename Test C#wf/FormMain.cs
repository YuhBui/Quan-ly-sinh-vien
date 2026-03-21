using System;
using System.Windows.Forms;

namespace Test_C_wf
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            // Đăng ký sự kiện click cho các item trên MenuStrip
            this.msQLSV.Click += new EventHandler(msQLSV_Click);
            this.msQLLH.Click += new EventHandler(msQLLH_Click);
            this.smLogout.Click += new EventHandler(msLogout_Click);
        }

        // Tự động load màn hình Sinh Viên ngay khi bật Form
        private void FormMain_Load_1(object sender, EventArgs e)
        {
            msQLSV_Click(null, null);
        }

        private void msQLSV_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear(); // Dọn dẹp Panel giữa màn hình
            ucSinhVien ucSV = new ucSinhVien();
            ucSV.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucSV); // Hiển thị User Control Sinh viên
        }

        private void msQLLH_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            ucLopHoc ucLH = new ucLopHoc();
            ucLH.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ucLH);
        }

        private void msLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.ShowDialog();
            this.Close();
        }
    }
}