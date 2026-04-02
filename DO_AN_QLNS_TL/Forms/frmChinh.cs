using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Forms.Tab;
using DO_AN_QLNS_TL.Forms.Tabs;
using DO_AN_QLNS_TL.Helpers;
using DO_AN_QLNS_TL.Reports;
using DocumentFormat.OpenXml.InkML;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using ThemeType = DO_AN_QLNS_TL.Helpers.ThemeType;

namespace DO_AN_QLNS_TL.Forms
{
    public partial class frmChinh : baseForm
    {
        QLNS_TLContext context = new QLNS_TLContext();
        private Form currentFormChild;
        private Form currentTabChild;

        bool isMenuExpand = false;
        public frmChinh()
        {
            InitializeComponent();
        }

        private void tmMenu_Tick(object sender, EventArgs e)
        {
            if (!isMenuExpand)
            {
                pnlMenu.Width -= 20;
                if (pnlMenu.Width <= 0)
                {
                    tmMenu.Stop();
                    isMenuExpand = true;
                }
            }
            else
            {
                pnlMenu.Width += 20;
                if (pnlMenu.Width >= 272)
                {
                    tmMenu.Stop();
                    isMenuExpand = false;
                }
            }
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            tmMenu.Start();
        }

        public void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        public void OpenChildTab(Form childTab)
        {
            if (currentTabChild != null)
            {
                currentTabChild.Close();
            }
            currentTabChild = childTab;
            childTab.TopLevel = false;
            childTab.FormBorderStyle = FormBorderStyle.None;
            childTab.Dock = DockStyle.Fill;
            pnlTop.Controls.Add(childTab);
            pnlTop.Tag = childTab;
            childTab.BringToFront();
            childTab.Show();
        }

        private void frmChinh_Load(object sender, EventArgs e)
        {
            // Cập nhật trạng thái nhân viên theo đơn xin nghỉ và theo hợp đồng khi mở chương trình
            CapNhatTrangThaiNhanVien();
            CapNhatTrangThaiHopDong();

            this.KeyPreview = true; // Form nhận phím trước khi control
            this.KeyDown += frmChinh_KeyDown;

            if (NguoiDungHienTai.TenDangNhap == null)
            {
                btnDangXuat.Text = "Đăng Nhập       ";
                return;
            }
            // Truyền tên nhân viên vào xin chào
            if (NguoiDungHienTai.HoTenNhanVien == null)
            {
                lblXinChao.Text = NguoiDungHienTai.TenDangNhap.ToUpper();
                lblTrangThaiDangNhap.Text = "Đã đăng nhập với tài khoản: " + NguoiDungHienTai.TenDangNhap;
            }
            else
            {
                lblXinChao.Text = NguoiDungHienTai.HoTenNhanVien.ToUpper();
                lblTrangThaiDangNhap.Text = "Đã đăng nhập với tài khoản: " + NguoiDungHienTai.TenDangNhap;
            }
            // Neo các nhãn
            lblXinChao.Left = (pnXinChao.Width - lblXinChao.Width) / 2;

            // lấy nhân viên
            var nhanVien = context.NhanVien
                .FirstOrDefault(nv => nv.ID == NguoiDungHienTai.NhanVienID);

            if (nhanVien != null && !string.IsNullOrEmpty(nhanVien.HinhAnh))
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", nhanVien.HinhAnh);

                if (File.Exists(path))
                {
                    // tạo avatar tròn
                    picAvatar.Size = new Size(95, 95);
                    GraphicsPath gp = new GraphicsPath();
                    gp.AddEllipse(0, 0, picAvatar.Width, picAvatar.Height);
                    picAvatar.Region = new Region(gp);
                    picAvatar.SizeMode = PictureBoxSizeMode.StretchImage;
                    picAvatar.Left = (pnXinChao.Width - picAvatar.Width) / 2;

                    picAvatar.Image = Image.FromFile(path);
                }
                else
                {
                    picAvatar.Image = Properties.Resources.Quản_lý_nhân_sự;
                }
            }
            else
            {
                picAvatar.Image = Properties.Resources.Quản_lý_nhân_sự;
            }
            // Phân quyền dashboard
            int kiemTraMoForm = 1;
            if (!phanQuyenHelper.CoQuyen(context, "DASHBOARD", "Xem"))
            {
                btnDashboard.Enabled = false;
            }
            else
            {
                btnDashboard_Click(sender, e);
                kiemTraMoForm = 0;
            }

