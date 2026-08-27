using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Reader.Excel
{
    public interface IExcelReader
    {

        string GetCellValue(string filePath, string sheetName , string cellAddress);
        int GetRowCount(string filePath, string sheetName);
        int GetColumnCount(string filePath, string sheetName);
        List<string> GetWorksheetNames(string filePath);
    }
}
