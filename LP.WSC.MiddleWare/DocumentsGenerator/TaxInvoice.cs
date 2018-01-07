using DMSIntegration;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Configuration;
using System.IO;
using System.Linq;

namespace DocumentsGenerator
{
    public class TaxInvoice
    {
        private static string _imgTaxInvoiceFooter = ConfigurationManager.AppSettings["ImgTaxInvoiceFooter"];
        private static string _imgTaxInvoiceHeader = ConfigurationManager.AppSettings["ImgTaxInvoiceHeader"];
        private static string _filename = ConfigurationManager.AppSettings["TaxInvoiceFilename"];
        private static string _imgArabicTitle = ConfigurationManager.AppSettings["ImgArabicTitle"];
        private static string _vatPercentage = ConfigurationManager.AppSettings["VATPercentage"];


        private const string _invoiceTitle = "Tax Invoice";
        private const string _dateFormat = "dd-MMM-yyyy";
        private const string _invoiceNote = "Note : This is an electronic document and it does not require signature";
        private const string _logoText = "Emirates Integrated Telecommunications Company PJSC";
        private const int _numberOfRowsInFirstPage = 36;



        public TaxInvoiceResponse SalesTaxInvoice(TaxInvoiceRequest taxInvoiceRequest)
        {
            MemoryStream memory = null;
            TaxInvoiceResponse taxInvoiceResponse = new TaxInvoiceResponse();
            Document document = new Document(new iTextSharp.text.Rectangle(0, 0), 32f, 32f, 0, 160);
            document.SetMargins(0, 0, 0, 83);
            memory = new MemoryStream();
            document.SetPageSize(iTextSharp.text.PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(document, memory);
            Chunk glue = new Chunk(new iTextSharp.text.pdf.draw.VerticalPositionMark());
            writer.PageEvent = new _eventsInvoice();
            document.Open();

            #region ---------Fonts----------

            iTextSharp.text.Font titleFont = iTextSharp.text.FontFactory.GetFont("Arial", 15, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font invoiceDetailsHeaderFont = iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font logoTitleFont = iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font invoiceDetailsInfoFont = iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

            #endregion ---------Fonts----------

            #region ---------Invoice Header----------

            Paragraph invoiceTitle = new Paragraph();
            invoiceTitle.Add(new Phrase(Chunk.NEWLINE));
            invoiceTitle.Add(new Phrase(Chunk.NEWLINE));

            invoiceTitle.Add(new Phrase(_invoiceTitle, titleFont));
            invoiceTitle.IndentationLeft = 500f;
            document.Add(invoiceTitle);

            iTextSharp.text.Image arabicTitleImg = iTextSharp.text.Image.GetInstance(@_imgArabicTitle);
            arabicTitleImg.ScalePercent(24f);
            arabicTitleImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
            arabicTitleImg.BorderWidth = 0f;
            arabicTitleImg.SpacingBefore = 40f;
            arabicTitleImg.SetAbsolutePosition(505, 770);
            document.Add(arabicTitleImg);


            iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(@_imgTaxInvoiceHeader);
            headerImg.ScalePercent(24f);
            headerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
            headerImg.BorderWidth = 0f;
            headerImg.SpacingBefore = 40f;
            headerImg.SetAbsolutePosition(30, 745);
            document.Add(headerImg);

            Paragraph logoTitle = new Paragraph(_logoText, logoTitleFont);
            logoTitle.SpacingBefore = 50;
            logoTitle.IndentationLeft = 20;
            document.Add(logoTitle);

            #endregion ---------Invoice Header----------

            #region ---------Invoice Header Details----------

            PdfPTable infoTBL = new PdfPTable(2);
            infoTBL.WidthPercentage = 95;
            infoTBL.SpacingBefore = 15f;

            PdfPTable custInfo = new PdfPTable(2);
            custInfo.SetWidths(new float[] { 180, 380 });

            if ((!string.IsNullOrEmpty(taxInvoiceRequest.Email) || !string.IsNullOrEmpty(taxInvoiceRequest.PhoneNumber)) && !string.IsNullOrEmpty(taxInvoiceRequest.Code))
            {
                AddChunkToInvoiceInfoParagraph(custInfo, "Email:", taxInvoiceRequest.Email, invoiceDetailsHeaderFont);
                AddChunkToInvoiceInfoParagraph(custInfo, "Phone number:", taxInvoiceRequest.PhoneNumber, invoiceDetailsInfoFont);
                AddChunkToInvoiceInfoParagraph(custInfo, "Code:", taxInvoiceRequest.Code, invoiceDetailsInfoFont);
            }
            else if (!string.IsNullOrEmpty(taxInvoiceRequest.Email) || !string.IsNullOrEmpty(taxInvoiceRequest.PhoneNumber))
            {
                AddChunkToInvoiceInfoParagraph(custInfo, "Email:", taxInvoiceRequest.Email, invoiceDetailsHeaderFont);
                AddChunkToInvoiceInfoParagraph(custInfo, "Phone number:", taxInvoiceRequest.PhoneNumber, invoiceDetailsInfoFont);
            }
            else
            {
                AddChunkToInvoiceInfoParagraph(custInfo, "Code:", taxInvoiceRequest.Code, invoiceDetailsHeaderFont);
            }


            AddChunkToInvoiceInfoParagraph(custInfo, "TRN:", taxInvoiceRequest.TRN, invoiceDetailsInfoFont);
            AddChunkToInvoiceInfoParagraph(custInfo, "Company name:", taxInvoiceRequest.CompanyName, invoiceDetailsInfoFont);
            AddChunkToInvoiceInfoParagraph(custInfo, "Company Address:", taxInvoiceRequest.CompanyAddress, invoiceDetailsInfoFont);

           // custInfo.IndentationLeft = 52f;

            PdfPCell infoCell1 = new PdfPCell(custInfo);
            infoCell1.Border = iTextSharp.text.Rectangle.NO_BORDER;
            infoCell1.PaddingRight = 40;
            infoTBL.AddCell(infoCell1);

            PdfPTable invoiceInfo = new PdfPTable(2);
            invoiceInfo.SetWidths(new float[] { 180, 380 });

            AddChunkToInvoiceInfoParagraph(invoiceInfo, "Invoice No.:", taxInvoiceRequest.InvoiceNo, invoiceDetailsHeaderFont);
            AddChunkToInvoiceInfoParagraph(invoiceInfo, "Invoice Date:", taxInvoiceRequest.InvoiceDate.ToString(_dateFormat), invoiceDetailsInfoFont);
            AddChunkToInvoiceInfoParagraph(invoiceInfo, "Currency:", "AED", invoiceDetailsInfoFont);

            PdfPCell invoiceInfoCell = new PdfPCell(invoiceInfo);
            invoiceInfoCell.PaddingLeft = 65;

            PdfPCell infoCell2 = new PdfPCell(invoiceInfoCell);
            infoCell2.Border = iTextSharp.text.Rectangle.NO_BORDER;
            infoTBL.AddCell(infoCell2);

            infoTBL.AddCell(invoiceInfoCell);

            document.Add(infoTBL);

            #endregion ---------Invoice Header Details----------

            #region ---------Invoice Details----------
            int rowNumber = 0;
            PdfPTable table = new PdfPTable(12);
            table.SpacingBefore = 10f;

            table.HorizontalAlignment = 0;
            table.TotalWidth = 580f;
            table.LockedWidth = true;
            float[] widths = new float[] { 15f, 20f, 50f, 150f, 40f, 45f, 45f, 30f, 45f, 30f, 45f, 45f };
            table.SetWidths(widths);

            AddHeaderCell(table, "", false, false, PdfPCell.ALIGN_CENTER);
            AddHeaderCell(table, "S. No.", true, false, PdfPCell.ALIGN_LEFT);
            AddHeaderCell(table, "No.", true, false, PdfPCell.ALIGN_LEFT); // empty
            AddHeaderCell(table, "Description", true, false, PdfPCell.ALIGN_LEFT);
            AddHeaderCell(table, "Unit", true, false, PdfPCell.ALIGN_CENTER); //Piece
            AddHeaderCell(table, "Quantity", true, false, PdfPCell.ALIGN_RIGHT);//1
            AddHeaderCell(table, "Sub-Total", true, false, PdfPCell.ALIGN_RIGHT);
            AddHeaderCell(table, "Disc. (%)", true, false, PdfPCell.ALIGN_RIGHT);
            AddHeaderCell(table, "Disc. Amount", true, false, PdfPCell.ALIGN_RIGHT);
            //addHeaderCell(table, "Net Amount", true, false, PdfPCell.ALIGN_RIGHT);
            AddHeaderCell(table, "VAT (%)", true, false, PdfPCell.ALIGN_RIGHT);
            AddHeaderCell(table, "VAT Amount", true, false, PdfPCell.ALIGN_RIGHT);
            AddHeaderCell(table, "Total", true, false, PdfPCell.ALIGN_RIGHT);

            foreach (TaxInvoiceDetails InvoiceDetails in taxInvoiceRequest.InvoiceDetails)
            {
                rowNumber++;
                if (rowNumber == _numberOfRowsInFirstPage)
                {
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "", false, false, 1, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "Other Comments", false, true, 12, PdfPCell.ALIGN_LEFT);

                    document.Add(table);
                    table = new PdfPTable(12);
                    table.SpacingBefore = 10f;
                    table.HorizontalAlignment = 0;
                    table.TotalWidth = 580f;
                    table.LockedWidth = true;
                    table.SetWidths(widths);
                    document.NewPage();
                }
                if ((rowNumber - _numberOfRowsInFirstPage) % 50==0 && rowNumber!= _numberOfRowsInFirstPage)
                {
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "", false, false, 1, PdfPCell.ALIGN_LEFT);
                    AddFooterCell(table, "Other Comments", false, true, 12, PdfPCell.ALIGN_LEFT);

                    document.Add(table);
                    table = new PdfPTable(12);
                    table.SpacingBefore = 10f;
                    table.HorizontalAlignment = 0;
                    table.TotalWidth = 580f;
                    table.LockedWidth = true;
                    table.SetWidths(widths);
                    document.NewPage();
                }
                AddDetailsCell(table, "", false, false, PdfPCell.ALIGN_CENTER);
                AddDetailsCell(table, rowNumber.ToString(), true, true, PdfPCell.ALIGN_CENTER);
                AddDetailsCell(table, InvoiceDetails.No == null ? string.Empty : InvoiceDetails.No, true, true, PdfPCell.ALIGN_LEFT); // empty
                AddDetailsCell(table, InvoiceDetails.Description, true, true, PdfPCell.ALIGN_LEFT);
                AddDetailsCell(table, InvoiceDetails.Unit, true, true, PdfPCell.ALIGN_CENTER); //Piece
                AddDetailsCell(table, InvoiceDetails.Quantity == null ? "1" : InvoiceDetails.Quantity.ToString(), true, true, PdfPCell.ALIGN_RIGHT);//1
                AddDetailsCell(table, String.Format("{0:0.000}",InvoiceDetails.SubTotal), true, true, PdfPCell.ALIGN_RIGHT);
                AddDetailsCell(table, String.Format("{0:0.00}", InvoiceDetails.DiscountPercentage), true, true, PdfPCell.ALIGN_RIGHT);
                AddDetailsCell(table, String.Format("{0:0.000}", InvoiceDetails.DiscountAmount), true, true, PdfPCell.ALIGN_RIGHT);
                //AddDetailsCell(table, String.Format("{0:0.00}", InvoiceDetails.NetAmount), true, true, PdfPCell.ALIGN_RIGHT);
                AddDetailsCell(table, _vatPercentage, true, true, PdfPCell.ALIGN_RIGHT);
                AddDetailsCell(table, String.Format("{0:0.000}", InvoiceDetails.VatAmount), true, true, PdfPCell.ALIGN_RIGHT);
                AddDetailsCell(table, String.Format("{0:0.000}", InvoiceDetails.Total), true, true, PdfPCell.ALIGN_RIGHT);
            }

            AddFooterCell(table, string.Empty, false, false, 1, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, string.Empty, true, true,3, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, "Total AED", true, true, 2, PdfPCell.ALIGN_RIGHT);
            AddFooterCell(table, String.Format("{0:0.000}", taxInvoiceRequest.InvoiceDetails.Sum(p => p.SubTotal)), true, true, 1, PdfPCell.ALIGN_RIGHT);
            AddFooterCell(table, string.Empty, true, true, 1, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, String.Format("{0:0.000}", taxInvoiceRequest.InvoiceDetails.Sum(p=>p.DiscountAmount)), true, true, 1, PdfPCell.ALIGN_RIGHT);
            AddFooterCell(table, string.Empty, true, true, 1, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, String.Format("{0:0.000}", taxInvoiceRequest.InvoiceDetails.Sum(p => p.VatAmount)), true, true, 1, PdfPCell.ALIGN_RIGHT);
            AddFooterCell(table, String.Format("{0:0.000}", taxInvoiceRequest.InvoiceDetails.Sum(p => p.Total)), true, true, 1, PdfPCell.ALIGN_RIGHT);



            AddFooterCell(table, "\n", false, false, 12,PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, "\n", false, false, 12,PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, "\n", false, false, 12, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, "", false, false, 1, PdfPCell.ALIGN_LEFT);
            AddFooterCell(table, "Other Comments", false, true, 11, PdfPCell.ALIGN_LEFT);

            document.Add(table);
            #endregion ---------Invoice Details----------

            document.Close();

            byte[] returnDataBytes = memory.ToArray();
         //   SaveData("test", returnDataBytes);

            DMSContract DMSContractobj = new DMSContract()
            {
                Base64 = Convert.ToBase64String(returnDataBytes),
                Description = "TaxInvoice-CustomerId=" + taxInvoiceRequest.CRMCustomerId,
                FileName = _filename + "_" + taxInvoiceRequest.CRMCustomerId + "_" + taxInvoiceRequest.InvoiceNo
            };
            DocumentDetails documentdetails = DMSWrapper.PostDocument(DMSContractobj);
            if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
            {
                taxInvoiceResponse.Response = (new ValidationMsg())[ResponseCode.General_Exception].Result;
                return taxInvoiceResponse;
            }
            taxInvoiceResponse.DocumentId = documentdetails.DocumentId.ToString();
            taxInvoiceResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return taxInvoiceResponse;
        }




