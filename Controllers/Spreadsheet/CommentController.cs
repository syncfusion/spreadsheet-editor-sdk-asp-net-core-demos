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
        public IActionResult Comment()
        {
            List<object> shipmentDetails = new List<object>()
            {
                new { OrderID = 10248, CustomerName = "Paul Henriot", Address = "59 rue de l Abbaye", Country = "France", Status = "Delivered" },
                new { OrderID = 10249, CustomerName = "Karin Josephs", Address = "Luisenstr. 48", Country = "Germany", Status = "Delivered" },
                new { OrderID = 10250, CustomerName = "Mario Pontes", Address = "Rua do Paço, 67", Country = "Brazil", Status = "Shipped" },
                new { OrderID = 10251, CustomerName = "Mary Saveley", Address = "2, rue du Commerce", Country = "France", Status = "Delivered" },
                new { OrderID = 10252, CustomerName = "Pascale Cartrain", Address = "Boulevard Tirou, 255", Country = "Belgium", Status = "Shipped" },
                new { OrderID = 10253, CustomerName = "Carlos Hernández", Address = "Rua do Paço, 67", Country = "Brazil", Status = "Cancelled" },
                new { OrderID = 10254, CustomerName = "Yang Wang", Address = "Hauptstr. 31", Country = "Switzerland", Status = "Pending" },
                new { OrderID = 10255, CustomerName = "Antonio Moreno", Address = "Starenweg 5", Country = "Switzerland", Status = "Delivered" },
                new { OrderID = 10256, CustomerName = "Paula Parente", Address = "Rua do Mercado, 12", Country = "Brazil", Status = "Shipped" },
                new { OrderID = 10257, CustomerName = "Michael Holz", Address = "Carrera 22 con Ave.", Country = "Venezuela", Status = "Delivered" },
                new { OrderID = 10258, CustomerName = "Roland Mendel", Address = "Kirchgasse 6", Country = "Austria", Status = "Cancelled" }
            };
            ViewData["shipmentDetails"] = shipmentDetails;
            return View();
        }

        public IActionResult CommentOpen(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            if (openRequest != null)
            {
                if (!SpreadsheetUploadValidator.TryGetValidatedFile(openRequest, out IFormFile uploadedFile, out string validationError))
                {
                    return BadRequest(validationError);
                }

                open.File = uploadedFile;

                if (openRequest.ContainsKey("IsManualCalculationEnabled") && bool.TryParse(openRequest["IsManualCalculationEnabled"].ToString(), out bool flag))
                {
                    open.IsManualCalculationEnabled = flag;
                }
                if (openRequest.ContainsKey("Password"))
                {
                    open.Password = openRequest["Password"];
                }
            }
            var result = Workbook.Open(open);
            return Content(result);
        }

        public IActionResult CommentSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                return Workbook.Save(saveSettings);

            }
            return Content(string.Empty);
        }
    }
}