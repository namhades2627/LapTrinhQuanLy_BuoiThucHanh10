using ClosedXML.Excel;
using QuanLyBanHang.Data;
using QuanLyBanHang.Reports;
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
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLapHoaDon.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnThoat.Enabled = !giaTri;

            btnInHoaDon.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;

            btnTimKiem.Enabled = !giaTri;

        }
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                NhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                KhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon chiTiet = new frmHoaDon())
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "HoaDon_ChiTiet_" + DateTime.Now.Ticks + ".xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. Tạo DataTable cho Hóa Đơn
                    DataTable dtHoaDon = new DataTable("HoaDon");
                    dtHoaDon.Columns.AddRange(new DataColumn[] {
                    new DataColumn("ID"),
                    new DataColumn("NgayLap"),
                    new DataColumn("NhanVienID"),
                    new DataColumn("KhachHangID")
            });
                    context.HoaDon.ToList().ForEach(h => dtHoaDon.Rows.Add(h.ID, h.NgayLap, h.NhanVienID, h.KhachHangID));

                    // 2. Tạo DataTable cho Chi Tiết Hóa Đơn
                    DataTable dtChiTiet = new DataTable("HoaDon_ChiTiet");
                    dtChiTiet.Columns.AddRange(new DataColumn[] {
                    new DataColumn("HoaDonID"),
                    new DataColumn("SanPhamID"),
                    new DataColumn("SoLuongBan"),
                    new DataColumn("DonGiaBan")
            });
                    context.HoaDon_ChiTiet.ToList().ForEach(c => dtChiTiet.Rows.Add(c.HoaDonID, c.SanPhamID, c.SoLuongBan, c.DonGiaBan));

                    // 3. Xuất ra file Excel với 2 Sheet
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet1 = wb.Worksheets.Add(dtHoaDon, "HoaDon");
                        var sheet2 = wb.Worksheets.Add(dtChiTiet, "HoaDon_ChiTiet");

                        sheet1.Columns().AdjustToContents();
                        sheet2.Columns().AdjustToContents();

                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất 2 sheet thành công!", "Thông báo");
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }

        }
    }
}
