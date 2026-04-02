using DO_AN_QLNS_TL.Data;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO_AN_QLNS_TL.Helpers
{
    public static class localDbHelper
    {
        private static readonly string AppDataFolder = Path.Combine( Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QLNS_TL");

        private static readonly string DbFilePath = Path.Combine(AppDataFolder, "QLNS_TL.mdf");
        private static readonly string LogFilePath = Path.Combine(AppDataFolder, "QLNS_TL_log.ldf");
        private static readonly string BackupFilePath = Path.Combine(AppDataFolder, "QLNS_TL.bak");

        public static bool BackupExists() => File.Exists(BackupFilePath);

        // Tạo database nếu chưa có
        public static void InitDatabase()
        {
            Directory.CreateDirectory(AppDataFolder);

            // Kiểm tra xem file .mdf đã tồn tại chưa
            if (!File.Exists(DbFilePath))
            {
                // File chưa có, để EF tạo mới
                using (var context = new QLNS_TLContext())
                {
                    context.Database.EnsureCreated();
                }
            }
            else
            {
                // File đã có, chỉ cần đảm bảo kết nối không bị giữ
                try
                {
                    // Detach nếu đang attach để tránh xung đột
                    using (var conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Initial Catalog=master"))
                    {
                        conn.Open();
                        string dbName = Path.GetFileNameWithoutExtension(DbFilePath);
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = $@"
                                IF EXISTS(SELECT name FROM sys.databases WHERE name = '{dbName}')
                                BEGIN
                                    ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                                    EXEC sp_detach_db '{dbName}';
                                END";
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch { /* Không detach được vẫn tiếp tục */ }
            }
        }

        // Backup: copy file .mdf
        public static void BackupDatabase()
        {
            Directory.CreateDirectory(AppDataFolder);

            using (var context = new QLNS_TLContext())
            {
                // Mở kết nối để đảm bảo tên database có giá trị
                var connection = context.Database.GetDbConnection();
                if (connection.State != System.Data.ConnectionState.Open)
                    connection.Open();

                string dbName = connection.Database; // Lấy tên database thực tế

                using (var conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Initial Catalog=master"))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $@"
                            BACKUP DATABASE [{dbName}]
                            TO DISK = N'{BackupFilePath}'
                            WITH INIT;";
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show($"Backup thành công: {BackupFilePath}");
        }

        // Restore: copy backup đè file hiện tại
        public static void RestoreDatabase()
        {
            if (!File.Exists(BackupFilePath))
            {
                MessageBox.Show("Không tìm thấy file backup!");
                return;
            }

            Directory.CreateDirectory(AppDataFolder);

            // Lấy tên database hiện tại từ context
            string dbName;
            using (var context = new QLNS_TLContext())
            {
                var connection = context.Database.GetDbConnection();
                if (connection.State != System.Data.ConnectionState.Open)
                    connection.Open();
                dbName = connection.Database;
            }

            // Đóng tất cả kết nối trước khi detach
            SqlConnection.ClearAllPools();

            using (var conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Initial Catalog=master"))
            {
                conn.Open();

                // Detach database hiện tại nếu tồn tại
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
                        IF EXISTS (SELECT name FROM sys.databases WHERE name = '{dbName}')
                        BEGIN
                            ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                            EXEC sp_detach_db '{dbName}';
                        END";
                            cmd.ExecuteNonQuery();
                }

                // Xóa file cũ
                try { if (File.Exists(DbFilePath)) File.Delete(DbFilePath); } catch { }
                try { if (File.Exists(LogFilePath)) File.Delete(LogFilePath); } catch { }

                // Lấy logical names từ file backup
                string logicalDataName = null, logicalLogName = null;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"RESTORE FILELISTONLY FROM DISK = N'{BackupFilePath}'";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string logicalName = reader["LogicalName"].ToString();
                            string type = reader["Type"].ToString();
                            if (type == "D")
                                logicalDataName = logicalName;
                            else if (type == "L")
                                logicalLogName = logicalName;
                        }
                    }
                }

                if (string.IsNullOrEmpty(logicalDataName) || string.IsNullOrEmpty(logicalLogName))
                    throw new Exception("Không thể xác định logical names từ backup.");

                // Restore
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
                        RESTORE DATABASE [{dbName}]
                        FROM DISK = N'{BackupFilePath}'
                        WITH 
                            MOVE '{logicalDataName}' TO N'{DbFilePath}',
                            MOVE '{logicalLogName}' TO N'{LogFilePath}',
                            REPLACE;";
                            cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Restore thành công! Ứng dụng sẽ khởi động lại.");
            Application.Restart();
        }
    }
}
