

using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Layout;
using GrapeCity.Documents.Pdf.Annotations;
using GrapeCity.Documents.Text;
using GrapeCity.Documents.Word;
using GrapeCity.Documents.Word.Layout;
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography.X509Certificates;

namespace CMM
{

    public class CMMWord
    {
        public const string WORD_DEFAULT_STYLE_NAME = "CMM_WORD_STANDARD";

        /************************************************************************/
        /* VARIABLES
        /************************************************************************/
        #region
        public GcWordDocument CMMWordDocument;
        public GrapeCity.Documents.Word.Section CMMCurrentSection = null;
        public GrapeCity.Documents.Word.Paragraph CMMCurrentParagraph = null;

        public int DefaultFontID = CMM.AdminFont.FONT_CENTURY_GOTHIC;
        public string SaveFileName = "";
        public string PDFSaveFileName = "";

        public CMM.AdminDocumentStyle[] AdminDocumentStyleList = new CMM.AdminDocumentStyle[0];
        public CMM.AdminHTMLConversion[] AdminHTMLConversionList = new AdminHTMLConversion[0];

        #endregion
        /************************************************************************/

        /************************************************************************/
        /* INITIALIZERS
        /************************************************************************/
        #region

        public CMMWord(string fileName)
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            this.CMMWordDocument = new GcWordDocument(licenseKey);
            this.SaveFileName = fileName;
            this.LoadDocumentStyles();
            this.LoadHTMLConversionList();
            this.SetCurrentSection();
            this.SetOrientation();
            this.SetMargins();
            this.SetZoom(75);
            this.AddDefaultStyles();
        }
        #endregion
        /************************************************************************/

        /*************************************************************************/
        /* LOAD DOCUMENT STYLE/HTLM CONVERSION OPTIONS */
        /*************************************************************************/
        #region
        public void LoadDocumentStyles()
        {
            this.AdminDocumentStyleList = CMM.AdminDocumentStyle.List();
        }
        public void UpdateDocumentStyles()
        {
            for (int counter = 0; counter < this.AdminDocumentStyleList.Length; counter++)
            {
                CMM.AdminDocumentStyle adminDocumentStyle = this.AdminDocumentStyleList[counter];
                if (adminDocumentStyle.ReportUsed)
                {
                    //load a new one in case it was used in another report
                    adminDocumentStyle = new AdminDocumentStyle(adminDocumentStyle.AdminDocumentStyleID);
                    int timesUsed = adminDocumentStyle.TimesUsed;
                    timesUsed++;
                    adminDocumentStyle.Update("TimesUsed", timesUsed);
                    adminDocumentStyle.Update("LastUsed", "getdate()");
                }

            }
        }
        public void LoadHTMLConversionList()
        {
            this.AdminHTMLConversionList = CMM.AdminHTMLConversion.List();
            this.AdminHTMLConversionList = Array.FindAll(this.AdminHTMLConversionList, x => x.WordConversion == true);

        }
        #endregion

        /************************************************************************/
        /* STYLES */
        /************************************************************************/
        #region
        public string SetStyleName(string styleName = "")
        {
            //this makes sure that we have at least the standard style
            if (string.IsNullOrEmpty(styleName))
            {
                styleName = WORD_DEFAULT_STYLE_NAME;
            }
             return styleName;
        }
        public void AddDefaultStyles(int fontStyleID = 1)
        {
            this.AddStyle("CMM_WORD_TITLE", fontStyleID);
            this.AddStyle(WORD_DEFAULT_STYLE_NAME, fontStyleID);
        }
        public void AddStyle(string styleName, int fontStyleID = 1)
        {
            CMM.CMMWord.Styles.CreateStyle(this.CMMWordDocument, styleName, fontStyleID);
        }
        #endregion
        /************************************************************************/

