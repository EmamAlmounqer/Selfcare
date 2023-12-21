using DMSIntegration;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Hosting;

using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System.Text.RegularExpressions;

namespace DocumentsGenerator
{

    public class AccountStatementPDF : PdfPageEventHelper
    {
        private static List<string> _PAYG = ConfigurationManager.AppSettings["PAYGValue"]?.Split(',').ToList();

        private static string _footerImg = ConfigurationManager.AppSettings["footerImg"];
        private static string _emailIcon = ConfigurationManager.AppSettings["emailIcon"];
        private static string _phoneNumberIcon = ConfigurationManager.AppSettings["phoneNumberIcon"];
        private static string _homeIcon = ConfigurationManager.AppSettings["homeIcon"];
        private static string _headerImg = ConfigurationManager.AppSettings["headerImg"];
        private static string _headerImgAR = ConfigurationManager.AppSettings["headerImg_AR"];
        private static string _Arabic = ConfigurationManager.AppSettings["Arabic"];


        private static string _extraBoldFontPath = ConfigurationManager.AppSettings["ExtraBoldFontPath"];
        private static string CurrencyDescription = ConfigurationManager.AppSettings["CurrencyDescription"];
        private static string ARCurrencyDescription = ConfigurationManager.AppSettings["ARCurrencyDescription"];
        private static string _lightFontPath = ConfigurationManager.AppSettings["LightFontPath"];
        private static string _mediumFontPath = ConfigurationManager.AppSettings["MediumFontPath"];
        private static string _boldFontPath = ConfigurationManager.AppSettings["BoldFontPath"];
        private static string _regularFontPath = ConfigurationManager.AppSettings["RegularFontPath"];

        private static string _extraBoldFontPathAR = ConfigurationManager.AppSettings["ExtraBoldFontPathAR"];
        private static string _lightFontPathAR = ConfigurationManager.AppSettings["LightFontPathAR"];
        private static string _mediumFontPathAR = ConfigurationManager.AppSettings["MediumFontPathAR"];
        private static string _boldFontPathAR = ConfigurationManager.AppSettings["BoldFontPathAR"];
        private static string _regularFontPathAR = ConfigurationManager.AppSettings["RegularFontPath"];

        private static float _regularFontSize = float.Parse(ConfigurationManager.AppSettings["RegularFontSize"] ?? "12");
        private static float _customerNameFontSize = float.Parse(ConfigurationManager.AppSettings["CustomerNameFontSize"] ?? "12");
        private static float _headerLabelsFontSize = float.Parse(ConfigurationManager.AppSettings["HeaderLabelsFontSize"] ?? "12");

        private static float _h1FontSize = float.Parse(ConfigurationManager.AppSettings["H1FontSize"] ?? "16");
        private static float _h2FontSize = float.Parse(ConfigurationManager.AppSettings["H2FontSize"] ?? "14");

        private static string _filename = ConfigurationManager.AppSettings["Filename"];

        private const string _currency = "SAR";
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

        public AccountStatementResponse AccountStatement(AccountStatementData accountStatementData)
        {
            System.IO.Stream returnData = null;
            string CustomerName = "";
            AccountStatementResponse accountStatementResponse = new AccountStatementResponse();
            MemoryStream memory = null;
            Document document = new Document(new iTextSharp.text.Rectangle(288f, 144f), 0, 0, 0, 0);
            memory = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, memory);
            PageEventHelper pageEventHelper = new PageEventHelper();
            writer.PageEvent = pageEventHelper;

            document.SetMargins(0, 0, 0, 20);
            document.SetPageSize(iTextSharp.text.PageSize.A4);
            document.Open();

            #region -----------Filling DataTables-----------

            if (accountStatementData != null)
            {


                #endregion -----------Filling DataTables-----------

                #region ---------Fonts----------

                BaseFont fntExtraBold = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_extraBoldFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntLight = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_lightFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntMedium = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _mediumFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntBold = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _boldFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntBoldAR = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _boldFontPathAR), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font dateFont = new iTextSharp.text.Font(fntLight, _regularFontSize);

                SetFontColor(dateFont);
                iTextSharp.text.Font labelFont = new iTextSharp.text.Font(fntBold, _regularFontSize);
                labelFont.IsBold();
                SetFontColor(labelFont);

                iTextSharp.text.Font customerNameFont = new iTextSharp.text.Font(fntBold, _customerNameFontSize);
                SetFontColor(customerNameFont);

                iTextSharp.text.Font customerNameFontAR = new iTextSharp.text.Font(fntBoldAR, _customerNameFontSize);
                SetFontColor(customerNameFont);

                iTextSharp.text.Font lastNameFont = new iTextSharp.text.Font(fntExtraBold, 50);
                SetFontColor(lastNameFont);

                iTextSharp.text.Font infoFont = new iTextSharp.text.Font(fntLight, 12);
                SetFontColor(infoFont);

                iTextSharp.text.Font tableHeaderAndFooterFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(tableHeaderAndFooterFont);

                iTextSharp.text.Font serviceNameFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(serviceNameFont);

                iTextSharp.text.Font serviceDetailsNameFont = new iTextSharp.text.Font(fntLight, 12);
                serviceDetailsNameFont.SetColor(139, 139, 139);

                iTextSharp.text.Font serviceDetailsValueFont = new iTextSharp.text.Font(fntMedium, 12);
                serviceDetailsValueFont.SetColor(135, 73, 158);

                iTextSharp.text.Font vatCurrencyLightFont = new iTextSharp.text.Font(fntLight, 15);
                SetFontColor(vatCurrencyLightFont);

                iTextSharp.text.Font vatAmountLightFont = new iTextSharp.text.Font(fntLight, 18);
                SetFontColor(vatAmountLightFont);

                iTextSharp.text.Font totalAmountCurrencyMediumFont = new iTextSharp.text.Font(fntMedium, 15);
                SetFontColor(totalAmountCurrencyMediumFont);

                iTextSharp.text.Font totalAmountMediumFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(totalAmountMediumFont);

                iTextSharp.text.Font totalAmount_footer_MediumFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(totalAmount_footer_MediumFont);

                iTextSharp.text.Font currency_footer_LightFont = new iTextSharp.text.Font(fntMedium, 12);
                SetFontColor(currency_footer_LightFont);

                iTextSharp.text.Font greyHead = new iTextSharp.text.Font(fntBold, _h2FontSize);
                greyHead.IsBold();
                SetGreyFontColor(greyHead);

                iTextSharp.text.Font Head = new iTextSharp.text.Font(fntBold, _h2FontSize);
                Head.IsBold();
                SetFontColor(Head);

                #endregion ---------Fonts----------

                #region ---------Header----------

