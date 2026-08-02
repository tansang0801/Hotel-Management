using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management
{
    public partial class BillInfoForm : Form
    {
        private HoaDonDAO hoaDonDAO;
        public BillInfoForm()
        {
            InitializeComponent();
            hoaDonDAO = new HoaDonDAO(); 
        }

        public void SetHoaDonInfo(string maHoaDon, string maPhong, string loaiPhong, DateTime checkIn, DateTime checkOut,
                              string hoKH, string tenKH, string cccd, string soDienThoai,
                              string quocTich, decimal giaPhong, int soNgayO,
                              decimal tienDichVu, decimal tienPhong, decimal tongTien, string trangThai)
        {
            lblMaHoaDon.Text = maHoaDon;
            lblMaPhong.Text = maPhong;           
            lblLoaiPhong.Text = loaiPhong;       
            lblCheckIn.Text = checkIn.ToString("dd/MM/yyyy");   
            lblCheckOut.Text = checkOut.ToString("dd/MM/yyyy"); 
            lblHoKH.Text = hoKH;                   
            lblTenKH.Text = tenKH;                
            lblCCCD_KH.Text = cccd;                 
            lblSDT_KH.Text = soDienThoai;   
            lblQuocTich.Text = quocTich;         
            lblGiaPhong.Text = giaPhong.ToString("#,##0 ₫");   
            lblSoNgayO.Text = soNgayO.ToString();             
            lblTongTienPhong.Text = tienPhong.ToString("#,##0 ₫"); 
            lblTongTienDichVu.Text = tienDichVu.ToString("#,##0 ₫");          
            lblThanhTien.Text = tongTien.ToString("#,##0 ₫");                 
            lblTrangThaiBill.Text = trangThai; 
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExit_BillInfoForm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                var (hoaDonData, dichVuData) = hoaDonDAO.LayDuLieuHoaDon(lblMaHoaDon.Text);

                if (hoaDonData.Rows.Count > 0)
                {
                    hoaDonDAO.CapNhatTrangThaiHoaDon(lblMaHoaDon.Text, "Đã thanh toán");

                    reportViewerHoaDon.ProcessingMode = ProcessingMode.Local;
                    reportViewerHoaDon.LocalReport.ReportEmbeddedResource = "Hotel_Management.Reports.HoaDonReport.rdlc";

                    reportViewerHoaDon.LocalReport.DataSources.Clear();
                    reportViewerHoaDon.LocalReport.DataSources.Add(new ReportDataSource("HoaDonDataset", hoaDonData));
                    reportViewerHoaDon.LocalReport.DataSources.Add(new ReportDataSource("DichVuDataset", dichVuData));

                    reportViewerHoaDon.RefreshReport();
                    reportViewerHoaDon.Visible = true;

                    MessageBox.Show("In hóa đơn thành công và đã cập nhật trạng thái thành 'Đã thanh toán'!",
                                   "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu hóa đơn với mã: " + lblMaHoaDon.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in hóa đơn hoặc cập nhật trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BillInfoForm_Load(object sender, EventArgs e)
        {

            this.reportViewerHoaDon.RefreshReport();
            this.reportViewerHoaDon.RefreshReport();
        }
    }
}