        /************************************************************************/
        /* Additional Options */
        /************************************************************************/
        #region
        public void SetZoom(int zoomPercentage = 100)
        {
            this.CMMWordDocument.Settings.ViewOptions.Zoom = zoomPercentage;
                
        }
        public void SetCurrentSection()
        {
            this.CMMCurrentSection = this.CMMWordDocument.Body.Sections.Last;

        }
        public void NewParagraph(int indentCount = 0)
        {
            this.CMMCurrentParagraph = this.CMMWordDocument.Body.Sections.First.GetRange().Paragraphs.Add();

            Paragraph paragraph = this.CMMCurrentParagraph;
            paragraph.Format.Alignment = GrapeCity.Documents.Word.ParagraphAlignment.Left;

            if (indentCount > 0)
            {
                int indentValue = indentCount * 20;
                paragraph.Format.Indentation.LeftIndent = indentValue;
            }
        }
        public void SetOrientation()
        {
            Section section = this.CMMCurrentSection;

            section.PageSetup.Size.Orientation = GrapeCity.Documents.Word.PageOrientation.Portrait;
            section.PageSetup.Size.PaperSize = GrapeCity.Documents.Word.PaperSize.PaperLetter;
        }
        public void SetMargins()
        {
            Section section = this.CMMCurrentSection;

            // Change default margins
            section.PageSetup.Margin.Left = section.PageSetup.Margin.Right = 25;
            section.PageSetup.Margin.Top = section.PageSetup.Margin.Bottom = 25;

        }
        public void SetNewSection()
        {


        }
        public void Save(bool convertToPDF=false)
        {
            this.CMMWordDocument.Save(this.SaveFileName);

            if (convertToPDF)
            {
                this.ConvertToPDF();
            }
        }
        public void ConvertToPDF()
        {
            GcWordDocument wordDocument = this.CMMWordDocument;
            string fullPath = this.SaveFileName;


            FileInfo fileInfo = new FileInfo(fullPath);

            string pdfFileName = fileInfo.Name;
            Functions.FileRemove(pdfFileName);

            pdfFileName = Functions.cmm_replace(pdfFileName, fileInfo.Extension, ".pdf");

            string fullPDFPath = fileInfo.Directory + "\\" + pdfFileName;
            this.PDFSaveFileName = fullPDFPath;

            using (var layout = new GcWordLayout(wordDocument))
            {
                // Define PDF output settings
                PdfOutputSettings pdfOutputSettings = new PdfOutputSettings();

                // Control compression level for the PDF file
                pdfOutputSettings.CompressionLevel = CompressionLevel.Fastest;

                // Export the document as a PDF file
                layout.SaveAsPdf(fullPDFPath, null, pdfOutputSettings);
            }


        }
        public void LinBreak()
        {
            Paragraph paragraph = this.CMMCurrentParagraph;
            var run = paragraph.AddRun();
            run.AddText("\n");
        }
        #endregion