                iTextSharp.text.Image headerImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_headerImg));
                headerImg.ScalePercent(50f);
                headerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
                headerImg.BorderWidth = 0f;
                headerImg.SetAbsolutePosition(0, 700);
                //headerImg.SpacingAfter = 150f;
                //headerImg.SpacingBefore= 20f;
                document.Add(headerImg);

                #endregion ---------Header----------

                #region ---------Customer Name----------


                PdfPTable infoTBL = new PdfPTable(5);

                infoTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                infoTBL.WidthPercentage = 95;


                //PdfPTable infoTBL = new PdfPTable(5);

                //infoTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                //infoTBL.WidthPercentage = 95;
                //PdfPCell NameCell = new PdfPCell(new Phrase(accountStatementData.CustomerName, customerNameFont));
                //NameCell.Colspan = 3;
                //NameCell.PaddingLeft = 40f;
                //NameCell.VerticalAlignment = Element.ALIGN_TOP;
                //NameCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                //infoTBL.AddCell(NameCell);

                #endregion ---------Customer Name----------

                #region ------------Account No------------


                PdfPCell AccountLabel = new PdfPCell(new Phrase("Account", labelFont));
                AccountLabel.Colspan = 1;
                AccountLabel.PaddingLeft = 30f;
                AccountLabel.VerticalAlignment = Element.ALIGN_TOP;
                AccountLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                AccountLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountLabel.MinimumHeight = 20f;
                infoTBL.AddCell(AccountLabel);

                PdfPCell AccountNO = new PdfPCell(new Phrase(accountStatementData.AccountNo, infoFont));
                AccountNO.Colspan = 1;
                AccountNO.PaddingRight = 5f;
                AccountNO.VerticalAlignment = Element.ALIGN_TOP;
                AccountNO.HorizontalAlignment = Element.ALIGN_RIGHT;
                AccountNO.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountNO.MinimumHeight = 20f;
                infoTBL.AddCell(AccountNO);
                if (accountStatementData.CustomerName != null)
                {
                    CustomerName = Regex.Replace(accountStatementData.CustomerName, @"\s+", " ");
                    accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                }
                else
                {
                    accountStatementData.CustomerName = "";
                }

                PdfPCell NameCell = new PdfPCell(new Phrase(CustomerName, Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$") ? customerNameFont : customerNameFontAR));
                //accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                if (!Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$"))
                {
                    NameCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                    NameCell.HorizontalAlignment = Element.ALIGN_LEFT;
                }
                else
                {
                    NameCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                }
                NameCell.Colspan = 3;
                NameCell.PaddingLeft = 5f;
                NameCell.VerticalAlignment = Element.ALIGN_TOP;
                NameCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                NameCell.PaddingLeft = 40f;
                NameCell.MinimumHeight = 20f;
                infoTBL.AddCell(NameCell);

                #endregion

                #region ---------Emial----------

                //CustomerName = Regex.Replace(accountStatementData.CustomerName, @"\s+", " ");
                //accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                //PdfPCell NameCell4 = new PdfPCell(new Phrase(""));
                ////accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                //if (!Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$"))
                //{ NameCell4.RunDirection = PdfWriter.RUN_DIRECTION_RTL; }
                //NameCell4.Colspan = 3;
                //NameCell4.PaddingLeft = 5f;
                //NameCell4.VerticalAlignment = Element.ALIGN_TOP;
                //NameCell4.HorizontalAlignment = Element.ALIGN_RIGHT;
                //NameCell4.Border = iTextSharp.text.Rectangle.NO_BORDER;
                //NameCell4.PaddingLeft = 40f;
                //NameCell4.MinimumHeight = 20f;

                //infoTBL.AddCell(NameCell4);




                PdfPCell EmialLabel = new PdfPCell(new Phrase("Email", labelFont));
                EmialLabel.Colspan = 1;
                EmialLabel.PaddingLeft = 30f;
                EmialLabel.VerticalAlignment = Element.ALIGN_TOP;
                EmialLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                EmialLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                EmialLabel.MinimumHeight = 20f;

                infoTBL.AddCell(EmialLabel);

                PdfPCell EmailCell = new PdfPCell(new Phrase(accountStatementData.Email, infoFont));
                EmailCell.Colspan = 1;
                EmailCell.PaddingLeft = -70f;
                EmailCell.VerticalAlignment = Element.ALIGN_TOP;
                EmailCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                EmailCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                EmailCell.MinimumHeight = 20f;
                infoTBL.AddCell(EmailCell);


                //CustomerName = Regex.Replace(accountStatementData.CustomerName, @"\s+", " ");
                //accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                //PdfPCell NameCell2 = new PdfPCell(new Phrase(""));
                ////accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                //if (!Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$"))
                //{ NameCell2.RunDirection = PdfWriter.RUN_DIRECTION_RTL; }
                //NameCell2.Colspan = 3;
                //NameCell2.PaddingLeft = 5f;
                //NameCell2.VerticalAlignment = Element.ALIGN_TOP;
                //NameCell2.HorizontalAlignment = Element.ALIGN_RIGHT;
                //NameCell2.Border = iTextSharp.text.Rectangle.NO_BORDER;
                //NameCell2.PaddingLeft = 40f;
                //NameCell2.MinimumHeight = 20f;
                //infoTBL.AddCell(NameCell2);

                #endregion ---------Emial----------


                #region ---------Date----------

                PdfPCell EmptyLabel = new PdfPCell(new Phrase(""));
                EmptyLabel.Colspan = 3;
                EmptyLabel.PaddingRight = 5f;
                EmptyLabel.VerticalAlignment = Element.ALIGN_TOP;
                EmptyLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                EmptyLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                EmptyLabel.PaddingLeft = 40f;
                EmptyLabel.MinimumHeight = 20f;
                infoTBL.AddCell(EmptyLabel);

                //infoTBL.AddCell(NameCell2);

                DateTime dtStartDate = Convert.ToDateTime(accountStatementData.StartDate);
                DateTime dtEndDate = Convert.ToDateTime(accountStatementData.EndDate);
                string periodText = $"{dtStartDate.Day} {dtStartDate.ToString(dtStartDate.Year == dtEndDate.Year ? "MMM" : "MMM yyyy")} - {dtEndDate.Day} {dtEndDate.ToString("MMM yyyy")}";

                PdfPCell periodLabel = new PdfPCell(new Phrase("Period", labelFont));
                periodLabel.Colspan = 1;
                periodLabel.PaddingLeft = 30f;
                periodLabel.VerticalAlignment = Element.ALIGN_TOP;
                periodLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                periodLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                periodLabel.MinimumHeight = 20f;
                infoTBL.AddCell(periodLabel);



                PdfPCell periodCell = new PdfPCell(new Phrase(periodText, infoFont));
                periodCell.Colspan = 1;
                periodCell.PaddingLeft = -70f;
                periodCell.VerticalAlignment = Element.ALIGN_TOP;
                periodCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                periodCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                periodCell.MinimumHeight = 20f;
                infoTBL.AddCell(periodCell);





                #endregion ---------Date----------




                #region ---------Infomation----------

                PdfPCell emptyspace = new PdfPCell(new Phrase("", Head));
                emptyspace.Colspan = 5;
                emptyspace.PaddingLeft = 40f;
                emptyspace.VerticalAlignment = Element.ALIGN_TOP;
                emptyspace.HorizontalAlignment = Element.ALIGN_LEFT;
                emptyspace.Border = iTextSharp.text.Rectangle.NO_BORDER;
                emptyspace.MinimumHeight = 40f;
                infoTBL.AddCell(emptyspace);

                PdfPCell Header = new PdfPCell(new Phrase("Summary of charges " + accountStatementData.MSISDN, Head));
                Header.Colspan = 3;
                Header.PaddingLeft = 40f;
                Header.VerticalAlignment = Element.ALIGN_TOP;
                Header.HorizontalAlignment = Element.ALIGN_LEFT;
                Header.Border = iTextSharp.text.Rectangle.NO_BORDER;
                infoTBL.AddCell(Header);


                PdfPCell GreyHeader = new PdfPCell(new Phrase(CurrencyDescription, Head));
                GreyHeader.Colspan = 2;
                GreyHeader.PaddingRight = 5f;
                GreyHeader.VerticalAlignment = Element.ALIGN_TOP;
                GreyHeader.HorizontalAlignment = Element.ALIGN_RIGHT;
                GreyHeader.Border = iTextSharp.text.Rectangle.NO_BORDER;
                infoTBL.AddCell(GreyHeader);





                document.Add(new Paragraph(165, "\u00a0"));
                document.Add(infoTBL);

                document.Add(new Paragraph(5, "\u00a0"));
                LineSeparator line = new LineSeparator(1f, 90f, new BaseColor(164, 164, 164), Element.ALIGN_MIDDLE, 1);
                document.Add(line);
                document.Add(new Paragraph(2, "\u00a0"));

                PdfPTable DataTBL = new PdfPTable(5);


                #endregion ---------Infomation----------

                #region ---------Data---------- 


                DataTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                DataTBL.WidthPercentage = 95;


                PdfPCell AccountStartingDateCell = new PdfPCell(new Phrase("Account Balance " + $"{ dtStartDate.Day } { dtStartDate.ToString("MMM yyyy") }", Head));
                AccountStartingDateCell.Colspan = 3;
                AccountStartingDateCell.PaddingLeft = 40f;
                AccountStartingDateCell.VerticalAlignment = Element.ALIGN_TOP;
                AccountStartingDateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                DataTBL.AddCell(AccountStartingDateCell);



                PdfPCell AccountStartingBalanceCell = new PdfPCell(new Phrase(accountStatementData.StartingBalance.ToString(), Head));
                AccountStartingBalanceCell.Colspan = 2;
                AccountStartingBalanceCell.PaddingRight = 5f;
                AccountStartingBalanceCell.VerticalAlignment = Element.ALIGN_TOP;
                AccountStartingBalanceCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountStartingBalanceCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                DataTBL.AddCell(AccountStartingBalanceCell);

                PdfPCell emptyspace20 = new PdfPCell(new Phrase("", Head));
                emptyspace20.Colspan = 5;
                emptyspace20.PaddingLeft = 40f;
                emptyspace20.VerticalAlignment = Element.ALIGN_TOP;
                emptyspace20.HorizontalAlignment = Element.ALIGN_LEFT;
                emptyspace20.Border = iTextSharp.text.Rectangle.NO_BORDER;
                emptyspace20.MinimumHeight = 20f;
                DataTBL.AddCell(emptyspace20);


                PdfPCell PaymentsVatCell = new PdfPCell(new Phrase("Payments (Including VAT) ", Head));
                PaymentsVatCell.Colspan = 5;
                PaymentsVatCell.PaddingLeft = 40f;
                PaymentsVatCell.VerticalAlignment = Element.ALIGN_TOP;
                PaymentsVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                PaymentsVatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                PaymentsVatCell.PaddingBottom = 10f;
                DataTBL.AddCell(PaymentsVatCell);


                using (WSCEntities db = new WSCEntities())
                {
                    #region ---------Payments Data---------- 
                    double TotalVatInc = 0;
                    double TotalVatExc = 0;
                    double vatAmount = 0;
                    foreach (LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions record in accountStatementData.PaymentTransactions.Where(r => r.Amount > 0))
                    {
                        DateTime cstTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(Convert.ToDateTime(record.Datetime), TimeZoneInfo.Local.Id, "Arabian Standard Time");
                        PdfPCell PaymentDate = new PdfPCell(new Phrase($"{ (cstTime.Day >= 10 ? cstTime.Day.ToString() : "0" + cstTime.Day.ToString())} { Convert.ToDateTime(cstTime).ToString("MMM") }", infoFont));
                        PaymentDate.Colspan = 1;
                        PaymentDate.PaddingLeft = 60f;
                        PaymentDate.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDate.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDate.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDate);

                        if (record.ServiceType != null)
                        {
                            //if (!_PAYG.Any(s => s == (record.ServiceType)))
                            //{
                            record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueEN;
                            //}
                            ////else
                            ////{
                            ////    record.ServiceType = "PAYG";
                            ////    record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueEN;
                            ////}

                        }




                        PdfPCell PaymentDetails = new PdfPCell(new Phrase(record.ServiceType, infoFont));
                        PaymentDetails.Colspan = 3;
                        PaymentDetails.PaddingLeft = 5f;
                        PaymentDetails.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDetails.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDetails);
                        double vat = record.VAT;
                        record.Amount = record.Amount + vat;
                        PdfPCell PaymentAmount = new PdfPCell(new Phrase(record.Amount.ToString("#,##0.00"), infoFont));
                        PaymentAmount.Colspan = 1;
                        PaymentAmount.PaddingRight = 5f;
                        PaymentAmount.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentAmount.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentAmount.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DataTBL.AddCell(PaymentAmount);

                        TotalVatInc += record.Amount;
                        vatAmount += vat;
                        TotalVatExc += record.Amount - vat;
                    }

                    #endregion ---------Payments Data---------- 


                    PdfPCell totalPaymentsVatCell = new PdfPCell(new Phrase("Total Payments (Including VAT) ", Head));
                    totalPaymentsVatCell.Colspan = 3;
                    totalPaymentsVatCell.PaddingLeft = 40f;
                    totalPaymentsVatCell.PaddingTop = 10f;
                    totalPaymentsVatCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsVatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(totalPaymentsVatCell);


                    PdfPCell totalPaymentsVatAmountCell = new PdfPCell(new Phrase(TotalVatInc.ToString("#,##0.00"), Head));
                    totalPaymentsVatAmountCell.Colspan = 2;
                    totalPaymentsVatAmountCell.PaddingRight = 5f;
                    totalPaymentsVatAmountCell.PaddingTop = 10f;
                    totalPaymentsVatAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsVatAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsVatAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalPaymentsVatAmountCell);


                    PdfPCell VatCell = new PdfPCell(new Phrase("VAT", Head));
                    VatCell.Colspan = 3;
                    VatCell.PaddingLeft = 40f;
                    VatCell.VerticalAlignment = Element.ALIGN_TOP;
                    VatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    VatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(VatCell);


                    PdfPCell VATAmountCell = new PdfPCell(new Phrase(vatAmount.ToString("#,##0.00"), Head));
                    VATAmountCell.Colspan = 2;
                    VATAmountCell.PaddingRight = 5f;
                    VATAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    VATAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    VATAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(VATAmountCell);



                    PdfPCell totalPaymentsCell = new PdfPCell(new Phrase("Total Payments (Excluding VAT)", Head));
                    totalPaymentsCell.Colspan = 3;
                    totalPaymentsCell.PaddingLeft = 40f;
                    totalPaymentsCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(totalPaymentsCell);


                    PdfPCell totalPaymentsAmountCell = new PdfPCell(new Phrase(TotalVatExc.ToString("#,##0.00"), Head));
                    totalPaymentsAmountCell.Colspan = 2;
                    totalPaymentsAmountCell.PaddingRight = 5f;
                    totalPaymentsAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalPaymentsAmountCell);

                    DataTBL.AddCell(emptyspace20);



                    PdfPCell ChargesVatCell = new PdfPCell(new Phrase("Charges ", Head));
                    ChargesVatCell.Colspan = 5;
                    ChargesVatCell.PaddingLeft = 40f;
                    ChargesVatCell.VerticalAlignment = Element.ALIGN_TOP;
                    ChargesVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    ChargesVatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    ChargesVatCell.PaddingBottom = 10f;
                    DataTBL.AddCell(ChargesVatCell);


                    #region ---------Cahrges Data---------- 
                    double TotalChargesVatInc = 0;
                    //double TotalChargesVatExc = 0;
                    //double vatChargesAmount = 0;
                    foreach (LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions record in accountStatementData.PaymentTransactions.Where(r => r.Amount < 0))
                    {
                        DateTime cstTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(Convert.ToDateTime(record.Datetime), TimeZoneInfo.Local.Id, "Arabian Standard Time");
                        PdfPCell PaymentDate = new PdfPCell(new Phrase($"{ (cstTime.Day >= 10 ? cstTime.Day.ToString() : "0" + cstTime.Day.ToString())} {cstTime.ToString("MMM") }", infoFont));
                        PaymentDate.Colspan = 1;
                        PaymentDate.PaddingLeft = 60f;
                        PaymentDate.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDate.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDate.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDate);
                        if (record.ServiceType != null)
                        {
                            //if (!_PAYG.Any(s => s == (record.ServiceType)))
                            //{
                            record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueEN;
                            //}
                            //else
                            //{
                            //record.ServiceType = "PAYG";
                            //record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueEN;
                            //}



                        }
                        PdfPCell PaymentDetails = new PdfPCell(new Phrase(record.ServiceType, infoFont));
                        PaymentDetails.Colspan = 3;
                        PaymentDetails.PaddingLeft = 5f;
                        PaymentDetails.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDetails.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDetails);


                        PdfPCell PaymentAmount = new PdfPCell(new Phrase(record.Amount.ToString("#,##0.00"), infoFont));
                        PaymentAmount.Colspan = 1;
                        PaymentAmount.PaddingRight = 5f;
                        PaymentAmount.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentAmount.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentAmount.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DataTBL.AddCell(PaymentAmount);

                        TotalChargesVatInc += record.Amount;
                        //TotalChargesVatExc += record.VAT;
                        //vatChargesAmount += record.Amount - record.VAT;
                    }


                    PdfPCell totalChargesCell = new PdfPCell(new Phrase("Total Charges", Head));
                    totalChargesCell.Colspan = 3;
                    totalChargesCell.PaddingLeft = 40f;
                    totalChargesCell.PaddingTop = 10f;
                    totalChargesCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalChargesCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalChargesCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(totalChargesCell);


                    PdfPCell totalCahrgesAmountCell = new PdfPCell(new Phrase(TotalChargesVatInc.ToString("#,##0.00"), Head));
                    totalCahrgesAmountCell.Colspan = 2;
                    totalCahrgesAmountCell.PaddingRight = 5f;
                    totalCahrgesAmountCell.PaddingTop = 10f;
                    totalCahrgesAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalCahrgesAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalCahrgesAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalCahrgesAmountCell);
                    #endregion ---------Charges Data---------- 

                    DataTBL.AddCell(emptyspace20);

                    PdfPCell AccountEndDateCell = new PdfPCell(new Phrase("Account Balance " + $"{ dtEndDate.Day } { dtEndDate.ToString("MMM yyyy") }", Head));
                    AccountEndDateCell.Colspan = 3;
                    AccountEndDateCell.PaddingLeft = 40f;
                    AccountEndDateCell.VerticalAlignment = Element.ALIGN_TOP;
                    AccountEndDateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    DataTBL.AddCell(AccountEndDateCell);

                    PdfPCell AccountEndBalanceCell = new PdfPCell(new Phrase(accountStatementData.EndingBalance.ToString(), Head));
                    AccountEndBalanceCell.Colspan = 2;
                    AccountEndBalanceCell.PaddingRight = 5f;
                    AccountEndBalanceCell.VerticalAlignment = Element.ALIGN_TOP;
                    AccountEndBalanceCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    AccountEndBalanceCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(AccountEndBalanceCell);

                    document.Add(DataTBL);

                    OnEndPage(writer, document);
                    //iTextSharp.text.Image emailImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_emailIcon));
                    //emailImg.ScalePercent(25f);

                    //PdfPTable infoTBL1 = new PdfPTable(7);
                    //infoTBL.SpacingBefore = 20f;
                    //infoTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                    //infoTBL.WidthPercentage = 77;
                    //PdfPCell emailImgCell = new PdfPCell(emailImg);
                    //emailImgCell.PaddingLeft = 40;
                    //emailImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //emailImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //emailImgCell.PaddingTop = 5;
                    //infoTBL.AddCell(emailImgCell);
                    //PdfPCell emailCell = new PdfPCell(new Phrase(accountStatementData.Email, infoFont));
                    //emailCell.Colspan = 2;
                    //emailCell.PaddingLeft = 5f;
                    //emailCell.VerticalAlignment = Element.ALIGN_TOP;
                    //emailCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //infoTBL.AddCell(emailCell);

                    //iTextSharp.text.Image phoneImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_phoneNumberIcon));
                    //phoneImg.ScalePercent(25f);

                    //PdfPCell phoneImgCell = new PdfPCell(phoneImg);
                    //phoneImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //phoneImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //phoneImgCell.PaddingTop = 4f;
                    //infoTBL.AddCell(phoneImgCell);
                    //string msisdn = "0" + accountStatementData.MSISDN.Remove(0, 3);
                    //PdfPCell phoneCell = new PdfPCell(new Phrase(msisdn.Substring(0, 3) + " " + msisdn.Substring(2, 3) + " " + msisdn.Substring(5), infoFont));
                    //phoneCell.PaddingLeft = 5f;
                    //phoneCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //phoneCell.VerticalAlignment = Element.ALIGN_TOP;
                    //infoTBL.AddCell(phoneCell);
                    //document.Add(infoTBL);

                    //iTextSharp.text.Image homeImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_homeIcon));
                    //homeImg.ScalePercent(25f);

                    //PdfPCell homeImgCell = new PdfPCell(homeImg);
                    //homeImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //homeImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //homeImgCell.PaddingTop = 4f;
                    //infoTBL.AddCell(homeImgCell);
                    //PdfPCell homeCell = new PdfPCell(new Phrase("N/A", infoFont));
                    //homeCell.PaddingLeft = 5f;

                    //homeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //homeCell.VerticalAlignment = Element.ALIGN_TOP;
                    //infoTBL.AddCell(homeCell);
                    //document.Add(infoTBL);

                    #endregion ---------Data----------

                    //#region ---------Invoice Header----------

                    //PdfPTable invoiceHeaderTBL = new PdfPTable(6);
                    //invoiceHeaderTBL.WidthPercentage = 100;
                    //invoiceHeaderTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                    //invoiceHeaderTBL.SpacingBefore = 20f;
                    //invoiceHeaderTBL.DefaultCell.BorderColor = BaseColor.WHITE;
                    //PdfPCell itemDescriptionCell = new PdfPCell(new Phrase("ITEM DESCRIPTION", tableHeaderAndFooterFont));
                    //itemDescriptionCell.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                    //itemDescriptionCell.PaddingLeft = 40f;
                    //itemDescriptionCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    //itemDescriptionCell.VerticalAlignment = Element.ALIGN_TOP;
                    //itemDescriptionCell.PaddingBottom = 10f;
                    //itemDescriptionCell.PaddingTop = 2f;
                    //PdfPTable itemDescriptionTBL = new PdfPTable(1);
                    //itemDescriptionTBL.AddCell(itemDescriptionCell);
                    //PdfPCell itemDescriptionCellTBL = new PdfPCell(itemDescriptionTBL);
                    //itemDescriptionCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCellTBL.Colspan = 4;
                    //itemDescriptionCellTBL.PaddingBottom = 10f;
                    //itemDescriptionCellTBL.PaddingTop = 2f;

                    //invoiceHeaderTBL.AddCell(itemDescriptionCellTBL);

                    //PdfPCell vatCell = new PdfPCell(new Phrase("VAT 0%", tableHeaderAndFooterFont));
                    //vatCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                    //vatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //vatCell.VerticalAlignment = Element.ALIGN_TOP;
                    //vatCell.PaddingBottom = 10f;
                    //vatCell.PaddingTop = 2f;
                    //PdfPTable vatTBL = new PdfPTable(1);
                    //vatTBL.AddCell(vatCell);
                    //PdfPCell vatCellTBL = new PdfPCell(vatTBL);
                    //vatCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatCellTBL.PaddingLeft = 2f;
                    //vatCellTBL.PaddingBottom = 10f;
                    //vatCellTBL.PaddingTop = 2f;
                    //invoiceHeaderTBL.AddCell(vatCellTBL);

                    //PdfPCell totalCell = new PdfPCell(new Phrase("TOTAL", tableHeaderAndFooterFont));
                    //totalCell.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                    //totalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //totalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCell.PaddingBottom = 10f;
                    //totalCell.PaddingTop = 2f;
                    //totalCell.VerticalAlignment = Element.ALIGN_TOP;
                    //PdfPTable totalTBL = new PdfPTable(1);
                    //totalTBL.AddCell(totalCell);
                    //PdfPCell totalCellTBL = new PdfPCell(totalTBL);
                    //totalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCellTBL.PaddingBottom = 10f;
                    //totalCellTBL.PaddingTop = 2f;
                    //totalCellTBL.PaddingLeft = 2f;
                    //invoiceHeaderTBL.AddCell(totalCellTBL);

                    //document.Add(invoiceHeaderTBL);

                    //#endregion ---------Invoice Header----------

                    //#region ---------Fill Tables----------
                    //int rownumber = 0;
                    //foreach (var dt in accountStatementData.PaymentTransactions)
                    //{
                    //    if (writer.GetVerticalPosition(false) < 150)
                    //    {
                    //        document.NewPage();
                    //    }
                    //    PdfPTable table = new PdfPTable(6);

                    //    BaseColor backgroundColor = (rownumber % 2 != 0) ? new iTextSharp.text.BaseColor(246, 246, 246) : new iTextSharp.text.BaseColor(255, 255, 255);

                    //    table.WidthPercentage = 100;
                    //    table.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    PdfPCell serviceTypeCell = new PdfPCell(new Phrase(dt.ServiceType, serviceNameFont));
                    //    serviceTypeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    serviceTypeCell.PaddingBottom = 3;
                    //    PdfPTable servicesTBL = new PdfPTable(1);
                    //    servicesTBL.AddCell(serviceTypeCell);
                    //    foreach (var serviceDetails in dt.ServiceTypeDetails)
                    //    {
                    //        Chunk servicetype = new Chunk(serviceDetails.Type, serviceDetailsNameFont);
                    //        Chunk space = new Chunk(" ");
                    //        Chunk serviceValue = new Chunk(UnitMaping(serviceDetails.Unit, serviceDetails.Value, dt.ServiceType == _payAsYouGo), serviceDetailsValueFont);
                    //        Phrase phrase = new Phrase(servicetype);
                    //        phrase.Add(space);
                    //        phrase.Add(serviceValue);
                    //        PdfPCell servicesCell = new PdfPCell(phrase);
                    //        servicesCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //        servicesTBL.AddCell(servicesCell);
                    //    }
                    //    PdfPCell serviceTypeCellTBL = new PdfPCell(servicesTBL);
                    //    serviceTypeCellTBL.Colspan = 4;
                    //    serviceTypeCellTBL.PaddingLeft = 40f;
                    //    serviceTypeCellTBL.PaddingBottom = 10;
                    //    serviceTypeCellTBL.PaddingTop = 0;
                    //    serviceTypeCellTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    serviceTypeCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    serviceTypeCellTBL.BackgroundColor = backgroundColor;

                    //    table.AddCell(serviceTypeCellTBL);

                    //    Phrase vatPhrase = new Phrase(new Chunk(_currency + " ", vatCurrencyLightFont));
                    //    vatPhrase.Add(new Chunk(dt.VAT.ToString(), vatAmountLightFont));
                    //    PdfPCell vatCellValue = new PdfPCell(vatPhrase);
                    //    vatCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    vatCellValue.BackgroundColor = backgroundColor;
                    //    vatCellValue.PaddingBottom = 10;
                    //    vatCellValue.PaddingTop = 0;
                    //    vatCellValue.VerticalAlignment = Element.ALIGN_TOP;
                    //    vatCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    table.AddCell(vatCellValue);

                    //    Phrase amountPhrase = new Phrase(new Chunk(_currency + " ", totalAmountCurrencyMediumFont));
                    //    amountPhrase.Add(new Chunk(dt.Amount.ToString(), totalAmountMediumFont));
                    //    PdfPCell amountCellValue = new PdfPCell(amountPhrase);
                    //    amountCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    amountCellValue.BackgroundColor = backgroundColor;
                    //    amountCellValue.PaddingBottom = 10;
                    //    amountCellValue.PaddingTop = 0;
                    //    amountCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    amountCellValue.VerticalAlignment = Element.ALIGN_TOP;
                    //    table.AddCell(amountCellValue);
                    //    document.Add(table);
                    //    rownumber++;
                    //}
                    //#endregion ---------Fill Tables----------

                    //#region ---------Invoice Footer----------

                    //PdfPTable invoiceFooterTBL = new PdfPTable(6);
                    //invoiceFooterTBL.WidthPercentage = 100;
                    //invoiceFooterTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                    //invoiceFooterTBL.SpacingBefore = 0f;
                    //invoiceFooterTBL.DefaultCell.BorderColor = BaseColor.WHITE;

                    //PdfPCell emptyCell_Footer = new PdfPCell(new Phrase(string.Empty));
                    //emptyCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //emptyCell_Footer.Colspan = 2;
                    //invoiceFooterTBL.AddCell(emptyCell_Footer);

                    //PdfPCell itemDescriptionCell_Footer = new PdfPCell(new Phrase("TOTAL PAID", tableHeaderAndFooterFont));
                    //itemDescriptionCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                    //itemDescriptionCell_Footer.PaddingLeft = 20f;
                    //itemDescriptionCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCell_Footer.PaddingBottom = 12;
                    //itemDescriptionCell_Footer.PaddingTop = 3;
                    //itemDescriptionCell_Footer.HorizontalAlignment = Element.ALIGN_LEFT;
                    //itemDescriptionCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //PdfPTable itemDescriptionTBL_Footer = new PdfPTable(1);
                    //itemDescriptionTBL_Footer.AddCell(itemDescriptionCell_Footer);
                    //PdfPCell itemDescriptionCellTBL_Footer = new PdfPCell(itemDescriptionTBL_Footer);
                    //itemDescriptionCellTBL_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCellTBL_Footer.PaddingBottom = 12;
                    //itemDescriptionCellTBL_Footer.PaddingTop = 3;
                    //itemDescriptionCellTBL_Footer.Colspan = 2;

                    //invoiceFooterTBL.AddCell(itemDescriptionCellTBL_Footer);

                    //Phrase totalVatPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                    //totalVatPhrase.Add(new Phrase(accountStatementData.PaymentTransactions.Sum(p => p.VAT).ToString(), totalAmount_footer_MediumFont));
                    //PdfPCell vatTotalCell = new PdfPCell(totalVatPhrase);
                    //vatTotalCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                    //vatTotalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //vatTotalCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //vatTotalCell.PaddingBottom = 12;
                    //vatTotalCell.PaddingTop = 3;
                    //vatTotalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //PdfPTable vatTotalTBL = new PdfPTable(1);
                    //vatTotalTBL.AddCell(vatTotalCell);
                    //PdfPCell vatTotalCellTBL = new PdfPCell(vatTotalTBL);
                    //vatTotalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatTotalCellTBL.PaddingBottom = 12;
                    //vatTotalCellTBL.PaddingTop = 3;
                    //vatTotalCellTBL.PaddingLeft = 2;

                    //invoiceFooterTBL.AddCell(vatTotalCellTBL);

                    //Phrase totalAmountPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                    //totalAmountPhrase.Add(new Phrase(accountStatementData.PaymentTransactions.Sum(p => p.Amount).ToString(), totalAmount_footer_MediumFont));
                    //PdfPCell totalCell_Footer = new PdfPCell(totalAmountPhrase);
                    //totalCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                    //totalCell_Footer.HorizontalAlignment = Element.ALIGN_CENTER;
                    //totalCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //totalCell_Footer.PaddingBottom = 12;
                    //totalCell_Footer.PaddingTop = 3;
                    //totalCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //PdfPTable FooterTotalTBL = new PdfPTable(1);
                    //FooterTotalTBL.AddCell(totalCell_Footer);
                    //PdfPCell totalCell_FooterCellTBL = new PdfPCell(FooterTotalTBL);
                    //totalCell_FooterCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCell_FooterCellTBL.PaddingBottom = 12;
                    //totalCell_FooterCellTBL.PaddingTop = 3;
                    //totalCell_FooterCellTBL.PaddingLeft = 2;
                    //invoiceFooterTBL.AddCell(totalCell_FooterCellTBL);

                    //document.Add(invoiceFooterTBL);

                    //#endregion ---------Invoice Footer----------

                    //#region ---------Footer Image----------

                    //iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance();
                    //footerImg.ScalePercent(24f);
                    //footerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //footerImg.BorderWidth = 0f;
                    //footerImg.SetAbsolutePosition(40, 20);
                    //document.Add(footerImg);

                    //#endregion ---------Footer Image----------
                }

                document.Close();
                byte[] returnDataBytes = memory.ToArray();
                returnData = new MemoryStream(returnDataBytes);

                SaveData("TestEn", returnDataBytes);

                DMSContract DMSContractobj = new DMSContract()
                {
                    Base64 = Convert.ToBase64String(returnDataBytes),
                    Description = "AccountStatement-email=" + accountStatementData.Email + ", PhoneNumber=" + accountStatementData.MSISDN + "," + accountStatementData.StartDate.ToString("yyyyMMdd"),
                    FileName = _filename + "_" + accountStatementData.MSISDN + "_" + accountStatementData.StartDate.ToString("yyyyMMdd"),
                    Tags = new string[] { "AccountStatement" },
                    Extention = "PDF"
                };
                DocumentDetails documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                {
                    accountStatementResponse.Response = (new ValidationMsg())[ResponseCode.General_Exception].Result;
                    return accountStatementResponse;
                }
                accountStatementResponse.DocumentId = documentdetails.DocumentId.ToString();
            }
            accountStatementResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return accountStatementResponse;

        }

        public AccountStatementResponse AccountStatement_AR(AccountStatementData accountStatementData)
        {
            string CustomerName = "";
            System.IO.Stream returnData = null;
            AccountStatementResponse accountStatementResponse = new AccountStatementResponse();
            MemoryStream memory = null;
            Document document = new Document(new iTextSharp.text.Rectangle(288f, 144f), 0, 0, 0, 0);
            memory = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, memory);
            PageEventHelper pageEventHelper = new PageEventHelper();
            writer.PageEvent = pageEventHelper;

            document.SetMargins(0, 0, 0, 20);
            document.SetPageSize(iTextSharp.text.PageSize.A4);
            document.Open();

            #region -----------Filling DataTables-----------

            if (accountStatementData != null)
            {


                #endregion -----------Filling DataTables-----------

                #region ---------Fonts----------

                BaseFont fntExtraBold = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _extraBoldFontPathAR), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntLight = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _lightFontPathAR), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntMedium = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _mediumFontPathAR), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntBold = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _boldFontPathAR), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                BaseFont fntBoldEn = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, _boldFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                //var el = new Chunk();
                //iTextSharp.text.Font f2 = new iTextSharp.text.Font(fntBold, el.Font.Size,
                //                                el.Font.Style, el.Font.Color);
                //el.Font = f2;
                iTextSharp.text.Font dateFont = new iTextSharp.text.Font(fntLight, _regularFontSize);

                SetFontColor(dateFont);
                iTextSharp.text.Font labelFont = new iTextSharp.text.Font(fntBold, _regularFontSize);
                labelFont.IsBold();
                SetFontColor(labelFont);

                iTextSharp.text.Font customerNameFontEn = new iTextSharp.text.Font(fntBoldEn, _customerNameFontSize);
                SetFontColor(customerNameFontEn);

                iTextSharp.text.Font customerNameFont = new iTextSharp.text.Font(fntBold, _customerNameFontSize);
                customerNameFont.SetStyle("Arabic");
                SetFontColor(customerNameFont);

                iTextSharp.text.Font lastNameFont = new iTextSharp.text.Font(fntExtraBold, 50);
                SetFontColor(lastNameFont);

                iTextSharp.text.Font infoFont = new iTextSharp.text.Font(fntLight, 12);
                SetFontColor(infoFont);

                iTextSharp.text.Font tableHeaderAndFooterFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(tableHeaderAndFooterFont);

                iTextSharp.text.Font serviceNameFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(serviceNameFont);

                iTextSharp.text.Font serviceDetailsNameFont = new iTextSharp.text.Font(fntLight, 12);
                serviceDetailsNameFont.SetColor(139, 139, 139);

                iTextSharp.text.Font serviceDetailsValueFont = new iTextSharp.text.Font(fntMedium, 12);
                serviceDetailsValueFont.SetColor(135, 73, 158);

                iTextSharp.text.Font vatCurrencyLightFont = new iTextSharp.text.Font(fntLight, 15);
                SetFontColor(vatCurrencyLightFont);

                iTextSharp.text.Font vatAmountLightFont = new iTextSharp.text.Font(fntLight, 18);
                SetFontColor(vatAmountLightFont);

                iTextSharp.text.Font totalAmountCurrencyMediumFont = new iTextSharp.text.Font(fntMedium, 15);
                SetFontColor(totalAmountCurrencyMediumFont);

                iTextSharp.text.Font totalAmountMediumFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(totalAmountMediumFont);

                iTextSharp.text.Font totalAmount_footer_MediumFont = new iTextSharp.text.Font(fntMedium, 18);
                SetFontColor(totalAmount_footer_MediumFont);

                iTextSharp.text.Font currency_footer_LightFont = new iTextSharp.text.Font(fntMedium, 12);
                SetFontColor(currency_footer_LightFont);

                iTextSharp.text.Font greyHead = new iTextSharp.text.Font(fntBold, _h2FontSize);
                greyHead.IsBold();
                SetGreyFontColor(greyHead);

                iTextSharp.text.Font Head = new iTextSharp.text.Font(fntBold, _h2FontSize);
                Head.IsBold();
                SetFontColor(Head);

                #endregion ---------Fonts----------

                #region ---------Header----------

                iTextSharp.text.Image headerImgAR = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_headerImgAR));
                headerImgAR.ScalePercent(50f);
                headerImgAR.Border = iTextSharp.text.Rectangle.NO_BORDER;
                headerImgAR.BorderWidth = 0f;
                headerImgAR.SetAbsolutePosition(0, 700);
                //headerImg.SpacingAfter = 150f;
                //headerImg.SpacingBefore= 20f;
                document.Add(headerImgAR);

                #endregion ---------Header----------

                #region ---------Customer Name----------


                PdfPTable infoTBL = new PdfPTable(5);
                //infoTBL.HorizontalAlignment = PdfWriter.RUN_DIRECTION_RTL;
                //infoTBL.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                infoTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                infoTBL.RunDirection = PdfWriter.RUN_DIRECTION_RTL;


                infoTBL.WidthPercentage = 95;




                #endregion ---------Customer Name----------

                #region ------------Account No------------

                PdfPCell AccountLabel = new PdfPCell(new Phrase("الحساب", customerNameFont));

                AccountLabel.Colspan = 1;
                AccountLabel.PaddingRight = 30;
                AccountLabel.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                AccountLabel.VerticalAlignment = Element.ALIGN_TOP;
                AccountLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                AccountLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountLabel.PaddingLeft = 40f;
                AccountLabel.MinimumHeight = 20f;


                infoTBL.AddCell(AccountLabel);

                PdfPCell AccountNO = new PdfPCell(new Phrase(accountStatementData.AccountNo, infoFont));
                AccountNO.Colspan = 1;
                AccountNO.PaddingLeft = -70f;
                AccountNO.VerticalAlignment = Element.ALIGN_TOP;
                AccountNO.HorizontalAlignment = Element.ALIGN_RIGHT;

                AccountNO.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountNO.MinimumHeight = 20f;
                infoTBL.AddCell(AccountNO);

                if (accountStatementData.CustomerName != null)
                {
                    CustomerName = Regex.Replace(accountStatementData.CustomerName, @"\s+", " ");
                    accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                }
                else
                {
                    accountStatementData.CustomerName = "";
                }
                PdfPCell NameCell = new PdfPCell(new Phrase(CustomerName, Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$") ? customerNameFont : customerNameFont));
                //accountStatementData.CustomerName = accountStatementData.CustomerName.Replace(" ", string.Empty);
                if (!Regex.IsMatch(accountStatementData.CustomerName, "^[a-zA-Z0-9]*$"))
                {
                    NameCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                    NameCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                }
                else
                {
                    NameCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                }
                NameCell.Colspan = 3;
                NameCell.PaddingLeft = 1f;
                NameCell.VerticalAlignment = Element.ALIGN_TOP;
                NameCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                NameCell.PaddingRight = 40f;
                NameCell.MinimumHeight = 20f;
                infoTBL.AddCell(NameCell);

                #endregion

                #region ---------Emial----------




                PdfPCell EmialLabel = new PdfPCell(new Phrase("البريد الألكتروني", labelFont));
                EmialLabel.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                EmialLabel.Colspan = 1;
                EmialLabel.PaddingRight = 30f;
                EmialLabel.VerticalAlignment = Element.ALIGN_TOP;
                EmialLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                EmialLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;

                EmialLabel.MinimumHeight = 20f;
                infoTBL.AddCell(EmialLabel);

                PdfPCell EmailCell = new PdfPCell(new Phrase(accountStatementData.Email, infoFont));
                EmailCell.Colspan = 1;
                EmailCell.PaddingLeft = -70f;
                EmailCell.VerticalAlignment = Element.ALIGN_TOP;
                EmailCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                EmailCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                EmailCell.MinimumHeight = 20f;
                infoTBL.AddCell(EmailCell);

                #endregion ---------Emial----------


                #region ---------Date----------

                PdfPCell EmptyLabel = new PdfPCell(new Phrase(""));
                EmptyLabel.Colspan = 3;
                EmptyLabel.PaddingRight = 0f;
                EmptyLabel.VerticalAlignment = Element.ALIGN_TOP;
                EmptyLabel.HorizontalAlignment = Element.ALIGN_RIGHT;
                EmptyLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                EmptyLabel.PaddingLeft = 40f;
                EmptyLabel.MinimumHeight = 20f;
                infoTBL.AddCell(EmptyLabel);

                DateTime dtStartDate = Convert.ToDateTime(accountStatementData.StartDate);
                DateTime dtEndDate = Convert.ToDateTime(accountStatementData.EndDate);
                string periodText = $"{dtStartDate.Day}-{dtStartDate.ToString(dtStartDate.Year == dtEndDate.Year ? "MMM" : "MMM yyyy")} - {dtEndDate.Day}-{dtEndDate.ToString("MMM yyyy")}";

                PdfPCell periodLabel = new PdfPCell(new Phrase("الفترة", labelFont));
                periodLabel.Colspan = 1;
                periodLabel.PaddingRight = 30f;
                periodLabel.VerticalAlignment = Element.ALIGN_TOP;
                periodLabel.HorizontalAlignment = Element.ALIGN_LEFT;
                periodLabel.Border = iTextSharp.text.Rectangle.NO_BORDER;
                periodLabel.MinimumHeight = 20f;
                infoTBL.AddCell(periodLabel);

                PdfPCell periodCell = new PdfPCell(new Phrase(periodText, infoFont));
                periodCell.Colspan = 1;
                periodCell.PaddingLeft = -70f;

                periodCell.VerticalAlignment = Element.ALIGN_TOP;
                periodCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                periodCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                //periodLabel.RunDirection = PdfWriter.RUN_DIRECTION_LTR;
                periodCell.MinimumHeight = 40f;
                periodCell.NoWrap = false;
                infoTBL.AddCell(periodCell);



                #endregion ---------Date----------



                #region ---------Infomation----------
                PdfPCell emptyspace = new PdfPCell(new Phrase("", Head));
                emptyspace.Colspan = 5;
                emptyspace.PaddingLeft = 40f;
                emptyspace.VerticalAlignment = Element.ALIGN_TOP;
                emptyspace.HorizontalAlignment = Element.ALIGN_LEFT;
                emptyspace.Border = iTextSharp.text.Rectangle.NO_BORDER;
                emptyspace.MinimumHeight = 40f;
                infoTBL.AddCell(emptyspace);

                PdfPCell Header = new PdfPCell(new Paragraph("ملخص الرسوم" + " " + accountStatementData.MSISDN, Head));
                Header.Colspan = 3;
                Header.PaddingRight = 40f;
                Header.VerticalAlignment = Element.ALIGN_TOP;
                Header.HorizontalAlignment = Element.ALIGN_LEFT;
                Header.Border = iTextSharp.text.Rectangle.NO_BORDER;
                NameCell.SpaceCharRatio = Element.LANGUAGE;
                NameCell.ExtraParagraphSpace = 0;
                infoTBL.AddCell(Header);


                PdfPCell GreyHeader = new PdfPCell(new Phrase(ARCurrencyDescription, Head));
                GreyHeader.Colspan = 2;
                GreyHeader.PaddingLeft = 5f;
                GreyHeader.VerticalAlignment = Element.ALIGN_TOP;
                GreyHeader.HorizontalAlignment = Element.ALIGN_RIGHT;
                GreyHeader.Border = iTextSharp.text.Rectangle.NO_BORDER;
                infoTBL.AddCell(GreyHeader);





                document.Add(new Paragraph(165, "\u00a0"));
                document.Add(infoTBL);

                document.Add(new Paragraph(5, "\u00a0"));
                LineSeparator line = new LineSeparator(1f, 90f, new BaseColor(164, 164, 164), Element.ALIGN_MIDDLE, 1);
                document.Add(line);
                document.Add(new Paragraph(2, "\u00a0"));

                PdfPTable DataTBL = new PdfPTable(5);


                #endregion ---------Infomation----------

                #region ---------Data---------- 


                DataTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                DataTBL.WidthPercentage = 95;
                DataTBL.HorizontalAlignment = Element.ALIGN_MIDDLE;
                DataTBL.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                PdfPCell AccountStartingDateCell = new PdfPCell(new Phrase("رصيد الحساب" + $" { dtStartDate.ToString("yyyy/MM/dd") } ", Head));
                AccountStartingDateCell.Colspan = 3;
                AccountStartingDateCell.PaddingRight = 40f;
                AccountStartingDateCell.VerticalAlignment = Element.ALIGN_TOP;
                AccountStartingDateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                DataTBL.AddCell(AccountStartingDateCell);


                PdfPCell AccountStartingBalanceCell = new PdfPCell(new Phrase(accountStatementData.StartingBalance.ToString(), Head));
                AccountStartingBalanceCell.Colspan = 2;
                AccountStartingBalanceCell.PaddingRight = 5f;
                AccountStartingBalanceCell.VerticalAlignment = Element.ALIGN_TOP;
                AccountStartingBalanceCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                AccountStartingBalanceCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                DataTBL.AddCell(AccountStartingBalanceCell);

                PdfPCell emptyspace20 = new PdfPCell(new Phrase("", Head));
                emptyspace20.Colspan = 5;
                emptyspace20.PaddingRight = 40f;
                emptyspace20.VerticalAlignment = Element.ALIGN_TOP;
                emptyspace20.HorizontalAlignment = Element.ALIGN_LEFT;
                emptyspace20.Border = iTextSharp.text.Rectangle.NO_BORDER;
                emptyspace20.MinimumHeight = 20f;
                DataTBL.AddCell(emptyspace20);



                PdfPCell PaymentsVatCell = new PdfPCell(new Phrase(" المدفوعات", Head));
                PaymentsVatCell.Colspan = 5;
                PaymentsVatCell.PaddingRight = 40f;
                PaymentsVatCell.VerticalAlignment = Element.ALIGN_TOP;
                PaymentsVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                PaymentsVatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                PaymentsVatCell.PaddingBottom = 10f;
                DataTBL.AddCell(PaymentsVatCell);


                #region ---------Payments Data---------- 

                double TotalVatInc = 0;
                double TotalVatExc = 0;
                double vatAmount = 0;

                using (WSCEntities db = new WSCEntities())
                {
                    foreach (LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions record in accountStatementData.PaymentTransactions.Where(r => r.Amount > 0))
                    {
                        DateTime cstTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(Convert.ToDateTime(record.Datetime), TimeZoneInfo.Local.Id, "Arabian Standard Time");
                        PdfPCell PaymentDate = new PdfPCell(new Phrase($"{ (cstTime.Day >= 10 ? cstTime.Day.ToString() : "0" + cstTime.Day.ToString())} { cstTime.ToString("MMM", new CultureInfo("ar-AE")) }", infoFont));
                        PaymentDate.Colspan = 1;
                        PaymentDate.PaddingRight = 60f;
                        PaymentDate.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDate.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDate.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDate);

                        if (record.ServiceType != null)
                        {
                            //if (!_PAYG.Any(s => s == (record.ServiceType)))
                            //{
                            record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueAR;
                            //}
                            //else
                            //{
                            //    record.ServiceType = "PAYG";
                            //    record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueAR;
                            //}



                        }

                        PdfPCell PaymentDetails = new PdfPCell(new Phrase(record.ServiceType, infoFont));
                        PaymentDetails.Colspan = 3;
                        PaymentDetails.PaddingLeft = 5f;
                        PaymentDetails.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDetails.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDetails);
                        double vat = record.VAT;
                        record.Amount = record.Amount + vat;

                        PdfPCell PaymentAmount = new PdfPCell(new Phrase(record.Amount.ToString("#,##0.00"), infoFont));
                        PaymentAmount.Colspan = 1;
                        PaymentAmount.PaddingRight = 5f;
                        PaymentAmount.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentAmount.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentAmount.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DataTBL.AddCell(PaymentAmount);


                        TotalVatInc += record.Amount;
                        vatAmount = vat;
                        TotalVatExc += record.Amount - vat;
                    }
                    #endregion ---------Payments Data---------- 


                    PdfPCell totalPaymentsVatCell = new PdfPCell(new Phrase("إجمالي المدفوعات (شاملة ال" + "VAT" + ")", Head));
                    totalPaymentsVatCell.Colspan = 3;
                    totalPaymentsVatCell.PaddingRight = 40f;
                    totalPaymentsVatCell.PaddingTop = 10f;
                    totalPaymentsVatCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsVatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    totalPaymentsVatCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                    DataTBL.AddCell(totalPaymentsVatCell);


                    PdfPCell totalPaymentsVatAmountCell = new PdfPCell(new Phrase(TotalVatInc.ToString("#,##0.00"), Head));
                    totalPaymentsVatAmountCell.Colspan = 2;
                    totalPaymentsVatAmountCell.PaddingRight = 5f;
                    totalPaymentsVatAmountCell.PaddingTop = 10f;
                    totalPaymentsVatAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsVatAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsVatAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalPaymentsVatAmountCell);


                    PdfPCell VatCell = new PdfPCell(new Phrase("VAT", Head));
                    VatCell.Colspan = 3;
                    VatCell.PaddingRight = 40f;
                    VatCell.VerticalAlignment = Element.ALIGN_TOP;
                    VatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    VatCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(VatCell);


                    PdfPCell VATAmountCell = new PdfPCell(new Phrase(vatAmount.ToString("#,##0.00"), Head));
                    VATAmountCell.Colspan = 2;
                    VATAmountCell.PaddingRight = 5f;

                    VATAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    VATAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    VATAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(VATAmountCell);



                    PdfPCell totalPaymentsCell = new PdfPCell(new Phrase("إجمالي المدفوعات ( غير شاملة ال" + "VAT" + ")", Head));
                    totalPaymentsCell.Colspan = 3;
                    totalPaymentsCell.PaddingRight = 40f;
                    totalPaymentsCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    totalPaymentsVatCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                    DataTBL.AddCell(totalPaymentsCell);


                    PdfPCell totalPaymentsAmountCell = new PdfPCell(new Phrase(TotalVatExc.ToString("#,##0.00"), Head));
                    totalPaymentsAmountCell.Colspan = 2;
                    totalPaymentsAmountCell.PaddingRight = 5f;
                    totalPaymentsAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalPaymentsAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalPaymentsAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalPaymentsAmountCell);

                    DataTBL.AddCell(emptyspace20);


                    PdfPCell ChargesVatCell = new PdfPCell(new Phrase(" الرسوم", Head));
                    ChargesVatCell.Colspan = 5;
                    ChargesVatCell.PaddingRight = 40f;
                    ChargesVatCell.PaddingBottom = 10f;
                    ChargesVatCell.VerticalAlignment = Element.ALIGN_TOP;
                    ChargesVatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    ChargesVatCell.HorizontalAlignment = Element.ALIGN_LEFT;

                    DataTBL.AddCell(ChargesVatCell);


                    #region ---------Cahrges Data---------- 
                    double TotalChargesVatInc = 0;
                    //double TotalChargesVatExc = 0;
                    //double vatChargesAmount = 0;
                    foreach (LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactions record in accountStatementData.PaymentTransactions.Where(r => r.Amount < 0))
                    {
                        DateTime cstTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(Convert.ToDateTime(record.Datetime), TimeZoneInfo.Local.Id, "Arabian Standard Time");
                        PdfPCell PaymentDate = new PdfPCell(new Phrase($"{ (cstTime.Day >= 10 ? cstTime.Day.ToString() : "0" + cstTime.Day.ToString())} { cstTime.ToString("MMM", new CultureInfo("ar-AE")) }", infoFont));
                        PaymentDate.Colspan = 1;
                        PaymentDate.PaddingRight = 60f;
                        PaymentDate.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDate.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDate.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDate);

                        if (record.ServiceType != null)
                        {
                            //if (!_PAYG.Any(s => s == (record.ServiceType)))
                            //{
                            record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueAR;
                            //}
                            //else
                            //{
                            //    record.ServiceType = "PAYG";
                            //    record.ServiceType = db.AccountStatementPDFValue.FirstOrDefault(x => x.WordKey == record.ServiceType).ValueAR;
                            //}



                        }
                        PdfPCell PaymentDetails = new PdfPCell(new Phrase(record.ServiceType, infoFont));
                        PaymentDetails.Colspan = 3;
                        PaymentDetails.PaddingLeft = 5f;
                        PaymentDetails.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentDetails.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                        DataTBL.AddCell(PaymentDetails);


                        PdfPCell PaymentAmount = new PdfPCell(new Phrase(record.Amount.ToString("#,##0.00"), infoFont));
                        PaymentAmount.Colspan = 1;
                        PaymentAmount.PaddingRight = 5f;
                        PaymentAmount.VerticalAlignment = Element.ALIGN_TOP;
                        PaymentAmount.Border = iTextSharp.text.Rectangle.NO_BORDER;
                        PaymentAmount.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DataTBL.AddCell(PaymentAmount);

                        TotalChargesVatInc += record.Amount;
                        //TotalChargesVatExc += record.VAT;
                        //vatChargesAmount += record.Amount - record.VAT;
                    }




                    PdfPCell totalChargesCell = new PdfPCell(new Phrase(" إجمالي الرسوم", Head));
                    totalChargesCell.Colspan = 3;
                    totalChargesCell.PaddingRight = 40f;
                    totalChargesCell.PaddingTop = 10f;
                    totalChargesCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalChargesCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalChargesCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    DataTBL.AddCell(totalChargesCell);



                    PdfPCell totalCahrgesAmountCell = new PdfPCell(new Phrase(TotalChargesVatInc.ToString("#,##0.00"), Head));
                    totalCahrgesAmountCell.Colspan = 2;
                    totalCahrgesAmountCell.PaddingRight = 5f;
                    totalCahrgesAmountCell.PaddingTop = 10f;
                    totalCahrgesAmountCell.VerticalAlignment = Element.ALIGN_TOP;
                    totalCahrgesAmountCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    totalCahrgesAmountCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(totalCahrgesAmountCell);
                    #endregion ---------Charges Data---------- 

                    DataTBL.AddCell(emptyspace20);

                    PdfPCell AccountEndDateCell = new PdfPCell(new Phrase("رصيد الحساب" + $" { dtEndDate.ToString("yyyy/MM/dd") } ", Head));
                    AccountEndDateCell.Colspan = 3;
                    AccountEndDateCell.PaddingRight = 40f;
                    AccountEndDateCell.VerticalAlignment = Element.ALIGN_TOP;
                    AccountEndDateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    DataTBL.AddCell(AccountEndDateCell);

                    PdfPCell AccountEndBalanceCell = new PdfPCell(new Phrase(accountStatementData.EndingBalance.ToString(), Head));
                    AccountEndBalanceCell.Colspan = 2;
                    AccountEndBalanceCell.PaddingRight = 5f;
                    AccountEndBalanceCell.VerticalAlignment = Element.ALIGN_TOP;
                    AccountEndBalanceCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    AccountEndBalanceCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DataTBL.AddCell(AccountEndBalanceCell);

                    document.Add(DataTBL);
                    OnEndPage(writer, document);

                    //iTextSharp.text.Image emailImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_emailIcon));
                    //emailImg.ScalePercent(25f);

                    //PdfPTable infoTBL1 = new PdfPTable(7);
                    //infoTBL.SpacingBefore = 20f;
                    //infoTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                    //infoTBL.WidthPercentage = 77;
                    //PdfPCell emailImgCell = new PdfPCell(emailImg);
                    //emailImgCell.PaddingLeft = 40;
                    //emailImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //emailImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //emailImgCell.PaddingTop = 5;
                    //infoTBL.AddCell(emailImgCell);
                    //PdfPCell emailCell = new PdfPCell(new Phrase(accountStatementData.Email, infoFont));
                    //emailCell.Colspan = 2;
                    //emailCell.PaddingLeft = 5f;
                    //emailCell.VerticalAlignment = Element.ALIGN_TOP;
                    //emailCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //infoTBL.AddCell(emailCell);

                    //iTextSharp.text.Image phoneImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_phoneNumberIcon));
                    //phoneImg.ScalePercent(25f);

                    //PdfPCell phoneImgCell = new PdfPCell(phoneImg);
                    //phoneImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //phoneImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //phoneImgCell.PaddingTop = 4f;
                    //infoTBL.AddCell(phoneImgCell);
                    //string msisdn = "0" + accountStatementData.MSISDN.Remove(0, 3);
                    //PdfPCell phoneCell = new PdfPCell(new Phrase(msisdn.Substring(0, 3) + " " + msisdn.Substring(2, 3) + " " + msisdn.Substring(5), infoFont));
                    //phoneCell.PaddingLeft = 5f;
                    //phoneCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //phoneCell.VerticalAlignment = Element.ALIGN_TOP;
                    //infoTBL.AddCell(phoneCell);
                    //document.Add(infoTBL);

                    //iTextSharp.text.Image homeImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_homeIcon));
                    //homeImg.ScalePercent(25f);

                    //PdfPCell homeImgCell = new PdfPCell(homeImg);
                    //homeImgCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //homeImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //homeImgCell.PaddingTop = 4f;
                    //infoTBL.AddCell(homeImgCell);
                    //PdfPCell homeCell = new PdfPCell(new Phrase("N/A", infoFont));
                    //homeCell.PaddingLeft = 5f;

                    //homeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //homeCell.VerticalAlignment = Element.ALIGN_TOP;
                    //infoTBL.AddCell(homeCell);
                    //document.Add(infoTBL);

                    #endregion ---------Data----------

                    //#region ---------Invoice Header----------

                    //PdfPTable invoiceHeaderTBL = new PdfPTable(6);
                    //invoiceHeaderTBL.WidthPercentage = 100;
                    //invoiceHeaderTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                    //invoiceHeaderTBL.SpacingBefore = 20f;
                    //invoiceHeaderTBL.DefaultCell.BorderColor = BaseColor.WHITE;
                    //PdfPCell itemDescriptionCell = new PdfPCell(new Phrase("ITEM DESCRIPTION", tableHeaderAndFooterFont));
                    //itemDescriptionCell.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                    //itemDescriptionCell.PaddingLeft = 40f;
                    //itemDescriptionCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    //itemDescriptionCell.VerticalAlignment = Element.ALIGN_TOP;
                    //itemDescriptionCell.PaddingBottom = 10f;
                    //itemDescriptionCell.PaddingTop = 2f;
                    //PdfPTable itemDescriptionTBL = new PdfPTable(1);
                    //itemDescriptionTBL.AddCell(itemDescriptionCell);
                    //PdfPCell itemDescriptionCellTBL = new PdfPCell(itemDescriptionTBL);
                    //itemDescriptionCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCellTBL.Colspan = 4;
                    //itemDescriptionCellTBL.PaddingBottom = 10f;
                    //itemDescriptionCellTBL.PaddingTop = 2f;

                    //invoiceHeaderTBL.AddCell(itemDescriptionCellTBL);

                    //PdfPCell vatCell = new PdfPCell(new Phrase("VAT 0%", tableHeaderAndFooterFont));
                    //vatCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                    //vatCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //vatCell.VerticalAlignment = Element.ALIGN_TOP;
                    //vatCell.PaddingBottom = 10f;
                    //vatCell.PaddingTop = 2f;
                    //PdfPTable vatTBL = new PdfPTable(1);
                    //vatTBL.AddCell(vatCell);
                    //PdfPCell vatCellTBL = new PdfPCell(vatTBL);
                    //vatCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatCellTBL.PaddingLeft = 2f;
                    //vatCellTBL.PaddingBottom = 10f;
                    //vatCellTBL.PaddingTop = 2f;
                    //invoiceHeaderTBL.AddCell(vatCellTBL);

                    //PdfPCell totalCell = new PdfPCell(new Phrase("TOTAL", tableHeaderAndFooterFont));
                    //totalCell.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                    //totalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //totalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCell.PaddingBottom = 10f;
                    //totalCell.PaddingTop = 2f;
                    //totalCell.VerticalAlignment = Element.ALIGN_TOP;
                    //PdfPTable totalTBL = new PdfPTable(1);
                    //totalTBL.AddCell(totalCell);
                    //PdfPCell totalCellTBL = new PdfPCell(totalTBL);
                    //totalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCellTBL.PaddingBottom = 10f;
                    //totalCellTBL.PaddingTop = 2f;
                    //totalCellTBL.PaddingLeft = 2f;
                    //invoiceHeaderTBL.AddCell(totalCellTBL);

                    //document.Add(invoiceHeaderTBL);

                    //#endregion ---------Invoice Header----------

                    //#region ---------Fill Tables----------
                    //int rownumber = 0;
                    //foreach (var dt in accountStatementData.PaymentTransactions)
                    //{
                    //    if (writer.GetVerticalPosition(false) < 150)
                    //    {
                    //        document.NewPage();
                    //    }
                    //    PdfPTable table = new PdfPTable(6);

                    //    BaseColor backgroundColor = (rownumber % 2 != 0) ? new iTextSharp.text.BaseColor(246, 246, 246) : new iTextSharp.text.BaseColor(255, 255, 255);

                    //    table.WidthPercentage = 100;
                    //    table.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    PdfPCell serviceTypeCell = new PdfPCell(new Phrase(dt.ServiceType, serviceNameFont));
                    //    serviceTypeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    serviceTypeCell.PaddingBottom = 3;
                    //    PdfPTable servicesTBL = new PdfPTable(1);
                    //    servicesTBL.AddCell(serviceTypeCell);
                    //    foreach (var serviceDetails in dt.ServiceTypeDetails)
                    //    {
                    //        Chunk servicetype = new Chunk(serviceDetails.Type, serviceDetailsNameFont);
                    //        Chunk space = new Chunk(" ");
                    //        Chunk serviceValue = new Chunk(UnitMaping(serviceDetails.Unit, serviceDetails.Value, dt.ServiceType == _payAsYouGo), serviceDetailsValueFont);
                    //        Phrase phrase = new Phrase(servicetype);
                    //        phrase.Add(space);
                    //        phrase.Add(serviceValue);
                    //        PdfPCell servicesCell = new PdfPCell(phrase);
                    //        servicesCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //        servicesTBL.AddCell(servicesCell);
                    //    }
                    //    PdfPCell serviceTypeCellTBL = new PdfPCell(servicesTBL);
                    //    serviceTypeCellTBL.Colspan = 4;
                    //    serviceTypeCellTBL.PaddingLeft = 40f;
                    //    serviceTypeCellTBL.PaddingBottom = 10;
                    //    serviceTypeCellTBL.PaddingTop = 0;
                    //    serviceTypeCellTBL.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    serviceTypeCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    serviceTypeCellTBL.BackgroundColor = backgroundColor;

                    //    table.AddCell(serviceTypeCellTBL);

                    //    Phrase vatPhrase = new Phrase(new Chunk(_currency + " ", vatCurrencyLightFont));
                    //    vatPhrase.Add(new Chunk(dt.VAT.ToString(), vatAmountLightFont));
                    //    PdfPCell vatCellValue = new PdfPCell(vatPhrase);
                    //    vatCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    vatCellValue.BackgroundColor = backgroundColor;
                    //    vatCellValue.PaddingBottom = 10;
                    //    vatCellValue.PaddingTop = 0;
                    //    vatCellValue.VerticalAlignment = Element.ALIGN_TOP;
                    //    vatCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    table.AddCell(vatCellValue);

                    //    Phrase amountPhrase = new Phrase(new Chunk(_currency + " ", totalAmountCurrencyMediumFont));
                    //    amountPhrase.Add(new Chunk(dt.Amount.ToString(), totalAmountMediumFont));
                    //    PdfPCell amountCellValue = new PdfPCell(amountPhrase);
                    //    amountCellValue.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //    amountCellValue.BackgroundColor = backgroundColor;
                    //    amountCellValue.PaddingBottom = 10;
                    //    amountCellValue.PaddingTop = 0;
                    //    amountCellValue.HorizontalAlignment = Element.ALIGN_CENTER;
                    //    amountCellValue.VerticalAlignment = Element.ALIGN_TOP;
                    //    table.AddCell(amountCellValue);
                    //    document.Add(table);
                    //    rownumber++;
                    //}
                    //#endregion ---------Fill Tables----------

                    //#region ---------Invoice Footer----------

                    //PdfPTable invoiceFooterTBL = new PdfPTable(6);
                    //invoiceFooterTBL.WidthPercentage = 100;
                    //invoiceFooterTBL.HorizontalAlignment = Element.ALIGN_CENTER;
                    //invoiceFooterTBL.SpacingBefore = 0f;
                    //invoiceFooterTBL.DefaultCell.BorderColor = BaseColor.WHITE;

                    //PdfPCell emptyCell_Footer = new PdfPCell(new Phrase(string.Empty));
                    //emptyCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //emptyCell_Footer.Colspan = 2;
                    //invoiceFooterTBL.AddCell(emptyCell_Footer);

                    //PdfPCell itemDescriptionCell_Footer = new PdfPCell(new Phrase("TOTAL PAID", tableHeaderAndFooterFont));
                    //itemDescriptionCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(0, 0, 0);
                    //itemDescriptionCell_Footer.PaddingLeft = 20f;
                    //itemDescriptionCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCell_Footer.PaddingBottom = 12;
                    //itemDescriptionCell_Footer.PaddingTop = 3;
                    //itemDescriptionCell_Footer.HorizontalAlignment = Element.ALIGN_LEFT;
                    //itemDescriptionCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //PdfPTable itemDescriptionTBL_Footer = new PdfPTable(1);
                    //itemDescriptionTBL_Footer.AddCell(itemDescriptionCell_Footer);
                    //PdfPCell itemDescriptionCellTBL_Footer = new PdfPCell(itemDescriptionTBL_Footer);
                    //itemDescriptionCellTBL_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //itemDescriptionCellTBL_Footer.PaddingBottom = 12;
                    //itemDescriptionCellTBL_Footer.PaddingTop = 3;
                    //itemDescriptionCellTBL_Footer.Colspan = 2;

                    //invoiceFooterTBL.AddCell(itemDescriptionCellTBL_Footer);

                    //Phrase totalVatPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                    //totalVatPhrase.Add(new Phrase(accountStatementData.PaymentTransactions.Sum(p => p.VAT).ToString(), totalAmount_footer_MediumFont));
                    //PdfPCell vatTotalCell = new PdfPCell(totalVatPhrase);
                    //vatTotalCell.BackgroundColor = new iTextSharp.text.BaseColor(37, 44, 50);
                    //vatTotalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    //vatTotalCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //vatTotalCell.PaddingBottom = 12;
                    //vatTotalCell.PaddingTop = 3;
                    //vatTotalCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //PdfPTable vatTotalTBL = new PdfPTable(1);
                    //vatTotalTBL.AddCell(vatTotalCell);
                    //PdfPCell vatTotalCellTBL = new PdfPCell(vatTotalTBL);
                    //vatTotalCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //vatTotalCellTBL.PaddingBottom = 12;
                    //vatTotalCellTBL.PaddingTop = 3;
                    //vatTotalCellTBL.PaddingLeft = 2;

                    //invoiceFooterTBL.AddCell(vatTotalCellTBL);

                    //Phrase totalAmountPhrase = new Phrase(new Phrase(_currency + " ", currency_footer_LightFont));
                    //totalAmountPhrase.Add(new Phrase(accountStatementData.PaymentTransactions.Sum(p => p.Amount).ToString(), totalAmount_footer_MediumFont));
                    //PdfPCell totalCell_Footer = new PdfPCell(totalAmountPhrase);
                    //totalCell_Footer.BackgroundColor = new iTextSharp.text.BaseColor(255, 9, 10);
                    //totalCell_Footer.HorizontalAlignment = Element.ALIGN_CENTER;
                    //totalCell_Footer.VerticalAlignment = Element.ALIGN_MIDDLE;
                    //totalCell_Footer.PaddingBottom = 12;
                    //totalCell_Footer.PaddingTop = 3;
                    //totalCell_Footer.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //PdfPTable FooterTotalTBL = new PdfPTable(1);
                    //FooterTotalTBL.AddCell(totalCell_Footer);
                    //PdfPCell totalCell_FooterCellTBL = new PdfPCell(FooterTotalTBL);
                    //totalCell_FooterCellTBL.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //totalCell_FooterCellTBL.PaddingBottom = 12;
                    //totalCell_FooterCellTBL.PaddingTop = 3;
                    //totalCell_FooterCellTBL.PaddingLeft = 2;
                    //invoiceFooterTBL.AddCell(totalCell_FooterCellTBL);

                    //document.Add(invoiceFooterTBL);

                    //#endregion ---------Invoice Footer----------

                    //#region ---------Footer Image----------

                    //iTextSharp.text.Image footerImg = iTextSharp.text.Image.GetInstance(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_footerImg));
                    //footerImg.ScalePercent(24f);
                    //footerImg.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //footerImg.BorderWidth = 0f;
                    //footerImg.SetAbsolutePosition(40, 20);
                    //document.Add(footerImg);

                    //#endregion ---------Footer Image----------
                }
                document.Close();
                byte[] returnDataBytes = memory.ToArray();
                returnData = new MemoryStream(returnDataBytes);

                SaveData("TestAR", returnDataBytes);

                DMSContract DMSContractobj = new DMSContract()
                {
                    Base64 = Convert.ToBase64String(returnDataBytes),
                    Description = "AccountStatement-email=" + accountStatementData.Email + ", PhoneNumber=" + accountStatementData.MSISDN + "," + accountStatementData.StartDate.ToString("yyyyMMdd"),
                    FileName = _filename + "_" + accountStatementData.MSISDN + "_" + accountStatementData.StartDate.ToString("yyyyMMdd"),
                    Tags = new string[] { "AccountStatement" },
                    Extention = "PDF"
                };
                DocumentDetails documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                {
                    accountStatementResponse.Response = (new ValidationMsg())[ResponseCode.General_Exception].Result;
                    return accountStatementResponse;
                }
                accountStatementResponse.DocumentId = documentdetails.DocumentId.ToString();
            }
            accountStatementResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return accountStatementResponse;
        }
        private void SetFontColor(iTextSharp.text.Font font)
        {
            font.SetColor(64, 64, 64);
        }

        private void SetGreyFontColor(iTextSharp.text.Font font)
        {
            font.SetColor(164, 164, 164);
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
    }

    public class PageEventHelper : PdfPageEventHelper
    {
        PdfContentByte cb;
        PdfContentByte cb2;
        PdfTemplate template;
        PdfTemplate templatestatement;
        private static string _regularFontPath = ConfigurationManager.AppSettings["RegularFontPath"];


        //BaseFont fntregular = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_regularFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        BaseFont fntregular = BaseFont.CreateFont(Path.Combine(HostingEnvironment.ApplicationPhysicalPath, @_regularFontPath), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);


        public override void OnOpenDocument(PdfWriter writer, Document document)
        {

            //writer.RunDirection = PdfTemplate.RUN_DIRECTION_RTL;
            cb = writer.DirectContent;
            cb2 = writer.DirectContent;

            template = cb.CreateTemplate(50, 50);
            templatestatement = cb.CreateTemplate(50, 50);
        }



        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            int pageN = writer.PageNumber;
            String text = "Page " + pageN.ToString() + " of ";
            float len = fntregular.GetWidthPoint(text, 12f);

            iTextSharp.text.Rectangle pageSize = document.PageSize;

            cb.SetRGBColorFill(100, 100, 100);

            cb.BeginText();
            cb.SetFontAndSize(fntregular, 12f);
            cb.SetTextMatrix(40f, pageSize.GetBottom(document.BottomMargin));
            cb.ShowText(text);

            cb.EndText();

            cb.AddTemplate(template, document.LeftMargin + len, pageSize.GetBottom(document.BottomMargin));


            string text2 = "For details, check your usage reports in the mobile app";
            cb2.SetRGBColorFill(100, 100, 100);


            cb2.BeginText();
            cb2.SetFontAndSize(fntregular, 12f);
            cb2.SetTextMatrix(pageSize.GetRight(document.RightMargin) - 305f, pageSize.GetBottom(document.BottomMargin));
            cb2.ShowText(text2);

            cb2.EndText();


            cb2.AddTemplate(templatestatement, pageSize.GetRight(document.RightMargin) - 150f, pageSize.GetBottom(document.BottomMargin));
        }



        public override void OnCloseDocument(PdfWriter writer, Document document)
        {

            base.OnCloseDocument(writer, document);

            template.BeginText();
            template.SetFontAndSize(fntregular, 12f);
            template.SetTextMatrix(40f, 0);
            template.ShowText("" + (writer.PageNumber));
            template.EndText();

            //iTextSharp.text.Rectangle pageSize = document.PageSize;
            //templatestatement.BeginText();
            //templatestatement.SetFontAndSize(fntregular, 12f);
            //templatestatement.SetTextMatrix(40f, 0);
            //templatestatement.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, "For details, check your usage reports in the mobile app", 0, 0, 0);
            //templatestatement.EndText();
        }


    }




}
