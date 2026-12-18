
 

using System.Drawing;
using System.IO;
using System;
using GrapeCity.Documents.Pdf;
using GrapeCity.Documents.Text;

namespace CMM
{
    public class CMMPDF
    {

        /*************************************************************************/
        //   V2 private string GrapeCityLicenseKey = "Critical Mass Media,157897626891848#A0mTuiojIklkI1pjIEJCLi4TPRBzTrITb6pFWBl7L03EdwkTV8w4N5czYP9WOXJGROF6NFFVMaBjWyVEMll4ZzYGNDBzdQJEVoRDS6FVNPxERuR7LvZEdCRXY4QzdQB5L6EkNaZkZ7QmI0IyUiwSM9QjMyEzMxMTM0IicfJye&Qf35VfikDS7IjI0IyQiwiIyYFI4VmTuACblNGeFBicvZGI49WZtV7YvREIDdkI0IiTis7W0ICZyBlIsICMwADMzADIzITMwkTMwIjI0ICdyNkIsISYpRWZNByczFWTgwWYjlGdpJ7QiojIh94QiwiI8QDOxkDO6IjN7oDK3";
        //V3  private string GrapeCityLicenseKey = "Critical Mass Media,396152318677991#A0mzKiojIklkI1pjIEJCLi4TP7dEO0Nld7onbxc5aIlWbGJnTIJDW8YXY584RMl5RDJXW7pHZJVXb694U8FndwMnVhhWU9YHWvMzdvV4QIpXOBF7c8RjWjRmdL3SThp4ZwATNwNjWLFmI0IyUiwiM6YDMykjM4ETM0IicfJye&Qf35VfiIzVTllI0IyQiwiIzYHI4VmTuACblNGeFBicvZGI49WZtV7YvREIDdkI0IiTis7W0ICZyBlIsISMzQjM5ADIzETMxkTMwIjI0ICdyNkIsISYpRWZNByczFWTgwWYjlGdpJ7QiojIh94QiwiIxkTO7cjN8EzMymTu2";//
       // public const string GrapeCityLicenseKey = "Critical Mass Media,283478146579347#A0eV7Iy3mZgQnbl5Wdj3GRgM4RiojIOJyebpjIkJHUiwiI5IDNxQDMgQTMyEDMyAjMiojI4J7QiwiIhlGZl5EIzNXYNBCbhNWa4lmcDJiOiEmTDJCLicDNzkzN5YDNxgzN4MDOyIiOiQWSisnOiQkIsISP3ElWlFWTtVTNHR5Ns34U5MzYFhHNBlTMmVmbCZ6K8tUSJZkdwoEbUJFT5czV0RTV5oGZw5UdEdGa5d4LXFmcDlEOXdTRoN4al36QYxEVjlTY5kVMDtERiojITJCL5UDNycjMzcTN0IicfJye35XX3JSTygTWiojIDJCLiQjdgQXZO9CIsV6Y8VEIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nITdVTTJiOiMkIsICN6BCdl9kLgcmbpdWYtlEIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nIIN5VRJiOiMkIsICN6BCdl9kLgYGZQBicvZGI49WZtV7YvREIDdkI0IiTisHL3JCNCF5SiojIDJCLiQjdgQXZO9CIkJ7bXBicvZGI49WZtV7YvREIDdkI0IiTisHL3JSRMdERiojIDJCLiQjdgEmdhpEI3VSY";
        public const string GrapeCityLicenseKey = "Critical Mass Media,225784579335571#A0JpBIkJHUiwiI9EjN5QDMgITMyEDNyAjMiojI4J7QiwiIhlGZl5EIzNXYNBCbhNWa4lmcDJiOiEmTDJCLiEzN5UzMzkzN5QDO7UjMyIiOiQWSisnOiQkIsISP3EFZ5MUczE4a5R7KCZHRUFVePxEMFJ5ajRkYL3iMtpFZsNjRsFWaOdjbvhmZ7cnbvgGOH5EMrgXYxpmarhDVTFTRIhzRoRDNilUMJVTM6NWSjV4crkESiojITJCLwITOyMDO7UTN0IicfJye#4Xfd5nII94UaJiOiMkIsICO6BCdl9kLgcmbpdWYtlEIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nIEB5QYJiOiMkIsICO6BCdl9kLgQmcvdFIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nI6gkWUJiOiMkIsICO6BCdl9kLgYGZQBicvZGI49WZtV7YvREIDdkI0IiTisHL3JyMEhVTiojIDJCLigjdgQXZO9CIsV6Y8VEIy3mZgQnbl5Wdj3GRgM4RiojIYJoe";
        /*************************************************************************/

        //public GcPdfDocument() CMMPDFDocument;
        public string SaveFileName = "";
        public string WebLink = "";

        public CMMPDF()
        {
            //this.CMMPDFDocument = new GcPdfDocument(GrapeCityLicenseKey);        
        }
        

        public static void DionTest(string pdfText)
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();

            // Create a new PDF document:
            GcPdfDocument doc = new GcPdfDocument(licenseKey);              
            // Add a page, get its graphics:
            GcPdfGraphics g = doc.NewPage().Graphics;
            // Render a string into the page:
            g.DrawString("Hello, World!",
                // Use a standard font (the 14 standard PDF fonts are built into DsPdf
                // and are always available):
                new TextFormat() { Font = StandardFonts.Times, FontSize = 12 },
                // DsPdf page coordinates start at top left corner, using 72 dpi by default:
                new PointF(72, 72));
            // Save the PDF:

            string filePath = CMM.Globals.ClientSaveAsPath() + "36353\\HellowWorld2.PDF";
            doc.Save(filePath);




        }
    }
}
