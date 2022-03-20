using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LP.WSC.TestApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ServiceReference2.NumberBookingServiceClient obj = new ServiceReference2.NumberBookingServiceClient();
            ServiceReference2.AvailableNumbers[] s=null;
            obj.searchAvailableNumber("111", out s);
            //obj.GetAvailableNumbersByVanityLevel(ServiceReference2.VanityLevel.Gold, out s);



        }
    }
}
