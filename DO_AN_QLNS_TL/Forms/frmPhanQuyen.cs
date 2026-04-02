using DO_AN_QLNS_TL.Data;
using DO_AN_QLNS_TL.Helpers;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.VisualBasic.Devices;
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
    public partial class frmPhanQuyen : baseForm, IHandleShortcut
    {
        QLNS_TLContext context = new QLNS_TLContext();
        bool isLoaded = false;
        public frmPhanQuyen()
        {
            InitializeComponent();
        }
        public void HandleKeyDown(KeyEventArgs e)
        {
            if (!e.Control) return;

            string maChucNang = "PHANQUYEN";
            switch (e.KeyCode)
            {
                case Keys.N:
                    if (canExecuteHelper.CanExecuteCoQuyen(btnThem, context, maChucNang, "Them"))
                        btnThem.PerformClick();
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

                case Keys.Enter:
                    picTimKiem_Click(null, null);
                    break;

                case Keys.R:
                    picHuyTimKiem_Click(null, null);
                    break;
            }

            e.Handled = true;
        }
        private void LayNhomQuyenVaoComboBox()
        {
            // Load dữ liệu cho ComboBox Loại bằng cấp

            cboNhomQuyen.DataSource = context.NhomQuyen.ToList();
            cboNhomQuyen.DisplayMember = "TenNhomQuyen";
            cboNhomQuyen.ValueMember = "ID";
        }
        private void frmPhanQuyen_Load(object sender, EventArgs e)
        {
            // Thêm nhóm quyền vào cbobox
            LayNhomQuyenVaoComboBox();

            // Đặt mặc định cho dgvHienThi
            dgvHienThi.AutoGenerateColumns = false;
            dgvHienThi.ReadOnly = false;

            // Đặt mặc định cho dgvHienThiPhamVi
            dgvHienThiPhamVi.AutoGenerateColumns = false;
            dgvHienThiPhamVi.ReadOnly = false;

            // Bật tìm kiếm mặc định
            radTenNhomQuyen.Checked = true;

            // Load dữ liệu
            if (cboNhomQuyen.SelectedValue != null)
            {
                int id = Convert.ToInt32(cboNhomQuyen.SelectedValue);
                LoadPhanQuyen(id);
            }

            isLoaded = true;


            // Phân quyền hệ thống
            phanQuyenHelper.ApDungQuyen(this, context, "PHANQUYEN");
        }
        private void LoadPhanQuyen(int nhomQuyenID)
        {
            LoadCRUD(nhomQuyenID);
            LoadScope(nhomQuyenID);
        }
        private void LoadCRUD(int nhomQuyenID)
        {
            var ds = (from cn in context.ChucNang
                      where !cn.MaChucNang.Contains("_SCOPE_")
                      join pq in context.PhanQuyen
                      on cn.ID equals pq.ChucNangID into temp
                      from pq in temp
                      .Where(x => x.NhomQuyenID == nhomQuyenID)
                      .DefaultIfEmpty()
                      select new PhanQuyenView
                      {
                          ID = cn.ID,
                          TenChucNang = cn.TenChucNang,
                          MaChucNang = cn.MaChucNang,
                          Xem = pq == null ? false : pq.Xem,
                          Them = pq == null ? false : pq.Them,
                          Sua = pq == null ? false : pq.Sua,
                          Xoa = pq == null ? false : pq.Xoa,
                          Khac = pq == null ? false : pq.Khac
                      }).OrderBy(x => x.MaChucNang).ToList();

            dgvHienThi.DataSource = ds;
        }
        private void LoadScope(int nhomQuyenID)
        {
            var ds = (from cn in context.ChucNang
                      where cn.MaChucNang.Contains("_SCOPE_")
                      join pq in context.PhanQuyen
                      on cn.ID equals pq.ChucNangID into temp
                      from pq in temp
                      .Where(x => x.NhomQuyenID == nhomQuyenID)
                      .DefaultIfEmpty()
                      select new PhanQuyenView
                      {
                          ID = cn.ID,
                          TenChucNang = cn.TenChucNang,
                          MaChucNang = cn.MaChucNang,
                          Khac = pq == null ? false : pq.Khac
                      }).OrderBy(x => x.MaChucNang).ToList();

            dgvHienThiPhamVi.DataSource = ds;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int nhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);

            var phanQuyen = context.PhanQuyen
                .Where(x => x.NhomQuyenID == nhomQuyenID)
                .ToList();

            // CRUD
            foreach (DataGridViewRow row in dgvHienThi.Rows)
            {
                if (row.IsNewRow) continue;

                int chucNangID = Convert.ToInt32(row.Cells["ChucNangID"].Value);

                bool xem = Convert.ToBoolean(row.Cells["Xem"].Value);
                bool them = Convert.ToBoolean(row.Cells["Them"].Value);
                bool sua = Convert.ToBoolean(row.Cells["Sua"].Value);
                bool xoa = Convert.ToBoolean(row.Cells["Xoa"].Value);
                bool khac = Convert.ToBoolean(row.Cells["Khac"].Value);

                var pq = phanQuyen.FirstOrDefault(x => x.ChucNangID == chucNangID);

                if (pq == null)
                {
                    pq = new PhanQuyen
                    {
                        NhomQuyenID = nhomQuyenID,
                        ChucNangID = chucNangID
                    };
                    context.PhanQuyen.Add(pq);
                }

                pq.Xem = xem;
                pq.Them = them;
                pq.Sua = sua;
                pq.Xoa = xoa;
                pq.Khac = khac;
            }

            //  SCOPE 
            foreach (DataGridViewRow row in dgvHienThiPhamVi.Rows)
            {
                if (row.IsNewRow) continue;

                int chucNangID = Convert.ToInt32(row.Cells["PVID"].Value);
                bool apDung = Convert.ToBoolean(row.Cells["ApDung"].Value);

                var pq = phanQuyen.FirstOrDefault(x => x.ChucNangID == chucNangID);

                if (pq == null)
                {
                    pq = new PhanQuyen
                    {
                        NhomQuyenID = nhomQuyenID,
                        ChucNangID = chucNangID
                    };
                    context.PhanQuyen.Add(pq);
                }

                pq.Khac = apDung;
            }

            context.SaveChanges();
            LogActionThongTin("Lưu phân quyền", $"Nhóm quyền ID {nhomQuyenID} đã cập nhật phân quyền. " + $"CRUD: {dgvHienThi.Rows.Count} chức năng, SCOPE: {dgvHienThiPhamVi.Rows.Count} phạm vi áp dụng.");


            // reload nhưng KHÔNG reset combobox
            LoadPhanQuyen(nhomQuyenID);

            MessageBox.Show("Lưu thành công", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvHienThi_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvHienThi.IsCurrentCellDirty)
                dgvHienThi.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgvHienThiPhamVi_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvHienThiPhamVi.IsCurrentCellDirty)
                dgvHienThiPhamVi.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        // Tự động tắt hết chức năng nếu không có quyền xem và tự động bật xem khi chọn các chức năng khác
        private void dgvHienThi_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgvHienThi.Columns[e.ColumnIndex].Name;

            // Nếu bỏ tick Xem thì tắt hết
            if (columnName == "Xem")
            {
                bool xem = Convert.ToBoolean(dgvHienThi.Rows[e.RowIndex].Cells["Xem"].Value);

                if (!xem)
                {
                    dgvHienThi.Rows[e.RowIndex].Cells["Them"].Value = false;
                    dgvHienThi.Rows[e.RowIndex].Cells["Sua"].Value = false;
                    dgvHienThi.Rows[e.RowIndex].Cells["Xoa"].Value = false;
                    dgvHienThi.Rows[e.RowIndex].Cells["Khac"].Value = false;
                }
            }

            // Nếu tick Them/Sua/Xoa/Khac thì auto bật Xem
            if (columnName == "Them" || columnName == "Sua" || columnName == "Xoa" || columnName == "Khac")
            {
                var value = dgvHienThi.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                if (value != null && Convert.ToBoolean(value))
                {
                    dgvHienThi.Rows[e.RowIndex].Cells["Xem"].Value = true;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int nhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);

            // GRID CRUD 
            if (dgvHienThi.Focused && dgvHienThi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucNangID"].Value);

                var pq = context.PhanQuyen
                    .FirstOrDefault(x => x.ChucNangID == id && x.NhomQuyenID == nhomQuyenID);

                if (pq != null)
                {
                    pq.Xem = false;
                    pq.Them = false;
                    pq.Sua = false;
                    pq.Xoa = false;
                    pq.Khac = false;
                }

                // update UI
                dgvHienThi.CurrentRow.Cells["Xem"].Value = false;
                dgvHienThi.CurrentRow.Cells["Them"].Value = false;
                dgvHienThi.CurrentRow.Cells["Sua"].Value = false;
                dgvHienThi.CurrentRow.Cells["Xoa"].Value = false;
                dgvHienThi.CurrentRow.Cells["Khac"].Value = false;
            }

            // GRID SCOPE 
            else if (dgvHienThiPhamVi.Focused && dgvHienThiPhamVi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThiPhamVi.CurrentRow.Cells["PVID"].Value);

                var pq = context.PhanQuyen
                    .FirstOrDefault(x => x.ChucNangID == id && x.NhomQuyenID == nhomQuyenID);

                if (pq != null)
                {
                    pq.Khac = false;
                }

                // update UI
                dgvHienThiPhamVi.CurrentRow.Cells["ApDung"].Value = false;
            }

            context.SaveChanges();
            // Log xóa phân quyền
            if (dgvHienThi.Focused && dgvHienThi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucNangID"].Value);
                LogActionCanhBao("Xóa phân quyền", $"Nhóm quyền ID {nhomQuyenID} đã xóa phân quyền CRUD cho chức năng ID {id}");
            }
            else if (dgvHienThiPhamVi.Focused && dgvHienThiPhamVi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThiPhamVi.CurrentRow.Cells["PVID"].Value);
                LogActionCanhBao("Xóa phân quyền", $"Nhóm quyền ID {nhomQuyenID} đã xóa phạm vi (SCOPE) cho chức năng ID {id}");
            }

            LoadPhanQuyen(nhomQuyenID);

            MessageBox.Show("Đã xóa phân quyền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhanQuyen_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            int nhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);

            //GRID CRUD
            if (dgvHienThi.Focused && dgvHienThi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucNangID"].Value);

                var pq = context.PhanQuyen
                    .FirstOrDefault(x => x.ChucNangID == id && x.NhomQuyenID == nhomQuyenID);

                if (pq == null)
                {
                    pq = new PhanQuyen
                    {
                        NhomQuyenID = nhomQuyenID,
                        ChucNangID = id
                    };
                    context.PhanQuyen.Add(pq);
                }

                pq.Xem = true;
                pq.Them = true;
                pq.Sua = true;
                pq.Xoa = true;
                pq.Khac = true;

                // update UI
                dgvHienThi.CurrentRow.Cells["Xem"].Value = true;
                dgvHienThi.CurrentRow.Cells["Them"].Value = true;
                dgvHienThi.CurrentRow.Cells["Sua"].Value = true;
                dgvHienThi.CurrentRow.Cells["Xoa"].Value = true;
                dgvHienThi.CurrentRow.Cells["Khac"].Value = true;
            }

            // GRID SCOPE
            else if (dgvHienThiPhamVi.Focused && dgvHienThiPhamVi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThiPhamVi.CurrentRow.Cells["PVID"].Value);

                var pq = context.PhanQuyen
                    .FirstOrDefault(x => x.ChucNangID == id && x.NhomQuyenID == nhomQuyenID);

                if (pq == null)
                {
                    pq = new PhanQuyen
                    {
                        NhomQuyenID = nhomQuyenID,
                        ChucNangID = id
                    };
                    context.PhanQuyen.Add(pq);
                }

                pq.Khac = true;

                // update UI
                dgvHienThiPhamVi.CurrentRow.Cells["ApDung"].Value = true;
            }

            context.SaveChanges();
            // Log thêm phân quyền
            if (dgvHienThi.Focused && dgvHienThi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThi.CurrentRow.Cells["ChucNangID"].Value);
                LogActionThongTin("Thêm phân quyền", $"Nhóm quyền ID {nhomQuyenID} đã cấp đầy đủ CRUD + Khác cho chức năng ID {id}");
            }
            else if (dgvHienThiPhamVi.Focused && dgvHienThiPhamVi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvHienThiPhamVi.CurrentRow.Cells["PVID"].Value);
                LogActionThongTin("Thêm phân quyền", $"Nhóm quyền ID {nhomQuyenID} đã áp dụng phạm vi (SCOPE) cho chức năng ID {id}");
            }
            LoadPhanQuyen(nhomQuyenID);

            MessageBox.Show("Đã nhập phân quyền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void picTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTimKiem.Text))
            {
                errTimKiem.SetError(txtTimKiem, "Vui lòng nhập để tìm kiếm");
                return;
            }

            string timKiem = txtTimKiem.Text.Trim().ToLower();
            int nhomQuyenID = Convert.ToInt32(cboNhomQuyen.SelectedValue);

            if (radTenChucNang.Checked)
            {
                // CRUD
                var dsCRUD = (from cn in context.ChucNang
                              where !cn.MaChucNang.Contains("_SCOPE_")
                              && cn.TenChucNang.ToLower().Contains(timKiem)
                              join pq in context.PhanQuyen
                              on cn.ID equals pq.ChucNangID into temp
                              from pq in temp
                              .Where(x => x.NhomQuyenID == nhomQuyenID)
                              .DefaultIfEmpty()
                              select new PhanQuyenView
                              {
                                  ID = cn.ID,
                                  TenChucNang = cn.TenChucNang,
                                  MaChucNang = cn.MaChucNang,
                                  Xem = pq == null ? false : pq.Xem,
                                  Them = pq == null ? false : pq.Them,
                                  Sua = pq == null ? false : pq.Sua,
                                  Xoa = pq == null ? false : pq.Xoa,
                                  Khac = pq == null ? false : pq.Khac
                              }).ToList();

                dgvHienThi.DataSource = dsCRUD;

                // SCOPE
                var dsScope = (from cn in context.ChucNang
                               where cn.MaChucNang.Contains("_SCOPE_")
                               && cn.TenChucNang.ToLower().Contains(timKiem)
                               join pq in context.PhanQuyen
                               on cn.ID equals pq.ChucNangID into temp
                               from pq in temp
                               .Where(x => x.NhomQuyenID == nhomQuyenID)
                               .DefaultIfEmpty()
                               select new PhanQuyenView
                               {
                                   ID = cn.ID,
                                   TenChucNang = cn.TenChucNang,
                                   MaChucNang = cn.MaChucNang,
                                   Khac = pq == null ? false : pq.Khac
                               }).ToList();

                dgvHienThiPhamVi.DataSource = dsScope;
            }
            else if (radTenNhomQuyen.Checked)
            {
                var nhom = context.NhomQuyen
                    .FirstOrDefault(x => x.TenNhomQuyen.ToLower().Contains(timKiem));

                if (nhom != null)
                {
                    cboNhomQuyen.SelectedValue = nhom.ID;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhóm quyền", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            errTimKiem.Clear();
        }

        private void picHuyTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            int id = Convert.ToInt32(cboNhomQuyen.SelectedValue);
            LoadPhanQuyen(id);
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

        private void cboNhomQuyen_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(cboNhomQuyen.SelectedValue);
            LoadPhanQuyen(id);
        }

        private void cboNhomQuyen_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cboNhomQuyen.SelectedValue is int id)
            {
                LoadPhanQuyen(id);
            }
        }
    }
}
