using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace EJ2CoreSampleBrowser.Helpers
{
    public static class SpreadsheetUploadValidator
    {
        private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".xls",
            ".xlsx",
            ".xlsm",
            ".xlsb",
            ".csv"
        };

        public static bool TryGetValidatedFile(IFormCollection openRequest, out IFormFile file, out string errorMessage)
        {
            file = null;
            errorMessage = string.Empty;
            if (openRequest == null || openRequest.Files == null || openRequest.Files.Count == 0)
            {
                errorMessage = "No file was provided.";
                return false;
            }

            file = openRequest.Files[0];

            if (file == null || file.Length == 0)
            {
                errorMessage = "Uploaded file is empty.";
                file = null;
                return false;
            }

            string fileName = Path.GetFileName(file.FileName ?? string.Empty);
            string extension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            {
                errorMessage = "Only .xls, .xlsx, .xlsm, .xlsb, and .csv files are allowed.";
                file = null;
                return false;
            }

            return true;
        }
    }
}