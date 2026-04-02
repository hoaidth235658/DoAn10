using DO_AN_QLNS_TL.Forms;
using DO_AN_QLNS_TL.Helpers;

namespace DO_AN_QLNS_TL
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //// Khởi tạo database nếu chưa có
            //localDbHelper.InitDatabase();

            Application.Run(new frmDangNhap());
        }

    }
}