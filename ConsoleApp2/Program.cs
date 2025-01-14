using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string query = "";
            var xlsxpath = "C:\\Users\\pam_lp_3\\source\\repos\\Selfcare\\ConsoleApp2\\Usage_postpaid numbers oct and Nov 2024.xlsx";
            DataSet ds = ConvertExcelToDataSet(xlsxpath);
            for (int i = 0; i < ds.Tables.Count; i++) {

            var Number=ds.Tables[i].TableName;

                var ListofData = ConvertToClassList(ds.Tables[i]);

               var result= ListofData.GroupBy(x => DateTimeConverter(x.StartingOfChDate).Date).Select(g => new MyDataConverted
               {
                    StartingOfChDate = DateTimeConverter(g.FirstOrDefault().StartingOfChDate).Date,
                    UsedQuota = g.Select(x=> long.Parse(x.UsedQuota)).Sum()
                }).ToList();

                query += $@"-- insert for number {Number}
                        ";

                foreach (var item in result)
                {
                    query += $@"INSERT INTO DailyDataCustomerConsumtion VALUES ('{item.StartingOfChDate.ToString("yyyy-MM-dd")}', '{Number}', '{item.UsedQuota}', 0.000,102,0.000,'VM_Postpaid_Data');
                            ";

                }
            }
        }
        static DataSet ConvertExcelToDataSet(string filePath)
        {
            // Ensure EPPlus license context is set
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            DataSet dataSet = new DataSet();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                foreach (var worksheet in package.Workbook.Worksheets)
                {
                    DataTable dataTable = new DataTable(worksheet.Name);

                    // Read the header row (assumes first row contains headers)
                    if (worksheet.Dimension != null)
                    {
                        for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                        {
                            dataTable.Columns.Add(worksheet.Cells[1, col].Text);
                        }

                        // Read the remaining rows
                        for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                        {
                            DataRow dataRow = dataTable.NewRow();
                            for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                            {
                                dataRow[col - 1] = worksheet.Cells[row, col].Text;
                            }
                            dataTable.Rows.Add(dataRow);
                        }

                        // Add DataTable to DataSet
                        dataSet.Tables.Add(dataTable);

                    }
                }
            }

                return dataSet;
        }
        public static DateTime DateTimeConverter(string date)
        {
            string[] formats = {
            "MM/dd/yyyy h:mm:ss tt",
            "dd/MM/yyyy h:mm:ss tt",
            "MM/dd/yyyy HH:mm:ss",
            "dd/MM/yyyy HH:mm:ss" ,
            "d/M/yyyy hh:mm",
            "d/MM/yy H:mm"

        };

          
                if (DateTime.TryParseExact(date, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                return parsedDate;
                }
                else
                {
                return new DateTime();
                }
            
        }
        static List<MyData> ConvertToClassList(DataTable dataTable)
        {
            return dataTable.AsEnumerable()
                            .Select(row => new MyData
                            {
                                StartingOfChDate = row.Field<string>("STARTING_OF_CH_DATE"),
                                UsedQuota = row.Field<string>("USEDQUOTA")
                            })
                            .ToList();
        }
        public class MyData
        {
            public string StartingOfChDate { get; set; }
            public string UsedQuota { get; set; }
        }

        public class MyDataConverted
        {
            public DateTime StartingOfChDate { get; set; }
            public long UsedQuota { get; set; }
        }
    }
}
