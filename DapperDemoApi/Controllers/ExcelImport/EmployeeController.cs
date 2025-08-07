using DapperDemoApi.Services.ExcelImport;
using DapperDemoInterface.ExcelImport;
using DapperDemoModel.Model.ExcelImport;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DapperDemoApi.Controllers.ExcelImport
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IexcelImport _iexcelImport;
        private readonly ExcelService _excelService;
        private readonly EmployeeExportService _exportService;

        public EmployeeController(
            IexcelImport iexcelImport,
            ExcelService excelService,
            EmployeeExportService exportService)
        {
            _iexcelImport = iexcelImport;
            _excelService = excelService;
            _exportService = exportService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddSingle([FromBody] Employee employee)
        {
            await _iexcelImport.ImportAsync(new[] { employee });
            return Ok("Employee imported.");
        }

        [HttpPost("upload-excelfile")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            var employees = _excelService.Parse(file);
            await _iexcelImport.ImportAsync(employees);
            return Ok("Bulk import completed.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Upsert([FromBody] Employee employee, [FromQuery] int id)
        {
            await _iexcelImport.updateEmployeeAsync(employee, id);
            return Ok("Employee added or updated.");
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var json = await _iexcelImport.GetAllEmployeesAsync();
            return Content(json, "application/json");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var json = await _iexcelImport.GetEmployeeByIdAsync(id);
            return Content(json, "application/json");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _iexcelImport.DeleteEmployeeAsync(id);
            return Ok($"Employee with ID {id} deleted.");
        }



        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportExcel()
        {
            var json = await _iexcelImport.GetExportDataAsync();
            var stream = _exportService.GenerateExcel(json);
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "employees.xlsx");
        }

        [HttpGet("export/pdf")]
        public async Task<IActionResult> ExportPdf()
        {
            var json = await _iexcelImport.GetExportDataAsync();
            var stream = _exportService.GeneratePdf(json);
            return File(stream, "application/pdf", "employees.pdf");
        }
    }
}