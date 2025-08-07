using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using DapperDemoModel.Model.ExcelImport;
using System.Text.Json;
using QuestPDF.Infrastructure;

namespace DapperDemoApi.Services.ExcelImport
{
    public class EmployeeExportService
    {
        public MemoryStream GenerateExcel(string json)
        {
            var employees = JsonSerializer.Deserialize<List<Employee>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                
            });


            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employees");

            worksheet.Cell(1, 1).Value = "Full Name";
            worksheet.Cell(1, 2).Value = "Email";
            worksheet.Cell(1, 3).Value = "Department";
            worksheet.Cell(1, 4).Value = "Hire Date";

            for (int i = 0; i < employees.Count; i++)
            {
                var row = i + 2;
                worksheet.Cell(row, 1).Value = employees[i].FullName;
                worksheet.Cell(row, 2).Value = employees[i].Email;
                worksheet.Cell(row, 3).Value = employees[i].Department;
                worksheet.Cell(row, 4).Value = employees[i].HireDate.ToString("yyyy-MM-dd");
            }

            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }

        public MemoryStream GeneratePdf(string json)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var employees = JsonSerializer.Deserialize<List<Employee>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        table.Header(h =>
                        {
                            h.Cell().Text("Full Name").Bold();
                            h.Cell().Text("Email").Bold();
                            h.Cell().Text("Department").Bold();
                            h.Cell().Text("Hire Date").Bold();
                        });

                        foreach (var emp in employees)
                        {
                            table.Cell().Text(emp.FullName);
                            table.Cell().Text(emp.Email);
                            table.Cell().Text(emp.Department);
                            table.Cell().Text(emp.HireDate.ToString("yyyy-MM-dd"));
                        }
                    });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;
            return stream;
        }
    }
}