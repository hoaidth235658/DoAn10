using DO_AN_QLNS_TL.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public class importService
    {
        public static int SaveChuyenNganh(DataTable table)
        {
            int soDong = 0;

            //  vì khai báo static nên không dùng biến đối tượng được
            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        ChuyenNganh cn = new ChuyenNganh();
                        cn.TenChuyenNganh = r["TenChuyenNganh"].ToString();

                        context.ChuyenNganh.Add(cn);
                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveChucVu(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        ChucVu cv = new ChucVu();

                        cv.MaChucVu = r["MaChucVu"].ToString();
                        cv.TenChucVu = r["TenChucVu"].ToString();

                        context.ChucVu.Add(cv);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SavePhongBan(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        PhongBan pb = new PhongBan();

                        pb.TenPhongBan = r["TenPhongBan"].ToString();
                        pb.DiaChi = r["TenPhongBan"].ToString();

                        context.PhongBan.Add(pb);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveNganHang(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        NganHang nh = new NganHang();

                        nh.TenNganHang = r["TenNganHang"].ToString();
                        nh.TenVietTat = r["TenVietTat"].ToString();

                        context.NganHang.Add(nh);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveTruongHoc(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        TruongHoc th = new TruongHoc();

                        th.TenTruong = r["TenTruong"].ToString();
                        th.DiaChi = r["DiaChi"].ToString();

                        context.TruongHoc.Add(th);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveLoaiBangCap(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        LoaiBangCap lbc = new LoaiBangCap();

                        lbc.TenLoaiBangCap = r["TenLoaiBangCap"].ToString();

                        context.LoaiBangCap.Add(lbc);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveLoaiChungChi(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        LoaiChungChi lcc = new LoaiChungChi();

                        lcc.TenLoaiChungChi = r["TenLoaiChungChi"].ToString();
                        lcc.MoTa = r["MoTa"].ToString();

                        context.LoaiChungChi.Add(lcc);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveQuanHe(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        QuanHe qh = new QuanHe();

                        qh.TenQuanHe = r["TenQuanHe"].ToString();

                        context.QuanHe.Add(qh);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SavePhuCapHopDong(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        PhuCapHopDong pc = new PhuCapHopDong();

                        pc.TenPhuCap = r["TenPhuCap"].ToString();
                        pc.MoTa = r["MoTa"].ToString();

                        context.PhuCapHopDong.Add(pc);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveNhanVien(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        NhanVien nv = new NhanVien();

                        nv.MaNhanVien = r["MaNhanVien"].ToString();
                        nv.HoVaTen = r["HoVaTen"].ToString();
                        nv.NgaySinh = Convert.ToDateTime(r["NgaySinh"]);
                        nv.GioiTinh = (GioiTinh)Convert.ToInt32(r["GioiTinh"]);
                        nv.CCCD = r["CCCD"].ToString();
                        nv.Email = r["Email"].ToString();
                        nv.SoDienThoai = r["SoDienThoai"].ToString();
                        nv.SoTaiKhoan = r["SoTaiKhoan"].ToString();
                        nv.DiaChi = r["DiaChi"].ToString();
                        nv.NgayVaoLam = Convert.ToDateTime(r["NgayVaoLam"]);

                        nv.PhongBanID = Convert.ToInt32(r["PhongBanID"]);
                        nv.ChucVuID = Convert.ToInt32(r["ChucVuID"]);
                        nv.NganHangID = Convert.ToInt32(r["NganHangID"]);
                        nv.TrangThai = (TrangThaiNhanVien)1;
                        context.NhanVien.Add(nv);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveHopDong(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        HopDong hd = new HopDong();

                        hd.MaHopDong = r["MaHopDong"].ToString();
                        hd.NhanVienID = Convert.ToInt32(r["NhanVienID"]);

                        hd.NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]);
                        hd.NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]);

                        hd.GioCongChuanNgay = Convert.ToInt32(r["GioCongChuanNgay"]);
                        hd.GioCongChuanThang = Convert.ToInt32(r["GioCongChuanThang"]);

                        hd.LuongCoBan = Convert.ToDecimal(r["LuongCoBan"]);
                        hd.LuongDongBaoHiem = Convert.ToDecimal(r["LuongDongBaoHiem"]);

                        hd.ThamGiaBHXH = Convert.ToBoolean(r["ThamGiaBHXH"]);
                        hd.TrangThai = (TrangThaiHopDong)1;

                        context.HopDong.Add(hd);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveQuanHeGiaDinh(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        QuanHeGiaDinh qh = new QuanHeGiaDinh();

                        qh.HoTenNguoiThan = r["HoTenNguoiThan"].ToString();
                        qh.NgaySinh = Convert.ToDateTime(r["NgaySinh"]);
                        qh.SoDienThoai = r["SoDienThoai"].ToString();
                        qh.LaNguoiPhuThuoc = Convert.ToBoolean(r["LaNguoiPhuThuoc"]);

                        qh.QuanHeID = Convert.ToInt32(r["QuanHeID"]);
                        qh.NhanVienID = Convert.ToInt32(r["NhanVienID"]);

                        context.QuanHeGiaDinh.Add(qh);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveTrinhDoHocVan(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        TrinhDoHocVan td = new TrinhDoHocVan();

                        td.NamTotNghiep = Convert.ToInt32(r["NamTotNghiep"]);
                        td.TruongHocID = Convert.ToInt32(r["TruongHocID"]);
                        td.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        td.LoaiBangCapID = Convert.ToInt32(r["LoaiBangCapID"]);
                        td.ChuyenNganhID = Convert.ToInt32(r["ChuyenNganhID"]);

                        context.TrinhDoHocVan.Add(td);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveChungChi(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        ChungChi cc = new ChungChi();

                        cc.NgayCap = Convert.ToDateTime(r["NgayCap"]);
                        cc.NgayHetHan = Convert.ToDateTime(r["NgayHetHan"]);

                        cc.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        cc.LoaiChungChiID = Convert.ToInt32(r["LoaiChungChiID"]);

                        context.ChungChi.Add(cc);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveNhomQuyen(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        NhomQuyen nq = new NhomQuyen();

                        nq.TenNhomQuyen = r["TenNhomQuyen"].ToString();
                        nq.MoTa = r["MoTa"].ToString();

                        context.NhomQuyen.Add(nq);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveTaiKhoan(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        TaiKhoan tk = new TaiKhoan();

                        tk.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        tk.NhomQuyenID = Convert.ToInt32(r["NhomQuyenID"]);
                        tk.TenDangNhap = r["TenDangNhap"].ToString();
                        tk.MatKhau = passwordHelper.HashPassword(r["MatKhau"].ToString());
                        tk.TrangThaiTaiKhoan = Convert.ToBoolean(r["TrangThaiTaiKhoan"].ToString());

                        context.TaiKhoan.Add(tk);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveThueTNCN(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        ThueTNCN ttncn = new ThueTNCN();

                        ttncn.ThuNhapTu = Convert.ToInt32(r["ThuNhapTu"]);
                        ttncn.ThuNhapDen = Convert.ToInt32(r["ThuNhapDen"]);
                        ttncn.ThueSuat = Convert.ToInt32(r["ThueSuat"]);

                        context.ThueTNCN.Add(ttncn);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveKhauTru(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        KhauTru kt = new KhauTru();

                        kt.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        kt.Nam = Convert.ToInt32(r["Nam"]);
                        kt.Thang = Convert.ToInt32(r["Thang"]);
                        kt.SoTien = Convert.ToInt32(r["SoTien"]);
                        kt.NgayTao = DateTime.Now;
                        kt.LyDo = (r["LyDo"]).ToString();

                        context.KhauTru.Add(kt);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveThuong(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        Thuong t = new Thuong();
                        
                        t.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        t.Nam = Convert.ToInt32(r["Nam"]);
                        t.Thang = Convert.ToInt32(r["Thang"]);
                        t.SoTien = Convert.ToInt32(r["SoTien"]);
                        t.NgayTao = DateTime.Now;
                        t.LyDo = (r["LyDo"]).ToString();

                        context.Thuong.Add(t);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
        public static int SaveThongTinNghi(DataTable table)
        {
            int soDong = 0;

            using (QLNS_TLContext context = new QLNS_TLContext())
            {
                foreach (DataRow r in table.Rows)
                {
                    if (r["TrangThai"].ToString() == "Hợp lệ")
                    {
                        ThongTinNghi t = new ThongTinNghi();

                        t.NhanVienID = Convert.ToInt32(r["NhanVienID"]);
                        t.LoaiNghi = (LoaiNghi)Convert.ToInt32(r["LoaiNghi"]);
                        t.NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]);
                        t.NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]);
                        t.LyDo = r["LyDo"].ToString();
                        t.NgayCapNhat = DateTime.Now;
                        t.TrangThai = TrangThaiDuyetNghi.ChoDuyet;

                        context.ThongTinNghi.Add(t);

                        soDong++;
                    }
                }

                context.SaveChanges();
            }

            return soDong;
        }
    }
}
