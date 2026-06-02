using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Text;
using CsvHelper;
using System.Globalization;

namespace OnlineLearningSystem.Services
{
    public class ExportService
    {
        public byte[] ExportToExcel<T>(List<T> data, string sheetName, Dictionary<string, string> columnHeaders)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(sheetName);

                // Заголовки
                int col = 1;
                foreach (var header in columnHeaders)
                {
                    worksheet.Cells[1, col].Value = header.Value;
                    worksheet.Cells[1, col].Style.Font.Bold = true;
                    worksheet.Cells[1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, col].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                    col++;
                }

                // Данные
                int row = 2;
                foreach (var item in data)
                {
                    col = 1;
                    var properties = typeof(T).GetProperties();
                    
                    foreach (var header in columnHeaders)
                    {
                        var prop = properties.FirstOrDefault(p => p.Name == header.Key);
                        if (prop != null)
                        {
                            var value = prop.GetValue(item);
                            worksheet.Cells[row, col].Value = value?.ToString() ?? "";
                            
                            if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                            {
                                worksheet.Cells[row, col].Style.Numberformat.Format = "dd.MM.yyyy HH:mm";
                            }
                        }
                        col++;
                    }
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }

        public byte[] ExportToCsv<T>(List<T> data, Dictionary<string, string> columnHeaders)
        {
            using (var memoryStream = new MemoryStream())
            using (var writer = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                foreach (var header in columnHeaders.Values)
                {
                    csv.WriteField(header);
                }
                csv.NextRecord();

                var properties = typeof(T).GetProperties();
                foreach (var item in data)
                {
                    foreach (var header in columnHeaders.Keys)
                    {
                        var prop = properties.FirstOrDefault(p => p.Name == header);
                        if (prop != null)
                        {
                            var value = prop.GetValue(item);
                            
                            if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                            {
                                var date = value as DateTime?;
                                csv.WriteField(date?.ToString("dd.MM.yyyy HH:mm") ?? "");
                            }
                            else
                            {
                                csv.WriteField(value?.ToString() ?? "");
                            }
                        }
                    }
                    csv.NextRecord();
                }

                writer.Flush();
                return memoryStream.ToArray();
            }
        }
    }
}