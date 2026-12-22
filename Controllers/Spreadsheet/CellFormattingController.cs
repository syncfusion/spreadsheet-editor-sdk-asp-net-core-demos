using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace EJ2CoreSampleBrowser.Controllers
{
    public partial class SpreadsheetController : Controller
    {
        public IActionResult CellFormatting()
        {
            List<object> orderDetails = new List<object>()
            {
                new { OrderID= 10248, CustomerName= "Paul Henriot", OrderedProducts= "Mineral Water H2O", OrderDate= "07-04-2026", Address= "no 59 rue de l Abbaye, Reims 51100", Country= "France", Status= "Delivered", OrderNotes= "Quality Checked | Signed by Customer", Freight= "32.38" },
                new { OrderID= 10249, CustomerName= "Karin Josephs", OrderedProducts= "Smart LED TV", OrderDate= "07-05-2026", Address= "Luisenstr. 48, Münster 44087", Country= "Germany", Status= "Delivered", OrderNotes= "Packed Securely | Customer Confirmed", Freight= "11.61" },
                new { OrderID= 10250, CustomerName= "Mario Pontes", OrderedProducts= "Energy Supplement C6H12O6", OrderDate= "07-08-2026", Address= "Rua do Mercado, 12, Resende 8737363", Country= "Brazil", Status= "Shipped", OrderNotes= "Tracking Active | Express Delivery", Freight= "65.83" },
                new { OrderID= 10251, CustomerName= "Mary Saveley", OrderedProducts= "Wooden Wall Clock", OrderDate= "07-04-2026", Address= "2e rue du Commerce, Lyon 69004", Country= "France", Status= "Delivered", OrderNotes= "Delivery Verified | Received On Time", Freight= "41.34" },
                new { OrderID= 10252, CustomerName= "Pascale Cartrain", OrderedProducts= "Refrigerant Gas CO2", OrderDate= "07-08-2026", Address= "Boulevard Tirou, 255, Charleroi 6000", Country= "Belgium", Status= "Shipped", OrderNotes= "Shipment Processed | Route Confirmed", Freight= "51.30" },
                new { OrderID= 10253, CustomerName= "Roland Mendel", OrderedProducts= "Leather Handbag", OrderDate= "07-03-2026", Address= "6th street, Kirchgasse, Graz 8010", Country= "Austria", Status= "Cancelled", OrderNotes= "Return Requested | Refund Approved", Freight= "140.51" },
                new { OrderID= 10254, CustomerName= "Yang Wang", OrderedProducts= "Laptop Backpack", OrderDate= "07-18-2026", Address= "Hauptstr. 31, Bern 3012", Country= "Switzerland", Status= "Pending", OrderNotes= "Awaiting Dispatch | Inventory Reserved", Freight= "22.98" },
                new { OrderID= 10255, CustomerName= "Antonio Moreno", OrderedProducts= "Bluetooth Headphones", OrderDate= "07-07-2026", Address= "Starenweg 5, Genève 1204", Country= "Switzerland", Status= "Delivered", OrderNotes= "Quality Checked | Signature Required", Freight= "148.33" },
                new { OrderID= 10256, CustomerName= "Paula Parente", OrderedProducts= "Water Purifier H2O System", OrderDate= "10-09-2026", Address= "Rua do Paço, 67, Rio de Janeiro 5454876", Country= "Brazil", Status= "Shipped", OrderNotes= "Tracking Active | Scheduled Delivery", Freight= "13.97" },
                new { OrderID= 10257, CustomerName= "Michael Holz", OrderedProducts= "Smartphone Android", OrderDate= "07-09-2026", Address= "22nd Carrera con Ave. Carlos Soublette, San Cristóbal 5022", Country= "Venezuela", Status= "Delivered", OrderNotes= "Package Delivered | Customer Verified", Freight= "81.91" },
                new { OrderID= 10258, CustomerName= "Carlos Hernández", OrderedProducts= "Office Chair", OrderDate= "07-01-2026", Address= "Rua do Paço, 67, Rio de Janeiro 5454876", Country= "Brazil", Status= "Cancelled", OrderNotes= "Refund Initiated | Case Closed", Freight= "58.17" },
                new { OrderID= 10259, CustomerName= "Francisco Chang", OrderedProducts= "Industrial Cleaner", OrderDate= "07-22-2026", Address= "Sierras de Granada 9993, México D.F. 5022", Country= "Mexico", Status= "Pending", OrderNotes= "Awaiting Processing | Stock Allocation", Freight= "3.25" },
                new { OrderID= 10260, CustomerName= "Henriette Pfalzheim", OrderedProducts= "Microwave Oven", OrderDate= "07-12-2026", Address= "Mehrheimerstr. 369, Köln 50739", Country= "Germany", Status= "Delivered", OrderNotes= "Inspection Passed | Customer Approved", Freight= "55.09" },
                new { OrderID= 10261, CustomerName= "Bernardo Batista", OrderedProducts= "Coffee Maker Machine", OrderDate= "07-15-2026", Address= "Rua da Panificadora, 12, Rio de Janeiro 2389673", Country= "Brazil", Status= "Shipped", OrderNotes= "Order Packed | Carrier Assigned", Freight= "3.05" },
                new { OrderID= 10262, CustomerName= "Paula Wilson", OrderedProducts= "Gaming Console", OrderDate= "07-08-2026", Address= "101 4th Street, San Francisco, Albuquerque 87110", Country= "USA", Status= "Delivered", OrderNotes= "Delivered Successfully | Signature Captured", Freight= "48.29" }
            };
            ViewData["orderDetails"] = orderDetails;
            return View();
        }
    }
}