using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Pdf;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Packaging;
using System.Linq;

namespace CMM
{
    public class CMM_CSVFile
    {
       
        public string excelData = "";
        public string FullPath = "";
        public string FileName = "";

        public int pageID = 0;

        public CMM_CSVFile(){}
        /*************************************************************************/
        public void Initialize(int pageID, bool intranetUserID = true, int userID = 0)
        {
           
        
            if (intranetUserID)
            {
                userID = CMM.Functions.IntranetUserID();
            }
            else
            {
                if (userID == 0)
                {
                    userID = pageID;
                }
            }

           
            this.FileName = "excel_" + pageID + "_" + userID + ".csv";

            this.FullPath = Globals.ClientSaveAsPath();
            this.FullPath += userID + "\\";
            Functions.DirectoryCreate(this.FullPath);

            this.FullPath += this.FileName;
            this.pageID = pageID;

            using (FileStream fs = new FileStream(this.FullPath, FileMode.Create))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine("");
            }

            this.FileName = userID + "/" + this.FileName;

        }
        public void Initialize(string fileName, string folder = "")
        {
            this.FileName = fileName;

            if (string.IsNullOrEmpty(folder))
            {
                folder = Globals.ClientSaveAsPath();
            }

            this.FullPath = folder + this.FileName;

            using (FileStream fs = new FileStream(this.FullPath, FileMode.Create))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.Write("");
            }
        }
        public void OpenFile(string fileName, string folder = "")
        {
            this.FileName = fileName;

            if (string.IsNullOrEmpty(folder))
            {
                folder = Globals.ClientSaveAsPath();
            }

            this.FullPath = folder + this.FileName;

            using (FileStream fs = new FileStream(this.FullPath, FileMode.Append,FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.Write("");
            }
        }
        /*************************************************************************/

        public void AppendNoQuotes(object writeData, bool lastColumn = false)
        {
            string write = writeData.ToString();

            
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(excelData).Append(write);
            excelData = sb.ToString();

            if (lastColumn)
            {
                this.WriteToFile();
                excelData = "";
            }

        }
        public void Append(object writeData, bool lastColumn = false, string delimter = ",", bool createNewLine = false, bool replaceComma = true)
        {
            string write = writeData.ToString();

            write = Functions.cmm_cstr(write);

            if ((delimter == ",") & (replaceComma))
            {
                write = Functions.cmm_replace(write, ",", " ");
            }

            if (delimter == "tab")
            {
                delimter = "\t";
            }

            if (delimter == "none")
            {
                delimter = "";

            }

            
            write = CMM.Functions.cmm_replace(write, "\r", "|");
            write = CMM.Functions.cmm_replace(write, "\n", "|");
            write = CMM.Functions.cmm_replace(write, "<br/>", "|");
            write = CMM.Functions.cmm_replace(write, "<br>", "|");

            if (createNewLine)
            {
                write = CMM.Functions.cmm_replace(write, delimter, System.Environment.NewLine);
            }

            write = CMM.Functions.CleanString(write);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();


            if (!string.IsNullOrEmpty(delimter))
            {
                sb.Append(excelData).Append("\"" + write + "\"" + delimter);
            }
            else
            {
                sb.Append(excelData).Append("\"" + write + "\"");
            }
            excelData = sb.ToString();
           
            if (lastColumn)
            {
                this.WriteToFile();
                excelData = "";
            }

        }
        public void WriteToFile()
        {
            using (FileStream fs = new FileStream(this.FullPath, FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(this.excelData);
                excelData = "";
                sw.Close();
            }
           
        }
    
    }



}

  