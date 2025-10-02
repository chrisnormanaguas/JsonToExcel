using System;
using System.Data;
using System.IO;
using Newtonsoft.Json.Linq;
using ClosedXML.Excel;

namespace JsonToExcel
{
    public class JsonExcelConverter
    {
        public event Action<int, int, string>? ProgressChanged;
        public event Action<string>? LogMessage;
        public event Action<string?>? Completed;

        public void ConvertFolder(string rootFolder, string outputFile)
        {
            var jsonFiles = Directory.GetFiles(rootFolder, "*.json");
            int processedFiles = 0;

            DataTable? masterTable = null;

            using (var workbook = new XLWorkbook())
            {
                foreach (string jsonFile in jsonFiles)
                {
                    processedFiles++;

                    try
                    {
                        string jsonText = File.ReadAllText(jsonFile).Trim();
                        if (string.IsNullOrWhiteSpace(jsonText)) continue;

                        // Wrap single object in array
                        if (jsonText.StartsWith("{"))
                            jsonText = "[" + jsonText + "]";

                        var jArray = JArray.Parse(jsonText);

                        DataTable dt = new();

                        // Build columns dynamically
                        foreach (var obj in jArray.Children<JObject>())
                        {
                            foreach (var prop in obj.Properties())
                            {
                                if (!dt.Columns.Contains(prop.Name))
                                    dt.Columns.Add(prop.Name, typeof(string));
                            }
                        }

                        // Fill rows
                        foreach (var obj in jArray.Children<JObject>())
                        {
                            var row = dt.NewRow();
                            foreach (var prop in obj.Properties())
                                row[prop.Name] = prop.Value?.ToString() ?? "";
                            dt.Rows.Add(row);
                        }

                        if (dt.Rows.Count > 0)
                        {
                            masterTable ??= dt.Clone();

                            foreach (DataRow row in dt.Rows)
                                masterTable.ImportRow(row);

                            LogMessage?.Invoke($"{processedFiles}: Added {Path.GetFileName(jsonFile)} ({dt.Rows.Count} rows)");
                        }
                        else
                        {
                            LogMessage?.Invoke($"{processedFiles}: Skipped {Path.GetFileName(jsonFile)} (no rows found).");
                        }
                    }
                    catch (Exception exFile)
                    {
                        LogMessage?.Invoke($"{processedFiles}: Error in {Path.GetFileName(jsonFile)}: {exFile.Message}");
                    }

                    ProgressChanged?.Invoke(processedFiles, jsonFiles.Length, $"Processed {processedFiles}/{jsonFiles.Length} files");
                }

                if (masterTable != null && masterTable.Rows.Count > 0)
                {
                    var ws = workbook.Worksheets.Add(masterTable, "AllData");

                    int totalRows = masterTable.Rows.Count;
                    for (int i = 0; i < totalRows; i++)
                    {
                        if (i % 1000 == 0)
                        {
                            ProgressChanged?.Invoke(i, totalRows, $"Writing {i:N0}/{totalRows:N0} rows...");
                        }
                    }

                    ws.Columns().AdjustToContents(1, 500);

                    workbook.SaveAs(outputFile);
                    LogMessage?.Invoke($"Saved {outputFile}");
                    Completed?.Invoke(outputFile);
                }
                else
                {
                    LogMessage?.Invoke("No valid JSON files found.");
                    Completed?.Invoke(null);
                }
            }
        }
    }
}
