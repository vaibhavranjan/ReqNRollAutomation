using System;
using System.Collections.Generic;
using System.Text;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ReqNRollAutomation.Framework.Reader.Excel;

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
    }
}
