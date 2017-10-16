using LP.WSC.BusinessLogic.Modules;
using LP.WSC.TestApp.Rica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LP.WSC.TestApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {



            SocialMediaProxy.Google.GetGoogleUserInfo("", "", "");
            try
            {
                using (Rica.RICAServiceClient client = new Rica.RICAServiceClient())
                {
                    client.ClientCredentials.Windows.ClientCredential.UserName = "vmsa\\AMC_Service";
                    client.ClientCredentials.Windows.ClientCredential.Password = "@mc$3rv1ce";

                    //"vmsa\\AMC_Service";
                    //client.ClientCredentials.Windows.ClientCredential.Password = "@mc$3rv1ce";


                    Rica.ResultCode code = client.RegisterMSISDN(GetPCRUser(), GetRegistrationInfo());

                }
            }
            catch { }

            //sendemail.EmailSenderService client = new sendemail.EmailSenderService();
            //client.SendEmail("ameeno@leading-point.com", new string []{ "eng_ameen2050@yahoo.com" }, "gggggggg", "kkkkkkkkkk");
        }

        static private RegistrationInfo GetRegistrationInfo()
        {
            RegistrationInfo registrationInfo = new RegistrationInfo();

            registrationInfo.SIM = "655073430152219";
            registrationInfo.MSISDN = "0741002581";


            // Future use, Dummy values..
            registrationInfo.NetworkOptIn = "0"; // For future use
            registrationInfo.RetailerOptIn = "true"; // For future use
            registrationInfo.ProofOfAddress = true; // For future use
            registrationInfo.PortMsisdn = "true"; // For future use. This field will be populated with the MSISDN of the PortIn donor. This field will only be used for PortIn processes otherwise this field will be empty.
            registrationInfo.PortInCheck = false; // For future use. Marked if this is a port in.
            registrationInfo.PortDate = "true"; // For future use. The Date when the PortInMSISDN will be porting in. This field will only be used for PortIn processes.


            registrationInfo.FirstName = "Testman"; // Maximum length is 20 characters
            registrationInfo.LastName = "Testman"; // Maximum length is 64 characters

            registrationInfo.IdInfo = new IDIndivBus();
            registrationInfo.IdInfo.CountryCode = "ZAF";
            registrationInfo.IdInfo.IDNumber = "8608190134082";
            registrationInfo.IdInfo.IDType = IDType.N;


            registrationInfo.ContactDetails = new ContactDetails();
            registrationInfo.ContactDetails.AreaCode = "011";
            registrationInfo.ContactDetails.CountryCode = "+27";
            registrationInfo.ContactDetails.DialingNo = "7973300";

            registrationInfo.AddressIndividual = new Address();
            registrationInfo.AddressIndividual.AddressLine1 = "102 Test Tower";
            registrationInfo.AddressIndividual.AddressLine2 = "102 Test Tower";
            registrationInfo.AddressIndividual.CountryCode = "ZAF";
            registrationInfo.AddressIndividual.PostalCode = "2157";
            registrationInfo.AddressIndividual.Suburb = "Testurb";
            registrationInfo.AddressIndividual.CityTown = "Test Town";
            registrationInfo.AddressIndividual.Region = "test";

            registrationInfo.AddressBusiness = new Address();
            registrationInfo.AddressBusiness.CountryCode = "ZAF";
            registrationInfo.AddressBusiness.PostalCode = "Please Select";
            registrationInfo.AddressBusiness.Region = "Test";
            registrationInfo.AddressBusiness.AddressLine1 = "test";
            registrationInfo.AddressBusiness.Suburb = "Testurb";
            registrationInfo.AddressBusiness.CityTown = "Test";

            return registrationInfo;
        }

        static private PCRUser GetPCRUser()
        {
            PCRUser user = new PCRUser();
            user.Agent = "GWJENAQ";
            user.GroupName = "C300 - Bethlehem";
            user.Network = "Virgin";
            user.OperatorID = "Tester";
            user.Password = "Ci2t4N5Q";

            return user;
        }




        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(45, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceReference4.WCFWSCAPIClient client = new ServiceReference4.WCFWSCAPIClient();
                using (new OperationContextScope(client.InnerChannel))
                {

                    ServiceReference4.ServicesLoginData f = client.Connect("dsff", "sdfsd");

                    //       SetSessionId(f.WSCSessionID);


                    //    ServiceReference1.WSCMSISDNValidityResponse validity = new ServiceReference1.WSCMSISDNValidityResponse();
                    //     ServiceReference1.WSCMSISDNValidityResponse resp = client.ValidateMSISDN("0555437910");

                    //   ServiceReference1.LoginData data = client.Login("0555437910", "P@ssw0rd123");

                    //   resp = client.SendRegPin("ameeno@leading-point.com", "Email");
                    //   resp = client.ValidateRegPin("1234");
                    //   ServiceReference1.ResponseResult resp2 = client.RegisterNewUserAccountType1("0555437910", "ameeno@leading-point.com", "1", "12345", "P@ssw0rd123");
                    //    ServiceReference1.ResponseResult fgs = client.Disconnect();



                }




            }
            catch { }

        }

    




    }
}
