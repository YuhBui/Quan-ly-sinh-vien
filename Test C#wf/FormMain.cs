using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Test_C_wf
{
    public partial class FormMain : Form
    {
        string connectionString = @"Data Source=MSI\MSSQLSERVER01;Initial Catalog=QuanLySinhVien;Integrated Security=True";

        public FormMain()
        {
            InitializeComponent();
            
            this.Load += new EventHandler(FormMain_Load);
            this.gdvSinhVien.CellClick += new DataGridViewCellEventHandler(gdvSinhVien_CellClick);
            
            this.btnAdd.Click += new EventHandler(btnAdd_Click);
            this.btnEdit.Click += new EventHandler(btnEdit_Click);
            this.btnDel.Click += new EventHandler(btnDel_Click);
            this.btnSearch.Click += new EventHandler(btnSearch_Click);
            this.btnLogout.Click += new EventHandler(btnLogout_Click);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadData();

            gdvSinhVien.ReadOnly = true;
            gdvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gdvSinhVien.AllowUserToAddRows = true;

            gdvSinhVien.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular);
            gdvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);

            gdvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dtpDateOfBirth.MaxDate = DateTime.Now;

            if (gdvSinhVien.Columns.Count > 0)
            {
                gdvSinhVien.Columns["MSSV"].HeaderText = "MSSV";
                gdvSinhVien.Columns["HoTen"].HeaderText = "Họ và tên";
                gdvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                gdvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                gdvSinhVien.Columns["Lop"].HeaderText = "Lớp";
            }

            ResetState();
        }

        private void LoadData(string query = "SELECT * FROM SinhVien")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gdvSinhVien.DataSource = dt;

                    if (gdvSinhVien.Columns.Contains("NgaySinh"))
                    {
                        gdvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";

                        gdvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
                }
            }
        }

        private void ResetState()
        {
            txtCode.Clear();
            txtName.Clear();
            txtGender.Clear();
            txtClass.Clear();

            dtpDateOfBirth.Value = DateTime.Today;

            txtCode.ReadOnly = false;

            btnAdd.Enabled = true;
            btnEdit.Enabled = true;
            btnDel.Enabled = true;

            txtCode.Focus();
        }

        private void gdvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = gdvSinhVien.Rows[e.RowIndex];

                if (row.IsNewRow || row.Cells["MSSV"].Value == null || string.IsNullOrWhiteSpace(row.Cells["MSSV"].Value.ToString()))
                {
                    ResetState();
                    return;
                }

                txtCode.Text = row.Cells["MSSV"].Value.ToString();
                txtName.Text = row.Cells["HoTen"].Value.ToString();
                txtGender.Text = row.Cells["GioiTinh"].Value.ToString();
                if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                {
                    dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                }
                else
                {
                    dtpDateOfBirth.Value = DateTime.Now;
                }

                txtClass.Text = row.Cells["Lop"].Value.ToString();

                txtCode.ReadOnly = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.ReadOnly == true)
            {
                ResetState();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                txtCode.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES (@MSSV, @HoTen, @GioiTinh, @NgaySinh, @Lop)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MSSV", txtCode.Text);
                cmd.Parameters.AddWithValue("@HoTen", txtName.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", txtGender.Text);
                cmd.Parameters.AddWithValue("@NgaySinh", dtpDateOfBirth.Value.ToString("dd/MM/yyyy"));
                cmd.Parameters.AddWithValue("@Lop", txtClass.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sinh viên thành công!");
                    LoadData();
                    ResetState(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm (Có thể MSSV đã tồn tại): " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE SinhVien SET HoTen=@HoTen, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh, Lop=@Lop WHERE MSSV=@MSSV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MSSV", txtCode.Text);
                cmd.Parameters.AddWithValue("@HoTen", txtName.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", txtGender.Text);
                cmd.Parameters.AddWithValue("@NgaySinh", dtpDateOfBirth.Value.ToString("dd/MM/yyyy"));
                cmd.Parameters.AddWithValue("@Lop", txtClass.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thông tin thành công!");
                    LoadData();
                    ResetState();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa: " + ex.Message);
                }
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên " + txtName.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM SinhVien WHERE MSSV=@MSSV";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MSSV", txtCode.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa sinh viên!");
                        LoadData();
                        ResetState();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = "SELECT * FROM SinhVien WHERE MSSV LIKE @keyword OR HoTen LIKE @keyword OR Lop LIKE @keyword";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gdvSinhVien.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.ShowDialog();
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            LoadData();

            ResetState();
        }
    }
}