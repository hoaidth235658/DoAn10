using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public class importValidator
    {
        // Kiểm tra thông tin import vào bảng Chuyên Ngành
        public static DataTable ValidateChuyenNganh(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenChuyenNganh"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenChuyenNganh"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên chuyên ngành; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }

        // Kiểm tra thông tin import vào bảng Chức Vụ
        public static DataTable ValidateChucVu(DataTable table, HashSet<string> dsMaDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "MaChucVu",
                "TenChucVu"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái nếu chưa có
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> maTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string maChucVu = r["MaChucVu"]?.ToString().Trim();
                string tenChucVu = r["TenChucVu"]?.ToString().Trim();

                // kiểm tra mã
                if (string.IsNullOrWhiteSpace(maChucVu))
                {
                    hopLe = false;
                    thongBao += "Thiếu mã chức vụ; ";
                }
                else
                {
                    // trùng trong file
                    if (maTrongFile.Contains(maChucVu))
                    {
                        hopLe = false;
                        thongBao += "Trùng mã chức vụ trong file; ";
                    }
                    else
                    {
                        maTrongFile.Add(maChucVu);
                    }

                    // trùng database
                    if (dsMaDB.Contains(maChucVu))
                    {
                        hopLe = false;
                        thongBao += "Mã chức vụ đã tồn tại trong hệ thống; ";
                    }
                }

                // kiểm tra tên
                if (string.IsNullOrWhiteSpace(tenChucVu))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên chức vụ; ";
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Phòng Ban
        public static DataTable ValidatePhongBan(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenPhongBan",
                "DiaChi"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenPhongBan"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên chuyên ngành; ";
                }

                if (string.IsNullOrWhiteSpace(r["DiaChi"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên chuyên ngành; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Ngân Hàng
        public static DataTable ValidateNganHang(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenNganHang",
                "TenVietTat"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenNganHang"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên ngân hàng; ";
                }

                if (string.IsNullOrWhiteSpace(r["TenVietTat"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên viết tắt; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Trường Học
        public static DataTable ValidateTruongHoc(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenTruong",
                "DiaChi"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenTruong"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên trường học; ";
                }

                if (string.IsNullOrWhiteSpace(r["DiaChi"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu địa chỉ; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Loại Bằng Cấp
        public static DataTable ValidateLoaiBangCap(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenLoaiBangCap"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenLoaiBangCap"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên loại bằng cấp; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Loại Chứng Chỉ
        public static DataTable ValidateLoaiChungChi(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenLoaiChungChi",
                "MoTa"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenLoaiChungChi"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên loại chứng chỉ; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Quan Hệ
        public static DataTable ValidateQuanHe(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenQuanHe"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenQuanHe"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên quan hệ; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Phụ Cấp Hợp Đồng
        public static DataTable ValidatePhuCapHopDong(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenPhuCap"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenPhuCap"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên phụ cấp; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateChungChi(DataTable table, HashSet<int> dsNhanVienDB,  HashSet<int> dsLoaiChungChiDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "LoaiChungChiID",
                "NgayCap",
                "NgayHetHan"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string nhanVienStr = r["NhanVienID"]?.ToString().Trim();
                string loaiCCStr = r["LoaiChungChiID"]?.ToString().Trim();
                string ngayCapStr = r["NgayCap"]?.ToString().Trim();
                string ngayHetHanStr = r["NgayHetHan"]?.ToString().Trim();

                int nhanVienID;
                int loaiChungChiID;
                DateTime ngayCap;
                DateTime ngayHetHan;

                // kiểm tra nhân viên
                if (!int.TryParse(nhanVienStr, out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // kiểm tra loại chứng chỉ
                if (!int.TryParse(loaiCCStr, out loaiChungChiID))
                {
                    hopLe = false;
                    thongBao += "Loại chứng chỉ không hợp lệ; ";
                }
                else if (!dsLoaiChungChiDB.Contains(loaiChungChiID))
                {
                    hopLe = false;
                    thongBao += "Loại chứng chỉ chưa tồn tại trong hệ thống; ";
                }

                // kiểm tra ngày cấp
                if (!DateTime.TryParse(ngayCapStr, out ngayCap))
                {
                    hopLe = false;
                    thongBao += "Ngày cấp không hợp lệ; ";
                }

                // kiểm tra ngày hết hạn
                if (!string.IsNullOrWhiteSpace(ngayHetHanStr))
                {
                    if (!DateTime.TryParse(ngayHetHanStr, out ngayHetHan))
                    {
                        hopLe = false;
                        thongBao += "Ngày hết hạn không hợp lệ; ";
                    }
                    else if (DateTime.TryParse(ngayCapStr, out ngayCap) && ngayHetHan < ngayCap)
                    {
                        hopLe = false;
                        thongBao += "Ngày hết hạn phải sau ngày cấp; ";
                    }
                }

                // kiểm tra trùng trong file
                if (hopLe)
                {
                    string key = nhanVienID + "_" + loaiChungChiID + "_" + ngayCap.ToString("yyyyMMdd");

                    if (trungTrongFile.Contains(key))
                    {
                        hopLe = false;
                        thongBao += "Chứng chỉ bị trùng trong file; ";
                    }
                    else
                    {
                        trungTrongFile.Add(key);
                    }
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateTrinhDoHocVan(DataTable table, HashSet<int> dsNhanVienDB, HashSet<int> dsTruongHocDB, HashSet<int> dsLoaiBangCapDB, HashSet<int> dsChuyenNganhDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "TruongHocID",
                "LoaiBangCapID",
                "ChuyenNganhID",
                "NamTotNghiep"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                int nhanVienID;
                int truongHocID;
                int loaiBangCapID;
                int chuyenNganhID;
                int namTotNghiep;

                // NhanVien
                if (!int.TryParse(r["NhanVienID"]?.ToString(), out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // TruongHoc
                if (!int.TryParse(r["TruongHocID"]?.ToString(), out truongHocID))
                {
                    hopLe = false;
                    thongBao += "Trường học không hợp lệ; ";
                }
                else if (!dsTruongHocDB.Contains(truongHocID))
                {
                    hopLe = false;
                    thongBao += "Trường học chưa tồn tại; ";
                }

                // LoaiBangCap
                if (!int.TryParse(r["LoaiBangCapID"]?.ToString(), out loaiBangCapID))
                {
                    hopLe = false;
                    thongBao += "Loại bằng cấp không hợp lệ; ";
                }
                else if (!dsLoaiBangCapDB.Contains(loaiBangCapID))
                {
                    hopLe = false;
                    thongBao += "Loại bằng cấp chưa tồn tại; ";
                }

                // ChuyenNganh
                if (!int.TryParse(r["ChuyenNganhID"]?.ToString(), out chuyenNganhID))
                {
                    hopLe = false;
                    thongBao += "Chuyên ngành không hợp lệ; ";
                }
                else if (!dsChuyenNganhDB.Contains(chuyenNganhID))
                {
                    hopLe = false;
                    thongBao += "Chuyên ngành chưa tồn tại; ";
                }

                // NamTotNghiep
                if (!int.TryParse(r["NamTotNghiep"]?.ToString(), out namTotNghiep))
                {
                    hopLe = false;
                    thongBao += "Năm tốt nghiệp không hợp lệ; ";
                }
                else if (namTotNghiep < 1950 || namTotNghiep > DateTime.Now.Year)
                {
                    hopLe = false;
                    thongBao += "Năm tốt nghiệp không hợp lệ; ";
                }

                // check trùng trong file
                if (hopLe)
                {
                    string key = nhanVienID + "_" + loaiBangCapID + "_" + chuyenNganhID;

                    if (trungTrongFile.Contains(key))
                    {
                        hopLe = false;
                        thongBao += "Trình độ học vấn bị trùng trong file; ";
                    }
                    else
                    {
                        trungTrongFile.Add(key);
                    }
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateQuanHeGiaDinh(DataTable table, HashSet<int> dsNhanVienDB, HashSet<int> dsQuanHeDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "QuanHeID",
                "HoTenNguoiThan"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                int nhanVienID;
                int quanHeID;
                DateTime ngaySinh;

                string hoTen = r["HoTenNguoiThan"]?.ToString().Trim();
                string sdt = r["SoDienThoai"]?.ToString().Trim();
                string ngaySinhStr = r["NgaySinh"]?.ToString().Trim();

                // NhanVien
                if (!int.TryParse(r["NhanVienID"]?.ToString(), out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // QuanHe
                if (!int.TryParse(r["QuanHeID"]?.ToString(), out quanHeID))
                {
                    hopLe = false;
                    thongBao += "Quan hệ không hợp lệ; ";
                }
                else if (!dsQuanHeDB.Contains(quanHeID))
                {
                    hopLe = false;
                    thongBao += "Quan hệ chưa tồn tại; ";
                }

                // HoTen
                if (string.IsNullOrWhiteSpace(hoTen))
                {
                    hopLe = false;
                    thongBao += "Thiếu họ tên người thân; ";
                }

                // NgaySinh
                if (!string.IsNullOrWhiteSpace(ngaySinhStr))
                {
                    if (!DateTime.TryParse(ngaySinhStr, out ngaySinh))
                    {
                        hopLe = false;
                        thongBao += "Ngày sinh không hợp lệ; ";
                    }
                    else if (ngaySinh > DateTime.Now)
                    {
                        hopLe = false;
                        thongBao += "Ngày sinh không hợp lệ; ";
                    }
                }

                // SoDienThoai
                if (!string.IsNullOrWhiteSpace(sdt))
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^\d{10}$"))
                    {
                        hopLe = false;
                        thongBao += "Số điện thoại không hợp lệ; ";
                    }
                }

                // check trùng trong file
                if (hopLe)
                {
                    string key = nhanVienID + "_" + hoTen + "_" + quanHeID;

                    if (trungTrongFile.Contains(key))
                    {
                        hopLe = false;
                        thongBao += "Quan hệ gia đình bị trùng trong file; ";
                    }
                    else
                    {
                        trungTrongFile.Add(key);
                    }
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateNhanVien( DataTable table, HashSet<string> dsMaNVDB, HashSet<string> dsCCCDDB, HashSet<string> dsEmailDB, HashSet<int> dsPhongBanDB, HashSet<int> dsChucVuDB, HashSet<int> dsNganHangDB)
        {
            string[] cotBatBuoc =
            {
                "MaNhanVien",
                "HoVaTen",
                "NgaySinh",
                "GioiTinh",
                "CCCD",
                "Email",
                "DiaChi",
                "SoTaiKhoan",
                "SoDienThoai",
                "NgayVaoLam",
                "PhongBanID",
                "ChucVuID",
                "NganHangID"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            HashSet<string> maNVTrongFile = new();
            HashSet<string> cccdTrongFile = new();
            HashSet<string> emailTrongFile = new();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string maNV = r["MaNhanVien"]?.ToString().Trim();
                string hoTen = r["HoVaTen"]?.ToString().Trim();
                string gioiTinhStr = r["GioiTinh"]?.ToString().Trim();
                string cccd = r["CCCD"]?.ToString().Trim();
                string email = r["Email"]?.ToString().Trim();
                string sdt = r["SoDienThoai"]?.ToString().Trim();

                DateTime ngaySinh;
                DateTime ngayVaoLam;

                int phongBanID;
                int chucVuID;
                int nganHangID;
                int gioiTinh;

                // MaNhanVien
                if (string.IsNullOrWhiteSpace(maNV))
                {
                    hopLe = false;
                    thongBao += "Thiếu mã nhân viên; ";
                }
                else
                {
                    if (maNVTrongFile.Contains(maNV))
                    {
                        hopLe = false;
                        thongBao += "Trùng mã nhân viên trong file; ";
                    }
                    else
                        maNVTrongFile.Add(maNV);

                    if (dsMaNVDB.Contains(maNV))
                    {
                        hopLe = false;
                        thongBao += "Mã nhân viên đã tồn tại; ";
                    }
                }

                // Họ tên
                if (string.IsNullOrWhiteSpace(hoTen))
                {
                    hopLe = false;
                    thongBao += "Thiếu họ tên; ";
                }

                // NgaySinh
                if (!DateTime.TryParse(r["NgaySinh"]?.ToString(), out ngaySinh))
                {
                    hopLe = false;
                    thongBao += "Ngày sinh không hợp lệ; ";
                }
                else if ((DateTime.Now.Year - ngaySinh.Year) < 18)
                {
                    hopLe = false;
                    thongBao += "Nhân viên phải >=18 tuổi; ";
                }

                // GioiTinh
                if (!(gioiTinhStr == "1" || gioiTinhStr == "2"))
                {
                    hopLe = false;
                    thongBao += "Giới tính không hợp lệ; ";
                }

                // CCCD
                if (!System.Text.RegularExpressions.Regex.IsMatch(cccd ?? "", @"^\d{12}$"))
                {
                    hopLe = false;
                    thongBao += "CCCD không hợp lệ; ";
                }
                else
                {
                    if (cccdTrongFile.Contains(cccd))
                    {
                        hopLe = false;
                        thongBao += "CCCD trùng trong file; ";
                    }
                    else
                        cccdTrongFile.Add(cccd);

                    if (dsCCCDDB.Contains(cccd))
                    {
                        hopLe = false;
                        thongBao += "CCCD đã tồn tại; ";
                    }
                }

                // Email
                if (!System.Text.RegularExpressions.Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    hopLe = false;
                    thongBao += "Email không hợp lệ; ";
                }
                else
                {
                    if (emailTrongFile.Contains(email))
                    {
                        hopLe = false;
                        thongBao += "Email trùng trong file; ";
                    }
                    else
                        emailTrongFile.Add(email);

                    if (dsEmailDB.Contains(email))
                    {
                        hopLe = false;
                        thongBao += "Email đã tồn tại; ";
                    }
                }

                // SoDienThoai
                if (!System.Text.RegularExpressions.Regex.IsMatch(sdt ?? "", @"^\d{10}$"))
                {
                    hopLe = false;
                    thongBao += "Số điện thoại không hợp lệ; ";
                }

                // NgayVaoLam
                if (!DateTime.TryParse(r["NgayVaoLam"]?.ToString(), out ngayVaoLam))
                {
                    hopLe = false;
                    thongBao += "Ngày vào làm không hợp lệ; ";
                }

                // PhongBan
                if (!int.TryParse(r["PhongBanID"]?.ToString(), out phongBanID) || !dsPhongBanDB.Contains(phongBanID))
                {
                    hopLe = false;
                    thongBao += "Phòng ban không tồn tại; ";
                }

                // ChucVu
                if (!int.TryParse(r["ChucVuID"]?.ToString(), out chucVuID) || !dsChucVuDB.Contains(chucVuID))
                {
                    hopLe = false;
                    thongBao += "Chức vụ không tồn tại; ";
                }

                // NganHang
                if (!int.TryParse(r["NganHangID"]?.ToString(), out nganHangID) || !dsNganHangDB.Contains(nganHangID))
                {
                    hopLe = false;
                    thongBao += "Ngân hàng không tồn tại; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateHopDong( DataTable table, HashSet<string> dsMaHopDongDB, HashSet<int> dsNhanVienDB)
        {
            string[] cotBatBuoc =
            {
                "MaHopDong",
                "NhanVienID",
                "NgayBatDau",
                "NgayKetThuc",
                "GioCongChuanNgay",
                "GioCongChuanThang",
                "LuongCoBan",
                "ThamGiaBHXH",
                "LuongDongBaoHiem"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }    
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            HashSet<string> maHopDongTrongFile = new();
            HashSet<string> trungHopDong = new();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string maHD = r["MaHopDong"]?.ToString().Trim();

                int nhanVienID;
                DateTime ngayBatDau;
                DateTime ngayKetThuc;
                int gioCongChuanNgay;
                int gioCongChuanThang;
                decimal luongCoBan;
                decimal? luongBH = null;

                // MaHopDong
                if (string.IsNullOrWhiteSpace(maHD))
                {
                    hopLe = false;
                    thongBao += "Thiếu mã hợp đồng; ";
                }
                else
                {
                    if (maHopDongTrongFile.Contains(maHD))
                    {
                        hopLe = false;
                        thongBao += "Trùng mã hợp đồng trong file; ";
                    }
                    else
                        maHopDongTrongFile.Add(maHD);

                    if (dsMaHopDongDB.Contains(maHD))
                    {
                        hopLe = false;
                        thongBao += "Mã hợp đồng đã tồn tại; ";
                    }
                }

                // NhanVien
                if (!int.TryParse(r["NhanVienID"]?.ToString(), out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // NgayBatDau
                if (!DateTime.TryParse(r["NgayBatDau"]?.ToString(), out ngayBatDau))
                {
                    hopLe = false;
                    thongBao += "Ngày bắt đầu không hợp lệ; ";
                }

                // NgayKetThuc
                if (!DateTime.TryParse(r["NgayKetThuc"]?.ToString(), out ngayKetThuc))
                {
                    hopLe = false;
                    thongBao += "Ngày kết thúc không hợp lệ; ";
                }
                else if (ngayKetThuc <= ngayBatDau)
                {
                    hopLe = false;
                    thongBao += "Ngày kết thúc phải sau ngày bắt đầu; ";
                }
                // GioCongChuanNgay
                if (!int.TryParse(r["GioCongChuanNgay"]?.ToString(), out gioCongChuanNgay) || gioCongChuanNgay <= 0)
                {
                    hopLe = false;
                    thongBao += "Giờ công chuẩn ngày không hợp lệ; ";
                }

                // GioCongChuanThang
                if (!int.TryParse(r["GioCongChuanThang"]?.ToString(), out gioCongChuanThang) || gioCongChuanThang <= 0)
                {
                    hopLe = false;
                    thongBao += "Giờ công chuẩn tháng không hợp lệ; ";
                }

                // LuongCoBan
                if (!decimal.TryParse(r["LuongCoBan"]?.ToString(), out luongCoBan) || luongCoBan <= 0)
                {
                    hopLe = false;
                    thongBao += "Lương cơ bản không hợp lệ; ";
                }

                // LuongDongBaoHiem
                if (!string.IsNullOrWhiteSpace(r["LuongDongBaoHiem"]?.ToString()))
                {
                    if (decimal.TryParse(r["LuongDongBaoHiem"].ToString(), out decimal tmp) && tmp >= 0)
                    {
                        luongBH = tmp;
                    }
                    else
                    {
                        hopLe = false;
                        thongBao += "Lương đóng BH không hợp lệ; ";
                    }
                }

                // ThamGiaBHXH
                if (!bool.TryParse(r["ThamGiaBHXH"]?.ToString(), out bool thamGia))
                {
                    hopLe = false;
                    thongBao += "Tham gia BHXH không hợp lệ; ";
                }
                else
                {
                    if (thamGia && luongBH == null)
                    {
                        hopLe = false;
                        thongBao += "Tham gia BHXH phải có lương đóng BH; ";
                    }

                    if (!thamGia && luongBH != null)
                    {
                        hopLe = false;
                        thongBao += "Không tham gia BHXH thì không được có lương đóng BH; ";
                    }
                }

                // check trùng trong file
                if (hopLe)
                {
                    string key = nhanVienID + "_" + ngayBatDau.ToString("yyyyMMdd");

                    if (trungHopDong.Contains(key))
                    {
                        hopLe = false;
                        thongBao += "Nhân viên đã có hợp đồng cùng ngày bắt đầu trong file; ";
                    }
                    else
                    {
                        trungHopDong.Add(key);
                    }
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra thông tin import vào bảng Loại Chứng Chỉ
        public static DataTable ValidateNhomQuyen(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "TenNhomQuyen",
                "MoTa"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";


                if (string.IsNullOrWhiteSpace(r["TenNhomQuyen"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên nhóm quyền; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateTaiKhoan(DataTable table, HashSet<string> dsTenDangNhapds, HashSet<int> dsNhanVienDB, HashSet<int> dsNhomQuyenDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "NhomQuyenID",
                "TenDangNhap",
                "MatKhau",
                "TrangThaiTaiKhoan"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();
            HashSet<string> tenDangNhapTrongFile = new();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string nhanVienStr = r["NhanVienID"]?.ToString().Trim();
                string nhomQuyenStr = r["NhomQuyenID"]?.ToString().Trim();
                string tenDangNhapStr = r["TenDangNhap"]?.ToString().Trim();
                string trangThaiStr = r["TrangThaiTaiKhoan"]?.ToString().Trim();
                string matKhauStr = r["MatKhau"]?.ToString().Trim();

                int nhanVienID;
                int nhomQuyenID;
                bool trangThai;

                // kiểm tra nhân viên
                if (!int.TryParse(nhanVienStr, out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // kiểm tra nhóm quyền
                if (!int.TryParse(nhomQuyenStr, out nhomQuyenID))
                {
                    hopLe = false;
                    thongBao += "Nhóm quyền không hợp lệ; ";
                }
                else if (!dsNhomQuyenDB.Contains(nhomQuyenID))
                {
                    hopLe = false;
                    thongBao += "Nhóm quyền chưa tồn tại trong hệ thống; ";
                }
                // kiểm tra trạng thái
                if (!bool.TryParse(trangThaiStr, out trangThai))
                {
                    hopLe = false;
                    thongBao += "Trạng thái không hợp lệ; ";
                }
                // kiểm tra mật khẩu
                if (string.IsNullOrWhiteSpace(matKhauStr))
                {
                    hopLe = false;
                    thongBao += "Mật khẩu không được để trống; ";
                }
                // kiểm tra tên đăng nhập
                if (string.IsNullOrWhiteSpace(tenDangNhapStr))
                {
                    hopLe = false;
                    thongBao += "Thiếu tên đăng nhập; ";
                }
                else if (tenDangNhapStr.Any(char.IsWhiteSpace))
                {
                    hopLe = false;
                    thongBao += "Tên đăng nhập không được chứa khoảng trắng; ";
                }
                else
                {
                    if (tenDangNhapTrongFile.Contains(tenDangNhapStr))
                    {
                        hopLe = false;
                        thongBao += "Trùng tên đăng nhập trong file; ";
                    }
                    else
                        tenDangNhapTrongFile.Add(tenDangNhapStr);

                    if (dsTenDangNhapds.Contains(tenDangNhapStr))
                    {
                        hopLe = false;
                        thongBao += "Tên đăng nhập đã tồn tại; ";
                    }
                }
                

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateThueTNCN(DataTable table)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "ThuNhapTu",
                "ThuNhapDen",
                "ThueSuat"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                int thuNhapTu;
                int thuNhapDen;
                int thueSuat;


                if (string.IsNullOrWhiteSpace(r["ThuNhapTu"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu thu nhập từ; ";
                }

                if (string.IsNullOrWhiteSpace(r["ThuNhapDen"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu thu nhập đến; ";
                }
                if (string.IsNullOrWhiteSpace(r["ThueSuat"]?.ToString()))
                {
                    hopLe = false;
                    thongBao += "Thiếu thuế suất; ";
                }

                // ThuNhapTu
                if (!int.TryParse(r["ThuNhapTu"]?.ToString(), out thuNhapTu))
                {
                    hopLe = false;
                    thongBao += "Thu nhập từ không hợp lệ; ";
                }

                // NgayKetThuc
                if (!int.TryParse(r["ThuNhapDen"]?.ToString(), out thuNhapDen))
                {
                    hopLe = false;
                    thongBao += "thu nhập đến không hợp lệ; ";
                }
                else if (thuNhapDen <= thuNhapTu)
                {
                    hopLe = false;
                    thongBao += "Thu nhập từ phải nhỏ hơn thu nhập đến; ";
                }
                // ThueSuat
                if (!int.TryParse(r["ThueSuat"]?.ToString(), out thueSuat))
                {
                    hopLe = false;
                    thongBao += "Thuế suất không hợp lệ; ";
                }

                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        // Kiểm tra dữ liệu khấu trừ
        public static DataTable ValidateKhauTru(DataTable table, HashSet<int> dsNhanVienDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "Thang",
                "Nam",
                "SoTien",
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string nhanVienStr = r["NhanVienID"]?.ToString().Trim();

                int nhanVienID;
                int nam;
                int thang;
                int soTien;

                // kiểm tra nhân viên
                if (!int.TryParse(nhanVienStr, out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                } 


                // Kiểm tra năm
                if (!int.TryParse(r["Nam"]?.ToString(), out nam))
                {
                    hopLe = false;
                    thongBao += "Năm không hợp lệ; ";
                }
                // Kiểm tra tháng
                if (!int.TryParse(r["Thang"]?.ToString(), out thang))
                {
                    hopLe = false;
                    thongBao += "Tháng không hợp lệ; ";
                }

                // Số tiền
                if (!int.TryParse(r["SoTien"]?.ToString(), out soTien))
                {
                    hopLe = false;
                    thongBao += "Số tiền không hợp lệ; ";
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }

        // Kiểm tra dữ liệu khấu trừ
        public static DataTable ValidateThuong(DataTable table, HashSet<int> dsNhanVienDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "Thang",
                "Nam",
                "SoTien",
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string nhanVienStr = r["NhanVienID"]?.ToString().Trim();

                int nhanVienID;
                int nam;
                int thang;
                int soTien;

                // kiểm tra nhân viên
                if (!int.TryParse(nhanVienStr, out nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không hợp lệ; ";
                }
                else if (!dsNhanVienDB.Contains(nhanVienID))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // Kiểm tra năm
                if (!int.TryParse(r["Nam"]?.ToString(), out nam))
                {
                    hopLe = false;
                    thongBao += "Năm không hợp lệ; ";
                }
                // Kiểm tra tháng
                if (!int.TryParse(r["Thang"]?.ToString(), out thang))
                {
                    hopLe = false;
                    thongBao += "Tháng không hợp lệ; ";
                }

                // Số tiền
                if (!int.TryParse(r["SoTien"]?.ToString(), out soTien))
                {
                    hopLe = false;
                    thongBao += "Số tiền không hợp lệ; ";
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
        public static DataTable ValidateThongTinNghi(DataTable table, HashSet<int> dsMaNhanVienDB)
        {
            // kiểm tra cột bắt buộc
            string[] cotBatBuoc =
            {
                "NhanVienID",
                "LoaiNghi",
                "NgayBatDau",
                "NgayKetThuc",
                "LyDo"
            };

            foreach (string col in cotBatBuoc)
            {
                if (!table.Columns.Contains(col))
                {
                    MessageBox.Show("File Excel thiếu cột: " + col, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // thêm cột trạng thái
            if (!table.Columns.Contains("TrangThai"))
                table.Columns.Add("TrangThai");

            if (!table.Columns.Contains("ThongBao"))
                table.Columns.Add("ThongBao");

            // kiểm tra trùng trong file
            HashSet<string> trungTrongFile = new HashSet<string>();

            foreach (DataRow r in table.Rows)
            {
                bool hopLe = true;
                string thongBao = "";

                string nhanVienIDstr = r["NhanVienID"]?.ToString().Trim();
                string loaiNghiStr = r["LoaiNghi"]?.ToString().Trim();
                string ngayBatDauStr = r["NgayBatDau"]?.ToString().Trim();
                string ngayKetThucStr = r["NgayKetThuc"]?.ToString().Trim();
                string lyDo = r["LyDo"]?.ToString().Trim();

                DateTime ngayBatDau, ngayKetThuc;
                int loaiNghi;
                int nhanVieniD = 0;

                // kiểm tra nhân viên
                if (string.IsNullOrWhiteSpace(nhanVienIDstr))
                {
                    hopLe = false;
                    thongBao += "Nhân viên ID trống; ";
                }
                else
                {
                    int.TryParse(nhanVienIDstr, out nhanVieniD);
                }

                if (!dsMaNhanVienDB.Contains(nhanVieniD))
                {
                    hopLe = false;
                    thongBao += "Nhân viên không tồn tại; ";
                }

                // kiểm tra loại nghỉ (enum)
                if (!int.TryParse(loaiNghiStr, out loaiNghi))
                {
                    hopLe = false;
                    thongBao += "Loại nghỉ không hợp lệ; ";
                }

                // kiểm tra ngày bắt đầu
                if (!DateTime.TryParse(ngayBatDauStr, out ngayBatDau))
                {
                    hopLe = false;
                    thongBao += "Ngày bắt đầu không hợp lệ; ";
                }

                // kiểm tra ngày kết thúc
                if (!DateTime.TryParse(ngayKetThucStr, out ngayKetThuc))
                {
                    hopLe = false;
                    thongBao += "Ngày kết thúc không hợp lệ; ";
                }
                else if (DateTime.TryParse(ngayBatDauStr, out ngayBatDau) && ngayKetThuc < ngayBatDau)
                {
                    hopLe = false;
                    thongBao += "Ngày kết thúc phải >= ngày bắt đầu; ";
                }

                // kiểm tra lý do
                if (string.IsNullOrWhiteSpace(lyDo))
                {
                    hopLe = false;
                    thongBao += "Lý do không được để trống; ";
                }

                // kiểm tra trùng trong file
                if (hopLe)
                {
                    string key = $"{nhanVieniD}_{loaiNghi}_{ngayBatDau:yyyyMMdd}_{ngayKetThuc:yyyyMMdd}";

                    if (trungTrongFile.Contains(key))
                    {
                        hopLe = false;
                        thongBao += "Dữ liệu bị trùng trong file; ";
                    }
                    else
                    {
                        trungTrongFile.Add(key);
                    }
                }

                // kết quả
                if (hopLe)
                {
                    r["TrangThai"] = "Hợp lệ";
                    r["ThongBao"] = "";
                }
                else
                {
                    r["TrangThai"] = "Lỗi";
                    r["ThongBao"] = thongBao;
                }
            }

            return table;
        }
    }
}
