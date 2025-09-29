using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Hospital_Management_System.Reception
{
    internal class PatientsBills
    {
        //عشان تشغل ال pdflibrary
        //Right-click on your project in Solution Explorer
        //Select "Manage NuGet Packages..."
        //Click on the "Browse" tab
        //Search for "iTextSharp"
        //Select "iTextSharp" by iText Software
        //Click "Install"
        //Accept any license agreements






         //4305

            static void Main()
            {
                // stored items
                string patientName = "ben 10";
                string patientaddress = "25 street beside 7eleven/ Assiut /Egypt";
                string supervisor = " Hania hany";
                string supemail = "haniahany23@gmail.com";
                string invoiceId = GenerateInvoiceId();
                DateTime dueDate = DateTime.Now.AddDays(30);
                string statementDate = DateTime.Now.ToString("MM/dd/yyyy  HH:mm:ss");
                decimal amountDue = 419.07m;

                Document doc = new(PageSize.A4, 40, 40, 40, 40);
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);


                string invoicesFolder = Path.Combine(desktopPath, "Invoices");//يعمل ملف على الديسكتوب 
                Directory.CreateDirectory(invoicesFolder);

                string safeFileName = patientName.Replace(" ", "_");
                string filePath = Path.Combine(invoicesFolder, $"Invoice_for_{safeFileName}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                PdfContentByte canvas = writer.DirectContentUnder;
                canvas.SetColorFill(new BaseColor(255, 245, 242));
                canvas.Rectangle(0, 0, PageSize.A4.Width, PageSize.A4.Height);
                canvas.Fill();

                PdfPTable headerTable = new PdfPTable(2);
                headerTable.WidthPercentage = 100;
                headerTable.SetWidths(new float[] { 1f, 3f }); // Adjust column width ratio as needed

                try
                {
                    Image logo = Image.GetInstance("logo.png"); //لازم يبقى في ملف صورة بنفس الاسم دا  
                    logo.ScaleToFit(110f, 110f);
                    PdfPCell logoCell = new PdfPCell(logo);
                    logoCell.Border = Rectangle.NO_BORDER;
                    logoCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    headerTable.AddCell(logoCell);
                }
                catch
                {
                    PdfPCell emptyLogoCell = new PdfPCell(new Phrase(""));
                    emptyLogoCell.Border = Rectangle.NO_BORDER;
                    headerTable.AddCell(emptyLogoCell);
                }

                // Text cell
                PdfPCell titleCell = new PdfPCell(new Phrase("HOSPITAL MANAGEMENT SYSTEM", new Font(Font.FontFamily.HELVETICA, 16, Font.BOLD)));
                titleCell.Border = Rectangle.NO_BORDER;
                titleCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                titleCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerTable.AddCell(titleCell);

                // Add the table to the document
                doc.Add(headerTable);


                // Header section
                doc.Add(new Paragraph("\nITEMIZED STATEMENT", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
                doc.Add(new Paragraph($"Invoice Date: {statementDate}"));
                doc.Add(new Paragraph($"INVOICE ID: {invoiceId}"));
                doc.Add(new Paragraph($"Patient: {patientName}                          SUPERVISING PHYSICAIAN: DR.{supervisor}"));
                doc.Add(new Paragraph($"Address: {patientaddress}                       EMAIL : {supemail}"));
                doc.Add(new Paragraph("\n"));

                // Create itemized table
                PdfPTable table = new PdfPTable(4);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2f, 4f, 3f, 2f });

                // Table headers
                AddTableHeaderCell(table, "DATE");
                AddTableHeaderCell(table, "SERVICE DESCRIPTION");
                AddTableHeaderCell(table, "INSURANCE PAYMENT");
                AddTableHeaderCell(table, "PATIENT RESPONSIBILITY");

                AddServiceRow(table, "19/05/2023", "Emergency Room Visit", 0, 185.00m);
                AddServiceRow(table, "05/15/2023", "Lab Work - Blood Test", 42.50m, 28.75m);
                AddServiceRow(table, "05/16/2023", "Radiology - X-Ray", 87.25m, 65.50m);
                AddServiceRow(table, "05/17/2023", "Physician Consultation", 120.00m, 80.00m);
                AddServiceRow(table, "05/18/2023", "Pharmacy - Medications", 35.75m, 24.25m);
                AddServiceRow(table, "05/19/2023", "Physical Therapy", 0, 35.57m);

                TotalRow(table, "TOTAL PATIENT RESPONSIBILITY:", amountDue);
                doc.Add(table);
                doc.Add(new Paragraph("\nPLEASE NOTE: If you have requested this itemized statement, the balance listed as patient responsibility may still be pending with your insurance company."));
                doc.Add(new Paragraph("\nThank you for choosing HMS! \n\n"));
                doc.Add(new Paragraph("Did you know you can pay this bill online?", new Font(Font.FontFamily.HELVETICA, 15, Font.BOLD)));
                doc.Add(new Paragraph("Go to HMShealth.org/payhospitalbill for secure payment with your credit card or bank account.\n"));

                Font boldFont = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
                Paragraph payNotice = new($"\nPLEASE PAY THIS AMOUNT before {dueDate:MM/dd/yyyy}", boldFont);
                payNotice.Alignment = Element.ALIGN_CENTER;
                doc.Add(payNotice);

                Font amountFont = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD);
                Paragraph amountParagraph = new(amountDue.ToString("C"), amountFont);
                amountParagraph.Alignment = Element.ALIGN_CENTER;
                doc.Add(amountParagraph);

                doc.Add(new Paragraph("\n\n\n\n\n\n\n\n\n"));
                doc.Add(new Paragraph("For further information:"));
                doc.Add(new Paragraph("612-262-9000 or 1-800-859-5077"));
                doc.Add(new Paragraph("EMAIL: Contact.Center@HMS.com"));
                doc.Add(new Paragraph("HMS Health | 2925 assiut ave | Assiut, AS 55407"));

                doc.Close();
                Console.WriteLine($"✓ The invoice was created at: {filePath}");
                Console.WriteLine("The invoice has been saved to the 'Invoices' folder on your desktop.");
            }

            static void AddTableHeaderCell(PdfPTable table, string text)
            {
                PdfPCell cell = new PdfPCell(new Phrase(text, new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD)));
                cell.BackgroundColor = new BaseColor(220, 220, 220);
                cell.BorderWidth = 1;
                cell.Padding = 5;
                table.AddCell(cell);
            }

            static void AddServiceRow(PdfPTable table, string date, string description, decimal insurancePaid, decimal patientOwed)
            {
                table.AddCell(new Phrase(date, new Font(Font.FontFamily.HELVETICA, 9)));
                table.AddCell(new Phrase(description, new Font(Font.FontFamily.HELVETICA, 9)));
                table.AddCell(new Phrase(insurancePaid.ToString("C"), new Font(Font.FontFamily.HELVETICA, 9)));
                table.AddCell(new Phrase(patientOwed.ToString("C"), new Font(Font.FontFamily.HELVETICA, 9)));
            }

            static void TotalRow(PdfPTable table, string label, decimal total)
            {
                PdfPCell cell = new PdfPCell(new Phrase(label, new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD)));
                cell.Colspan = 3;
                cell.BorderWidth = 1;
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                table.AddCell(cell);

                cell = new PdfPCell(new Phrase(total.ToString("C"), new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD)));
                cell.BorderWidth = 1;
                table.AddCell(cell);
            }
            static string GenerateInvoiceId()
            {
                return $"HMS-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
            }
        }








        //امثلة دي يا شباب !!!!!!!!!!!!!!

}
