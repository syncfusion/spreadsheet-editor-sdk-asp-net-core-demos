using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Spreadsheet;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class SpreadsheetController : Controller
    {
        public IActionResult Shape()
        {
            return View();
        }

        public IActionResult ShapeOpen(OpenRequest openRequest)
        {
            return Content(Workbook.Open(openRequest));
        }

        public IActionResult ShapeSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                return Workbook.Save(saveSettings);
            }
            return Content(string.Empty);
        }
    }
}
