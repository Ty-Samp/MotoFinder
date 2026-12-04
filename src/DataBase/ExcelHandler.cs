using System;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using MudBlazor;
using static MudBlazor.CategoryTypes;

namespace MyApplication.DataBase
{
    public class ExcelHandler
    {
        private string _filePath;

        public ExcelHandler()
        {
            try
            {
                _filePath = @"C:\Users\tsamp\OneDrive - Faith Technologies Inc\Documents\DataBases\MotorcycleDatabase.xlsx";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading Excel File: " + ex.Message);
            }
        }

        public void UpdateCell(string cellAddress, object newValue)
        {
            try
            {
                using (var workbook = new XLWorkbook(_filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    worksheet.Cell(cellAddress).Value = newValue?.ToString() ?? "";
                    workbook.Save();
                    Console.WriteLine($"Cell {cellAddress} updated to '{newValue}'.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating Excel file: " + ex.Message);
            }
        }

        public List<string> ReadRow(int row)
        {
            if (row < 1) return new List<string> { "Invalid row number" };

            try
            {
                var RowValues = new List<string>();
                using (var workbook = new XLWorkbook(_filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    for (int i = 1; i <= 20; i++)
                    {
                        RowValues.Add(worksheet.Cell(row, i).Value.ToString());
                    }
                }
                return RowValues;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Reading Excel File Row: " + ex.Message);
                return new List<string> { "Error reading Excel row" };
            }
        }

        public List<string> ReadCol(int col)
        {
            if (col < 1) return new List<string> { "Invalid row number" };

            try
            {
                var ColValues = new List<string>();
                if (col == 2) ColValues.Add("");
                using (var workbook = new XLWorkbook(_filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    for (int i = 2; i <= 61; i++)
                    {
                        ColValues.Add(worksheet.Cell(i, col).Value.ToString());
                    }
                }
                return ColValues;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Reading Excel File Column: " + ex.Message);
                return new List<string> { "" };
            }
        }
        public string ReadCell(string cellAddress)
        {
            try
            {
                using (var workbook = new XLWorkbook(_filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    var value = worksheet.Cell(cellAddress).Value;
                    return value.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Reading Excel File Cell: " + ex.Message);
                return "";
            }
        }
    }
}