        /************************************************************************/
        /* MASTER WRITE OPTIONS
        /************************************************************************/
        #region
        public void WriteText(string writeText, string styleName = "", bool newParagraph = false, int indentValue = 0)
        {
            /************************************************************************/
            //This is the master WRITER, all other options should use this in 
            //som way to write the data.
            /************************************************************************/

            /************************************************************************/
            //make sure we have a valid styleName
            /************************************************************************/
            styleName = this.SetStyleName(styleName);

            /************************************************************************/
            //make sure that the style is added to the document
            /************************************************************************/
            this.AddStyle(styleName);

            /************************************************************************/
            //get the word setup, to clean, and make sure that all the BOLD/UNDERLINE/ITALICS are 
            //set properly
            /************************************************************************/
            CMMWord.TextSetup textList = CMMWord.TextSetup.ProcessText(this, writeText, styleName);

            /************************************************************************/
            //if we want to make a new paragraph
            /************************************************************************/
            if (newParagraph)
            {
                this.NewParagraph(indentValue);
            }

            /************************************************************************/
            //now write out all the text that we have created
            /************************************************************************/
            this.WriteText(textList, styleName);
        }
        public void WriteText(CMMWord.TextSetup textSetup, string styleName)
        {
            /************************************************************************/
            //make sure we have a good stylName
            /************************************************************************/
            styleName = this.SetStyleName(styleName);

            /************************************************************************/
            //if we don't have a new TEXT SETUP then we have reached the end of
            //our recursiveness, and time to write out the information
            /************************************************************************/
            if (textSetup.FrontTextSetup == null)
            {
                string writeValue = textSetup.TextWrite;
                string newStyleName = styleName;

                /*********************************************************/
                //if we have something to write
                /*********************************************************/
                if (!string.IsNullOrEmpty(writeValue))
                {
                    /*********************************************************/
                    //if it's got, bold, underline, or italics then we
                    //wan to add that to the new style name
                    /*********************************************************/
                    #region
                    if (textSetup.HasBold)
                    {
                        newStyleName += "_B";
                    }
                    if (textSetup.HasUnderline)
                    {
                        newStyleName += "_U";
                    }
                    if (textSetup.HasItalics)
                    {
                        newStyleName += "_I";
                    }
                    #endregion

                    /*********************************************************/
                    //let's see if this NEW style already exists in the document
                    /*********************************************************/
                    GrapeCity.Documents.Word.Style gcWordStyle = Styles.GetStyle(this.CMMWordDocument, newStyleName);

                    /*********************************************************/
                    //if it doesn't exists, then we want to create a new one
                    /*********************************************************/
                    if (gcWordStyle == null)
                    {
                        /*********************************************************/
                        /* FIND THE ORIGINAL STYLE, and then we will create  */
                        /* a new one based off that one */
                        /*********************************************************/
                        //CMM.CMMWord.Styles cmmStyle = new Styles();
                        CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle(styleName);
                        if (adminDocumentStyle.AdminDocumentStyleID > 0)
                        {

                            /*********************************************************/
                            //get the CMM Style
                            /*********************************************************/
                            //cmmStyle = CMM.CMMWord.Styles.CreateStyleFromDocumentStyle(adminDocumentStyle);

                            /*********************************************************/
                            //convert it to Word Documetn Style and add it to the document
                            /*********************************************************/
                            gcWordStyle = this.CMMWordDocument.Styles.Add(newStyleName, StyleType.Character);

                            //**********************************************************************
                            //based on the text setup Bold/Italic/Underline, update settings
                            //**********************************************************************
                            #region
                            gcWordStyle.Font.Bold = textSetup.HasBold;
                            gcWordStyle.Font.Italic = textSetup.HasItalics;
                            if (textSetup.HasUnderline)
                            {
                                gcWordStyle.Font.Underline = GrapeCity.Documents.Word.Underline.Single;
                            }
                            #endregion
                        }
                    }

                    /*********************************************************/
                    //we got the style so let's now write out some data
                    /*********************************************************/
                    #region
                    string[] writeValueArray = Functions.Split(writeValue, "{LB}");

                    /*********************************************************/
                    //get reference to the current paragraph
                    /*********************************************************/
                    Paragraph paragraph = this.CMMCurrentParagraph;

                    /*********************************************************/
                    //if the value is just a BLANK LINE, then do it
                    /*********************************************************/
                    if ((writeValue == "{LB}") && (writeValueArray.Length == 0))
                    {
                        /*********************************************************/
                        //get reference to the current paragraph
                        /*********************************************************/
                        var run = paragraph.AddRun("\n", gcWordStyle);
                    }
                    for (int arrayCounter = 0; arrayCounter < writeValueArray.Length; arrayCounter++)
                    {
                        string writeArrayValue = writeValueArray[arrayCounter];

                        if ((arrayCounter > 0) || (string.IsNullOrEmpty(writeArrayValue)))
                        {
                            /*********************************************************/
                            //get reference to the current paragraph
                            /*********************************************************/
                            var run = paragraph.AddRun("\n", gcWordStyle);
                        }

                        /*********************************************************/
                        //write out a paragraph, with the new style
                        /*********************************************************/
                        paragraph.AddRun(writeArrayValue, gcWordStyle);
                    }
                    
                    #endregion
                }

                /*********************************************************/
                //We are done, so we will return, and it will contineu
                //the recursivenewss
                /*********************************************************/
                return;
            }



            /*********************************************************/
            // let's do it for the rest of the text to write out
            /*********************************************************/
            WriteText(textSetup.FrontTextSetup, styleName);
            WriteText(textSetup.MiddleTextSetup, styleName);
            WriteText(textSetup.BackTextSetup, styleName);
        }
        #endregion

