using LP.WSC.Micro.DataContact.Login;

using LP.WSC.Micro.PasswordManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MicroServices.Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SocialLoginFaceBook_Click(object sender, EventArgs e)
        {
            //SCLogin login = new SCLogin();
            //LoginData result = login.SocialLogin(token.Text, SocialMediaType.facebook, "En");
        }

        private void SocialLoginGoogle_Click(object sender, EventArgs e)
        {
            //SCLogin login = new SCLogin();
            //LoginData result = login.SocialLogin(token.Text, SocialMediaType.google, "En");

            SocialMediaProxy.Google goog = new SocialMediaProxy.Google();
            goog.GetGoogleUserInfo("", "", "");
        }

        private void SendResetPassword_Click(object sender, EventArgs e)
        {
            SCPassword password = new SCPassword();
            password.SendResetPasswordEmail(textBox10.Text);
        }

        private void SetPassword_Click(object sender, EventArgs e)
        {
            SCPassword password = new SCPassword();
            password.SetPassword(textBox2.Text, textBox3.Text, textBox4.Text, "En");
        }
    }
}
