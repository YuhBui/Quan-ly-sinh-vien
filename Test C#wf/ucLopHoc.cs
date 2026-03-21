using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Test_C_wf
{
    public partial class ucLopHoc : UserControl
    {
        private QuanLySinhVienDataContext db = new QuanLySinhVienDataContext();
        private int currentPage = 1;
        private int pageSize = 15;
        private int totalPages = 1;

        public ucLopHoc()
        {
            InitializeComponent();

            this.Load += new EventHandler(ucLopHoc_Load);
            this.gdvSinhVien.CellClick += new DataGridViewCellEventHandler(gdvSinhVien_CellClick);

            this.btnAdd.Click += new EventHandler(btnAdd_Click);
            this.btnEdit.Click += new EventHandler(btnEdit_Click);
            this.btnDel.Click += new EventHandler(btnDel_Click);
            this.btnSearch.Click += new EventHandler(btnSearch_Click);
            this.btnPrev.Click += new EventHandler(btnPrev_Click);
            this.btnNext.Click += new EventHandler(btnNext_Click);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            this.cboClass.SelectedIndexChanged += new EventHandler(cboClass_SelectedIndexChanged);
        }

        private void ucLopHoc_Load(object sender, EventArgs e)
        {
            LoadClassesToComboBox();

            cboClass.Text = "68PM1";

            gdvSinhVien.ReadOnly = true;
            gdvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gdvSinhVien.AllowUserToAddRows = false;
            gdvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ResetState();
        }

        private void LoadClassesToComboBox()
        {
            var classes = db.SinhViens.Select(s => s.Lop).Distinct().ToList();
            cboClass.Items.Clear();

            foreach (var c in classes)
            {
                if (!string.IsNullOrEmpty(c)) cboClass.Items.Add(c);
            }

            string[] defaultClasses = { "68PM1", "68PM2", "68PM3", "68PM4", "68PM5", "68PM6" };
            foreach (var dc in defaultClasses)
            {
                if (!cboClass.Items.Contains(dc)) cboClass.Items.Add(dc);
            }
        }

        private void cboClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            ResetState();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string selectedClass = cboClass.Text;
                string keyword = txtSearch.Text.Trim();

                var query = db.SinhViens.AsQueryable();

                if (!string.IsNullOrEmpty(selectedClass))
                {
                    query = query.Where(sv => sv.Lop == selectedClass);
                }

                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(sv => sv.MSSV.Contains(keyword) || sv.HoTen.Contains(keyword));
                }

                int totalRecords = query.Count();
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages == 0) totalPages = 1;
                if (currentPage > totalPages) currentPage = totalPages;

                var dsSinhVien = query.OrderBy(sv => sv.MSSV)
                                      .Skip((currentPage - 1) * pageSize)
                                      .Take(pageSize)
                                      .ToList();

                gdvSinhVien.DataSource = dsSinhVien;
                lblPage.Text = $"{currentPage} / {totalPages}";
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            gdvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            gdvSinhVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (gdvSinhVien.Columns.Count > 0)
            {
                if (gdvSinhVien.Columns["MSSV"] != null) gdvSinhVien.Columns["MSSV"].HeaderText = "MSSV";
                if (gdvSinhVien.Columns["HoTen"] != null) gdvSinhVien.Columns["HoTen"].HeaderText = "Họ và tên";
                if (gdvSinhVien.Columns["GioiTinh"] != null) gdvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                if (gdvSinhVien.Columns["Lop"] != null) gdvSinhVien.Columns["Lop"].HeaderText = "Lớp";
                if (gdvSinhVien.Columns["NgaySinh"] != null)
                {
                    gdvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                    gdvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
        }

        private void ResetState()
        {
            txtCode.Clear();
            txtName.Clear();
            if (cboGender != null) cboGender.SelectedIndex = -1;

            txtClass.Text = cboClass.Text;

            dtpDateOfBirth.Value = DateTime.Today;
            txtCode.ReadOnly = false;
            txtCode.Focus();
        }

        private SinhVien GetSinhVienFromForm()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Vui lòng nhập Mã sinh viên!"); return null; }
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Vui lòng nhập Họ tên!"); return null; }
            if (string.IsNullOrWhiteSpace(txtClass.Text)) { MessageBox.Show("Vui lòng nhập Lớp cho sinh viên!"); return null; }

            return new SinhVien
            {
                MSSV = txtCode.Text.Trim(),
                HoTen = txtName.Text.Trim(),
                GioiTinh = cboGender.Text,
                NgaySinh = dtpDateOfBirth.Value.Date,
                Lop = txtClass.Text.Trim()
            };
        }

        private void gdvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gdvSinhVien.Rows[e.RowIndex];

            txtCode.Text = row.Cells["MSSV"].Value?.ToString();
            txtName.Text = row.Cells["HoTen"].Value?.ToString();
            cboGender.Text = row.Cells["GioiTinh"].Value?.ToString();

            txtClass.Text = row.Cells["Lop"].Value?.ToString();

            if (row.Cells["NgaySinh"].Value is DateTime dt) dtpDateOfBirth.Value = dt;
            txtCode.ReadOnly = true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || txtCode.ReadOnly == false) return;

            var svEdit = db.SinhViens.FirstOrDefault(s => s.MSSV == txtCode.Text);
            if (svEdit != null)
            {
                svEdit.HoTen = txtName.Text.Trim();
                svEdit.GioiTinh = cboGender.Text;
                svEdit.NgaySinh = dtpDateOfBirth.Value.Date;

                string lopMoi = txtClass.Text.Trim();
                bool isChuyenLop = svEdit.Lop != lopMoi;
                svEdit.Lop = lopMoi;

                db.SubmitChanges();
                MessageBox.Show("Cập nhật thông tin thành công!");

                LoadData();
                ResetState();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.ReadOnly == true) { ResetState(); return; }

            SinhVien svNew = GetSinhVienFromForm();
            if (svNew == null) return;

            if (db.SinhViens.Any(s => s.MSSV == svNew.MSSV))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!"); return;
            }

            db.SinhViens.InsertOnSubmit(svNew);
            db.SubmitChanges();
            MessageBox.Show("Thêm sinh viên thành công!");
            LoadClassesToComboBox();
            LoadData(); ResetState();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || txtCode.ReadOnly == false) return;
            if (MessageBox.Show($"Bạn có chắc chắn xóa sinh viên '{txtName.Text}'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var svDelete = db.SinhViens.FirstOrDefault(s => s.MSSV == txtCode.Text);
                if (svDelete != null)
                {
                    db.SinhViens.DeleteOnSubmit(svDelete);
                    db.SubmitChanges();
                    MessageBox.Show("Đã xóa sinh viên!");
                    LoadData(); ResetState();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboClass.Text = "68PM1";
            LoadData();
            ResetState();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1) { currentPage--; LoadData(); }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages) { currentPage++; LoadData(); }
        }
    }
}