        protected bool SaveData(string FileName, byte[] Data)
        {
            BinaryWriter Writer = null;
            string Name = @"C:\" + FileName + ".pdf";

            try
            {
                Writer = new BinaryWriter(File.OpenWrite(Name));
                Writer.Write(Data);
                Writer.Flush();
                Writer.Close();
            }
            catch
            {
                return false;
            }

            return true;
        }

        private static void AddDetailsCell(PdfPTable table, string text, bool topBorder, bool bottomBorder, int horizontalAlignment)
        {
            iTextSharp.text.Font invoiceDetails = iTextSharp.text.FontFactory.GetFont("Arial", 7, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            PdfPCell cell = new PdfPCell(new Phrase(text, invoiceDetails));
            cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            if (topBorder)
            {
                cell.BorderWidthTop = 0.5f;
            }
            if (bottomBorder)
            {
                cell.BorderWidthBottom = 0.5f;
            }
            cell.HorizontalAlignment = horizontalAlignment;

            table.AddCell(cell);

        }

        private static void AddHeaderCell(PdfPTable table, string text, bool topBorder, bool bottomBorder, int horizontalAlignment)
        {
            iTextSharp.text.Font invoiceHeaderFont = iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            PdfPCell cell = new PdfPCell(new Phrase(text, invoiceHeaderFont));

            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            if (topBorder)
            {
                cell.BorderWidthTop = 0.5f;
            }
            if (bottomBorder)
            {
                cell.BorderWidthBottom = 0.5f;
            }

            cell.HorizontalAlignment = horizontalAlignment;

            table.AddCell(cell);
        }

        private static void AddFooterCell(PdfPTable table, string text, bool topBorder, bool bottomBorder, int colspan, int horizontalAlignment)
        {
            iTextSharp.text.Font invoiceHeaderFont = iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            PdfPCell cell = new PdfPCell(new Phrase(text, invoiceHeaderFont));
            cell.HorizontalAlignment = horizontalAlignment;
            cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
            cell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            cell.Colspan = colspan;
            if (topBorder)
            {
                cell.BorderWidthTop = 0.5f;
            }
            if (bottomBorder)
            {
                cell.BorderWidthBottom = 0.5f;
            }
            table.AddCell(cell);
        }

        private static void AddChunkToInvoiceInfoParagraph(PdfPTable table, string text, string value, Font font)
        {
            //Chunk glue = new Chunk(new iTextSharp.text.pdf.draw.VerticalPositionMark());
            //paragraph.Add(new Chunk(text, font));
            //paragraph.Add(glue);
            //paragraph.Add(new Chunk(value, font));
            //paragraph.Add(Chunk.NEWLINE);

            PdfPCell cellText = new PdfPCell(new Phrase(text, font));
            cellText.Border = iTextSharp.text.Rectangle.NO_BORDER;
            cellText.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            table.AddCell(cellText);
            PdfPCell cellValue = new PdfPCell(new Phrase(value, font));
            cellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
            cellValue.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            table.AddCell(cellValue);
        }

    }
    public class _eventsInvoice : PdfPageEventHelper
    {
        PdfContentByte cb;
        PdfTemplate template;

