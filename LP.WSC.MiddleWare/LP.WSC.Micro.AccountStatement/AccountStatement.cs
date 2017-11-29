using iTextSharp.text;
using iTextSharp.text.pdf;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.DMSIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.AccountStatement;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.AccountStatement
{
    public class AccountStatement
    {
        private static string _footerImg = ConfigurationManager.AppSettings["footerImg"];
        private static string _emailIcon = ConfigurationManager.AppSettings["emailIcon"];
        private static string _phoneNumberIcon = ConfigurationManager.AppSettings["phoneNumberIcon"];
        private static string _homeIcon = ConfigurationManager.AppSettings["homeIcon"];
        private static string _headerImg = ConfigurationManager.AppSettings["headerImg"];

        private static string _extraBoldFontPath = ConfigurationManager.AppSettings["ExtraBoldFontPath"];
        private static string _lightFontPath = ConfigurationManager.AppSettings["LightFontPath"];
        private static string _mediumFontPath = ConfigurationManager.AppSettings["MediumFontPath"];

        private static string _filename = ConfigurationManager.AppSettings["Filename"];

        private const string _currency = "AED";
        private const string _usageLocalCalls = "Local calls";
        private const string _usageLocalSMS = "Local SMS";
        private const string _usageInternationalcalls = "International calls";
        private const string _usageInternationalSMS = "International SMS";
        private const string _usageData = "Data";
        private const string _usageDataSocail = "Data Social";
        private const string _usageDataRoaming = "Data Roaming";
        private const string _usageRoamingCalls = "Roaming calls";
        private const string _usageRoamingSMS = "Roaming SMS";

        private const string _historyLocal = "Local";
        private const string _historyInternational = "International";
        private const string _historyData = "Data";
        private const string _historyDataSocail = "Data Social";
        private const string _historyDataRoaming = "Data Roaming";

        private const string _payAsYouGo = "Pay as you go";
        private const string _monthlyRenewal = "Monthly renewal";


        public booleanResult SendAccountStatement(string date, int regId, out ResponseCode responseCode)
        {
            responseCode = new ResponseCode();
            booleanResult response = new booleanResult();
            System.IO.Stream returnData = null;
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(date));
            var startDate = new DateTime(dateTime.Year, dateTime.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            if (startDate.Month == DateTime.Now.Month)
            {
                responseCode = ResponseCode.YouCanNotSelectCurrentMonth;
                return response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    responseCode = ResponseCode.FAILED;
                    return response;
                }
                AccountStatementHistory accountStatementLog = db.AccountStatementHistory.FirstOrDefault(p => p.AccountStatementDate == startDate && p.RegId == regId);
                if (accountStatementLog != null)
                {
                    HttpClientContext.Add("uniqueDeviceId", number.Email);
                    HttpClientContext.Add("DMSId", accountStatementLog.DocumentId);
                    HttpClientContext.Add("Attachment_Filename", _filename + "-" + Convert.ToDateTime(startDate).ToString("MMMM", CultureInfo.InvariantCulture).ToUpper() + " " + Convert.ToDateTime(startDate).ToString("yyyy", CultureInfo.InvariantCulture));
                    responseCode = ResponseCode.Success;
                    return response;
                }

                CRMWrapper CRMIntegration = new CRMWrapper();
                ReadCustomerResponse customerData = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = number.Registration.CustomerID });

                #region -----------Filling DataTables-----------
                using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
                {
                    ExternalApis.UsageHistoryResponse UsageHistoryResponse = client.GetUsageHistorySummaryForPayAsYouGo(number.BookedNumber, startDate, endDate);
                    ExternalApis.PaymentHistoryLogs paymentHistoryLogs = client.GetPaymentTransactionsHistory(number.Email, startDate, endDate);
                    if (paymentHistoryLogs != null)
                    {
                        List<paymentHistoryData> paymentHistoryDatalist = (Logs(paymentHistoryLogs.PaymentHistory, UsageHistoryResponse.UsageHistory, plantypes));

                        #endregion -----------Filling DataTables-----------

                        MemoryStream memory = null;
                        Document document = new Document(new iTextSharp.text.Rectangle(288f, 144f), 0, 0, 0, 0);
                        document.SetMargins(0, 0, 0, 20);
                        memory = new MemoryStream();
                        document.SetPageSize(iTextSharp.text.PageSize.A4);
                        PdfWriter writer = PdfWriter.GetInstance(document, memory);
                        document.Open();

                        #region ---------Fonts----------

                        BaseFont extraBold = BaseFont.CreateFont(@_extraBoldFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        BaseFont light = BaseFont.CreateFont(@_lightFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        BaseFont medium = BaseFont.CreateFont(_mediumFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                        iTextSharp.text.Font dateFont = new iTextSharp.text.Font(light, 18);
                        dateFont.SetColor(255, 255, 255);

                        iTextSharp.text.Font firstNameFont = new iTextSharp.text.Font(light, 50);
                        firstNameFont.SetColor(255, 255, 255);

                        iTextSharp.text.Font lastNameFont = new iTextSharp.text.Font(extraBold, 50);
                        lastNameFont.SetColor(255, 255, 255);

                        iTextSharp.text.Font infoFont = new iTextSharp.text.Font(medium, 12);
                        infoFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font tableHeaderAndFooterFont = new iTextSharp.text.Font(medium, 18);
                        tableHeaderAndFooterFont.SetColor(255, 255, 255);

                        iTextSharp.text.Font serviceNameFont = new iTextSharp.text.Font(medium, 18);
                        serviceNameFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font serviceDetailsNameFont = new iTextSharp.text.Font(light, 12);
                        serviceDetailsNameFont.SetColor(139, 139, 139);

                        iTextSharp.text.Font serviceDetailsValueFont = new iTextSharp.text.Font(medium, 12);
                        serviceDetailsValueFont.SetColor(135, 73, 158);

                        iTextSharp.text.Font vatCurrencyLightFont = new iTextSharp.text.Font(light, 15);
                        vatCurrencyLightFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font vatAmountLightFont = new iTextSharp.text.Font(light, 18);
                        vatAmountLightFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font totalAmountCurrencyMediumFont = new iTextSharp.text.Font(medium, 15);
                        totalAmountCurrencyMediumFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font totalAmountMediumFont = new iTextSharp.text.Font(medium, 18);
                        totalAmountMediumFont.SetColor(64, 64, 64);

                        iTextSharp.text.Font totalAmount_footer_MediumFont = new iTextSharp.text.Font(medium, 18);
                        totalAmount_footer_MediumFont.SetColor(255, 255, 255);

                        iTextSharp.text.Font currency_footer_LightFont = new iTextSharp.text.Font(medium, 12);
                        currency_footer_LightFont.SetColor(255, 255, 255);

                        #endregion ---------Fonts----------

                        #region ---------Header----------

                        iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(@_headerImg);
                        headerImg.ScalePercent(24f);
                        headerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        headerImg.BorderWidth = 0f;
                        headerImg.SetAbsolutePosition(0, 755);
                        document.Add(headerImg);

                        #endregion ---------Header----------

                        #region ---------Date----------

                        Paragraph datePara = new Paragraph(Convert.ToDateTime(startDate).ToString("MMMM", CultureInfo.InvariantCulture).ToUpper() + " " + Convert.ToDateTime(startDate).ToString("yyyy", CultureInfo.InvariantCulture), dateFont);
                        datePara.SpacingBefore = 24f;
                        datePara.IndentationLeft = 130f;
                        document.Add(datePara);

                        #endregion ---------Date----------

                        #region ---------Customer Name----------

                        Chunk firstName = new Chunk(customerData.Data.firstname, firstNameFont);
                        firstName.SetBackground(BaseColor.BLACK, 5, -5, 10, 0);
                        Paragraph namePara = new Paragraph(firstName);
                        namePara.SpacingBefore = 20f;
                        namePara.IndentationLeft = 50f;
                        document.Add(namePara);
                        Chunk lastName = new Chunk(customerData.Data.lastname, lastNameFont);
                        lastName.SetBackground(BaseColor.BLACK, 5, -5, 6, 0);
                        namePara = new Paragraph();
                        namePara.Add(lastName);
                        namePara.SpacingBefore = 32f;
                        namePara.IndentationLeft = 50f;
                        document.Add(namePara);

                        #endregion ---------Customer Name----------

                        #region ---------Infomation----------

                        iTextSharp.text.Image emailImg = iTextSharp.text.Image.GetInstance(@_emailIcon);
                        emailImg.ScalePercent(25f);

                        PdfPTable infoTBL = new PdfPTable(7);
                        infoTBL.SpacingBefore = 20f;
                        infoTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                        infoTBL.WidthPercentage = 72;
                        PdfPCell emailImgCell = new PdfPCell(emailImg);
                        emailImgCell.PaddingLeft = 40;
                        emailImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        emailImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        emailImgCell.PaddingTop = 5;
                        infoTBL.AddCell(emailImgCell);
                        PdfPCell emailCell = new PdfPCell(new Phrase(number.Email, infoFont));
                        emailCell.Colspan = 2;
                        emailCell.PaddingLeft = 5f;
                        emailCell.VerticalAlignment = Element.ALIGN_TOP;
                        emailCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        infoTBL.AddCell(emailCell);

                        iTextSharp.text.Image phoneImg = iTextSharp.text.Image.GetInstance(@_phoneNumberIcon);
                        phoneImg.ScalePercent(25f);

                        PdfPCell phoneImgCell = new PdfPCell(phoneImg);
                        phoneImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        phoneImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        phoneImgCell.PaddingTop = 4f;
                        infoTBL.AddCell(phoneImgCell);
                        string msisdn = "0" + number.BookedNumber.Remove(0, 3);
                        PdfPCell phoneCell = new PdfPCell(new Phrase(msisdn.Substring(0, 3) + " " + msisdn.Substring(2, 3) + " " + msisdn.Substring(5), infoFont));
                        phoneCell.PaddingLeft = 5f;
                        phoneCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        phoneCell.VerticalAlignment = Element.ALIGN_TOP;
                        infoTBL.AddCell(phoneCell);
                        document.Add(infoTBL);

                        iTextSharp.text.Image homeImg = iTextSharp.text.Image.GetInstance(@_homeIcon);
                        homeImg.ScalePercent(25f);

                        PdfPCell homeImgCell = new PdfPCell(homeImg);
                        homeImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        homeImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        homeImgCell.PaddingTop = 4f;
                        infoTBL.AddCell(homeImgCell);
                        PdfPCell homeCell = new PdfPCell(new Phrase("N/A", infoFont));
                        homeCell.PaddingLeft = 5f;
                        homeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        homeCell.VerticalAlignment = Element.ALIGN_TOP;
                        infoTBL.AddCell(homeCell);
                        document.Add(infoTBL);

                        #endregion ---------Infomation----------

                        #region ---------Invoice Header----------

                        PdfPTable invoiceHeaderTBL = new PdfPTable(6);
                        invoiceHeaderTBL.WidthPercentage = 100;
                        invoiceHeaderTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                        invoiceHeaderTBL.SpacingBefore = 20f;
                        invoiceHeaderTBL.DefaultCell.BorderColor = BaseColor.WHITE;
                        PdfPCell itemDescriptionCell = new PdfPCell(new Phrase("ITEM DESCRIPTION", tableHeaderAndFooterFont));
                        itemDescriptionCell.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                        itemDescriptionCell.PaddingLeft = 40f;
                        itemDescriptionCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        itemDescriptionCell.HorizontalAlignment = Element.ALIGN_LEFT;
                        itemDescriptionCell.VerticalAlignment = Element.ALIGN_TOP;
                        itemDescriptionCell.PaddingBottom = 10f;
                        itemDescriptionCell.PaddingTop = 2f;
                        PdfPTable itemDescriptionTBL = new PdfPTable(1);
                        itemDescriptionTBL.AddCell(itemDescriptionCell);
                        PdfPCell itemDescriptionCellTBL = new PdfPCell(itemDescriptionTBL);
                        itemDescriptionCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        itemDescriptionCellTBL.Colspan = 4;
                        itemDescriptionCellTBL.PaddingBottom = 10f;
                        itemDescriptionCellTBL.PaddingTop = 2f;

                        invoiceHeaderTBL.AddCell(itemDescriptionCellTBL);

                        PdfPCell vatCell = new PdfPCell(new Phrase("VAT 0%", tableHeaderAndFooterFont));
                        vatCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                        vatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        vatCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        vatCell.VerticalAlignment = Element.ALIGN_TOP;
                        vatCell.PaddingBottom = 10f;
                        vatCell.PaddingTop = 2f;
                        PdfPTable vatTBL = new PdfPTable(1);
                        vatTBL.AddCell(vatCell);
                        PdfPCell vatCellTBL = new PdfPCell(vatTBL);
                        vatCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        vatCellTBL.PaddingLeft = 2f;
                        vatCellTBL.PaddingBottom = 10f;
                        vatCellTBL.PaddingTop = 2f;
                        invoiceHeaderTBL.AddCell(vatCellTBL);

                        PdfPCell totalCell = new PdfPCell(new Phrase("TOTAL", tableHeaderAndFooterFont));
                        totalCell.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                        totalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        totalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        totalCell.PaddingBottom = 10f;
                        totalCell.PaddingTop = 2f;
                        totalCell.VerticalAlignment = Element.ALIGN_TOP;
                        PdfPTable totalTBL = new PdfPTable(1);
                        totalTBL.AddCell(totalCell);
                        PdfPCell totalCellTBL = new PdfPCell(totalTBL);
                        totalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        totalCellTBL.PaddingBottom = 10f;
                        totalCellTBL.PaddingTop = 2f;
                        totalCellTBL.PaddingLeft = 2f;
                        invoiceHeaderTBL.AddCell(totalCellTBL);

                        document.Add(invoiceHeaderTBL);

                        #endregion ---------Invoice Header----------

                        #region ---------Fill Tables----------
                        int rownumber = 0;
                        foreach (paymentHistoryData dt in paymentHistoryDatalist)
                        {
                            if (writer.GetVerticalPosition(false) < 150)
                            {
                                document.NewPage();
                            }
                            PdfPTable table = new PdfPTable(6);

                            BaseColor backgroundColor = (rownumber % 2 != 0) ? new iTextSharp.text.BaseColor(246, 246, 246) : new iTextSharp.text.BaseColor(246, 246, 246);

                            table.WidthPercentage = 100;
                            table.HorizontalAlignment = Element.ALIGN_CENTER;
                            PdfPCell serviceTypeCell = new PdfPCell(new Phrase(dt.ServiceType, serviceNameFont));
                            serviceTypeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            serviceTypeCell.PaddingBottom = 3;
                            PdfPTable servicesTBL = new PdfPTable(1);
                            servicesTBL.AddCell(serviceTypeCell);
                            foreach (ExternalApis.ServiceTypeDetails serviceDetails in dt.ServiceTypeDetails)
                            {
                                Chunk servicetype = new Chunk(serviceDetails.Type, serviceDetailsNameFont);
                                Chunk space = new Chunk(" ");
                                Chunk serviceValue = new Chunk(UnitMaping(serviceDetails.Unit, serviceDetails.Value, dt.ServiceType == _payAsYouGo), serviceDetailsValueFont);
                                Phrase phrase = new Phrase(servicetype);
                                phrase.Add(space);
                                phrase.Add(serviceValue);
                                PdfPCell servicesCell = new PdfPCell(phrase);
                                servicesCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                                servicesTBL.AddCell(servicesCell);
                            }
                            PdfPCell serviceTypeCellTBL = new PdfPCell(servicesTBL);
                            serviceTypeCellTBL.Colspan = 4;
                            serviceTypeCellTBL.PaddingLeft = 40f;
                            serviceTypeCellTBL.PaddingBottom = 10;
                            serviceTypeCellTBL.PaddingTop = 0;
                            serviceTypeCellTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                            serviceTypeCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            serviceTypeCellTBL.BackgroundColor = backgroundColor;

                            table.AddCell(serviceTypeCellTBL);

                            Phrase vatPhrase = new Phrase(new Chunk(_currency + " ", vatCurrencyLightFont));
                            vatPhrase.Add(new Chunk(dt.VAT.ToString(), vatAmountLightFont));
                            PdfPCell vatCellValue = new PdfPCell(vatPhrase);
                            vatCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            vatCellValue.BackgroundColor = backgroundColor;
                            vatCellValue.PaddingBottom = 10;
                            vatCellValue.PaddingTop = 0;
                            vatCellValue.VerticalAlignment = Element.ALIGN_TOP;
                            vatCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(vatCellValue);

                            Phrase amountPhrase = new Phrase(new Chunk(_currency + " ", totalAmountCurrencyMediumFont));
                            amountPhrase.Add(new Chunk(dt.Amount.ToString(), totalAmountMediumFont));
                            PdfPCell amountCellValue = new PdfPCell(amountPhrase);
                            amountCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            amountCellValue.BackgroundColor = backgroundColor;
                            amountCellValue.PaddingBottom = 10;
                            amountCellValue.PaddingTop = 0;
                            amountCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                            amountCellValue.VerticalAlignment = Element.ALIGN_TOP;
                            table.AddCell(amountCellValue);
                            document.Add(table);
                            rownumber++;
                        }
                        #endregion ---------Fill Tables----------

                        #region ---------Invoice Footer----------

                        PdfPTable invoiceFooterTBL = new PdfPTable(6);
                        invoiceFooterTBL.WidthPercentage = 100;
                        invoiceFooterTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                        invoiceFooterTBL.SpacingBefore = 0f;
                        invoiceFooterTBL.DefaultCell.BorderColor = BaseColor.WHITE;

                        PdfPCell emptyCell_Footer = new PdfPCell(new Phrase(string.Empty));
                        emptyCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        emptyCell_Footer.Colspan = 2;
                        invoiceFooterTBL.AddCell(emptyCell_Footer);

                        PdfPCell itemDescriptionCell_Footer = new PdfPCell(new Phrase("TOTAL PAID", tableHeaderAndFooterFont));
                        itemDescriptionCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                        itemDescriptionCell_Footer.PaddingLeft = 20f;
                        itemDescriptionCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        itemDescriptionCell_Footer.PaddingBottom = 12;
                        itemDescriptionCell_Footer.PaddingTop = 3;
                        itemDescriptionCell_Footer.HorizontalAlignment = Element.ALIGN_LEFT;
                        itemDescriptionCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                        PdfPTable itemDescriptionTBL_Footer = new PdfPTable(1);
                        itemDescriptionTBL_Footer.AddCell(itemDescriptionCell_Footer);
                        PdfPCell itemDescriptionCellTBL_Footer = new PdfPCell(itemDescriptionTBL_Footer);
                        itemDescriptionCellTBL_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        itemDescriptionCellTBL_Footer.PaddingBottom = 12;
                        itemDescriptionCellTBL_Footer.PaddingTop = 3;
                        itemDescriptionCellTBL_Footer.Colspan = 2;

                        invoiceFooterTBL.AddCell(itemDescriptionCellTBL_Footer);

                        Phrase totalVatPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                        totalVatPhrase.Add(new Phrase(paymentHistoryDatalist.Sum(p => p.VAT).ToString(), totalAmount_footer_MediumFont));
                        PdfPCell vatTotalCell = new PdfPCell(totalVatPhrase);
                        vatTotalCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                        vatTotalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        vatTotalCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        vatTotalCell.PaddingBottom = 12;
                        vatTotalCell.PaddingTop = 3;
                        vatTotalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PdfPTable vatTotalTBL = new PdfPTable(1);
                        vatTotalTBL.AddCell(vatTotalCell);
                        PdfPCell vatTotalCellTBL = new PdfPCell(vatTotalTBL);
                        vatTotalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        vatTotalCellTBL.PaddingBottom = 12;
                        vatTotalCellTBL.PaddingTop = 3;
                        vatTotalCellTBL.PaddingLeft = 2;

                        invoiceFooterTBL.AddCell(vatTotalCellTBL);

                        Phrase totalAmountPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                        totalAmountPhrase.Add(new Phrase(paymentHistoryDatalist.Sum(p => p.Amount).ToString(), totalAmount_footer_MediumFont));
                        PdfPCell totalCell_Footer = new PdfPCell(totalAmountPhrase);
                        totalCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                        totalCell_Footer.HorizontalAlignment = Element.ALIGN_CENTER;
                        totalCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                        totalCell_Footer.PaddingBottom = 12;
                        totalCell_Footer.PaddingTop = 3;
                        totalCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PdfPTable FooterTotalTBL = new PdfPTable(1);
                        FooterTotalTBL.AddCell(totalCell_Footer);
                        PdfPCell totalCell_FooterCellTBL = new PdfPCell(FooterTotalTBL);
                        totalCell_FooterCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        totalCell_FooterCellTBL.PaddingBottom = 12;
                        totalCell_FooterCellTBL.PaddingTop = 3;
                        totalCell_FooterCellTBL.PaddingLeft = 2;
                        invoiceFooterTBL.AddCell(totalCell_FooterCellTBL);

                        document.Add(invoiceFooterTBL);

                        #endregion ---------Invoice Footer----------

                        #region ---------Footer Image----------

                        iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(@_footerImg);
                        footerImg.ScalePercent(24f);
                        footerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        footerImg.BorderWidth = 0f;
                        footerImg.SetAbsolutePosition(40, 20);
                        document.Add(footerImg);

                        #endregion ---------Footer Image----------

                        document.Close();
                        byte[] returnDataBytes = memory.ToArray();
                        returnData = new MemoryStream(returnDataBytes);
                        DMSContract DMSContractobj = new DMSContract() { Base64 = Convert.ToBase64String(returnDataBytes), Description = "AccountStatement-email=" + number.Email + ",regId=" + number.RegId + ",CustromerId=" + customerData.Data.contactid, FileName = "AccountStatement_" + regId + "_" + startDate.ToString("yyyyMMdd") };
                        DocumentDetails documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                        if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                        {
                            responseCode = ResponseCode.FAILED;
                            return response;
                        }
                        db.AccountStatementHistory.Add(new AccountStatementHistory()
                        {
                            AccountStatementDate = startDate,
                            DocumentId = documentdetails.DocumentId.ToString(),
                            CreationDate = DateTime.Now,
                            RegId = regId
                        });
                        db.SaveChanges();
                        HttpClientContext.Add("uniqueDeviceId", number.Email);
                        HttpClientContext.Add("DMSId", documentdetails.DocumentId.ToString());
                        HttpClientContext.Add("Attachment_Filename", _filename + "-" + Convert.ToDateTime(startDate).ToString("MMMM", CultureInfo.InvariantCulture).ToUpper() + " " + Convert.ToDateTime(startDate).ToString("yyyy", CultureInfo.InvariantCulture));

                        //SaveData("test", returnDataBytes);
                    }
                }
                responseCode = ResponseCode.Success;
                return response;
            }
        }

        private string UnitMaping(string unit, double value, bool isPayAsYouGo)
        {
            if (unit.ToLower() == "milliseconds" && isPayAsYouGo)
            {
                return Math.Ceiling(TimeSpan.FromMilliseconds(value).TotalMinutes).ToString() + " min";
            }
            else if (unit.ToLower() == "milliseconds" && !isPayAsYouGo)
            {
                return Math.Ceiling(TimeSpan.FromMilliseconds(value).TotalMinutes).ToString() + " min/SMS";
            }
            else if (unit.ToLower() == "sms")
            {
                return value.ToString() + " SMS";
            }
            else if (unit.ToLower() == "bytes")
            {
                string size = "0 Bytes";
                if (value >= 1073741824.0)
                    size = String.Format("{0:##.##}", value / 1073741824.0) + " GB";
                else
                    size = String.Format("{0:##.##}", value / 1048576.0) + " MB";
                return size;
            }
            return string.Empty;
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

        public List<paymentHistoryData> Logs(List<ExternalApis.PaymentHistory> paymentHistoryLogs, List<ExternalApis.UsageHistory> UsageHistory, List<LP.WSC.DataAccess.PlanType> plantypes)
        {
            List<paymentHistoryData> Logs = new List<paymentHistoryData>();
            List<ExternalApis.ServiceTypeDetails> usageDetails = new List<ExternalApis.ServiceTypeDetails>();
            foreach (ExternalApis.UsageHistory item in UsageHistory.Where(
                p => p.Value > 0 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name
                                 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name
                                 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name))
            {
                string type = string.Empty;
                if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name == item.Type)
                {
                    type = _usageLocalCalls;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name == item.Type)
                {
                    type = _usageLocalSMS;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name == item.Type)
                {
                    type = _usageInternationalcalls;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_INT).Name == item.Type)
                {
                    type = _usageInternationalSMS;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name == item.Type)
                {
                    type = _usageData;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name == item.Type)
                {
                    type = _usageDataSocail;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name == item.Type)
                {
                    type = _usageDataRoaming;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_IN_ROM).Name == item.Type || plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_OUT_ROM).Name == item.Type)
                {
                    type = _usageRoamingCalls;
                }
                else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_ROM).Name == item.Type)
                {
                    type = _usageRoamingSMS;
                }
                usageDetails.Add(new ExternalApis.ServiceTypeDetails() { Unit = item.Unit, Value = item.Value, Type = type });
            }
            if (usageDetails.Count > 0)
            {
                Logs.Add(new paymentHistoryData() { Amount = Convert.ToDouble(UsageHistory.Where(
                p => p.Value > 0 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name
                                 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name
                                 && p.Type != plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name)
                                 .Sum(p => p.Amount)), ServiceType = _payAsYouGo, VAT = 0, ServiceTypeDetails = usageDetails });
            }
            foreach (ExternalApis.PaymentHistory usr in paymentHistoryLogs)
            {
                paymentHistoryData paymentHistoryData = new paymentHistoryData();
                paymentHistoryData.ServiceType = usr.ServiceType.ToLower() == "plans" ? _monthlyRenewal : usr.ServiceType;
                paymentHistoryData.Amount = usr.Amount;
                paymentHistoryData.ServiceTypeDetails = usr.ServiceTypeDetails;
                paymentHistoryData.VAT = 0;
                if (paymentHistoryData.ServiceTypeDetails != null)
                {
                    foreach (ExternalApis.ServiceTypeDetails service in paymentHistoryData.ServiceTypeDetails)
                    {
                        if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name == service.Type || plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name == service.Type)
                        {
                            service.Type = _historyLocal;
                        }
                        else if (plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name == service.Type || plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_INT).Name == service.Type)
                        {
                            service.Type = _historyInternational;
                        }
                        else if (service.Type == plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name)
                        {
                            service.Type = _historyData;
                        }
                        else if (service.Type == plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name)
                        {
                            service.Type = _historyDataSocail;
                        }
                        else if (service.Type == plantypes.FirstOrDefault(p => p.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name)
                        {
                            service.Type = _historyDataRoaming;
                        }
                    }
                }
                Logs.Add(paymentHistoryData);
            }
            return Logs;
        }
    }

    public class paymentHistoryData
    {
        public string ServiceType { get; set; }
        public double Amount { get; set; }
        public double VAT { get; set; }
        public List<ExternalApis.ServiceTypeDetails> ServiceTypeDetails { get; set; }
    }

}