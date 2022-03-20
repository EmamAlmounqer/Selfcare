using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LP.WSC.BusinessLogic.Modules.NumberBooking;
using LP.WSC.BusinessLogic.Modules;

namespace LP.WSC.TestApp
{
    public partial class generatcodeTest : Form
    {
        public generatcodeTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           string bookingCode = string.Empty;

           bookingCode = BookingCodeGenerator.GetBookingCode("0571001382".Substring("0571001382".Length - 7, 7));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool result = false;
            PaymentsManagement PaymentsManagementObj = new PaymentsManagement();
            if (textBox1.Text != string.Empty)
            {
                result = PaymentsManagementObj.DeleteAlias(textBox1.Text);
            }
            else
            {
                MessageBox.Show("Fill The Alias !!!");
            }

            label1.Text = result ? "True !!! Great Job , The Alias has been deleted !" : "False !! Sorry The Alias Still Exist !";
        }
    }
}
