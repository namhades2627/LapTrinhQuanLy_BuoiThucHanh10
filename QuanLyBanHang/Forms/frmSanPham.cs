using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Images");
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }

        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", true, DataSourceUpdateMode.OnPropertyChanged);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                {

                    e.Value = Path.Combine(imagesFolder, "no-image.jpg");
                }
                else
                {

                    e.Value = Path.Combine(imagesFolder, e.Value.ToString());
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;
        }



        public frmSanPham()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string fileName = e.Value.ToString();
                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    string fullPath = Path.Combine(imagesFolder, fileName);


                    if (File.Exists(fullPath))
                    {
                        using (Image image = Image.FromFile(fullPath))
                        {
                            e.Value = new Bitmap(image, 24, 24);
                        }
                    }
                    else
                    {

                        e.Value = null;
                    }
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);


            txtTenSanPham.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            cboLoaiSanPham.SelectedIndex = -1;
            cboHangSanXuat.SelectedIndex = -1;
            picHinhAnh.Image = null;

            txtTenSanPham.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        string tenFileAnhDangChon = "";
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboLoaiSanPham.SelectedValue == null)
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (cboHangSanXuat.SelectedValue == null)
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    if (xuLyThem)
                    {
                        // TRƯỜNG HỢP THÊM MỚI
                        SanPham sp = new SanPham();
                        sp.TenSanPham = txtTenSanPham.Text;
                        sp.MoTa = txtMoTa.Text;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.DonGia = (int)numDonGia.Value;

                        // Gán mã khóa ngoại từ ComboBox
                        sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                        sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                        sp.HinhAnh = tenFileAnhDangChon;

                        context.SanPham.Add(sp);
                    }
                    else
                    {
                        // TRƯỜNG HỢP CẬP NHẬT (SỬA)
                        SanPham sp = context.SanPham.Find(id);
                        if (sp != null)
                        {
                            sp.TenSanPham = txtTenSanPham.Text;
                            sp.MoTa = txtMoTa.Text;
                            sp.SoLuong = (int)numSoLuong.Value;
                            sp.DonGia = (int)numDonGia.Value;

                            sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                            sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;

                            if (!string.IsNullOrEmpty(tenFileAnhDangChon))
                            {
                                sp.HinhAnh = tenFileAnhDangChon;
                            }

                            context.SanPham.Update(sp);
                        }
                    }

                    // Lưu thay đổi xuống CSDL
                    context.SaveChanges();
                    MessageBox.Show("Lưu thông tin sản phẩm thành công!", "Thông báo");
                    tenFileAnhDangChon = "";
                    // Tải lại danh sách
                    frmSanPham_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();
                frmSanPham_Load(sender, e);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        string tenFileAnhTam = "";
        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(openFileDialog.FileName);
                string fileSavePath = Path.Combine(imagesFolder, fileName);

                if (!File.Exists(fileSavePath))
                    File.Copy(openFileDialog.FileName, fileSavePath, true);

                // Nếu đang không trong chế độ Thêm mới (nghĩa là đang xem/sửa)
                if (!xuLyThem && dataGridView.CurrentRow != null)
                {
                    int currentId = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                    var sp = context.SanPham.Find(currentId);
                    if (sp != null)
                    {
                        sp.HinhAnh = fileName;
                        context.SaveChanges();
                        MessageBox.Show("Cập nhật ảnh thành công!");
                        frmSanPham_Load(sender, e); // Load lại để cập nhật Grid
                    }
                }
                else
                {
                    // Nếu đang chế độ Thêm, chỉ gán biến tạm để tí nhấn Lưu chung
                    picHinhAnh.ImageLocation = fileSavePath;
                    tenFileAnhDangChon = fileName;
                }
            }
        }

        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenSanPham.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm cần tìm!", "Thông báo");
                return;
            }

            // Thực hiện truy vấn lọc dữ liệu theo phong cách EF của bạn
            var ketQua = context.SanPham
                .Where(r => r.TenSanPham.Contains(tuKhoa))
                .Select(r => new DanhSachSanPham
                {
                    ID = r.ID,
                    TenLoai = r.LoaiSanPham.TenLoai,
                    TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                    TenSanPham = r.TenSanPham,
                    SoLuong = r.SoLuong,
                    DonGia = r.DonGia,
                    HinhAnh = r.HinhAnh
                }).ToList();

            dataGridView.DataSource = ketQua;

            // Thay vì xóa trang, ta chỉ cần thoát chế độ Thêm và khóa Form
            xuLyThem = false;
            BatTatChucNang(false);

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm nào khớp!", "Thông báo");
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Sản phẩm từ Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xlsx;*.xls";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        var worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString().Trim());
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString().Trim();
                                    cellIndex++;
                                }
                            }
                        }

                        if (table.Rows.Count > 0)
                        {
                            int count = 0;
                            foreach (DataRow r in table.Rows)
                            {
                                // 1. Tìm ID của Loại sản phẩm dựa trên tên trong Excel
                                string tenLoai = r["TenLoai"].ToString();
                                var loai = context.LoaiSanPham.FirstOrDefault(l => l.TenLoai == tenLoai);

                                // 2. Tìm ID của Hãng sản xuất dựa trên tên trong Excel
                                string tenHang = r["TenHangSanXuat"].ToString();
                                var hang = context.HangSanXuat.FirstOrDefault(h => h.TenHangSanXuat == tenHang);

                                if (loai != null && hang != null)
                                {
                                    SanPham sp = new SanPham();
                                    sp.TenSanPham = r["TenSanPham"].ToString();
                                    sp.MoTa = r["MoTa"].ToString();
                                    sp.SoLuong = int.Parse(r["SoLuong"].ToString());
                                    sp.DonGia = int.Parse(r["DonGia"].ToString());
                                    sp.HinhAnh = r["HinhAnh"].ToString(); // Tên file ảnh (ví dụ: iphone.jpg)

                                    // Gán ID tìm được từ tên
                                    sp.LoaiSanPhamID = loai.ID;
                                    sp.HangSanXuatID = hang.ID;

                                    context.SanPham.Add(sp);
                                    count++;
                                }
                            }
                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} sản phẩm.", "Thành công");
                            frmSanPham_Load(sender, e); // Tải lại giao diện
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi nhập dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachSanPham.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID"), 
                new DataColumn("TenSanPham"),
                new DataColumn("SoLuong"),
                new DataColumn("DonGia"), 
                new DataColumn("MoTa")
                });
                context.SanPham.ToList().ForEach(p => dt.Rows.Add(p.ID, p.TenSanPham, p.SoLuong, p.DonGia, p.MoTa));
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "SanPham").Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                }
            }
        }
    }
}
