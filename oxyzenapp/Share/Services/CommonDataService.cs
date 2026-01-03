using grapevine.io;
using Newtonsoft.Json;
using oxyzenapp.Helpers;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace oxyzenapp.Share.Services
{
    public class CommonDataService
    {
        private ConnnectionMaster con = new ConnnectionMaster();

        public class UI_ACTION_RESULT
        {
            public Dictionary<string, object> result { get; set; }  // Now a dictionary directly
            public List<string> errors { get; set; }

            public UI_ACTION_RESULT()
            {
                result = new Dictionary<string, object>();
                errors = new List<string>();
            }
        }

        private string ToCamelCase(string input)
        {
            // Convert snake_case or SCREAMING_SNAKE_CASE to PascalCase
            var parts = input.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(p => char.ToUpperInvariant(p[0]) + p.Substring(1).ToLowerInvariant());

            string pascal = string.Join("", parts);
            return char.ToLowerInvariant(pascal[0]) + pascal.Substring(1);
        }
        public Dictionary<string, object> ConvertDataSetToDictionary(DataSet dataSet)
        {
            var result = new Dictionary<string, object>();
            int tableIndex = 1;

            foreach (DataTable table in dataSet.Tables)
            {
                var tableList = new List<Dictionary<string, object>>();

                foreach (DataRow row in table.Rows)
                {
                    var dict = new Dictionary<string, object>();

                    foreach (DataColumn column in table.Columns)
                    {
                        var value = row[column];
                        var finalValue = value == DBNull.Value
                            ? null
                            : value is DateTime dt
                                ? dt.ToString("o")
                                : value;

                        string originalKey = column.ColumnName;
                        string camelKey = ToCamelCase(originalKey);

                        //dict[originalKey] = finalValue;
                        if (!dict.ContainsKey(camelKey))
                        {
                            dict[camelKey] = finalValue;
                        }
                    }

                    tableList.Add(dict);
                }

             //   string tableKey = !string.IsNullOrWhiteSpace(table.TableName) ? table.TableName : $"dataset{tableIndex}";
                string tableKey =  $"dataset{tableIndex}";
                result[tableKey] = tableList;
                tableIndex++;
            }

            return result;
        }

        public UI_ACTION_RESULT GetDataResult(string sqlQuery)
        {
            var data = new UI_ACTION_RESULT();

            if (!string.IsNullOrWhiteSpace(sqlQuery))
            {
                try
                {
                    DataSet dataSet = con.GetRecordWithDataset(sqlQuery);
                    var tableData = ConvertDataSetToDictionary(dataSet);
                    data.result = tableData;  // Assign directly
                }
                catch (Exception ex)
                {
                    data.errors.Add($"An error occurred: {ex.Message}");
                }
            }
            else
            {
                data.errors.Add("Invalid SQL query provided.");
            }

            return data;
        }
        public DataSet DataInDataSet(string Sqlquery)
        {
            DataSet ds = con.GetRecordWithDataset(Sqlquery);
            return ds;
        }
        public string stringToHtmlString(string html)
        {
            if (string.IsNullOrEmpty(html) == false)
            {
                String quot = "'";
                //string quot = new string(chars);
                html = html.Replace("&quot;", quot);
                html = html.Replace("&#39;", "'");
                html = html.Replace("&lt;", "<");
                html = html.Replace("&gt;", ">");
                html = html.Replace("&amp;", "&");
            }
            else
            {
                html = null;
            }

            return html;

        }
        public string FormatDate(string date, bool forceFirstDay = false, string outputFormat = "MM-dd-yyyy")
        {
            if (DateTime.TryParse(date, out DateTime d))
            {
                // If you want the date forced to 01
                if (forceFirstDay)
                    d = new DateTime(d.Year, d.Month, 1);

                return d.ToString(outputFormat);
            }

            return "";
        }
        /* public JsonResult DataInJson(string Sqlquery)
       {
           UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
           if (string.IsNullOrEmpty(Sqlquery) == false)
           {
               DataSet ds = con.GetRecordWithDataset(Sqlquery);
               var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
               actionResult.result.Add(jsondata);
               var result = new { ActionResult = actionResult };
               return Json(result, JsonRequestBehavior.AllowGet);
           }
           else { return Json(null, JsonRequestBehavior.AllowGet); }
       }*/
    }
}
