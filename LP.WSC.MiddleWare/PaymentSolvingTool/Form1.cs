using ExcelDataReader;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace PaymentSolvingTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataTable dt;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dt = dataTableCollection[comboBox1.SelectedItem.ToString()];
            dataGridView1.DataSource = dt;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        OpenFileDialog openfiledialog;
        DataTableCollection dataTableCollection;
        private void BtnBrows_Click(object sender, EventArgs e)
        {
            using (openfiledialog = new OpenFileDialog { Filter = "Excel 97-2003 Workbook|*.xls|Excel Workbook|*.xlsx" })
            {
                if (openfiledialog.ShowDialog() == DialogResult.OK)
                {
                    FileTest.Text = openfiledialog.FileName;
                    using (var stream = File.Open(openfiledialog.FileName, FileMode.Open, FileAccess.ReadWrite))
                    {
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            DataSet Results = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }

                            });
                            dataTableCollection = Results.Tables;
                            comboBox1.Items.Clear();
                            foreach (DataTable table in dataTableCollection)
                            {
                                comboBox1.Items.Add(table.TableName);

                            }


                        }
                    }
                }
            }


        }



        public class PaymentDetails
        {
            public int REGID { get; set; }
            public string MSISDN { get; set; }
            public string UserEmail { get; set; }
            public DateTime CreationDate { get; set; }
            public int? PaymentTransactionId { get; set; }
            public string OrderID { get; set; }
            public Decimal Amount { get; set; }
            public string paymentId { get; set; }
            public string NumberStatus { get; set; }
            public string uid { get; set; }
            public string ReasonOfSuccessPayment { get; set; }
            public string ResierveForAnoutherCustomer { get; set; }
            public string Fixe { get; set; }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            int CounterRegord = 1;
            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbook sheet = excel.Workbooks.Open(openfiledialog.FileName);
            Microsoft.Office.Interop.Excel.Worksheet x = excel.ActiveSheet as Microsoft.Office.Interop.Excel.Worksheet;
            List<PaymentDetails> PaymentList = new List<PaymentDetails>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                PaymentDetails PaymentDetail = new PaymentDetails();
                PaymentDetail.REGID = Convert.ToInt32(dt.Rows[i]["REGID"]);
                PaymentDetail.MSISDN = dt.Rows[i]["MSISDN"].ToString();
                PaymentDetail.UserEmail = dt.Rows[i]["User Email"].ToString();
                PaymentDetail.CreationDate = Convert.ToDateTime(dt.Rows[i]["Creation Date"]);
                PaymentDetail.PaymentTransactionId = Convert.ToInt32(dt.Rows[i]["PaymentTransactioniD"]);
                PaymentDetail.OrderID = dt.Rows[i]["OrderID"].ToString();
                PaymentDetail.Amount = Convert.ToDecimal(dt.Rows[i]["Amount"]);
                PaymentDetail.paymentId = dt.Rows[i]["OrderID"].ToString();
                PaymentDetail.uid = dt.Rows[i]["uid"].ToString();
                PaymentDetail.NumberStatus = dt.Rows[i]["Number Status"].ToString();
                PaymentDetail.ReasonOfSuccessPayment = dt.Rows[i]["Reason Of Success Payment"].ToString();
                PaymentDetail.ResierveForAnoutherCustomer = dt.Rows[i]["Resierve For Anouther Customer"].ToString();
                PaymentDetail.Fixe = dt.Rows[i]["Fixe?"].ToString();
                CounterRegord++;



                //PaymentList.Add(PaymentDetail);

                WSCEntities db = new WSCEntities();

                var paymentgateway = new PaymentGateWayAPIs();


                ServicePayment SPayment = db.ServicePayment.FirstOrDefault(y => y.PaymentTransactionId == PaymentDetail.PaymentTransactionId);
                if (!(PaymentDetail.NumberStatus == "Initial"))
                {
                    if (SPayment != null && (SPayment.IsConfirmed == null || SPayment.IsConfirmed == false) && SPayment.IsServiceDelivered == false)
                    {
                        //Refund tha Payment 
                        var PaymentRefund = paymentgateway.RefundByCreditCard(SPayment.PaymentTransactionId ?? 0, true);

                        ///--------------------------
                        dataGridView1.DataSource = dt;
                        var row = dataGridView1.Rows[i];
                        if (PaymentRefund.response.IsSuccess)
                        {
                            row.Cells[14].Value = "Success";

                            x.Cells[CounterRegord, 15] = "Success";
                        }
                        else
                        {
                            row.Cells[14].Value = PaymentRefund.response.ErrorMessage;

                            x.Cells[CounterRegord, 15] = PaymentRefund.response.ErrorMessage;
                        }



                        //-------------------------------

                    }
                }


            }
            sheet.Close(true, Type.Missing, Type.Missing);
            excel.Quit();
        }
    }
}
