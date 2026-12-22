using Microsoft.AspNetCore.Mvc;
using EJ2CoreSampleBrowser.Helpers;
using Syncfusion.EJ2.Spreadsheet;

namespace EJ2CoreSampleBrowser_NET6.Controllers.Spreadsheet
{
    public partial class SpreadsheetController : Controller
    {
        public IActionResult FormControls()
        {
            ViewData["assetCategoryData"] = this.GetFormControlSource("Asset Category", new string[] { "Laptop", "Desktop", "Workstation", "Tablet" });
            ViewData["operatingSystemData"] = this.GetFormControlSource("Operating System", new string[] { "Windows 11", "macOS Sonoma", "Ubuntu 24.04 LTS" });
            ViewData["memoryData"] = this.GetFormControlSource("Memory", new string[] { "8 GB", "16 GB", "32 GB", "64 GB" });
            ViewData["priorityData"] = this.GetFormControlSource("Priority", new string[] { "Low", "Medium", "High", "Urgent" });
            return View();
        }

        public IActionResult FormControlsOpen(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            if (!SpreadsheetUploadValidator.TryGetValidatedFile(openRequest, out IFormFile uploadedFile, out string validationError))
            {
                return BadRequest(validationError);
            }

            open.File = uploadedFile;
            return Content(Workbook.Open(open));
        }

        public IActionResult FormControlsSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                return Workbook.Save(saveSettings);
            }
            return Content(string.Empty);
        }

        private List<Dictionary<string, object>> GetFormControlSource(string header, string[] items)
        {
            return items.Select(item => new Dictionary<string, object> { { header, item } }).ToList();
        }
    }
}