        /************************************************************************/
        /* SPECIFIC WRITE OPTIONS (LIKE TITLE, RADIO, CHECKBOX) */
        /************************************************************************/
        #region
        public void AddTitle(string writeTitle, string writeStyle = "")
        {
            /************************************************************************/
            //if we don't have a style, make it the default
            /************************************************************************/
            if (string.IsNullOrEmpty(writeStyle))
            {
                writeStyle = "CMM_WORD_TITLE";
            }

            /************************************************************************/
            //create new paragraph
            /************************************************************************/
            this.NewParagraph();

            /************************************************************************/
            //get the current paragraph and make it center
            /************************************************************************/
            Paragraph paragraph = this.CMMCurrentParagraph;
            paragraph.Format.Alignment = GrapeCity.Documents.Word.ParagraphAlignment.Center;

            /************************************************************************/
            //now right out the information
            /************************************************************************/
            WriteText(writeTitle, writeStyle);
        }
        public void WriteTextCheckBox(string writeText, string styleName = "", int imageSize = 5, int indentCount = 0)
        {
            //mak
            styleName = this.SetStyleName(styleName);
            
            Paragraph paragraph = this.CMMCurrentParagraph;



            var run = paragraph.AddRun();
            var shape = run.GetRange().Shapes.Add(imageSize, imageSize, GeometryType.Rectangle);


            //Set line format to solid
            shape.Line.Fill.Type = FillType.Solid;
            shape.Line.DashType = LineDashType.Solid;
            shape.Line.JoinType = LineJoinType.Round;
            shape.Line.Width = 1;

            //write the three spaces
            string writeSpaces = "&nbsp;&nbsp;&nbsp;";
            WriteText(writeSpaces, styleName);

            WriteText(writeText, styleName);

        }
        public void WriteTextRadioButton(string writeText, string styleName = "", int imageSize = 5, int indentCount = 0)
        {
            Paragraph paragraph = this.CMMCurrentParagraph;

            var run = paragraph.AddRun();
            var shape = run.GetRange().Shapes.Add(imageSize, imageSize, GeometryType.Ellipse);


            //Set line format to solid
            shape.Line.Fill.Type = FillType.Solid;
            shape.Line.DashType = LineDashType.Solid;
            shape.Line.JoinType = LineJoinType.Round;
            shape.Line.Width = 1;

            //write the three spaces
            string writeSpaces = "&nbsp;&nbsp;&nbsp;";
            WriteText(writeSpaces, styleName);

            //now write the correspoinding text
            WriteText(writeText, styleName);


        }
        #endregion




        /************************************************************************/
        /* TEST
        /************************************************************************/
        #region
        public static void DionTest()
        {
            string fileName = "DionWordTest.docx";
            
            string folderName = Globals.ClientSaveAsPath() + "36353\\DionTemp\\";
            Functions.DirectoryCreate(folderName);
            string fullPath = folderName + fileName;

            CMMWord cmmWord = new CMMWord(fullPath);

            string dionWrite = "<strong>I'm some before text</strong> <em><u><strong>This is a test</strong></u></em> and <u>I'm some underline</u> text";
            cmmWord.NewParagraph();
            cmmWord.WriteText(dionWrite);




            cmmWord.CMMWordDocument.Save(cmmWord.SaveFileName);
        }

