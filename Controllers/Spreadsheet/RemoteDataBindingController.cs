using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EJ2CoreSampleBrowser.Helpers;
using Syncfusion.EJ2.Spreadsheet;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class SpreadsheetController : Controller
    {
        public IActionResult RemoteDataBinding()
        {
            return View();
        }

        public IActionResult RemoteDataOpen(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            if (!SpreadsheetUploadValidator.TryGetValidatedFile(openRequest, out IFormFile uploadedFile, out string validationError))
            {
                return BadRequest(validationError);
            }

            open.File = uploadedFile;
            return Content(Workbook.Open(open));
        }

        public IActionResult RemoteDataSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                return Workbook.Save(saveSettings);

            }
            return Content(string.Empty);
        }
    }
}