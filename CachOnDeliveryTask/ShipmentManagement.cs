using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using OfficeOpenXml;


namespace CachOnDeliveryTask
{
   public class ShipmentManagement 
    {
       public bool ShipmentManagementTask()
        {
            try
            {
           
                string ShipmentDetailsBatchLength = ConfigurationManager.AppSettings.Get("ShipmentDetailsBatchLength").ToString();

                using (WSCEntities db = new WSCEntities())
                {
                    List<VanityLevels> VanityLevelsList = db.VanityLevels.ToList();
                    List<ShipmentDetails> ShipmentDetailsList = db.ShipmentDetails.Where(p => p.IsSend == false && (p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || p.Booked_Numbers.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)  && p.Booked_Numbers.BookingStatus == 0).OrderBy(p => p.BookedNumberID).ToList();
                   // List<ShipmentDetails> ShipmentDetailsList = db.ShipmentDetails.Where(p => p.IsSend == false && p.Booked_Numbers.VanityLevelId != 1).ToList();
                    if (ShipmentDetailsList != null && ShipmentDetailsList.Count > 0)
                    {
                        int batchlength = Convert.ToInt32(ShipmentDetailsBatchLength);
                        int lengthoflist = ShipmentDetailsList.Count / batchlength;
                        if (lengthoflist * batchlength != ShipmentDetailsList.Count) lengthoflist++;
                        List<ShipmentDetails>[] NewlistShipmentDetails = new List<ShipmentDetails>[lengthoflist];
                        for (int i = 0; i < lengthoflist; i++)
                        {

                            int batch = batchlength * i;
                            NewlistShipmentDetails[i] = (ShipmentDetailsList.Skip(batch).Take(batchlength)).ToList();
                            string archivingFileFullPath = CreateFolderAndGetPath();
                            archivingFileFullPath += "Batch-" + (i + 1).ToString();
                            if (!System.IO.Directory.Exists(archivingFileFullPath))
                            {
                                System.IO.Directory.CreateDirectory(archivingFileFullPath);
                            }
                            archivingFileFullPath = archivingFileFullPath + "\\";
                            GenerateExeclFile(NewlistShipmentDetails[i], archivingFileFullPath);
                            CreateRegistrationForm(NewlistShipmentDetails[i], archivingFileFullPath);
                            addBarCodeAndFillData(NewlistShipmentDetails[i], archivingFileFullPath);

                            if (SendEmail(archivingFileFullPath))
                            {
                                foreach (ShipmentDetails item in NewlistShipmentDetails[i])
                                {
                                    item.UpdatedDate = DateTime.Now;
                                    item.IsSend = true;
                                    db.SaveChanges();

                                    string TemplateKey = string.Empty;
                                    if (item.Booked_Numbers.VanityLevels.VanitLevel.ToLower().Contains(Enum.GetName(typeof(VanityLevel), VanityLevel.Special).ToLower()))
                                    {
                                        if (item.Booked_Numbers.Language != null && item.Booked_Numbers.Language == "ar")
                                        {
                                            TemplateKey = "Shipping_Special_Ar";
                                        }
                                        else
                                        {
                                            TemplateKey = "Shipping_Special_En";
                                        }
                                    }
                                    else if (item.Booked_Numbers.VanityLevels.VanitLevel.ToLower().Contains(Enum.GetName(typeof(VanityLevel), VanityLevel.Silver).ToLower()))
                                    {
                                        if (item.Booked_Numbers.Language != null && item.Booked_Numbers.Language == "ar")
                                        {
                                            TemplateKey = "Shipping_Silver_Ar";
                                        }
                                        else
                                        {
                                            TemplateKey = "Shipping_Silver_En";
                                        }
                                    }
                                    else if (item.Booked_Numbers.VanityLevels.VanitLevel.ToLower().Contains(Enum.GetName(typeof(VanityLevel), VanityLevel.ClassicSilver).ToLower()))
                                    {
                                        if (item.Booked_Numbers.Language != null && item.Booked_Numbers.Language == "ar")
                                        {
                                            TemplateKey = "Shipping_Classic_Silver_Ar";
                                        }
                                        else
                                        {
                                            TemplateKey = "Shipping_Classic_Silver_En";
                                        }
                                    }
                                    else if (item.Booked_Numbers.VanityLevels.VanitLevel.ToLower().Contains(Enum.GetName(typeof(VanityLevel), VanityLevel.Gold).ToLower()))
                                    {
                                        if (item.Booked_Numbers.Language != null && item.Booked_Numbers.Language == "ar")
                                        {
                                            TemplateKey = "Shipping_Gold_Ar";
                                        }
                                        else
                                        {
                                            TemplateKey = "Shipping_Gold_En";
                                        }
                                    }

                                    if (TemplateKey != string.Empty)
                                    {
                                        EmailOperation EmailOperation = new EmailOperation();
                                        EmailOperation.SendBatch(EmailOperation.PrepareEmailTemplate(item), TemplateKey);
                                    }
                                }
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }
   
        private string CreateFolderAndGetPath()
        {
            string archivingFileFullPath = archivingToSavePDFAndExcel + "\\" + DateTime.Now.Year.ToString();
            bool exists = System.IO.Directory.Exists(archivingFileFullPath);
            if (!exists)
            {
                System.IO.Directory.CreateDirectory(archivingFileFullPath);
            }
            archivingFileFullPath += "\\"+DateTime.Now.Month.ToString();
            if (!System.IO.Directory.Exists(archivingFileFullPath))
            {
                System.IO.Directory.CreateDirectory(archivingFileFullPath);
            }
            archivingFileFullPath += "\\" + DateTime.Now.Day.ToString();
            if (!System.IO.Directory.Exists(archivingFileFullPath))
            {
                System.IO.Directory.CreateDirectory(archivingFileFullPath);
            }
            return archivingFileFullPath + "\\";
        }
        private string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        private string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        private string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        private string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");
        private string EMAIL_SENDER = ConfigurationManager.AppSettings.Get("EMAIL_SENDER");
        private string EMAIL_SENDER_Address = ConfigurationManager.AppSettings.Get("EMAIL_SENDER_Address");
        private string SendMailTo = ConfigurationManager.AppSettings.Get("SendMailTo");
        private string BackgroundImgURL = ConfigurationManager.AppSettings.Get("BackgroundImgURL");
        private string archivingToSavePDFAndExcel = ConfigurationManager.AppSettings.Get("archivingToSavePDFAndExcel");
        private string ExeclFileTemplatePath = ConfigurationManager.AppSettings.Get("ExeclFileTemplatePath");
        private string EmailTemplatePath = ConfigurationManager.AppSettings.Get("EmailTemplatePath");
        private void CreateRegistrationForm(List<ShipmentDetails> ShipmentDetailsList, string PDFarchivingFullPath)
        {
            
          
         string outputFile = PDFarchivingFullPath + "GeneratorTemplate.pdf";
            iTextSharp.text.Image backgroundImage = iTextSharp.text.Image.GetInstance(BackgroundImgURL);
            backgroundImage.ScaleToFit(3000, 770);
            backgroundImage.Alignment = iTextSharp.text.Image.UNDERLYING;
            backgroundImage.SetAbsolutePosition(7, 69);
            using (Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 0f))
            {
                using (PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outputFile, FileMode.Create)))
                {
                    doc.Open();
                    doc.Add(backgroundImage);
                    BaseColor bColor = new BaseColor(246, 229, 151);
                    //TextBox border color
                    BaseColor borderColor = new BaseColor(140, 148, 210);
                    for (int i = 0; i < ShipmentDetailsList.Count; i++)
                    {
                        Paragraph ParagraphObj = new Paragraph();

                        PdfContentByte cb = writer.DirectContent;


                        TextField _text = new TextField(writer, new iTextSharp.text.Rectangle(465, 801, 524, 780), "ShipmentNo" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        //_text.BorderColor = BaseColor.BLACK;
                        BaseColor bColor1 = new BaseColor(255, 255, 255);
                        _text.BackgroundColor = bColor1;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        #region ADD TXT For IDNumber
                        //Add TextBox
                       
                         _text = new TextField(writer, new iTextSharp.text.Rectangle(155, 631, 176, 610), "TF_IDNumber_1" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        //_text.BorderColor = BaseColor.BLACK;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        ////Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(180, 631, 201, 610), "TF_IDNumber_2" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        ////Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(205, 631, 226, 610), "TF_IDNumber_3" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        ////Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(230, 631, 251, 610), "TF_IDNumber_4" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(255, 631, 276, 610), "TF_IDNumber_5" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(281, 631, 302, 610), "TF_IDNumber_6" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(307, 631, 328, 610), "TF_IDNumber_7" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(331, 631, 352, 610), "TF_IDNumber_8" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(355, 631, 376, 610), "TF_IDNumber_9" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(381, 631, 402, 610), "TF_IDNumber_10" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.Options = TextField.READ_ONLY;
                        _text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;
                        #endregion

                        #region Id Type
                        //Add CheckBox
                        iTextSharp.text.Rectangle _rect;
                        PdfFormField _Field1;

                        PdfAppearance[] onOff = new PdfAppearance[2];
                        onOff[0] = cb.CreateAppearance(20, 20);
                        onOff[0].SetRGBColorFill(246, 229, 151);
                        onOff[0].Rectangle(1, 1, 18, 18);
                        onOff[0].FillStroke();
                        onOff[0].Stroke();

                        onOff[1] = cb.CreateAppearance(20, 20);
                        onOff[1].SetRGBColorFill(246, 229, 151);
                        onOff[1].Rectangle(1, 1, 18, 18);
                        onOff[1].FillStroke();
                        onOff[1].MoveTo(1, 1);
                        onOff[1].LineTo(19, 19);
                        onOff[1].MoveTo(1, 19);
                        onOff[1].LineTo(19, 1);
                        onOff[1].Stroke();
                        RadioCheckField _checkbox1;


                        _rect = new iTextSharp.text.Rectangle(155, 664, 176, 641);
                        _checkbox1 = new RadioCheckField(writer, _rect, "CF_NationalID" + i, "Yes");
                        _checkbox1.Options = RadioCheckField.READ_ONLY;
                        _Field1 = _checkbox1.CheckField;
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff[0]);
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff[1]);
                       
                        writer.AddAnnotation(_Field1);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;





                        //Add CheckBox
                        RadioCheckField _checkbox2;

                        _rect = new iTextSharp.text.Rectangle(218, 664, 239, 641);
                        _checkbox2 = new RadioCheckField(writer, _rect, "CF_Iqama" + i, "Yes");
                        _checkbox2.Options = RadioCheckField.READ_ONLY;
                        _Field1 = _checkbox2.CheckField;
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff[0]);
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff[1]);
                        writer.AddAnnotation(_Field1);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;


                        //Add CheckBox
                        RadioCheckField _checkbox3;
                        _rect = new iTextSharp.text.Rectangle(268, 664, 289, 641);
                        _checkbox3 = new RadioCheckField(writer, _rect, "CF_GCCIDAndPasport" + i, "Yes");
                        _checkbox3.Options = RadioCheckField.READ_ONLY;
                        _Field1 = _checkbox3.CheckField;
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff[0]);
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff[1]);
                        writer.AddAnnotation(_Field1);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;


                        //Add CheckBox
                        RadioCheckField _checkbox4;

                        _rect = new iTextSharp.text.Rectangle(351, 664, 372, 641);
                        _checkbox4 = new RadioCheckField(writer, _rect, "CF_VisitVisa" + i, "Yes");
                        _checkbox4.Options = RadioCheckField.READ_ONLY;
                        _Field1 = _checkbox4.CheckField;
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff[0]);
                        _Field1.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff[1]);
                        writer.AddAnnotation(_Field1);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;