        /*************************************************************************/
        //   TEST SEND EXCEL
        /*************************************************************************/
        public static void TestSendWord()
        {
            CMM.Personnel personnel = new Personnel(36353);

            string fileName = "DionWordTest" + CMM.Functions.DateTimeStamp(true) + ".docx";

            string folderName = Globals.ClientSaveAsPath() + "36353\\DionTemp\\";
            Functions.DirectoryCreate(folderName);
            string fullPath = folderName + fileName;

            CMMWord cmmWord = new CMMWord(fullPath);

            string dionWrite = "<strong>I'm some before text</strong> <em><u><strong>This is a test</strong></u></em> and <u>I'm some underline</u> text";
            cmmWord.NewParagraph();
            cmmWord.WriteText(dionWrite);
            cmmWord.CMMWordDocument.Save(cmmWord.SaveFileName);

            CMM.Email email = new Email(Email.INTRANET);
            //make updates to subject and message
            email.To = personnel.Email;
            email.Subject = "Test Word";
            email.Message = "File is attached";
            email.AttachmentLocation = fullPath;
            email.Send();


        }
        /*************************************************************************/

        #endregion
        /************************************************************************/

        public class Styles
        {
            /************************************************************************/
            /* GLOBALS */
            /************************************************************************/
            #region
            private const int HORIZONTAL_LEFT = 1;
            private const int HORIZONTAL_CENTER = 2;
            private const int HORIZONTAL_RIGHT = 3;
            #endregion

            /************************************************************************/
            /* VARIABLES */
            /************************************************************************/
            #region
            public int FontSize = 11;
            public bool FontBold = false;
            public bool FontItalics = false;
            public bool Underline = false;
            public System.Drawing.Color FontColor = System.Drawing.Color.FromArgb(0, 0, 0); //black
            #endregion

            /************************************************************************/
            /* Initializer */
            /************************************************************************/
            #region
            public Styles() { }
            #endregion