            // Phân quyền danh mục tổ chức
            if (!phanQuyenHelper.CoQuyen(context, "CHUCVU", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "PHONGBAN", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "NGANHANG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "TRUONGHOC", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "CHUYENNGANH", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "LOAIBANGCAP", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "LOAICHUNGCHI", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "QUANHE", "Xem"))
            {
                btnDanhMucToChuc.Enabled = false;
            }

            // Phân quyền hồ sơ nhân sự
            if (!phanQuyenHelper.CoQuyen(context, "NHANVIEN", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "HOPDONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "QUANHEGIADINH", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "TRINHDOHOCVAN", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "CHUNGCHI", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THONGTINNGHI", "Xem"))
            {
                btnHoSoNhanSu.Enabled = false;
            }
            else
            {
                if (kiemTraMoForm == 1)
                {
                    btnHoSoNhanSu_Click(sender, e);
                }
            }


            // Phân quyền chấm công
            if (!phanQuyenHelper.CoQuyen(context, "BANGCONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "CHAMCONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "CALAM", "Xem"))
            {
                btnChamCong.Enabled = false;
            }

            // Phân quyền bảng tiền lương và thuế
            if (!phanQuyenHelper.CoQuyen(context, "BANGLUONG", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "BANGLUONGCHITIET", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "PHUCAPHOPDONG", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "KHAUTRU", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THUONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THUETNCN", "Xem"))
            {
                btnTienLuongThue.Enabled = false;
            }

            // Phân quyền bảng tiền lương và thuế
            if (!phanQuyenHelper.CoQuyen(context, "BAOCAONHANSU", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "BAOCAOCHAMCONG", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "BAOCAOBANGLUONG", "Xem") &&
                !phanQuyenHelper.CoQuyen(context, "PHIEULUONGCANHAN", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THONGKENHANSU", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THONGKELUONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "THONGKEHOPDONG", "Xem"))
            {
                btnThongKeBaoCao.Enabled = false;
            }

            // Phân quyền hệ thống
            if (!phanQuyenHelper.CoQuyen(context, "MATKHAUHETHONG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "CHUCNANG", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "PHANQUYEN", "Xem"))
            {
                btnHeThong.Enabled = false;
            }

            // Phân quyền tài khoản
            if (!phanQuyenHelper.CoQuyen(context, "TAIKHOAN", "Xem") &&
               !phanQuyenHelper.CoQuyen(context, "NHOMQUYEN", "Xem"))
            {
                btnTaiKhoan.Enabled = false;
            }
            // Phân quyền cài đặt
            if (!phanQuyenHelper.CoQuyen(context, "CAIDAT", "Xem"))
            {
                btnCaiDat.Enabled = false;
            }


            // Load font và theme
            LoadFontVaTheme(NguoiDungHienTai.TaiKhoanID);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.FromArgb(239, 107, 72);

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabDashBoard(this));
            if (phanQuyenHelper.CoQuyen(context, "DASHBOARD", "Xem"))
            {
                OpenChildForm(new frmDashboard());
            }
        }
        private void btnHoSoNhanSu_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabHoSoNhanSu(this));
            if (phanQuyenHelper.CoQuyen(context, "NHANVIEN", "Xem"))
            {
                OpenChildForm(new frmNhanVien());
            }
            else if (phanQuyenHelper.CoQuyen(context, "HOPDONG", "Xem"))
            {
                OpenChildForm(new frmHopDong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "QUANHEGIADINH", "Xem"))
            {
                OpenChildForm(new frmQuanHeGiaDinh());
            }
            else if (phanQuyenHelper.CoQuyen(context, "TRINHDOHOCVAN", "Xem"))
            {
                OpenChildForm(new frmTrinhDoHocVan());
            }
            else if (phanQuyenHelper.CoQuyen(context, "CHUNGCHI", "Xem"))
            {
                OpenChildForm(new frmChungChi());
            }

        }

        private void btnDanhMucToChuc_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnDanhMucToChuc.BackColor = Color.FromArgb(239, 107, 72);

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabDanhMucToChuc(this));

            if (phanQuyenHelper.CoQuyen(context, "CHUCVU", "Xem"))
            {
                OpenChildForm(new frmChucVu());
            }
            else if (phanQuyenHelper.CoQuyen(context, "PHONGBAN", "Xem"))
            {
                OpenChildForm(new frmPhongBan());
            }
            else if (phanQuyenHelper.CoQuyen(context, "NGANHANG", "Xem"))
            {
                OpenChildForm(new frmNganHang());
            }
            else if (phanQuyenHelper.CoQuyen(context, "TRUONGHOC", "Xem"))
            {
                OpenChildForm(new frmTruongHoc());
            }
            else if (phanQuyenHelper.CoQuyen(context, "CHUYENNGANH", "Xem"))
            {
                OpenChildForm(new frmChuyenNganh());
            }
            else if (phanQuyenHelper.CoQuyen(context, "LOAIBANGCAP", "Xem"))
            {
                OpenChildForm(new frmLoaiBangCap());
            }
            else if (phanQuyenHelper.CoQuyen(context, "LOAICHUNGCHI", "Xem"))
            {
                OpenChildForm(new frmLoaiChungChi());
            }
            else if (phanQuyenHelper.CoQuyen(context, "QUANHE", "Xem"))
            {
                OpenChildForm(new frmQuanHe());
            }
        }

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabChamCong(this));
            if (phanQuyenHelper.CoQuyen(context, "BANGCONG", "Xem"))
            {
                OpenChildForm(new frmBangCong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "CHAMCONG", "Xem"))
            {
                int? nhanVienID = NguoiDungHienTai.NhanVienID;
                OpenChildForm(new frmChamCong(nhanVienID, DateTime.Now.Month, DateTime.Now.Year));
            }
            else if (phanQuyenHelper.CoQuyen(context, "CALAM", "Xem"))
            {
                OpenChildForm(new frmCaLam());
            }
        }

