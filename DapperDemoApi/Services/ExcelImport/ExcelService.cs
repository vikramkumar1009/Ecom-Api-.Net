using ClosedXML.Excel;
using DapperDemoModel.Model.ExcelImport;

namespace DapperDemoApi.Services.ExcelImport
{
    public class ExcelService
    {
        public IEnumerable<Employee> Parse(IFormFile file)
        {
            var employees = new List<Employee>();
            using var stream = new MemoryStream();
            file.CopyTo(stream);
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheet(1);

            foreach (var row in sheet.RowsUsed().Skip(1))
            {
                employees.Add(new Employee
                {
                    FullName = row.Cell(1).GetString(),
                    Email = row.Cell(2).GetString(),
                    Department = row.Cell(3).GetString(),
                    HireDate = row.Cell(4).GetDateTime()
                });
            }

            return employees;
        }

    }
}