            /************************************************************************/
            /* OTHER FUNCTIONS */
            /************************************************************************/
            #region
            public static GrapeCity.Documents.Word.Style CreateStyle(GcWordDocument wordDocument, string styleName, int fontStyleID)
            {
                //**********************************************************************
                //initialize a word document style and other variables
                //**********************************************************************
                GrapeCity.Documents.Word.Style gcStyle = null;

                //**********************************************************************
                //make sure we have a valid style name
                //**********************************************************************
                if (string.IsNullOrEmpty(styleName))
                {
                    styleName = WORD_DEFAULT_STYLE_NAME;
                }

                //**********************************************************************
                //Mark Sure We havea valid font name
                //**********************************************************************
                if (fontStyleID == 0)
                {
                    fontStyleID = CMM.AdminFont.FONT_CENTURY_GOTHIC;
                }

                //**********************************************************************
                //see if the style already exists, if so, return it
                //**********************************************************************
                #region
                for (int counter = 0; counter < wordDocument.Styles.Count; counter++)
                {
                    GrapeCity.Documents.Word.Style checkStyle = wordDocument.Styles[counter];
                    string checkStyleName = checkStyle.Name;

                    if (checkStyleName == styleName)
                    {
                        return checkStyle;
                    }
                }
                #endregion

                //**********************************************************************
                //if we didn't find it then we need to create it
                //**********************************************************************
                #region
                try
                {
                    //**********************************************************************
                    //see if we can find an Admin Document Style, if so, then build from that
                    //**********************************************************************
                    #region
                    CMM.CMMWord.Styles cmmStyle = new Styles();
                    CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle(styleName);
                    if (adminDocumentStyle.AdminDocumentStyleID > 0)
                    {
                        cmmStyle = CreateStyleFromDocumentStyle(adminDocumentStyle);
                    }
                    else
                    {
                        styleName = WORD_DEFAULT_STYLE_NAME;
                        adminDocumentStyle = new AdminDocumentStyle(styleName);
                        cmmStyle = CreateStyleFromDocumentStyle(adminDocumentStyle);
                    }
                    #endregion

                    //**********************************************************************
                    //only if we found the style do we want to greate WordDoc Style
                    //baded on it
                    //**********************************************************************
                    #region
                    if (adminDocumentStyle.AdminDocumentStyleID > 0)
                    {
                        GrapeCity.Documents.Word.Style newStyle = null;
                        newStyle = wordDocument.Styles.Add(styleName, StyleType.Character);

                        //**********************************************************************
                        //set the font name
                        //**********************************************************************
                        CMM.AdminFont adminFont = new AdminFont(fontStyleID);
                        newStyle.Font.Name = adminFont.AdminFontName;

                        //**********************************************************************
                        //set other font settings
                        //**********************************************************************
                        newStyle.Font.Size = cmmStyle.FontSize;
                        newStyle.Font.Bold = cmmStyle.FontBold;
                        newStyle.Font.Color.RGB = cmmStyle.FontColor;
                        if (cmmStyle.Underline)
                        {
                            newStyle.Font.Underline = GrapeCity.Documents.Word.Underline.Single;
                        }
                        
                        //**********************************************************************
                        //return the style
                        //**********************************************************************                 
                        return newStyle;

                    }
                    else
                    {
                        return gcStyle;
                    }
                    #endregion
                }

                catch
                {
                    return gcStyle;
                }
                #endregion

            }
            public static bool StyleExists(GcWordDocument wordDocument, string styleName)
            {
                //**********************************************************************
                //loop through the Word Documetn and see if we find the style 
                //if so, return TRUE
                //**********************************************************************
                for (int counter = 0; counter < wordDocument.Styles.Count; counter++)
                {
                    GrapeCity.Documents.Word.Style style = wordDocument.Styles[counter];
                    if (style.Name == styleName)
                    {
                        return true;
                    }
                }

                //**********************************************************************
                //Otherwise, we don't have it FALSE
                //**********************************************************************
                return false;
            }
            public static GrapeCity.Documents.Word.Style GetStyle(GcWordDocument wordDocument, string styleName)
            {
                //**********************************************************************
                //search for the style in the document, and if found, return it
                //**********************************************************************
                for (int counter = 0; counter < wordDocument.Styles.Count; counter++)
                {
                    GrapeCity.Documents.Word.Style checkStyle = wordDocument.Styles[counter];
                    if (checkStyle.Name == styleName)
                    {
                        return checkStyle;
                    }
                }

                //**********************************************************************
                //otherwsie return NO STYLE
                //**********************************************************************
                GrapeCity.Documents.Word.Style noStyle = null;
                return noStyle;
            }
            public static CMM.CMMWord.Styles CreateStyleFromDocumentStyle(CMM.AdminDocumentStyle adminDocumentStyle)
            {
                //**********************************************************************
                //This will take a CMM AdminDocument Style and convert it to a 
                //CMM Word Style, so that we can then turn it into a WORD DOC Style
                //**********************************************************************

                //**********************************************************************
                //get the font color
                //**********************************************************************
                CMM.AdminColor fontColor = new AdminColor(adminDocumentStyle.FontAdminColorID);

                //**********************************************************************
                //build the CMM Style
                //**********************************************************************
                CMM.CMMWord.Styles cmmWordStyle = new CMM.CMMWord.Styles();
                cmmWordStyle.FontColor = System.Drawing.Color.FromArgb(fontColor.ColorRed, fontColor.ColorGreen, fontColor.ColorBlue);
                cmmWordStyle.FontBold = adminDocumentStyle.FontBold;
                cmmWordStyle.FontItalics = adminDocumentStyle.FontItalics;
                cmmWordStyle.FontSize = adminDocumentStyle.FontSize;
                cmmWordStyle.Underline = adminDocumentStyle.FontUnderline;

                //**********************************************************************
                //return the style
                //**********************************************************************
                return cmmWordStyle;
            }
            #endregion
        }

        public class TextSetup
        {
            /************************************************************************/
            /* VARIABLES */
            /************************************************************************/
            #region
            public bool HasUnderline = false;
            public bool HasItalics = false;
            public bool HasBold = false;
            public string TextWrite = "";
            public string StyleName = "";
            public TextSetup FrontTextSetup = null;
            public TextSetup MiddleTextSetup = null;
            public TextSetup BackTextSetup = null;

            public bool ValidRecord = false;
            #endregion

            /************************************************************************/
            /* INTIALIZERS */
            /************************************************************************/
            #region
            public TextSetup()
            {

            }
            #endregion