        private void btnTienLuongThue_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabTienLuongThue(this));
            if (phanQuyenHelper.CoQuyen(context, "BANGLUONG", "Xem"))
            {
                OpenChildForm(new frmBangLuong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "BANGLUONGCHI", "Xem"))
            {
                OpenChildForm(new frmBangLuongChiTiet());
            }
            else if (phanQuyenHelper.CoQuyen(context, "PHUCAPHOPDONG", "Xem"))
            {
                OpenChildForm(new frmPhuCapHopDong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "KHAUTRU", "Xem"))
            {
                OpenChildForm(new frmKhauTru());
            }
            else if (phanQuyenHelper.CoQuyen(context, "THUONG", "Xem"))
            {
                OpenChildForm(new frmThuong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "THUETNCN", "Xem"))
            {
                OpenChildForm(new frmThueTNCN());
            }
        }

        private void bntThongKeBaoCao_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabBaoCaoThongKe(this));
            if (phanQuyenHelper.CoQuyen(context, "BAOCAONHANSU", "Xem"))
            {
                OpenChildForm(new frmBaoCaoNhanSu());
            }
            else if (phanQuyenHelper.CoQuyen(context, "BAOCAOCHAMCONG", "Xem"))
            {
                OpenChildForm(new frmBaoCaoChamCong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "BAOCAOBANGLUONG", "Xem"))
            {
                OpenChildForm(new frmBaoCaoBangLuong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "PHIEULUONGCANHAN", "Xem"))
            {
                OpenChildForm(new frmPhieuLuongCaNhan());
            }
            else if (phanQuyenHelper.CoQuyen(context, "THONGKENHANSU", "Xem"))
            {
                OpenChildForm(new frmThongKeNhanSu());
            }
            else if (phanQuyenHelper.CoQuyen(context, "THONGKELUONG", "Xem"))
            {
                OpenChildForm(new frmThongKeLuong());
            }
            else if (phanQuyenHelper.CoQuyen(context, "THONGKEHOPDONG", "Xem"))
            {
                OpenChildForm(new frmThongKeHopDong());
            }
        }

        private void btnHeThong_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabHeThong(this));
            if (phanQuyenHelper.CoQuyen(context, "MATKHAUHETHONG", "Xem"))
            {
                OpenChildForm(new frmMatKhauHeThong());

            }
            else if (phanQuyenHelper.CoQuyen(context, "CHUCNANG", "Xem"))
            {
                OpenChildForm(new frmChucNang());

            }
            else if (phanQuyenHelper.CoQuyen(context, "PHANQUYEN", "Xem"))
            {
                OpenChildForm(new frmPhanQuyen());
            }
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;

            OpenChildTab(new frmTabTaiKhoan(this));
            if (phanQuyenHelper.CoQuyen(context, "TAIKHOAN", "Xem"))
            {
                OpenChildForm(new frmTaiKhoan());
            }
            else if (phanQuyenHelper.CoQuyen(context, "NHOMQUYEN", "Xem"))
            {
                OpenChildForm(new frmNhomQuyen());
            }
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmCaiDat());
            OpenChildTab(new frmTabCaiDat(this));

            btnDashboard.BackColor = Color.Transparent;

            btnCaiDat.BackColor = Color.FromArgb(239, 107, 72);

            btnDanhMucToChuc.BackColor = Color.Transparent;

            btnChamCong.BackColor = Color.Transparent;

            btnHoSoNhanSu.BackColor = Color.Transparent;

            btnTienLuongThue.BackColor = Color.Transparent;

            btnThongKeBaoCao.BackColor = Color.Transparent;

            btnHeThong.BackColor = Color.Transparent;

            btnTaiKhoan.BackColor = Color.Transparent;

            btnHuongDanSuDung.BackColor = Color.Transparent;
        }

        private void btnHuongDanSuDung_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider.HelpNamespace, HelpNavigator.Topic, "huongdan.html");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (lblTrangThaiDangNhap.Text == "Chưa đăng nhập")
            {
                this.Hide();
                NguoiDungHienTai.Reset();
                frmDangNhap dangNhap = new frmDangNhap();
                dangNhap.ShowDialog();
                this.Close();
                return;
            }
            if (MessageBox.Show("Bạn có chắn chắn muốn đăng xuất khỏi ứng dụng không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                NguoiDungHienTai.Reset();
                frmDangNhap dangNhap = new frmDangNhap();
                dangNhap.ShowDialog();

                LogActionThongTin("Đăng xuất", "Đăng xuất khỏi hệ thống");
                this.Close();
            }
        }
        private void picAvatar_Click(object sender, EventArgs e)
        {
            frmDangNhap _frmDangNhap = new frmDangNhap();
            
            frmChinh_Load(sender, e);
        }
        private void CapNhatTrangThaiNhanVien()
        {
            var today = DateTime.Today;

            var dsNhanVien = context.NhanVien.ToList();

            foreach (var nv in dsNhanVien)
            {
                // Nhân viên đã từng có hợp đồng chưa
                bool daTungCoHopDong = context.HopDong.Any(h =>
                    h.NhanVienID == nv.ID
                );

                //  Có hợp đồng còn hiệu lực không
                bool conHopDong = context.HopDong.Any(h =>
                    h.NhanVienID == nv.ID &&
                    h.TrangThai == TrangThaiHopDong.DaKy &&
                    (h.NgayKetThuc == null || h.NgayKetThuc > today)
                );

                //  chưa từng có hợp đồng thành CHỜ KÝ
                if (!daTungCoHopDong)
                {
                    nv.TrangThai = TrangThaiNhanVien.ChoKyHopDong;
                    continue;
                }

                //  có nhưng hết hạn thành NGHỈ VIỆC
                if (!conHopDong)
                {
                    nv.TrangThai = TrangThaiNhanVien.NghiViec;
                    continue;
                }

                // Kiểm tra đang nghỉ phép không
                bool dangNghi = context.ThongTinNghi.Any(x =>
                    x.NhanVienID == nv.ID &&
                    x.TrangThai == TrangThaiDuyetNghi.DaDuyet &&
                    x.NgayBatDau <= today &&
                    x.NgayKetThuc >= today
                );

                //  đang nghỉ thành TẠM NGHỈ
                if (dangNghi)
                {
                    nv.TrangThai = TrangThaiNhanVien.TamNghi;
                }
                else
                {
                    // bình thường thành ĐANG LÀM
                    nv.TrangThai = TrangThaiNhanVien.DangLam;
                }
            }

            context.SaveChanges();
        }
        private void CapNhatTrangThaiHopDong()
        {
            var today = DateTime.Today;

            var dsHopDong = context.HopDong.ToList();

            foreach (var hd in dsHopDong)
            {
                if (hd.TrangThai == TrangThaiHopDong.DaKy &&
                    hd.NgayKetThuc != null &&
                    hd.NgayKetThuc <= today)
                {
                    hd.TrangThai = TrangThaiHopDong.HetHan;
                }
            }

            context.SaveChanges();
        }
        // Load font + theme từ DB
        public static void LoadFontVaTheme(int taiKhoanID)
        {
            using (var context = new QLNS_TLContext())
            {
                var tk = context.TaiKhoan.Find(taiKhoanID);
                if (tk == null) return;

                // Font
                switch (tk.FontType)
                {
                    case FontType.Arial:
                        fontManagerHelper.CurrentFont = new Font("Arial", 10);
                        break;
                    case FontType.Tahoma:
                        fontManagerHelper.CurrentFont = new Font("Tahoma", 10);
                        break;
                    default:
                        fontManagerHelper.CurrentFont = new Font("Segoe UI", 10);
                        break;
                }

                // Theme
                switch (tk.ThemeType)
                {
                    case ThemeType.Sang:
                        themeManagerHelper.BackColor = Color.White;
                        themeManagerHelper.ForeColor = Color.Black;
                        break;
                    case ThemeType.Toi:
                        themeManagerHelper.BackColor = Color.FromArgb(45, 45, 48);
                        themeManagerHelper.ForeColor = Color.White;
                        break;
                    default:
                        themeManagerHelper.BackColor = themeManagerHelper.DefaultBackColor;
                        themeManagerHelper.ForeColor = themeManagerHelper.DefaultForeColor;
                        break;
                }
            }
        }

        private void frmChinh_KeyDown(object sender, KeyEventArgs e)
        {
            Control focusedCtrl = FindFocusedControl(this);
            // Nếu control đang focus là ô nhập liệu, bỏ qua phím tắt
            if (IsInputControl(focusedCtrl)) return;
            if (currentTabChild is IHandleShortcut f1)
            {
                f1.HandleKeyDown(e);
            }

            if (currentFormChild is IHandleShortcut f2)
            {
                f2.HandleKeyDown(e);
            }
        }
        private bool IsInputControl(Control ctrl)
        {
            if (ctrl == null) return false;

            // Kiểm tra tất cả control nhập liệu cần bỏ qua phím tắt
            if (ctrl is TextBoxBase
                || ctrl is ComboBox
                || ctrl is MaskedTextBox
                || ctrl is Krypton.Toolkit.KryptonTextBox
                || ctrl is Krypton.Toolkit.KryptonNumericUpDown
                || ctrl is Krypton.Toolkit.KryptonDateTimePicker
                || ctrl is Krypton.Toolkit.KryptonComboBox
                || ctrl is Krypton.Toolkit.KryptonMaskedTextBox)
            {
                return true;
            }

            // Nếu control có parent, đệ quy kiểm tra
            return ctrl.Parent != null && IsInputControl(ctrl.Parent);
        }

        private Control FindFocusedControl(Control parent)
        {
            if (parent == null) return null;

            var container = parent as ContainerControl ?? parent;
            Control focused = null;

            foreach (Control ctrl in container.Controls)
            {
                if (ctrl.Focused)
                    return ctrl;
                else if (ctrl.HasChildren)
                {
                    focused = FindFocusedControl(ctrl);
                    if (focused != null)
                        return focused;
                }
            }
            return null;
        }


        private void frmChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogActionThongTin("Thoát hệ thống", "Thoát hệ thống");
        }
    }
}
