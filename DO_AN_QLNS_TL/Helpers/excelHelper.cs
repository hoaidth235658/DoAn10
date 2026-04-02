using System;
using System.Data;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcelDataReader;
using ClosedXML.Excel;

namespace DO_AN_QLNS_TL.Helpers
{
    public class excelHelper
    {
        public static DataTable ReadExcel(string path)
        {
            try
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                if (!File.Exists(path))
                    throw new Exception("File không tồn tại.");

                using (var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });

                        if (result.Tables.Count == 0)
                            throw new Exception("File Excel không có sheet nào.");

                        DataTable table = result.Tables[0];

                        if (table.Columns.Count == 0)
                            throw new Exception("File Excel không có cột dữ liệu.");

                        return table;
                    }
                }
            }
            catch (IOException)
            {
                MessageBox.Show("File Excel đang được mở. Vui lòng đóng file trước khi import.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
