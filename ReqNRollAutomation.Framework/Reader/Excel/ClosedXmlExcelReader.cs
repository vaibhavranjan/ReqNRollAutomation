using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ReqNRollAutomation.Framework.Reader.Excel;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Reader.Excel
{
    public class ClosedXmlExcelReader : IExcelReader
    {

        public string GetCellValue(string filePath, string sheetName, string cellAddress)
        {            
            var wb = new XLWorkbook(filePath);            
            var ws = wb.Worksheet(sheetName);
            return ws.Cell(cellAddress).GetString();
        }

        public int GetColumnCount(string filePath, string sheetName)
        {
            var wb = new XLWorkbook(filePath);

            var ws = wb.Worksheet(sheetName);
            return ws.LastColumnUsed()?.ColumnNumber() ?? 0;
        }

        public int GetRowCount(string filePath, string sheetName)
        {
            var wb = new XLWorkbook(filePath);

            var ws = wb.Worksheet(sheetName);
            return ws.LastRowUsed()?.RowNumber() ?? 0;
        }

        public List<string> GetWorksheetNames(string filePath)
        {
            using var wb = new XLWorkbook(filePath);

            return wb.Worksheets
                .Select(ws => ws.Name)
                .ToList();
        }

        public bool SheetExists(string filePath,string sheetName)
        {
            using var wb = new XLWorkbook(filePath);

            return wb.Worksheets.Any(ws => ws.Name.Equals(sheetName,StringComparison.OrdinalIgnoreCase));
        }

        public Dictionary<string, string> GetARow(string filePath, string sheetName, int rowNumber)
        {
            var wb = new XLWorkbook(filePath);

            var ws = wb.Worksheet(sheetName);
            var row = ws.Row(rowNumber);

            return row.Cells()
                .ToDictionary(cell => cell.Address.ToString(), cell => cell.GetString());
        }

        public int FindRow(string filePath, string sheetName,string columnName, string cellValue)
        {
            var wb = new XLWorkbook(filePath);

            var ws = wb.Worksheet(sheetName);
            var headerRow = ws.FirstRowUsed();

            if (headerRow == null)
            {
                throw new InvalidOperationException(
                    $"Worksheet '{sheetName}' is empty.");
            }

            var column = headerRow.CellsUsed().FirstOrDefault(Cell => Cell.GetString().Equals(columnName, StringComparison.OrdinalIgnoreCase));
            if (column == null)
            {
                throw new InvalidOperationException(
                    $"Column '{columnName}' not found in worksheet '{sheetName}'.");
            }

            int columnNumber = column.Address.ColumnNumber;

            // Search the column for the requested value
            foreach (var row in ws.RowsUsed().Skip(1))
            {
                var cell_Value = row.Cell(columnNumber).GetString();

                if (cell_Value.Equals(
                        cellValue,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return row.RowNumber();
                }
            }

            return -1;
        }

        public Dictionary<string, int> GetRowAndColumn(string filePath, string sheetName, string value)
        {
            Dictionary<string, int> data = new Dictionary<string, int>();
            var wb = new XLWorkbook(filePath);
            var ws = wb.Worksheet(sheetName);

            foreach(var column in ws.Columns())
            {
                foreach(var row in ws.Rows())
                {
                    if (row.Cell(column.ColumnNumber()).GetString().Equals(value, StringComparison.OrdinalIgnoreCase))
                    {
                        data.Add("RowNumber", row.RowNumber());
                        data.Add("ColumnNumber", column.ColumnNumber());
                        return data;
                    }
                }
            }

            return data;
        }

        public Dictionary<string, int> GetTheRowAndColumnNumber(string filePath, string sheetName, string value)
        {
            Dictionary<string, int> data = new Dictionary<string, int>();
            var wb = new XLWorkbook(filePath);
            var ws = wb.Worksheet(sheetName);

            foreach (var cell in ws.CellsUsed())
            {
                if (cell.GetString().Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    data.Add("RowNumber", cell.Address.RowNumber);
                    data.Add("ColumnNumber", cell.Address.ColumnNumber);
                    return data;
                }
            }

            throw new InvalidOperationException("Value not found.");
        }
    }
}