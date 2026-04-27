using ClosedXML.Excel;
using ICSharpCode.SharpZipLib.Zip;
using TailorShopManage.Models;
using System.IO;

namespace TailorShopManage.Services
{
    public class ReportService : IReportService
    {
        public async Task<byte[]> ExportToExcelAsync(List<WorkerTask> tasks, string fileName)
        {
            return await Task.Run(() =>
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Công việc");

                // Headers
                worksheet.Cell(1, 1).Value = "Mã công nhân";
                worksheet.Cell(1, 2).Value = "Tên công nhân";
                worksheet.Cell(1, 3).Value = "Ngày làm";
                worksheet.Cell(1, 4).Value = "Công đoạn";
                worksheet.Cell(1, 5).Value = "Số lượng";
                worksheet.Cell(1, 6).Value = "Giá thành";
                worksheet.Cell(1, 7).Value = "Tổng tiền";
                worksheet.Cell(1, 8).Value = "Ghi chú";

                // Style header
                var headerRange = worksheet.Range(1, 1, 1, 8);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Data
                int row = 2;
                foreach (var task in tasks.OrderBy(t => t.Worker?.Code))
                {
                    worksheet.Cell(row, 1).Value = task.Worker?.Code ?? "";
                    worksheet.Cell(row, 2).Value = task.Worker?.FullName ?? "";
                    worksheet.Cell(row, 3).Value = task.WorkDate.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 4).Value = task.WorkStage?.StageName ?? "";
                    worksheet.Cell(row, 5).Value = task.Quantity;
                    worksheet.Cell(row, 6).Value = task.UnitPrice;
                    worksheet.Cell(row, 7).Value = task.TotalAmount;
                    worksheet.Cell(row, 8).Value = task.Notes ?? "";

                    row++;
                }

                // Format columns
                worksheet.Columns().AdjustToContents();
                worksheet.Column(6).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Column(7).Style.NumberFormat.Format = "#,##0.00";

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            });
        }

        public async Task<byte[]> ExportWorkerPaymentReportAsync(int workerId, DateTime startDate, DateTime endDate)
        {
            return await Task.Run(() =>
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Bảng lương");

                // Title
                worksheet.Cell(1, 1).Value = "BÁO CÁO LƯƠNG CÔNG NHÂN";
                worksheet.Range(1, 1, 1, 7).Merge();
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 14;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                worksheet.Cell(2, 1).Value = $"Từ ngày {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}";
                worksheet.Range(2, 1, 2, 7).Merge();

                // Headers
                worksheet.Cell(4, 1).Value = "STT";
                worksheet.Cell(4, 2).Value = "Ngày làm";
                worksheet.Cell(4, 3).Value = "Công đoạn";
                worksheet.Cell(4, 4).Value = "Số lượng";
                worksheet.Cell(4, 5).Value = "Giá thành";
                worksheet.Cell(4, 6).Value = "Tổng tiền";
                worksheet.Cell(4, 7).Value = "Ghi chú";

                var headerRange = worksheet.Range(4, 1, 4, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            });
        }

        public async Task<byte[]> CompressFilesAsync(List<byte[]> files, List<string> fileNames)
        {
            return await Task.Run(() =>
            {
                using var outputStream = new MemoryStream();
                using (var zipStream = new ZipOutputStream(outputStream))
                {
                    zipStream.SetLevel(6); // 0-9, 9 being the highest level of compression

                    for (int i = 0; i < files.Count; i++)
                    {
                        var entry = new ZipEntry(fileNames[i])
                        {
                            DateTime = DateTime.Now,
                            Size = files[i].Length
                        };

                        zipStream.PutNextEntry(entry);
                        zipStream.Write(files[i], 0, files[i].Length);
                        zipStream.CloseEntry();
                    }
                }

                return outputStream.ToArray();
            });
        }
    }
}
