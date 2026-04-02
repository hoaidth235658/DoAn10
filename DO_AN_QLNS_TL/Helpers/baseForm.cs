using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public class baseForm : Form
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            fontManagerHelper.ApplyFont(this);
            themeManagerHelper.ApplyThemePanelOnly(this);
        }
        // Phương thức log chung
        protected void LogActionThongTin(string hanhDong, string moTa = "")
        {
            int taiKhoanID = NguoiDungHienTai.TaiKhoanID;
            loggerHelper.Log(taiKhoanID, LoaiGhiLog.ThongTin, hanhDong, moTa);
        }
        protected void LogActionCanhBao(string hanhDong, string moTa = "")
        {
            int taiKhoanID = NguoiDungHienTai.TaiKhoanID;
            loggerHelper.Log(taiKhoanID, LoaiGhiLog.CanhBao, hanhDong, moTa);
        }
    }
}
