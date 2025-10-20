using BUS;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GUI
{
    public partial class Form1 : Form
    {
        private readonly DiaPhuongService _diaPhuongService;
        private readonly TrangThaiService _trangThaiService;
        private bool _sortAscending = false; // Biến để theo dõi trạng thái sắp xếp

        public Form1()
        {
            InitializeComponent();
            _diaPhuongService = new DiaPhuongService();
            _trangThaiService = new TrangThaiService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTrangThaiComboBox();
            LoadDiaPhuongDataGridView();
            ResetInputFields();
        }

        // Tải dữ liệu vào ComboBox Trạng Thái
        private void LoadTrangThaiComboBox()
        {
            var trangThais = _trangThaiService.GetAll();
            cboTrangThai.DataSource = trangThais;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
        }

        // Tải và hiển thị dữ liệu lên DataGridView
        private void LoadDiaPhuongDataGridView(List<DiaPhuong> listDiaPhuong = null)
        {
            dgvDiaPhuong.Rows.Clear();
            var data = listDiaPhuong ?? _diaPhuongService.GetAll();

            foreach (var dp in data)
            {
                int rowIndex = dgvDiaPhuong.Rows.Add();
                dgvDiaPhuong.Rows[rowIndex].Cells[0].Value = dp.MaDP;
                dgvDiaPhuong.Rows[rowIndex].Cells[1].Value = dp.TenDP;
                dgvDiaPhuong.Rows[rowIndex].Cells[2].Value = dp.SoCaNhiemMoi;
                dgvDiaPhuong.Rows[rowIndex].Cells[3].Value = dp.TrangThai.TenTT;
            }
        }

        // Reset các ô nhập liệu về trạng thái ban đầu
        private void ResetInputFields()
        {
            txtMaDP.Clear();
            txtTenDP.Clear();
            txtSoCaNhiemMoi.Text = "0";
            if (cboTrangThai.Items.Count > 0)
            {
                cboTrangThai.SelectedIndex = 0;
            }
        }

        // Sự kiện khi click vào một dòng trên DataGridView
        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDiaPhuong.Rows.Count - 1)
            {
                DataGridViewRow row = dgvDiaPhuong.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells[0].Value.ToString();
                txtTenDP.Text = row.Cells[1].Value.ToString();
                txtSoCaNhiemMoi.Text = row.Cells[2].Value.ToString();
                cboTrangThai.Text = row.Cells[3].Value.ToString();
            }
        }

        // Sự kiện click nút "Thêm"
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) || string.IsNullOrWhiteSpace(txtTenDP.Text) || string.IsNullOrWhiteSpace(txtSoCaNhiemMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMaDP.Text.Length != 3)
            {
                MessageBox.Show("Mã địa phương phải có đúng 3 kí tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtSoCaNhiemMoi.Text, out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên lớn hơn hoặc bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra mã đã tồn tại chưa
            if (_diaPhuongService.GetById(txtMaDP.Text) != null)
            {
                MessageBox.Show("Mã địa phương đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thêm vào CSDL
            try
            {
                var newDp = new DiaPhuong
                {
                    MaDP = txtMaDP.Text,
                    TenDP = txtTenDP.Text,
                    SoCaNhiemMoi = soCa,
                    MaTT = (int)cboTrangThai.SelectedValue
                };
                _diaPhuongService.Add(newDp);

                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaPhuongDataGridView();
                ResetInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm thất bại. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Cập nhật"
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var maDP = txtMaDP.Text;
            var existingDp = _diaPhuongService.GetById(maDP);

            if (existingDp == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy thông tin trạng thái cũ và mới
            var trangThaiCu = existingDp.TrangThai.TenTT;
            var trangThaiMoi = cboTrangThai.Text;

            // Nếu trạng thái thay đổi, hiển thị cảnh báo
            if (trangThaiCu != trangThaiMoi)
            {
                var result = MessageBox.Show(
                    $"Địa phương có sự thay đổi về từ {trangThaiCu} -> {trangThaiMoi}?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return; // Người dùng không đồng ý thì dừng lại
                }
            }

            // Thực hiện cập nhật
            try
            {
                existingDp.TenDP = txtTenDP.Text;
                existingDp.SoCaNhiemMoi = int.Parse(txtSoCaNhiemMoi.Text);
                existingDp.MaTT = (int)cboTrangThai.SelectedValue;

                _diaPhuongService.Update(existingDp);

                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaPhuongDataGridView();
                ResetInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chức năng menu: Sắp xếp theo số ca nhiễm
        private void sắpXếpTheoSốCaNhiễmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var data = _diaPhuongService.GetAll();
            if (_sortAscending)
            {
                data = data.OrderBy(dp => dp.SoCaNhiemMoi).ToList();
            }
            else
            {
                data = data.OrderByDescending(dp => dp.SoCaNhiemMoi).ToList();
            }
            _sortAscending = !_sortAscending; // Đảo ngược trạng thái sắp xếp cho lần click sau
            LoadDiaPhuongDataGridView(data);
        }

        // Chức năng menu: Lọc các địa phương nhóm nguy cơ
        private void cácĐịaPhươngNhómNguyCơToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var data = _diaPhuongService.GetAll()
                                        .Where(dp => dp.TrangThai.TenTT != "Bình thường")
                                        .ToList();
            LoadDiaPhuongDataGridView(data);
        }

        // Chức năng menu: Xuất báo cáo
        private void xuấtBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XuatSaoKe formBaoCao = new XuatSaoKe();
            formBaoCao.Show();
        }

        private void dgvDiaPhuong_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (dgvDiaPhuong.SelectedRows.Count > 0)
            {
                // Lấy dòng được chọn đầu tiên
                DataGridViewRow row = dgvDiaPhuong.SelectedRows[0];

                // Kiểm tra xem dòng có hợp lệ không (phòng trường hợp là dòng mới để thêm)
                if (row != null && !row.IsNewRow)
                {
                    // Gán giá trị từ các ô của dòng được chọn vào các control
                    // Dùng ?.ToString() để tránh lỗi nếu giá trị là null
                    txtMaDP.Text = row.Cells[0].Value?.ToString();
                    txtTenDP.Text = row.Cells[1].Value?.ToString();
                    txtSoCaNhiemMoi.Text = row.Cells[2].Value?.ToString();
                    cboTrangThai.Text = row.Cells[3].Value?.ToString();
                }
            }
        }
    }
}
