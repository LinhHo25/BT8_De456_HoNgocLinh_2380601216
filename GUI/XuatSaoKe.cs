using BUS;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GUI
{
    public partial class XuatSaoKe : Form
    {
        private readonly DiaPhuongService _diaPhuongService;
        private readonly TrangThaiService _trangThaiService;

        public XuatSaoKe()
        {
            InitializeComponent();
            _diaPhuongService = new DiaPhuongService();
            _trangThaiService = new TrangThaiService();
        }

        private void XuatSaoKe_Load(object sender, EventArgs e)
        {
            LoadTrangThaiComboBox();
            // Ẩn phần báo cáo khi mới load form
            panelReport.Visible = false;
        }

        // Tải dữ liệu vào ComboBox
        private void LoadTrangThaiComboBox()
        {
            var trangThais = _trangThaiService.GetAll();
            cboTrangThai.DataSource = trangThais;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
        }

        // Sự kiện khi nhấn nút "Xem"
        private void btnXem_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ ComboBox
            int selectedMaTT = (int)cboTrangThai.SelectedValue;
            string tenTrangThai = cboTrangThai.Text;

            // Lọc danh sách địa phương theo trạng thái được chọn
            var listDiaPhuong = _diaPhuongService.GetAll()
                .Where(dp => dp.MaTT == selectedMaTT).ToList();

            // Cập nhật tiêu đề phụ
            lblSubTitle.Text = "Tình hình: " + tenTrangThai;

            // Hiển thị dữ liệu lên DataGridView
            dgvResult.Rows.Clear();
            foreach (var dp in listDiaPhuong)
            {
                int rowIndex = dgvResult.Rows.Add();
                dgvResult.Rows[rowIndex].Cells[0].Value = dp.MaDP;
                dgvResult.Rows[rowIndex].Cells[1].Value = dp.TenDP;
                dgvResult.Rows[rowIndex].Cells[2].Value = dp.SoCaNhiemMoi;
            }

            // Hiển thị panel báo cáo
            panelReport.Visible = true;
        }
    }
}

