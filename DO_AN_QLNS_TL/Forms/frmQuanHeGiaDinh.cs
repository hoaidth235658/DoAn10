using ClosedXML.Excel;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmQuanHeGiaDinh : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool xuLyThem = false;
        int id;

        private bool dangDongBo = false;
        private string? temporaryUploadedUrl = null;

        BindingSource bindingSource = new BindingSource();
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "QUANHEGIADINH";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnThem, context, maChucNang, "Them"))
                        btnThem.PerformClick();
                    break;

                case Keys.E:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnSua, context, maChucNang, "Sua"))
                        btnSua.PerformClick();
                    break;

                case Keys.D:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnXoa, context, maChucNang, "Xoa"))
                        btnXoa.PerformClick();
                    break;

                case Keys.S:
                    if (canExecuteHelper.CanExecuteKhongQuyen(btnLuu))
                        btnLuu.PerformClick();
                    break;

                case Keys.Z:
                    btnHuyBo.PerformClick();
                    break;

                case Keys.Q:
                    btnThoat.PerformClick();
                    break;

                case Keys.I:
                    btnNhapExcel.PerformClick();
                    break;

                case Keys.X:
                    btnXuatExcel.PerformClick();
                    break;

                case Keys.T:
                    btnTaiTemplate.PerformClick();
                    break;

                case Keys.Enter:
                    picTimKiem_Click(null, null);
                    break;

                case Keys.R:
                    picHuyTimKiem_Click(null, null);
                    break;
            }

            e.Handled = true;
        }
        public frmQuanHeGiaDinh()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboMaNhanVien.Enabled = giaTri;
            cboHoVaTen.Enabled = giaTri;
            cboQuanHe.Enabled = giaTri;
            dtNgaySinh.Enabled = giaTri;
            txtSoDienThoai.Enabled = giaTri;
            txtHoTenNguoiThan.Enabled = giaTri;
            chkLaNguoiPhuThuoc.Enabled = giaTri;
            btnUploadQuyetDinh.Enabled = giaTri;

            grpTimKiem.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void LayNhanVienVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Max nhân viên và Họ và tên
            var nhanVien = ApplyScopeNhanVien(context.NhanVien)
            .Select(n => new
            {
                ID = n.ID,
                MaNhanVien = n.MaNhanVien,
                HoVaTen = n.HoVaTen
            }).ToList();

            cboMaNhanVien.DataSource = nhanVien;
            cboMaNhanVien.DisplayMember = "MaNhanVien";
            cboMaNhanVien.ValueMember = "ID";
            cboMaNhanVien.SelectedIndex = -1;

            cboHoVaTen.DataSource = nhanVien;
            cboHoVaTen.DisplayMember = "HoVaTen";
            cboHoVaTen.ValueMember = "ID";
            cboHoVaTen.SelectedIndex = -1;
        }
        private void LayQuanHeVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Loại bằng cấp

            cboQuanHe.DataSource = context.QuanHe.ToList();
            cboQuanHe.DisplayMember = "TenQuanhe";
            cboQuanHe.ValueMember = "ID";
            cboQuanHe.SelectedIndex = -1;

            cboLocQuanHe.DataSource = context.QuanHe.ToList();
            cboLocQuanHe.DisplayMember = "TenQuanhe";
            cboLocQuanHe.ValueMember = "ID";
            cboLocQuanHe.SelectedIndex = -1;
        }
        private void frmQuanHeGiaDinh_Load(object sender, EventArgs e)
        {
            // Tắt tự động tạo cột cho DataGridView
            dgvHienThi.AutoGenerateColumns = false;

            // Load dữ liệu cho ComboBox
            LayNhanVienVaoComboBox();
            LayQuanHeVaoComboBox();

            // Load dữ liệu cho DataGridView
            BatTatChucNang(false);

            var query = ApplyScopeQHGD(
                context.QuanHeGiaDinh
                    .Include(t => t.NhanVien)
                    .Include(t => t.QuanHe)
                    .AsNoTracking()
            );

            var qhgd = query.Select(t => new DanhSachQuanHeGiaDinh
            {
                ID = t.ID,
                HoTenNguoiThan = t.HoTenNguoiThan,
                NgaySinh = t.NgaySinh,
                SoDienThoai = t.SoDienThoai,
                LaNguoiPhuThuoc = t.LaNguoiPhuThuoc,
                NhanVienID = t.NhanVienID,
                HoTenNhanVien = t.NhanVien.HoVaTen,
                MaNhanVien = t.NhanVien.MaNhanVien,
                UrlQuyetDinh = t.UrlQuyetDinh,
                QuanHeID = t.QuanHeID,
                TenQuanHe = t.QuanHe.TenQuanHe
            }).ToList();

            bindingSource.DataSource = qhgd;

            cboMaNhanVien.DataBindings.Clear();
            cboMaNhanVien.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboHoVaTen.DataBindings.Clear();
            cboHoVaTen.DataBindings.Add("SelectedValue", bindingSource, "NhanVienID", false, DataSourceUpdateMode.Never);

            cboQuanHe.DataBindings.Clear();
            cboQuanHe.DataBindings.Add("SelectedValue", bindingSource, "QuanHeID", false, DataSourceUpdateMode.Never);

            txtSoDienThoai.DataBindings.Clear();
            txtSoDienThoai.DataBindings.Add("Text", bindingSource, "SoDienThoai", false, DataSourceUpdateMode.Never);

            txtHoTenNguoiThan.DataBindings.Clear();
            txtHoTenNguoiThan.DataBindings.Add("Text", bindingSource, "HoTenNguoiThan", false, DataSourceUpdateMode.Never);

            txtQuyetDinhUrl.DataBindings.Clear();
            txtQuyetDinhUrl.DataBindings.Add("Text", bindingSource, "UrlQuyetDinh", false, DataSourceUpdateMode.Never);

            chkLaNguoiPhuThuoc.DataBindings.Clear();
            chkLaNguoiPhuThuoc.DataBindings.Add("Checked", bindingSource, "LaNguoiPhuThuoc", true, DataSourceUpdateMode.Never);

            dgvHienThi.DataSource = bindingSource;

            // Đặt mặc định chọn tìm kiếm theo Mã nhân viên
            radNguoiThanID.Checked = true;

            cboLocQuanHe.Text = "";
            cboHoVaTen.Text = "";
            cboMaNhanVien.Text = "";

            // Xóa các lỗi
            errMaNhanVien.Clear();
            errHoVaTen.Clear();
            errSoDienThoai.Clear();
            errHoTenNguoiThan.Clear();
            errQuanHe.Clear();
            errLocQuanHe.Clear();
            errLocTenNguoiThan.Clear();
            errCoLaNguoiPhuThuoc.Clear();
            errKhongLaNguoiPhuThuoc.Clear();
            errLocNgaySinh.Clear();
            errTimKiem.Clear();

            // Load TreeView
            LoadTreeQuanHeGiaDinh();


            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "QUANHEGIADINH");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboMaNhanVien.SelectedIndex = -1;
            cboHoVaTen.SelectedIndex = -1;
            cboQuanHe.SelectedIndex = -1;
            dtNgaySinh.Value = DateTime.Now;
            txtSoDienThoai.Text = "";
            txtHoTenNguoiThan.Text = "";
            txtQuyetDinhUrl.Text = "";
            chkLaNguoiPhuThuoc.Checked = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["QuanHeGiaDinhID"].Value.ToString());
        }
        private bool kiemTraTrungSoDienThoai(string soDienThoai)
        {
            if (!xuLyThem)
            {
                int idHienTai = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["QuanHeGiaDinhID"].Value.ToString());
                var thanNhanHienTai = context.QuanHeGiaDinh.Find(idHienTai);
                if (thanNhanHienTai != null && thanNhanHienTai.SoDienThoai == soDienThoai)
                {
                    return false;
                }
            }
            int count = context.QuanHeGiaDinh.Count(nv => nv.SoDienThoai == soDienThoai);
            return count > 0;
        }
        private bool KiemTraSoDienThoaiHopLe(string soDienThoai)
        {
            return Regex.IsMatch(soDienThoai, @"^\d{10}$");
        }
        private async void btnLuu_Click(object sender, EventArgs e)
        {
            bool kiemTra = true;
            if (string.IsNullOrWhiteSpace(cboMaNhanVien.Text))
            {
                errMaNhanVien.SetError(cboMaNhanVien, "Mã nhân viên không được để trống!");
                kiemTra = false;
            }
            else
            {
                errMaNhanVien.Clear();
            }

            if (string.IsNullOrWhiteSpace(cboHoVaTen.Text))
            {
                errHoVaTen.SetError(cboHoVaTen, "Họ và tên không được để trống!");
                kiemTra = false;
            }
            else
            {
                errHoVaTen.Clear();
            }
            if (string.IsNullOrWhiteSpace(cboQuanHe.Text))
            {
                errQuanHe.SetError(cboQuanHe, "Quan hệ không được để trống");
                kiemTra = false;
            }
            else
            {
                errQuanHe.Clear();
            }
            if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                if (!KiemTraSoDienThoaiHopLe(txtSoDienThoai.Text))
                {
                    errSoDienThoai.SetError(txtSoDienThoai, "Số điện thoại phải đủ 10 số và không chứa chữ cái hoặc ký tự đặc biệt");
                    kiemTra = false;
                }
                else
                {
                    errSoDienThoai.Clear();
                }

                if (kiemTraTrungSoDienThoai(txtSoDienThoai.Text))
                {
                    errSoDienThoai.SetError(txtSoDienThoai, "Số điện thoại đã tồn tại");
                    kiemTra = false;
                }
                else
                {
                    errSoDienThoai.Clear();
                }

            }
            if (chkCoLaNguoiPhuThuoc.Checked)
            {
                if(string.IsNullOrWhiteSpace(txtQuyetDinhUrl.Text))
                {
                    errQuyetDinh.SetError(txtQuyetDinhUrl, "Nếu là người phụ thuộc phải có nghị quyết");
                    kiemTra = false;
                }
                else
                {
                    errQuyetDinh.Clear();
                }
            }
            if (kiemTra)
            {
                if (xuLyThem)
                {
                    QuanHeGiaDinh qhgd = new QuanHeGiaDinh();
                    qhgd.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                    qhgd.QuanHeID = Convert.ToInt32(cboQuanHe.SelectedValue);
                    qhgd.SoDienThoai = txtSoDienThoai.Text;
                    qhgd.HoTenNguoiThan = txtHoTenNguoiThan.Text;
                    qhgd.NgaySinh = dtNgaySinh.Checked ? dtNgaySinh.Value : (DateTime?)null;
                    qhgd.LaNguoiPhuThuoc = chkLaNguoiPhuThuoc.Checked ? true : false;
                    qhgd.UrlQuyetDinh = txtQuyetDinhUrl.Text;
                    context.QuanHeGiaDinh.Add(qhgd);

                    context.SaveChanges();

                    if (!string.IsNullOrEmpty(temporaryUploadedUrl))
                    {
                        temporaryUploadedUrl = null;
                    }

                    LogActionThongTin("Thêm", $"Thêm thân nhân {qhgd.HoTenNguoiThan} cho NV {cboMaNhanVien.Text} - {cboHoVaTen.Text}");
                }
                else
                {
                    QuanHeGiaDinh qhgd = context.QuanHeGiaDinh.Find(id);
                    if (qhgd != null)
                    {
                        string oldUrl = qhgd.UrlQuyetDinh; // lưu URL cũ
                        string newUrl = txtQuyetDinhUrl.Text;

                        // Nếu URL thay đổi và URL cũ không rỗng thì xóa file cũ trên cloud
                        if (oldUrl != newUrl && !string.IsNullOrEmpty(oldUrl))
                        {
                            await DeleteFileFromCloudinary(oldUrl);
                        }

                        // Cập nhật các trường khác...
                        qhgd.UrlQuyetDinh = newUrl;
                        string oldInfo = $"NV: {cboMaNhanVien.Text}-{cboHoVaTen.Text}, Thân nhân: {qhgd.HoTenNguoiThan}, Ngày sinh: {qhgd.NgaySinh?.ToString("dd/MM/yyyy")}, SDT: {qhgd.SoDienThoai}, Quan hệ: {cboQuanHe.Text}, Là phụ thuộc: {qhgd.LaNguoiPhuThuoc}";

                        qhgd.NhanVienID = Convert.ToInt32(cboMaNhanVien.SelectedValue);
                        qhgd.QuanHeID = Convert.ToInt32(cboQuanHe.SelectedValue);
                        qhgd.SoDienThoai = txtSoDienThoai.Text;
                        qhgd.HoTenNguoiThan = txtHoTenNguoiThan.Text;
                        qhgd.NgaySinh = dtNgaySinh.Checked ? dtNgaySinh.Value : (DateTime?)null;
                        qhgd.LaNguoiPhuThuoc = chkLaNguoiPhuThuoc.Checked ? true : false;
                        qhgd.UrlQuyetDinh = newUrl;
                        context.QuanHeGiaDinh.Update(qhgd);

                        context.SaveChanges();

                        if (!string.IsNullOrEmpty(temporaryUploadedUrl))
                        {
                            temporaryUploadedUrl = null;
                        }

                        string newInfo = $"NV: {cboMaNhanVien.Text}-{cboHoVaTen.Text}, Thân nhân: {qhgd.HoTenNguoiThan}, Ngày sinh: {qhgd.NgaySinh?.ToString("dd/MM/yyyy")}, SDT: {qhgd.SoDienThoai}, Quan hệ: {cboQuanHe.Text}, Là phụ thuộc: {qhgd.LaNguoiPhuThuoc}";
                        LogActionThongTin("Sửa quan hệ gia đình", $"{oldInfo} thành {newInfo}");
                    }

                }
                frmQuanHeGiaDinh_Load(sender, e);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa thân nhân " + txtHoTenNguoiThan.Text + " của nhân viên " + cboMaNhanVien.Text + " - " + cboHoVaTen.Text + " không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["QuanHeGiaDinhID"].Value.ToString());
                    QuanHeGiaDinh qhgd = context.QuanHeGiaDinh.Find(id);
                    if (qhgd != null)
                    {
                        // Xóa file trên Cloud nếu có
                        if (!string.IsNullOrEmpty(qhgd.UrlQuyetDinh))
                        {
                            await DeleteFileFromCloudinary(qhgd.UrlQuyetDinh);
                        }
                        context.QuanHeGiaDinh.Remove(qhgd);
                        context.SaveChanges();
                        LogActionThongTin("Xóa", $"Xóa thân nhân {qhgd.HoTenNguoiThan} của NV {cboMaNhanVien.Text} - {cboHoVaTen.Text}");
                    }
                    frmQuanHeGiaDinh_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Nếu đang trong trạng thái thêm/sửa và có URL tạm chưa lưu thì xóa trên cloud
            if ((xuLyThem || !xuLyThem) && !string.IsNullOrEmpty(temporaryUploadedUrl))
            {
                await DeleteFileFromCloudinary(temporaryUploadedUrl);
                temporaryUploadedUrl = null;
            }

            frmQuanHeGiaDinh_Load(sender, e);
        }

        private async void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private async Task<string?> UploadFileToCloudinary(string filePath)
        {
            try
            {
                // Lấy thông tin từ App.config 
                string cloudName = ConfigurationManager.AppSettings["CLOUDINARY_CLOUD_NAME"];
                string apiKey = ConfigurationManager.AppSettings["CLOUDINARY_API_KEY"];
                string apiSecret = ConfigurationManager.AppSettings["CLOUDINARY_API_SECRET"];

                Account account = new Account(cloudName, apiKey, apiSecret);
                Cloudinary cloudinary = new Cloudinary(account);
                cloudinary.Api.Secure = true;

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(filePath),
                    Folder = "quyet_dinh_phu_thuoc"
                };

                var uploadResult = await cloudinary.UploadAsync(uploadParams);
                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return uploadResult.SecureUrl.ToString();
                }
                else
                {
                    MessageBox.Show("Upload thất bại: " + uploadResult.Error.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Cloudinary: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        private async Task<bool> DeleteFileFromCloudinary(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return false;
            try
            {
                // Lấy thông tin từ config
                string cloudName = ConfigurationManager.AppSettings["CLOUDINARY_CLOUD_NAME"];
                string apiKey = ConfigurationManager.AppSettings["CLOUDINARY_API_KEY"];
                string apiSecret = ConfigurationManager.AppSettings["CLOUDINARY_API_SECRET"];
                Account account = new Account(cloudName, apiKey, apiSecret);
                Cloudinary cloudinary = new Cloudinary(account);
                cloudinary.Api.Secure = true;

                // Trích xuất public_id từ URL
                Uri uri = new Uri(fileUrl);
                string path = uri.AbsolutePath;

                string uploadMarker = "/upload/";
                int idx = path.IndexOf(uploadMarker);
                if (idx >= 0)
                {
                    string afterUpload = path.Substring(idx + uploadMarker.Length);
                    // Bỏ version: có dạng v{number}/, ta tìm '/' đầu tiên
                    int versionSlash = afterUpload.IndexOf('/');
                    if (versionSlash >= 0)
                    {
                        string publicIdWithExt = afterUpload.Substring(versionSlash + 1);
                        // Bỏ extension (lấy đến dấu chấm cuối)
                        int lastDot = publicIdWithExt.LastIndexOf('.');
                        string publicId = lastDot > 0 ? publicIdWithExt.Substring(0, lastDot) : publicIdWithExt;
                        var deletionParams = new DeletionParams(publicId);
                        var result = await cloudinary.DestroyAsync(deletionParams);
                        return result.Result == "ok";
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        private async void btnUploadQuyetDinh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png|PDF Files|*.pdf|All files|*.*";
                openFileDialog.Title = "Chọn file quyết định người phụ thuộc";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    btnUploadQuyetDinh.Enabled = false;
                    btnUploadQuyetDinh.Text = "Đang upload...";
                    string? url = await UploadFileToCloudinary(filePath);
                    btnUploadQuyetDinh.Enabled = true;
                    btnUploadQuyetDinh.Text = "Tải lên quyết định";

                    if (!string.IsNullOrEmpty(url))
                    {
                        // Nếu trước đó có file tạm (do upload lần trước chưa lưu), xóa nó đi
                        if (!string.IsNullOrEmpty(temporaryUploadedUrl))
                        {
                            await DeleteFileFromCloudinary(temporaryUploadedUrl);
                        }
                        temporaryUploadedUrl = url;
                        txtQuyetDinhUrl.Text = url;
                        MessageBox.Show("Upload thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        private void cboMaNhanVien_SelectedValueChanged(object sender, EventArgs e)
        {
            if (dangDongBo) return;

            if (cboMaNhanVien.SelectedValue != null)
            {
                dangDongBo = true;
                cboHoVaTen.SelectedValue = cboMaNhanVien.SelectedValue;
                dangDongBo = false;
            }
        }

        private void cboHoVaTen_SelectedValueChanged(object sender, EventArgs e)
        {
            if (dangDongBo) return;

            if (cboHoVaTen.SelectedValue != null)
            {
                dangDongBo = true;
                cboMaNhanVien.SelectedValue = cboHoVaTen.SelectedValue;
                dangDongBo = false;
            }
        }
        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocTenNguoiThan.Text) && !dtLocNgaySinh.Checked && !chkCoLaNguoiPhuThuoc.Checked && !chkKhongLaNguoiPhuThuoc.Checked && string.IsNullOrWhiteSpace(cboLocQuanHe.Text) && string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                errLocTenNguoiThan.SetError(txtLocTenNguoiThan, "Vui lòng nhập tên người thân để tìm kiếm!");
                errLocQuanHe.SetError(cboLocQuanHe, "Vui lòng chọn quan hệ để tìm kiếm!");
                errCoLaNguoiPhuThuoc.SetError(chkCoLaNguoiPhuThuoc, "Vui chọn để tìm kiếm!");
                errKhongLaNguoiPhuThuoc.SetError(chkKhongLaNguoiPhuThuoc, "Vui chọn để tìm kiếm!");
                errLocNgaySinh.SetError(chkKhongLaNguoiPhuThuoc, "Vui chọn để tìm kiếm!");

                if (radNguoiThanID.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập ID người thân để tìm kiếm!");
                else if (radMaNhanVien.Checked)
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập mã nhân viên để tìm kiếm!");
                else
                    errTimKiem.SetError(txtTimKiem, "Vui lòng nhập tên nhân viên để tìm kiếm!");
            }
            else
            {
                int? quanHe = string.IsNullOrWhiteSpace(cboLocQuanHe.Text) ? (int?)null : Convert.ToInt32(cboLocQuanHe.SelectedValue);
                DateTime? ngaySinh = dtLocNgaySinh.Checked ? dtLocNgaySinh.Value : (DateTime?)null;

                var query = ApplyScopeQHGD(
                context.QuanHeGiaDinh
                    .Include(c => c.NhanVien)
                    .Include(c => c.QuanHe)
                    .AsNoTracking()
                );

                if (!string.IsNullOrEmpty(txtLocTenNguoiThan.Text))
                {
                    query = query.Where(t => t.HoTenNguoiThan.Contains(txtLocTenNguoiThan.Text));
                }
                if (quanHe.HasValue)
                {
                    query = query.Where(cc => cc.QuanHeID == quanHe.Value);
                }
                if (ngaySinh.HasValue)
                {
                    query = query.Where(cc => cc.NgaySinh.HasValue && cc.NgaySinh.Value.Date == ngaySinh.Value.Date);
                }
                if (chkCoLaNguoiPhuThuoc.Checked && !chkKhongLaNguoiPhuThuoc.Checked)
                {
                    query = query.Where(cc => cc.LaNguoiPhuThuoc == true);
                }
                else if (!chkCoLaNguoiPhuThuoc.Checked && chkKhongLaNguoiPhuThuoc.Checked)
                {
                    query = query.Where(cc => cc.LaNguoiPhuThuoc == false);
                }
                // nếu check cả 2 hoặc không check thì không lọc
                if (radNguoiThanID.Checked)
                {
                    int id;
                    if (int.TryParse(txtTimKiem.Text, out id))
                    {
                        query = query.Where(t => t.ID == id);
                    }
                }
                else if (radMaNhanVien.Checked)
                {
                    query = query.Where(t => t.NhanVien.MaNhanVien.Contains(txtTimKiem.Text));
                }
                else
                {
                    query = query.Where(t => t.NhanVien.HoVaTen.Contains(txtTimKiem.Text));
                }

                var list = query.Select(c => new DanhSachQuanHeGiaDinh
                {
                    ID = c.ID,
                    NhanVienID = c.NhanVienID,
                    HoTenNhanVien = c.NhanVien.HoVaTen,
                    MaNhanVien = c.NhanVien.MaNhanVien,
                    HoTenNguoiThan = c.HoTenNguoiThan,
                    QuanHeID = c.QuanHeID,
                    TenQuanHe = c.QuanHe.TenQuanHe,
                    SoDienThoai = c.SoDienThoai,
                    NgaySinh = c.NgaySinh,
                    LaNguoiPhuThuoc = c.LaNguoiPhuThuoc,
                    UrlQuyetDinh = c.UrlQuyetDinh
                }).ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thân nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bindingSource.DataSource = list;
                }
            }
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            txtLocTenNguoiThan.Text = "";
            cboLocQuanHe.Text = "";
            dtLocNgaySinh.Checked = false;
            chkCoLaNguoiPhuThuoc.Checked = false;
            chkKhongLaNguoiPhuThuoc.Checked = false;
            radNguoiThanID.Checked = false;
            frmQuanHeGiaDinh_Load(sender, e);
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
        private void LoadTreeQuanHeGiaDinh()
        {
            tvQuanHeGiaDinh.Nodes.Clear();

            TreeNode root = new TreeNode("QUAN HỆ GIA ĐÌNH NHÂN VIÊN");
            root.ImageIndex = 0;
            root.SelectedImageIndex = 0;

            var list = ApplyScopeQHGD(
                    context.QuanHeGiaDinh
                        .Include(q => q.NhanVien)
                        .Include(q => q.QuanHe)
                        .AsNoTracking()
               ).ToList();

            var nhanViens = list
                .GroupBy(q => q.NhanVien)
                .Select(g => new
                {
                    NhanVien = g.Key,
                    QuanHeGiaDinh = g.ToList()
                }).ToList();

            foreach (var nv in nhanViens)
            {
                TreeNode nodeNV = new TreeNode($"{nv.NhanVien.MaNhanVien} - {nv.NhanVien.HoVaTen}");
                nodeNV.Tag = nv.NhanVien.ID;
                nodeNV.ImageIndex = 1;
                nodeNV.SelectedImageIndex = 1;

                foreach (var qh in nv.QuanHeGiaDinh)
                {
                    TreeNode nodeCC = new TreeNode($"{qh.QuanHe.TenQuanHe}");

                    nodeCC.Tag = qh.ID;
                    nodeCC.ImageIndex = 2;
                    nodeCC.SelectedImageIndex = 2;

                    nodeNV.Nodes.Add(nodeCC);
                }

                root.Nodes.Add(nodeNV);
            }

            tvQuanHeGiaDinh.Nodes.Add(root);
            root.Expand();
        }

        private void tvQuanHeGiaDinh_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Level == 2)
            {
                int thanhNhanID = (int)e.Node.Tag;

                var qhgd = context.QuanHeGiaDinh
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == thanhNhanID);

                if (qhgd == null) return;

                cboQuanHe.SelectedValue = qhgd.QuanHeID;
                if (qhgd.NgaySinh.HasValue)
                {
                    dtNgaySinh.Checked = true;
                    dtNgaySinh.Value = qhgd.NgaySinh.Value;
                }
                else
                {
                    dtNgaySinh.Checked = false;
                }
                cboMaNhanVien.SelectedValue = qhgd.NhanVienID;
                cboHoVaTen.SelectedValue = qhgd.NhanVienID;
                txtHoTenNguoiThan.Text = qhgd.HoTenNguoiThan;
                txtSoDienThoai.Text = qhgd.SoDienThoai;
                txtQuyetDinhUrl.Text = qhgd.UrlQuyetDinh;
                chkLaNguoiPhuThuoc.Checked = qhgd.LaNguoiPhuThuoc;
            }
        }

        private void dgvHienThi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null)
                return;

            var value = dgvHienThi.CurrentRow.Cells["NgaySinh"].Value;

            if (value == DBNull.Value || value == null)
            {
                dtNgaySinh.Checked = false;
            }
            else
            {
                dtNgaySinh.Checked = true;
                dtNgaySinh.Value = Convert.ToDateTime(value);
            }
        }

        private void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Excel Files|*.xlsx;*.xls";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                DataTable table = excelHelper.ReadExcel(dlg.FileName);

                if (table == null)
                {
                    return;
                }

                var dsNhanVien = context.NhanVien.Select(x => x.ID).ToHashSet();
                var dsQuanHe = context.QuanHe.Select(x => x.ID).ToHashSet();

                table = importValidator.ValidateQuanHeGiaDinh(table, dsNhanVien, dsQuanHe);
                if (table == null)
                    return;

                frmPreviewImport f = new frmPreviewImport(table);
                f.SaveFunction = importService.SaveQuanHeGiaDinh;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    LogActionThongTin("Nhập Excel", $"Nhập dữ liệu quan hệ gia đình từ file {dlg.FileName}");
                    frmQuanHeGiaDinh_Load(sender, e);

                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu tệp ra tệp tin Excel";
            saveFileDialog.Filter = "Tệp tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "QuanHeGiaDinh" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[8]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("MaNhanVien", typeof(string)),
                        new DataColumn("HoTenNhanVien", typeof(string)),
                        new DataColumn("HoTenNguoiThan", typeof(string)),
                        new DataColumn("NgaySinh", typeof(DateTime)),
                        new DataColumn("SoDienThoai", typeof(string)),
                        new DataColumn("QuanHe", typeof(string)),
                        new DataColumn("LaNguoiPhuThuoc", typeof(bool)),
                    });

                    var quanHeGiaDinh = ApplyScopeQHGD(
                        context.QuanHeGiaDinh
                            .Include(p => p.NhanVien)
                            .Include(p => p.QuanHe)
                    ).ToList();

                    if (quanHeGiaDinh != null)
                    {
                        foreach (var p in quanHeGiaDinh)
                            table.Rows.Add(p.ID, p.NhanVien.MaNhanVien, p.NhanVien.HoVaTen, p.HoTenNguoiThan, p.NgaySinh, p.SoDienThoai, p.QuanHe.TenQuanHe, p.LaNguoiPhuThuoc);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "QuanHeGiaDinh");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tệp tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogActionThongTin("Xuất Excel", $"Xuất dữ liệu quan hệ gia đình ra file {saveFileDialog.FileName}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Tải template import quan hệ gia đình";
            saveFileDialog.Filter = "Excel File|*.xlsx";
            saveFileDialog.FileName = "Template_Import_QuanHeGiaDinh.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add("QuanHeGiaDinhTemplate");

                        // Header
                        sheet.Cell(1, 1).Value = "HoTenNguoiThan";
                        sheet.Cell(1, 2).Value = "NgaySinh";
                        sheet.Cell(1, 3).Value = "SoDienThoai";
                        sheet.Cell(1, 4).Value = "QuanHeID";
                        sheet.Cell(1, 5).Value = "NhanVienID";

                        // Dữ liệu mẫu
                        sheet.Cell(2, 1).Value = "Phan Thanh Hoài";
                        sheet.Cell(2, 2).Value = "08/12/2005";
                        sheet.Cell(2, 3).Value = "0356639827";
                        sheet.Cell(2, 4).Value = "1";
                        sheet.Cell(2, 5).Value = "1";

                        sheet.Cell(3, 1).Value = "Trần Văn A";
                        sheet.Cell(3, 2).Value = "05/12/2005";
                        sheet.Cell(3, 3).Value = "0356639828";
                        sheet.Cell(3, 4).Value = "1";
                        sheet.Cell(3, 5).Value = "2";

                        sheet.Columns().AdjustToContents();

                        // Style header
                        sheet.Range(1, 1, 1, 6).Style.Font.Bold = true;
                        sheet.Range(1, 1, 1, 6).Style.Fill.BackgroundColor = XLColor.LightGray;

                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã tải template thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // Áp dụng scope
        private IQueryable<QuanHeGiaDinh> ApplyScopeQHGD(IQueryable<QuanHeGiaDinh> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "QUANHEGIADINH");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

            switch (scope)
            {
                case Scope.TATCA:
                    return query;

                case Scope.PHONGBAN:
                    if (nvHienTai?.PhongBanID != null)
                        return query.Where(x => x.NhanVien.PhongBanID == nvHienTai.PhongBanID);

                    return query.Where(x => x.ID == -1); // thay vì false

                case Scope.CANHAN:
                    if (NguoiDungHienTai.NhanVienID != null)
                        return query.Where(x => x.NhanVienID == NguoiDungHienTai.NhanVienID);

                    return query.Where(x => x.ID == -1);

                default:
                    return query.Where(x => x.ID == -1);
            }
        }
        private IQueryable<NhanVien> ApplyScopeNhanVien(IQueryable<NhanVien> query)
        {
            Scope scope = phanQuyenHelper.GetScope(context, "NHANVIEN");

            NhanVien nvHienTai = null;
            if (NguoiDungHienTai.NhanVienID != null)
            {
                nvHienTai = context.NhanVien
                    .AsNoTracking()
                    .FirstOrDefault(x => x.ID == NguoiDungHienTai.NhanVienID);
            }

            switch (scope)
            {
                case Scope.TATCA:
                    return query;

                case Scope.PHONGBAN:
                    if (nvHienTai?.PhongBanID != null)
                        return query.Where(x => x.PhongBanID == nvHienTai.PhongBanID);

                    return query.Where(x => false);

                case Scope.CANHAN:
                    if (NguoiDungHienTai.NhanVienID != null)
                        return query.Where(x => x.ID == NguoiDungHienTai.NhanVienID);

                    return query.Where(x => false);

                default:
                    return query.Where(x => false);
            }
        }

        private void dgvHienThi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Chỉ xử lý cột link
            if (dgvHienThi.Columns[e.ColumnIndex].Name == "XemQuyetDinh")
            {
                // Lấy dòng hiện tại
                var row = dgvHienThi.Rows[e.RowIndex];
                if (row.DataBoundItem is DanhSachQuanHeGiaDinh item)
                {
                    if (!string.IsNullOrEmpty(item.UrlQuyetDinh))
                    {
                        // Có URL: hiển thị text link
                        e.Value = "Xem chi tiết";
                        e.FormattingApplied = true;
                    }
                    else
                    {
                        // Không có URL: để trống, không hiển thị link
                        e.Value = "";
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void dgvHienThi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ xử lý khi click vào cột link
            if (e.RowIndex >= 0 && dgvHienThi.Columns[e.ColumnIndex].Name == "XemQuyetDinh")
            {
                var row = dgvHienThi.Rows[e.RowIndex];
                if (row.DataBoundItem is DanhSachQuanHeGiaDinh item)
                {
                    if (!string.IsNullOrEmpty(item.UrlQuyetDinh))
                    {
                        // Mở URL trong trình duyệt mặc định
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = item.UrlQuyetDinh,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

    }
}
