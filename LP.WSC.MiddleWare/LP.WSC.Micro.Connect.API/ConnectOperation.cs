using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Connect;
using System;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web;
using System.Runtime.Remoting.Messaging;
namespace LP.WSC.Micro.Connect.API
{
    public class ConnectOperation : OperationBase
    {
        private ResponseResult Result;
        private ValidationMsg validationMsg;

        internal ConnectOperation()
            : base()
        {

            Result = new ResponseResult();
            validationMsg = new ValidationMsg();

        }
        internal ServicesLoginData Connect(string UserName, string Password)
        {
            ServicesLoginData SData = new ServicesLoginData() { Response = validationMsg[ResponseCode.WrongUserNameOrPassword].Result };
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.WSCAPIUsers.Where(z => z.UserName.Equals(UserName, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                string channelID = (string)CallContext.GetData("ChannelID");/*HttpContext.Current.Items["ChannelID"].ToString();*/
                var channel = db.SCChannels.Where(z => z.ID.Equals(channelID, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                if (user == null)
                {
                    return SData;
                }
                else
                {
                    if (user.Password == Password && (string)CallContext.GetData("SecTokn")/*HttpContext.Current.Items["SecTokn"].ToString()*/ == user.SCChannels.ChannelToken)
                    {
                        VMKSAAuthentication auth = new VMKSAAuthentication()
                        {
                            CreationTime = DateTime.Now.ToString(),
                            ExpiryTime = DateTime.Now.AddMinutes((double)user.SCChannels.LoginIDTimeOut).ToString("MM/dd/yyyy HH:mm:ss"),
                            ChannelToken = user.SCChannels.ChannelToken,
                            UserName = UserName,
                            IpAddress = GetIpAddress(),
                            ChannelID = channel.ID
                        };

                        ConnectedUsers ConUser = new ConnectedUsers()
                        {
                            DateTime = Convert.ToDateTime(auth.CreationTime),
                            ExpiryTime = DateTime.Now.AddMinutes((double)user.SCChannels.LoginIDTimeOut),
                            UserName = user.UserName,

                        };
                        SData = new ServicesLoginData()
                        {
                            Response = validationMsg[ResponseCode.Success].Result,
                            LoginID = VMKSAAuthentication.GetLoginID(auth),
                        };
                        ConUser.LoginID = SData.LoginID;
                        db.ConnectedUsers.Add(ConUser);
                        db.SaveChanges();

                        return SData;
                    }
                    else { return SData; }
                }
            }
        }
        internal static string GetIpAddress()
        {
            //var props = OperationContext.Current.IncomingMessageProperties;
            //var endpointProperty = props[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            if (CallContext.GetData("UserIP") != null)
            {
                //return endpointProperty.Address;
                return (string)CallContext.GetData("UserIP");
            }
            return "127.0.0.1";
        }
    }
}