        private static string _imgTaxInvoiceFooter = ConfigurationManager.AppSettings["ImgTaxInvoiceFooter"];
        private static string _imgTaxInvoiceHeader = ConfigurationManager.AppSettings["ImgTaxInvoiceHeader"];
        private const string _invoiceNote = "Note : This is an electronic document and it does not require signature";


        BaseFont infoFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);


        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            cb = writer.DirectContent;
            template = cb.CreateTemplate(600, 85);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            PdfPTable footerTbl = new PdfPTable(2);
            footerTbl.AddCell(new PdfPCell(new Phrase("Approved By", iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK))) { Border = 0, PaddingBottom = 50f });
            footerTbl.AddCell(new PdfPCell(new Phrase("Created By", iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK))) { Border = 0, PaddingBottom = 50f });

            PdfPCell noteCell = new PdfPCell(new Phrase(_invoiceNote, iTextSharp.text.FontFactory.GetFont("Arial", 6, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
            noteCell.Border = 0;
            noteCell.Colspan = 2;
            footerTbl.AddCell(noteCell);

            iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(@_imgTaxInvoiceFooter);
            footerImg.ScalePercent(24f);
            footerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
            footerTbl.TotalWidth = 570;
            footerTbl.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell cell = new PdfPCell(footerImg);
            cell.Border = 0;
            cell.Colspan = 2;
            cell.BorderWidthTop = 1f;
            cell.PaddingTop = 2f;
            cell.PaddingLeft = 0;

            footerTbl.AddCell(cell);
            footerTbl.WriteSelectedRows(0, -1, 15, 150, writer.DirectContent);

            int pageN = writer.PageNumber;
            String text = "Page " + pageN.ToString() + " of ";

            iTextSharp.text.Rectangle pageSize = document.PageSize;

            cb.SetRGBColorFill(0, 0, 0);

            cb.BeginText();

            cb.SetFontAndSize(infoFont, 6);
            cb.SetTextMatrix(document.LeftMargin + 548, pageSize.GetBottom(document.BottomMargin));
            cb.ShowText(text);

            cb.EndText();

            cb.AddTemplate(template, document.LeftMargin, pageSize.GetBottom(document.BottomMargin),true);
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {

            base.OnCloseDocument(writer, document);

            template.BeginText();
            template.SetFontAndSize(infoFont, 6);
            template.SetTextMatrix(document.LeftMargin + 578, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();


        }
    }
}
