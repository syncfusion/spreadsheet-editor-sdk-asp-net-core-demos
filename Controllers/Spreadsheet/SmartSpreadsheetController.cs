using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using EJ2CoreSampleBrowser.Helpers;
using Syncfusion.EJ2.Spreadsheet;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class SpreadsheetController : Controller
    {
        public IActionResult SmartSpreadsheet()
        {
            List<object> grossPayData = new List<object>()
            {
                new { EmployeeID = "1001", EmployeeName = "Vin Disel", Date = "4/5/2021", Weekday = "Mon", TimeIn = "8:00 AM", TimeOut = "10:00 PM", HoursWorked = "14", BasicSalary = "420", GrossPayWithOvertime = "510" },
                new { EmployeeID = "1002", EmployeeName = "Steve", Date = "4/6/2021", Weekday = "Tue", TimeIn = "8:00 AM", TimeOut = "6:00 PM", HoursWorked = "10", BasicSalary = "300", GrossPayWithOvertime = "330" },
                new { EmployeeID = "1003", EmployeeName = "Paul Waulker", Date = "4/6/2021", Weekday = "Tue", TimeIn = "11:00 AM", TimeOut = "4:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1004", EmployeeName = "John", Date = "4/8/2021", Weekday = "Thu", TimeIn = "8:00 AM", TimeOut = "4:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1005", EmployeeName = "Sam", Date = "4/9/2021", Weekday = "Fri", TimeIn = "7:00 AM", TimeOut = "6:00 PM", HoursWorked = "11", BasicSalary = "330", GrossPayWithOvertime = "375" },
                new { EmployeeID = "1006", EmployeeName = "Chistoper", Date = "4/12/2021", Weekday = "Mon", TimeIn = "10:00 AM", TimeOut = "6:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1007", EmployeeName = "Adrew", Date = "4/13/2021", Weekday = "Tue", TimeIn = "10:00 AM", TimeOut = "7:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1004", EmployeeName = "John", Date = "4/14/2021", Weekday = "Wed", TimeIn = "8:00 AM", TimeOut = "4:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1009", EmployeeName = "Bravo", Date = "4/14/2021", Weekday = "Wed", TimeIn = "11:00 AM", TimeOut = "8:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1002", EmployeeName = "Steve", Date = "4/15/2021", Weekday = "Thu", TimeIn = "9:00 AM", TimeOut = "8:00 PM", HoursWorked = "11", BasicSalary = "330", GrossPayWithOvertime = "376" }
            };

            ViewData["SmartSpreadsheetData"] = grossPayData;
            return View();
        }

        public IActionResult SmartSpreadsheetOpen(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            if (!SpreadsheetUploadValidator.TryGetValidatedFile(openRequest, out IFormFile uploadedFile, out string validationError))
            {
                return BadRequest(validationError);
            }

            open.File = uploadedFile;
            return Content(Workbook.Open(open));
        }

        public IActionResult SmartSpreadsheetSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                return Workbook.Save(saveSettings);

            }
            return Content(string.Empty);
        }
    }
}