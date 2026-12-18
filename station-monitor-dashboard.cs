using GrapeCity.Documents.Pdf.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class StationMonitorDashboard
    {

       public static void AddToDashboard()
        {
            string fileName = "StationMonitorDashboard.xslx";

            string processingFolder = Globals.ClientSaveAsPath() + "36353\\";

            string fullFileName = processingFolder + fileName;

            //open the file
            CMM.CMMExcel cmmExcel = new CMMExcel();
            cmmExcel.OpenFile(fullFileName, true);

            

        }
    }
}
