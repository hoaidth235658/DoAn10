using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmNhatKyHeThong : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        public frmNhatKyHeThong()
        {
            InitializeComponent();
        }
        private void LayLoaiVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Trạng Thái
            var list = Enum.GetValues(typeof(LoaiGhiLog))
               .Cast<LoaiGhiLog>()
               .Select(x => new
               {
                   Value = (int)x,
                   Text = enumHelper.GetEnumDescription(x)
               })
               .ToList();
            cboLoai.DataSource = list;
            cboLoai.DisplayMember = "Text";
            cboLoai.ValueMember = "Value";
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "NHATKYHETHONG";
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    picTimKiem_Click(null, null);
                    break;

                case Keys.C:
                    picHuyTimKiem_Click(null, null);
                    break;

                case Keys.B:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnBackup, context, maChucNang, "Them"))
                        btnBackup.PerformClick();
                    break;

                case Keys.R:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnRestore, context, maChucNang, "Sua"))
                        btnRestore.PerformClick();
                    break;

                case Keys.E:
                    btnInTXT.PerformClick();
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;
            }

            e.Handled = true;
        }

        private void frmNhatKyHeThong_Load(object sender, EventArgs e)
        {
            // Lấy loại ghi log vào combox
            LayLoaiVaoComboBox();

            // Tắt tự động sinh cột
            dgvHienThi.AutoGenerateColumns = false;

            List<DanhSachNhatKyHeThong> nk = new List<DanhSachNhatKyHeThong>();
            nk = context.NhatKyHeThong
                .Include(x => x.TaiKhoan).Select(x => new DanhSachNhatKyHeThong
                {
                    ID = x.ID,
                    TaiKhoanID = x.TaiKhoanID,
                    TenTaiKhoan = x.TaiKhoan.TenDangNhap,
                    HanhDong = x.HanhDong,
                    Loai = x.Loai,
                    LoaiText = enumHelper.GetEnumDescription(x.Loai),
                    ThoiGian = x.ThoiGian,
                    MoTa = x.MoTa,
                }).OrderByDescending(x => x.ThoiGian).ToList();

            dgvHienThi.DataSource = nk;

            // Phân quyền
            phanQuyenHelper.ApDungQuyen(this, context, "NHATKYHETHONG");

            errTenTaiKhoan.Clear();
            errHanhDong.Clear();
            errLoai.Clear();
            errThoiGian.Clear();
            errMoTa.Clear();

        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenTaiKhoan.Text) && string.IsNullOrWhiteSpace(txtHanhDong.Text) && string.IsNullOrWhiteSpace(txtMoTa.Text) && cboLoai.SelectedIndex == 0 && !dtThoiGian.Checked)
            {
                errTenTaiKhoan.SetError(txtTenTaiKhoan, "Bạn cần nhập tên tài khoản để tìm kiếm");
                errHanhDong.SetError(txtHanhDong, "Bạn cần nhập hành động để tìm kiếm");
                errLoai.SetError(cboLoai, "Bạn cần chọn loại để tìm kiếm");
                errThoiGian.SetError(dtThoiGian, "Bạn cần nhập thời gian để tìm kiếm");
                errMoTa.SetError(txtMoTa, "Bạn cần nhập mô tả để tìm kiếm");
                return;
            }
            var query = context.NhatKyHeThong.Include(x => x.TaiKhoan).AsQueryable();

            // Lọc theo tên tài khoản
            if (!string.IsNullOrWhiteSpace(txtTenTaiKhoan.Text))
            {
                query = query.Where(x => x.TaiKhoan.TenDangNhap.Contains(txtTenTaiKhoan.Text));
            }

            // Lọc theo hành động
            if (!string.IsNullOrWhiteSpace(txtHanhDong.Text))
            {
                query = query.Where(x => x.HanhDong.Contains(txtHanhDong.Text));
            }

            // Lọc theo loại
            if (cboLoai.SelectedValue != null)
            {
                int loai = Convert.ToInt32(cboLoai.SelectedValue);
                query = query.Where(x => x.Loai == (LoaiGhiLog)loai);
            }

            // Lọc theo thời gian
            if (dtThoiGian.Checked)
            {
                query = query.Where(x => x.ThoiGian.Date == dtThoiGian.Value.Date);
            }

            // Lọc theo mô tả
            if (!string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                query = query.Where(x => x.MoTa.Contains(txtMoTa.Text));
            }

            // Lấy dữ liệu và đưa vào DataGrid
            var nk = query.Select(x => new DanhSachNhatKyHeThong
            {
                ID = x.ID,
                TaiKhoanID = x.TaiKhoanID,
                TenTaiKhoan = x.TaiKhoan.TenDangNhap,
                HanhDong = x.HanhDong,
                Loai = x.Loai,
                LoaiText = enumHelper.GetEnumDescription(x.Loai),
                ThoiGian = x.ThoiGian,
                MoTa = x.MoTa,
            }).ToList();

            dgvHienThi.DataSource = nk;
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTenTaiKhoan.Clear();
            txtHanhDong.Clear();
            cboLoai.SelectedIndex = 0;
            dtThoiGian.Checked = false;
            txtMoTa.Clear();
            frmNhatKyHeThong_Load(sender, e);
        }

        private void dgvHienThi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvHienThi.Columns[e.ColumnIndex].Name == "LoaiText" && e.Value != null)
            {
                if (e.Value.ToString() == enumHelper.GetEnumDescription(LoaiGhiLog.CanhBao).ToString())
                {
                    dgvHienThi.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }
        private void picTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Bisque;
            picTimKiem.Cursor = Cursors.Hand;
        }

        private void picHuyTimKiem_MouseEnter(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = Color.Bisque;
            picHuyTimKiem.Cursor = Cursors.Hand;
        }

        private void picTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picTimKiem.BackColor = Color.Transparent;
        }

        private void picHuyTimKiem_MouseLeave(object sender, EventArgs e)
        {
            picHuyTimKiem.BackColor = Color.Transparent;
        }

        private void btnInTXT_Click(object sender, EventArgs e)
        {
            if (dgvHienThi.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text file (*.txt)|*.txt";
                sfd.FileName = $"NhatKyHeThong_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            // Ghi tiêu đề cột
                            var headers = dgvHienThi.Columns.Cast<DataGridViewColumn>()
                                .Where(c => c.Visible)
                                .Select(c => c.HeaderText);
                            sw.WriteLine(string.Join("\t", headers));

                            // Ghi dữ liệu từng dòng
                            foreach (DataGridViewRow row in dgvHienThi.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    var cells = row.Cells.Cast<DataGridViewCell>()
                                        .Where(c => c.Visible)
                                        .Select(c => c.Value?.ToString() ?? "");
                                    sw.WriteLine(string.Join("\t", cells));
                                }
                            }
                        }

                        MessageBox.Show("Xuất file TXT thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                if(MessageBox.Show("Bạn có chắn chắn muốn backup dữ liệu lại không?", "Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    frmXacNhanMatKhau f = new frmXacNhanMatKhau();
                    if(f.ShowDialog() == DialogResult.OK)
                    {
                        LogActionCanhBao("Backup hệ thống", "Thực hiện sao lưu dữ liệu");
                        localDbHelper.BackupDatabase();
                    }
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắn chắn muốn restore dữ liệu lại không?(Quá trình này có thể làm mất nhiều dữ liệu hiện tại của bạn và không thể khôi phục lại trạng hiện hiện tại)", "Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    frmXacNhanMatKhau f = new frmXacNhanMatKhau();
                    if (f.ShowDialog() == DialogResult.OK)
                    {

                        LogActionCanhBao("Restore hệ thống", "Thực hiện khôi phục dữ liệu");

                        localDbHelper.RestoreDatabase();

                        frmNhatKyHeThong_Load(sender, e);
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
