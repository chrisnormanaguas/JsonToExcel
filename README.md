# Json To Excel Converter

A lightweight Windows desktop application (WinForms, .NET 8) that converts multiple `.json` files into a single consolidated Excel workbook.

## ✨ Features
- Batch convert `.json` files into Excel
- Merges all data into one sheet for easy analysis
- Handles inconsistent JSON schemas by treating all values as text for compatibility
- Progress bar and log window for real-time updates
- Option to open the output folder after conversion
- Portable build — runs as a single `.exe`, no installer required

## 🔧 Tech Stack
- [.NET 8 (WinForms)](https://dotnet.microsoft.com/)  
- [ClosedXML](https://github.com/ClosedXML/ClosedXML) for Excel generation  
- [Newtonsoft.Json](https://www.newtonsoft.com/json) for JSON parsing  

## 📂 Usage
1. Place your `.json` files in a folder.  
2. Run the app and select the folder.  
3. The app will generate an Excel file in a new folder called `ExcelOutputs` beside your JSON folder.  

Example:
```
MyJsonFiles/
   ├─ file1.json
   ├─ file2.json
   └─ file3.json

ExcelOutputs/
   └─ MyJsonFiles.xlsx
```

## 🚀 Building
To build from source:
```sh
git clone https://github.com/chrisnormanaguas/JsonToExcel.git
cd JsonToExcel
dotnet build
```

To publish as a **portable single .exe** (no installer):
```sh
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 📸 Screenshots
---
![Json File 1](sample/text1.png "Json File 1")

---
![Json File 2](sample/text2.png "Json File 2")

---
![Json File 3](sample/text3.png "Json File 3")

---
![Converted Successful](sample/app.png "Converted Successful")

---
![Excel File Output](sample/excel.png "Excel File Output")