                        #endregion

                        #region SubscriptionType

                        //Add CheckBox
                        iTextSharp.text.Rectangle _rect1;
                        PdfFormField _Field2;

                        PdfAppearance[] onOff1 = new PdfAppearance[2];
                        onOff1[0] = cb.CreateAppearance(20, 20);
                        onOff1[0].SetRGBColorFill(246, 229, 151);
                        onOff1[0].Rectangle(1, 1, 18, 18);
                        onOff1[0].FillStroke();
                        onOff1[0].Stroke();

                        onOff1[1] = cb.CreateAppearance(20, 20);
                        onOff1[1].SetRGBColorFill(246, 229, 151);
                        onOff1[1].Rectangle(1, 1, 18, 18);
                        onOff1[1].FillStroke();
                        onOff1[1].MoveTo(1, 1);
                        onOff1[1].LineTo(19, 19);
                        onOff1[1].MoveTo(1, 19);
                        onOff1[1].LineTo(19, 1);
                        onOff1[1].Stroke();

                        RadioCheckField _checkbox5;


                        _rect1 = new iTextSharp.text.Rectangle(156, 692, 177, 672);
                        _checkbox5 = new RadioCheckField(writer, _rect1, "CF_Premium_Postpaid" + i, "Yes");
                        _checkbox5.Options = RadioCheckField.READ_ONLY;
                        _Field2 = _checkbox5.CheckField;
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff1[0]);
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff1[1]);
                        _checkbox5.Options = TextField.READ_ONLY;
                        writer.AddAnnotation(_Field2);

                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;

                        RadioCheckField _checkbox6;


                        _rect1 = new iTextSharp.text.Rectangle(263, 692, 285, 672);
                        _checkbox6 = new RadioCheckField(writer, _rect1, "CF_Postpaid" + i, "Yes");
                        _checkbox6.Options = RadioCheckField.READ_ONLY;
                        _Field2 = _checkbox6.CheckField;
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff1[0]);
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff1[1]);
              
                        writer.AddAnnotation(_Field2);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;



                        RadioCheckField _checkbox7;
                        _rect1 = new iTextSharp.text.Rectangle(338, 692, 360, 672);
                        _checkbox7 = new RadioCheckField(writer, _rect1, "CF_Prepaid" + i, "Yes");
                        _checkbox7.Options = TextField.READ_ONLY;
                        _Field2 = _checkbox7.CheckField;
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Off", onOff1[0]);
                        _Field2.SetAppearance(PdfAnnotation.APPEARANCE_NORMAL, "Yes", onOff1[1]);
                        writer.AddAnnotation(_Field2);
                        //ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase("", new Font(Font.FontFamily.HELVETICA, 18)), 210, 790 - i * 40, 0);
                        cb = writer.DirectContent;

                        #endregion

                        #region DateOfBitrh
                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(155, 598, 176, 577), "TF_Year_1" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(180, 598, 201, 577), "TF_Year_2" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(204, 598, 226, 577), "TF_Year_3" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;


                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(230, 598, 251, 577), "TF_Year_4" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;


                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(281, 598, 303, 577), "TF_Month_1" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;



                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(307, 598, 328, 577), "TF_Month_2" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;


                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(355, 598, 376, 577), "TF_Day_1" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;



                        //Add TextBox
                        _text = new TextField(writer, new iTextSharp.text.Rectangle(381, 598, 402, 577), "TF_Day_2" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.DO_NOT_SCROLL;
                        _text.BackgroundColor = bColor;
                        _text.Options = TextField.READ_ONLY;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;


                        #endregion

                        #region Generate Barcode

                        _text = new TextField(writer, new iTextSharp.text.Rectangle(300, 20, 515, 60), "TF_barcode" + i);
                        _text.Alignment = Element.ALIGN_CENTER;
                        _text.Options = TextField.MULTILINE;
                        _text.Options = TextField.READ_ONLY;
                        //_text.BackgroundColor = bColor;
                        _text.Text = "";
                        writer.AddAnnotation(_text.GetTextField());
                        cb = writer.DirectContent;

                        #endregion

                        ParagraphObj.Add(backgroundImage);
                        doc.Add(ParagraphObj);
                        doc.NewPage();
                    }
                    doc.Close();
                }
            }
        }
        private void addBarCodeAndFillData(List<ShipmentDetails> ShipmentDetailsList, string PDFarchivingFullPath)
        {
            string FileAfterGenerator = PDFarchivingFullPath + "GeneratorTemplate.pdf";
            using (PdfReader reader = new PdfReader(FileAfterGenerator))
            {
                using (PdfStamper stamper = new PdfStamper(reader, new System.IO.FileStream(PDFarchivingFullPath + "GeneratorTemplate-Fill.pdf", FileMode.Create)))
                {
                    for (int j = 0; j < ShipmentDetailsList.Count; j++)
                    {
                        ShipmentDetails Obj = ShipmentDetailsList[j];
                        string i = j.ToString();
                        AcroFields pdfFormFields = stamper.AcroFields;
                        pdfFormFields.SetField("ShipmentNo" + i, Obj.ID.ToString());

                        char[] IdNumber = Obj.Booked_Numbers.IDNumber.ToArray();
                 
                        if (IdNumber.Length >= 1)
                            pdfFormFields.SetField("TF_IDNumber_1" + i, IdNumber[0].ToString());
                        if (IdNumber.Length >= 2)
                            pdfFormFields.SetField("TF_IDNumber_2" + i, IdNumber[1].ToString());
                        if (IdNumber.Length >= 3)
                            pdfFormFields.SetField("TF_IDNumber_3" + i, IdNumber[2].ToString());
                        if (IdNumber.Length >= 4)
                            pdfFormFields.SetField("TF_IDNumber_4" + i, IdNumber[3].ToString());
                        if (IdNumber.Length >= 5)
                            pdfFormFields.SetField("TF_IDNumber_5" + i, IdNumber[4].ToString());
                        if (IdNumber.Length >= 6)
                            pdfFormFields.SetField("TF_IDNumber_6" + i, IdNumber[5].ToString());
                        if (IdNumber.Length >= 7)
                            pdfFormFields.SetField("TF_IDNumber_7" + i, IdNumber[6].ToString());
                        if (IdNumber.Length >= 8)
                            pdfFormFields.SetField("TF_IDNumber_8" + i, IdNumber[7].ToString());
                        if (IdNumber.Length >= 9)
                            pdfFormFields.SetField("TF_IDNumber_9" + i, IdNumber[8].ToString());
                        if (IdNumber.Length >= 10)
                            pdfFormFields.SetField("TF_IDNumber_10" + i, IdNumber[9].ToString());

                        switch (Obj.Booked_Numbers.IDType.Value)
                        {
                            case (int)idType.Iqama:
                                pdfFormFields.SetField("CF_Iqama" + i, "Yes");
                                break;
                            case (int)idType.GCCID:
                            case (int)idType.GCCPassport:
                                pdfFormFields.SetField("CF_GCCIDAndPasport" + i, "Yes");
                                break;
                            case (int)idType.VisitVisa:
                                pdfFormFields.SetField("CF_VisitVisa" + i, "Yes");
                                break;
                            case (int)idType.SaudiNationalID:
                                pdfFormFields.SetField("CF_NationalID" + i, "Yes");
                                break;
                        }
                        //if (!string.IsNullOrEmpty(Obj.Booked_Numbers.ExpectedSubscriptionType))
                        //{
                        //    if (Obj.Booked_Numbers.ExpectedSubscriptionType.ToLower() == "")
                        //    {
                        //        pdfFormFields.SetField("CF_Prepaid" + i, "Yes");
                        //    }
                        //}
                        //if (!string.IsNullOrEmpty(Obj.Booked_Numbers.ExpectedSubscriptionType))
                        //{
                        //    if (Obj.Booked_Numbers.ExpectedSubscriptionType.ToLower() == "")
                        //    {
                        //        pdfFormFields.SetField("CF_Postpaid" + i, "Yes");
                        //    }
                        //}
                        //if (!string.IsNullOrEmpty(Obj.Booked_Numbers.ExpectedSubscriptionType))
                        //{
                        //    if (Obj.Booked_Numbers.ExpectedSubscriptionType.ToLower() == "")
                        //    {
                        //        pdfFormFields.SetField("CF_Premium_Postpaid" + i, "Yes");
                        //    }
                        //}

                        char[] IdNumberExpiryDateArr = Obj.IdNumberExpiryDate.Replace("-", "").ToArray();
                        pdfFormFields.SetField("TF_Day_1" + i, IdNumberExpiryDateArr[0].ToString());
                        pdfFormFields.SetField("TF_Day_2" + i, IdNumberExpiryDateArr[1].ToString());
                        pdfFormFields.SetField("TF_Month_1" + i, IdNumberExpiryDateArr[2].ToString());
                        pdfFormFields.SetField("TF_Month_2" + i, IdNumberExpiryDateArr[3].ToString());
                        pdfFormFields.SetField("TF_Year_1" + i, IdNumberExpiryDateArr[4].ToString());
                        pdfFormFields.SetField("TF_Year_2" + i, IdNumberExpiryDateArr[5].ToString());
                        pdfFormFields.SetField("TF_Year_3" + i, IdNumberExpiryDateArr[6].ToString());
                        pdfFormFields.SetField("TF_Year_4" + i, IdNumberExpiryDateArr[7].ToString());

                        //Generate Barcode
                        Barcode128 bcb = new Barcode128();
                        bcb.Code = Obj.ID.ToString();
                        System.Drawing.Image iBC = bcb.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White);
                        iTextSharp.text.Rectangle rect = stamper.AcroFields.GetFieldPositions("TF_barcode" + i)[0].position;
                        rect = stamper.AcroFields.GetFieldPositions("TF_barcode" + i)[0].position;
                        //Create an image
                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(iBC, BaseColor.WHITE);
                        //Scale it
                        img.ScaleAbsolute(rect.Width, rect.Height);
                        ////Position it
                        img.SetAbsolutePosition(rect.Left, rect.Bottom);
                        //Add it to page 1 of the document
                        stamper.GetOverContent(j + 1).AddImage(img);
                        iTextSharp.text.Font blackFont = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                        ColumnText.ShowTextAligned(stamper.GetUnderContent(j+1), Element.ALIGN_RIGHT, new Phrase((j+1).ToString(), blackFont), 568f, 15f, 0);
                    }
                }
            }
        }
        private bool SendEmail(string path)
        {
            try
            {
                string PDFarchivingFullPath = path+ "\\"+"GeneratorTemplate-Fill.pdf";
                string ExcelarchivingFullPath = path+ @"\ShipmentDetails.xlsx";
                string[] ListSendMailTo = SendMailTo.Split(',').ToArray();
                SmtpClient SmtpServer = new SmtpClient();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(EMAIL_SENDER_Address);
                for (int i = 0; i < ListSendMailTo.Length; i++)
                {
                    mail.To.Add(ListSendMailTo[i].Trim());
                }
                mail.Subject = EMAIL_SENDER;
                 using (StreamReader reader = File.OpenText(@EmailTemplatePath))// Path to your
            {                                                         // HTML file
                mail.Body = reader.ReadToEnd();  // Load the content from your file...
            }
                mail.IsBodyHtml = true;
                System.Net.Mail.Attachment attachmentExcelFile;
                attachmentExcelFile = new System.Net.Mail.Attachment(ExcelarchivingFullPath);
                System.Net.Mail.Attachment attachmentPDFFile;
                attachmentPDFFile = new System.Net.Mail.Attachment(PDFarchivingFullPath);
                mail.Attachments.Add(attachmentExcelFile);
                mail.Attachments.Add(attachmentPDFFile);
                SmtpServer.Port = Convert.ToInt32(WSC_SMTP_PORT);
                SmtpServer.Host = WSC_SMTP_HOST;
                SmtpServer.Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME,NUMBER_BOOKING_SMTP_PASSWORD);
                SmtpServer.Send(mail);
                return true;
            }
            catch (Exception ex)
            {

               LPLogger.Error("Failed To Send Email "+ex.ToString());
               return false;
            }
        }
        private void GenerateExeclFile(List<ShipmentDetails> ShipmentDetailsList, string ExcelarchivingFullPath)
        {
            string[] Resources =
                 {
              "Shipment No",
              "ContactNo",
              "Customer Name",
              "Customer Email",
              "Customer Id No",
              "IdExpiryDate",
              "Amount SAR",
              "Contact Language",
              "Vanity Number",
              "Vanity Level",
              "Prefered Delivery Time",
              "Customer Address", 
              "Landmark",
              "BulidingNumber"
                 };
            if (ShipmentDetailsList == null || ShipmentDetailsList.Count == 0)
                return;

            string FullPathToSaveFile = ExcelarchivingFullPath + @"\ShipmentDetails.xlsx";
            FileInfo template = new FileInfo(@ExeclFileTemplatePath);
            string filePath = FullPathToSaveFile;
            using (ExcelPackage package = new ExcelPackage(template, true))
            {
                var ws = package.Workbook.Worksheets[1];
                for (int i = 1; i <= Resources.Count(); i++)
                {
                    ws.SetValue(1, i, Resources[i - 1]);
                }
                int row = 2;
                foreach (ShipmentDetails objRecord in ShipmentDetailsList)
                {
                    ws.SetValue(row, 1, GetDefualtValue(objRecord.ID));
                    ws.SetValue(row, 2, GetDefualtValue(objRecord.Booked_Numbers.CurrentMSISDN));
                    ws.SetValue(row, 3, GetDefualtValue(objRecord.Booked_Numbers.Name));
                    ws.SetValue(row, 4, GetDefualtValue(objRecord.Booked_Numbers.Email));
                    ws.SetValue(row, 5, GetDefualtValue(objRecord.Booked_Numbers.IDNumber));
                    ws.SetValue(row, 6, objRecord.IdNumberExpiryDate);
                    if (objRecord.Booked_Numbers.ReservationStatus.HasValue && objRecord.Booked_Numbers.ReservationStatus.Value == (int)ReservationType.CommitedWaitingPayment)
                    {
                        ws.SetValue(row, 7, GetDefualtValue(objRecord.Booked_Numbers.VanityLevels.Price));
                    }
                    ws.SetValue(row, 8, GetDefualtValue(objRecord.Booked_Numbers.Language));
                    ws.SetValue(row, 9, GetDefualtValue(objRecord.Booked_Numbers.BookedNumber));
                    ws.SetValue(row, 10, GetDefualtValue(objRecord.Booked_Numbers.VanityLevels.VanitLevel));
                    ws.SetValue(row, 11, GetDefualtValue(objRecord.PreferableTime));
                    ws.SetValue(row, 12, GetDefualtValue(objRecord.Address));
                    ws.SetValue(row, 13, GetDefualtValue(objRecord.Landmark));
                    ws.SetValue(row, 14, GetDefualtValue(objRecord.BuildingNumber));
                    row++;
                }
                Byte[] bin = package.GetAsByteArray();
                File.WriteAllBytes(filePath, bin);
            }
        }
        private static string GetDefualtValue<T>(T obj)
        {
            if (obj == null)
                return "";

            return obj.ToString();
        }
    }
   public enum idType
   {
       [EnumMember]
       SaudiNationalID = 5,
       [EnumMember]
       Iqama = 6,
       [EnumMember]
       VisitVisa = 9,
       [EnumMember]
       GCCID = 10,
       [EnumMember]
       GCCPassport = 11,

   }
   [Serializable]
   [DataContract]
   public enum ReservationType
   {
       [EnumMember]
       initial = 1,
       [EnumMember]
       extend = 2,
       [EnumMember]
       commit = 3,
       [EnumMember]
       cancel = 4,
       [EnumMember]
       autoCancel = 5,
       [EnumMember]
       Return = 6,
       [EnumMember]
       CommitedWaitingPayment = 7,
       [EnumMember]
       Termination = 8,
   }
       public enum VanityLevel
    {
        [EnumMember(Value = "Free")]
        Free = 0,
        [EnumMember(Value = "Special")]
        Special = 1,
        [EnumMember(Value = "Silver")]
        Silver = 2,
        [EnumMember(Value = "ClassicSilver")]
        ClassicSilver = 3,
        [EnumMember(Value = "Gold")]
        Gold = 4,
        //[EnumMember(Value = "All")]
        All = -2,

    }
}