            /************************************************************************/
            /* FUNCTIONS */
            /************************************************************************/
            #region
            public static TextSetup ProcessText(CMM.CMMWord cmmWord, string writeText, string styleName)
            {
                /************************************************************************/
                /* This is the starter function that take in the master text and then */
                /* builds out from there 
                /************************************************************************/

                /************************************************************************/
                //Initialize a TextSetup
                /************************************************************************/
                TextSetup textSetup = new TextSetup();

                /************************************************************************/
                //let's clean up the data to make sure all the HMTL code and other stufff
                //is in the proper format
                /************************************************************************/
                writeText = CleanText(cmmWord, writeText);

                /************************************************************************/
                //set the initial values
                /************************************************************************/
                textSetup.TextWrite = writeText;
                textSetup.StyleName = styleName;

                /************************************************************************/
                //call the setup that will recursively build upon itself until all the
                //text is a line of Text Setups
                /************************************************************************/
                textSetup.CreateSetup();

                /************************************************************************/
                //return the final result
                /************************************************************************/
                return textSetup;
            }
            public void CreateSetup()
            {
                /************************************************************************/
                //variables
                /************************************************************************/
                #region
                int firstUnderline = -1;
                int firstBold = -1;
                int firstItalics = -1;

                string htmlUnderline = "u"; //this doesn't include the < > 
                string htmlItalics = "em"; //this doesn't include the < > 
                string htmlBold= "strong"; //this doesn't include the < > 

                #endregion

                /************************************************************************/
                //intialize the text that we want to work with
                /************************************************************************/
                string writeText = this.TextWrite;

                /************************************************************************/
                //if we don't have any text, then we are done
                /************************************************************************/
                #region
                if (string.IsNullOrEmpty(writeText))
                {
                    return;
                }
                #endregion

                /************************************************************************/
                //find the first instance of each type
                //we want to work from left to right
                /************************************************************************/
                firstUnderline = Functions.FindStringLocation(writeText, "<" + htmlUnderline + ">");
                firstBold = Functions.FindStringLocation(writeText, "<" + htmlBold + ">");
                firstItalics = Functions.FindStringLocation(writeText, "<" + htmlItalics + ">");

                /************************************************************************/
                //for each type, see if it's the first issue in the text and if so
                //work on that
                /************************************************************************/
                #region
                if (firstItalics >=0)
                {
                    if ((firstBold == -1) && (firstUnderline == -1))
                    {
                        this.CleanType(htmlItalics, writeText);
                    }
                    else
                    {

                        if ((firstItalics < firstUnderline) && (firstItalics < firstBold))
                        {
                            this.CleanType(htmlItalics, writeText);
                        }
                    }
                }

                if (firstBold >= 0)
                {
                    if ((firstBold < firstItalics) || (firstItalics == -1))
                    {
                        if ((firstBold < firstUnderline) || (firstUnderline == -1))
                        {
                            this.CleanType(htmlBold, writeText);
                        }
                    }
                }

                if (firstUnderline >= 0)
                {
                    if ((firstUnderline < firstItalics) || (firstItalics == -1))
                    {
                        if ((firstUnderline < firstBold) || (firstBold == -1))
                        {
                            this.CleanType(htmlUnderline, writeText);
                        }
                    }
                }

                #endregion

            }

