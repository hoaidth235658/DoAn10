using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Data
{
    public class QLNS_TLContext:DbContext
    {
        public DbSet<ChamCong> ChamCong { get; set; }
        public DbSet<ChucVu> ChucVu { get; set; }
        public DbSet<HopDong> HopDong { get; set; }
        public DbSet<BangLuong> BangLuong { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<NhomQuyen> NhomQuyen { get; set; }
        public DbSet<PhongBan> PhongBan { get; set; }
        public DbSet<QuanHeGiaDinh> QuanHeGiaDinh { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }   
        public DbSet<TrinhDoHocVan> TrinhDoHocVan { get; set; }
        public DbSet<ChucNang> ChucNang { get; set; }
        public DbSet<PhanQuyen> PhanQuyen { get; set; }
        public DbSet<NganHang> NganHang { get; set; }
        public DbSet<TruongHoc> TruongHoc { get; set; }
        public DbSet<ChuyenNganh> ChuyenNganh { get; set; }
        public DbSet<LoaiBangCap> LoaiBangCap { get; set; }
        public DbSet<ChungChi> ChungChi { get; set; }
        public DbSet<LoaiChungChi> LoaiChungChi { get; set; }
        public DbSet<PhuCapHopDong> PhuCapHopDong { get; set; }
        public DbSet<MatKhauHeThong> MatKhauHeThong { get; set; }
        public DbSet<ChiTietPhuCapHopDong> ChiTietPhuCapHopDong { get; set; }
        public DbSet<QuanHe> QuanHe { get; set; }
        public DbSet<BangCong> BangCong { get; set; }
        public DbSet<CaLam> CaLam { get; set; }
        public DbSet<BangLuongChiTiet> BangLuongChiTiet { get; set; }
        public DbSet<Thuong> Thuong { get; set; }
        public DbSet<KhauTru> KhauTru { get; set; }
        public DbSet<ThueTNCN> ThueTNCN { get; set; }
        public DbSet<ThongTinNghi> ThongTinNghi { get; set; }
        public DbSet<NhatKyHeThong> NhatKyHeThong { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            ////optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLNS_TLCOnnection"].ConnectionString);
            //if (!optionsBuilder.IsConfigured)
            //{
            //    //string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QLNS_TL.mdf");
            //    //string conn = $@"Data Source=(LocalDB)\MSSQLLocalDB;
            //    //                 AttachDbFilename={dbFile};
            //    //                 Integrated Security=True;
            //    //                 Connect Timeout=30";
            //    string appData = Path.Combine(
            //        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            //        "QLNS_TL"
            //    );
            //    Directory.CreateDirectory(appData);

            //    string dbPath = Path.Combine(appData, "QLNS_TL.mdf");
            //    string conn = $@"
            //        Data Source=(LocalDB)\MSSQLLocalDB;
            //        AttachDbFilename={dbPath};
            //        Integrated Security=True;
            //        ";

            //    Directory.CreateDirectory(appData);

            //    optionsBuilder.UseSqlServer(conn);
            //}
            if (!optionsBuilder.IsConfigured)
            {
                string appData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "QLNS_TL"
                );

                Directory.CreateDirectory(appData);

                string dbPath = Path.Combine(appData, "QLNS_TL.mdf");
                string logPath = Path.Combine(appData, "QLNS_TL_log.ldf");

                // 🔥 THÊM ĐOẠN NÀY (QUAN TRỌNG NHẤT)
                if (!File.Exists(dbPath))
                {
                    string sourceMdf = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "QLNS_TL.mdf");
                    string sourceLdf = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "QLNS_TL_log.ldf");

                    File.Copy(sourceMdf, dbPath);
                    File.Copy(sourceLdf, logPath);
                }

                string conn = $@"
            Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename={dbPath};
            Integrated Security=True;
        ";

                optionsBuilder.UseSqlServer(conn);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<HopDong>()
                .Property(h => h.LuongCoBan)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<HopDong>()
                .Property(l => l.LuongDongBaoHiem)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<ChiTietPhuCapHopDong>()
                .Property(l => l.SoTien)
                .HasColumnType("decimal(18, 2)");

            // ===== NguoiKy-BangHopDong =====
            modelBuilder.Entity<HopDong>()
                .HasOne(hd => hd.NhanVien)
                .WithMany(nv => nv.HopDong)
                .HasForeignKey(hd => hd.NhanVienID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HopDong>()
                .HasOne(hd => hd.NguoiKy)
                .WithMany()
                .HasForeignKey(hd => hd.NguoiKyID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== PhanQuyen =====
            modelBuilder.Entity<PhanQuyen>()
                .HasOne(p => p.NhomQuyen)
                .WithMany(c => c.PhanQuyen)
                .HasForeignKey(p => p.NhomQuyenID);

            modelBuilder.Entity<PhanQuyen>()
                .HasOne(p => p.ChucNang)
                .WithMany(c => c.PhanQuyen)
                .HasForeignKey(p => p.ChucNangID);

            modelBuilder.Entity<PhanQuyen>()
                .Property(p => p.Xem).HasDefaultValue(false);

            modelBuilder.Entity<PhanQuyen>()
                .Property(p => p.Them).HasDefaultValue(false);

            modelBuilder.Entity<PhanQuyen>()
                .Property(p => p.Sua).HasDefaultValue(false);

            modelBuilder.Entity<PhanQuyen>()
                .Property(p => p.Xoa).HasDefaultValue(false);

            modelBuilder.Entity<PhanQuyen>()
                .Property(p => p.Khac).HasDefaultValue(false);

            // ===== TaiKhoan =====
            modelBuilder.Entity<TaiKhoan>()
                .Property(t => t.TrangThaiTaiKhoan)
                .HasDefaultValue(true);

            modelBuilder.Entity<TaiKhoan>()
                .HasOne(t => t.NhomQuyen)
                .WithMany(n => n.TaiKhoan)
                .HasForeignKey(t => t.NhomQuyenID);

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(t => t.NhanVienID)
                .IsUnique();
        }
        public QLNS_TLContext(string connectionString) : base(new DbContextOptionsBuilder<QLNS_TLContext>().UseSqlServer(connectionString).Options)
        {

        }
        public QLNS_TLContext()
        {

        }
    }
}
