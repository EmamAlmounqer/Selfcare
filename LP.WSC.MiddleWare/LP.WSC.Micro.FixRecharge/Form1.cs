using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.RechargeAccountBalance;

namespace LP.WSC.Micro.FixRecharge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void FixRecharge_Click(object sender, EventArgs e)
        {
            RechargeAccountBalance.RechargeAccountBalance rechargeAccountBalance = new RechargeAccountBalance.RechargeAccountBalance();
            int responseCode = 0;
            string paymentTransactionID = string.Empty;
            string status = string.Empty;

            string path = ConfigurationManager.AppSettings["Path"].ToString();
            int transactionIDColumn = int.Parse(ConfigurationManager.AppSettings["TransactionIdColumn"].ToString());
            int statusColumn = int.Parse(ConfigurationManager.AppSettings["StatusColumn"].ToString());
            int sheet = int.Parse(ConfigurationManager.AppSettings["Sheet"].ToString());

            try
            {
                var excel = new Microsoft.Office.Interop.Excel.Application();
                Workbook wb;
                Worksheet ws;
                wb = excel.Workbooks.Open(path);
                ws = wb.Worksheets[sheet];

                int rowsCounter = 2;

                string fixedInNobill = "";
                string fixedInSC = "";

                while (rowsCounter < 103) //the last row in sheet is 102
                {
                    paymentTransactionID = ws.Cells[rowsCounter, transactionIDColumn].Value2.ToString();
                    status = ws.Cells[rowsCounter, statusColumn].Value2.ToString();

                    if (status.ToLower().Equals("not fixed"))
                    {
                        rechargeAccountBalance.ConfirmOneTimeRecharge(int.Parse(paymentTransactionID), string.Empty, ePaymentStatus.COMPLETED, out responseCode);
                        if (responseCode != 0) //Failure
                        {
                            MessageBox.Show("The last paymentTransactionID: " + paymentTransactionID, "Error");
                        }
                        else
                        {
                            fixedInNobill += " --" + paymentTransactionID + "-- ";
                            //code
                        }
                    }
                    else if (status.ToLower().Equals("in fixed"))
                    {
                        try
                        {
                            using (ExternalApis.SCExternalApis client = new ExternalApis.SCExternalApis())
                            {
                                ExternalApis.booleanResult result = client.UpdateServiceStatus(new ExternalApis.ServiceStatusObj { status = ExternalApis.ServiceStatus.Success, transactionID = int.Parse(paymentTransactionID) });
                                fixedInNobill += " --" + paymentTransactionID + "-- ";
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("The last paymentTransactionID: " + paymentTransactionID, "Error");
                        }
                    }

                    rowsCounter++;
                }
                MessageBox.Show("Done..", "Fix Recharge");
            }
            catch (Exception ex)
            {
                MessageBox.Show("The last paymentTransactionID: " + paymentTransactionID, "Error");
            }
        }
    }
}