            public void CleanType(string htmlType, string writeText)
            {
                /************************************************************************/
                //VARIABLES
                /************************************************************************/
                #region
                bool isUnderline = false;
                bool isBold = false;
                bool isItalic = false;
                int forwardFind = 0;
                int backwardFind = 0;

                /************************************************************************/
                //SET THE HTML CODEs for Start and End
                /************************************************************************/
                string htmlCodeCheckStart = "<" + htmlType + ">";
                string htmlCodeCheckEnd = "</" + htmlType + ">";
                #endregion

                /************************************************************************/
                //based on what type we are doing take the proper value
                /************************************************************************/
                #region
                switch (htmlType)
                {
                    case "u":
                        isUnderline = true;
                        break;
                    case "em":
                        isItalic = true;
                        break;
                    case "strong":
                        isBold = true;
                        break;
                }
                #endregion

                /************************************************************************/
                //find that start and end point of where it is
                /************************************************************************/
                forwardFind = Functions.FindStringLocation(writeText, htmlCodeCheckStart);
                backwardFind = Functions.FindStringLocation(forwardFind, writeText, htmlCodeCheckEnd);

                /************************************************************************/
                //only if the back end is greater than the front end
                /************************************************************************/
                if (backwardFind > forwardFind)
                {
                    int fullTextLength = writeText.Length;
                    string manipulateText = writeText;
                    string startText = Functions.cmm_left(manipulateText, forwardFind, false); //get everything left

                    int clipEndLength = fullTextLength - backwardFind;
                    string rightText = Functions.cmm_right(manipulateText, clipEndLength, false);
                    rightText = Functions.cmm_right(rightText, (rightText.Length - htmlCodeCheckEnd.Length), false); //don't trim

                    //now build the middle
                    string middleText = Functions.cmm_left(manipulateText, (backwardFind), false);
                    middleText = Functions.cmm_right(middleText, (middleText.Length - startText.Length), false);
                    //get rid of the front an back
                    middleText = Functions.cmm_right(middleText, (middleText.Length - htmlCodeCheckStart.Length), false);


                    this.FrontTextSetup = new TextSetup();
                    this.FrontTextSetup.TextWrite = startText;
                    this.FrontTextSetup.CreateSetup();
                    if (this.HasBold)
                    {
                        this.FrontTextSetup.HasBold = true;
                    }
                    if (this.HasItalics)
                    {
                        this.FrontTextSetup.HasItalics = true;
                    }
                    if (this.HasUnderline)
                    {
                        this.FrontTextSetup.HasUnderline = true;
                    }


                    this.MiddleTextSetup = new TextSetup();
                    this.MiddleTextSetup.TextWrite = middleText;

                    if (isUnderline)
                    {
                        this.HasUnderline = true;
                    }
                    if (isBold)
                    {
                        this.HasBold = true;
                    }
                    if (isItalic)
                    {
                        this.HasItalics = true;
                    }
                    if (this.HasItalics)
                    {
                        this.MiddleTextSetup.HasItalics = this.HasItalics;
                    }
                    if (this.HasUnderline)
                    {
                        this.MiddleTextSetup.HasUnderline = this.HasUnderline;
                    }
                    if (this.HasBold)
                    {
                        this.MiddleTextSetup.HasBold = this.HasBold;
                    }
                    this.MiddleTextSetup.CreateSetup();

                    this.BackTextSetup = new TextSetup();
                    this.BackTextSetup.TextWrite = rightText;
                    this.BackTextSetup.CreateSetup();


                }

            }
            public static string CleanText(CMM.CMMWord cmmWord, string writeText)
            {
                /************************************************************************/
                //This brings in some text and cleans up any thing that might need to 
                //be tweaked - dionx - this needs to be moved to database format
                /************************************************************************/
                #region
                for (int counter= 0; counter< cmmWord.AdminHTMLConversionList.Length; counter++)
                {
                    CMM.AdminHTMLConversion adminHTMLConversion = cmmWord.AdminHTMLConversionList[counter];
                    writeText = Functions.cmm_replace(writeText, adminHTMLConversion.AdminHTMLText, adminHTMLConversion.AdminHTMLConversionText);

                }

                /************************************************************************/
                //don't include this two in the master list, because the space will be a problem
                //and then make sure all other <br> values are new lines
                /************************************************************************/
                writeText = Functions.cmm_replace(writeText, "&nbsp;", " ");
                writeText = Functions.cmm_replace(writeText, "<br>", "\n");
                writeText = Functions.cmm_replace(writeText, "<hr>", "\n");

                /************************************************************************/
                //this is a HACK becase \n is computed as one space and screws things up
                //when trying to do string stuff
                /************************************************************************/
                writeText = Functions.cmm_replace(writeText, "\n", "{LB}");

                #endregion

                /************************************************************************/
                //return the final results
                /************************************************************************/
                return writeText;
            }


            #endregion
        }
    }
}
