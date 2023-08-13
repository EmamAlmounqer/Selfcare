using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationContract
    {

        public class UpdateCustomerPreferencesRequest
        {

            public List<string> DeviceId { get; set; }
            public List<string> AndroidToken { get; set; }
            public List<string> IOSToken { get; set; }
            public List<string> MSISDN { get; set; }
            public string Email { get; set; }
            public string Lang { get; set; }
            //public bool PushIsEnable { get; set; }
            //public bool InAppIsEnable { get; set; }
            //public bool SMSIsEnable { get; set; }
            //public bool EmailIsEnable { get; set; }
            public string OperationType { get; set; }
            public string ExternalMSISDN { get; set; }
            public string ParentMSISDN { get; set; }
            public string CRMID { get; set; }
            public string ParentEmail { get; set; }
            public string IMEI { get; set; }
            public bool? WaitResponse { get; set; }
            public bool? IsParent { get; set; }

            public UserChannelPermission userChannelPermission { get; set; }
            public string ContactNumber { get; set; }
            
        }

        public class UpdateCustomerPreferencesResponse
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }

        //public class UserChannelPermission
        //{
        //    public UserChannelPermission()
        //    {
        //        MSISDN = "";
        //        Email = "";
        //        Informative_PushIsEnable = true;
        //        Informative_SMSIsEnable = true;
        //        Informative_EmailIsEnable = true;
        //        Campaign_PushIsEnable = true;
        //        Campaign_SMSIsEnable = true;
        //        Campaign_EmailIsEnable = true;

        //    }
        //    public string MSISDN { get; set; }
        //    public string Email { get; set; }
        //    public bool Informative_PushIsEnable { get; set; }
        //    public bool Informative_SMSIsEnable { get; set; }
        //    public bool Informative_EmailIsEnable { get; set; }

        //    public bool Campaign_PushIsEnable { get; set; }
        //    public bool Campaign_SMSIsEnable { get; set; }
        //    public bool Campaign_EmailIsEnable { get; set; }
        //}
        public class UserChannelPermission
        {
            public UserChannelPermission()
            {
                Informative_PushIsEnable = true;
                Informative_SMSIsEnable = true;
                Informative_EmailIsEnable = true;
                Informative_InboxIsEnable = true;
                Campaign_PushIsEnable = true;
                Campaign_SMSIsEnable = true;
                Campaign_EmailIsEnable = true;
                Campaign_InboxIsEnable = true;

            }

            public bool Informative_PushIsEnable { get; set; }
            public bool Informative_SMSIsEnable { get; set; }
            public bool Informative_EmailIsEnable { get; set; }
            public bool Informative_InboxIsEnable { get; set; }
            public bool Campaign_PushIsEnable { get; set; }
            public bool Campaign_SMSIsEnable { get; set; }
            public bool Campaign_EmailIsEnable { get; set; }
            public bool Campaign_InboxIsEnable { get; set; }

        }
       
        public class SCCustomerDetails
        {
            
            public bool? WaitResponse { get; set; }
           
            public string CRMID { get; set; }
           
            public string ExternalMSISDN { get; set; }
           
            public string OperationType { get; set; }
           
            public List<string> DeviceId { get; set; }
           
            public List<string> AndroidToken { get; set; }
           
            public List<string> IOSToken { get; set; }
            
            public string MSISDN { get; set; }
           
            public string ParentMSISDN { get; set; }
            
            public string Email { get; set; }
      
            public string ParentEmail { get; set; }
           
            public string Lang { get; set; }
            
            public string IMEI { get; set; }
            
            public bool? IsParent { get; set; }
            public bool? _IsParent
            {
                get

                {
                    if (IsParent.HasValue)
                        return IsParent;

                    if (this.ParentMSISDN == this.MSISDN && this.ParentMSISDN != null)
                        return true;

                    if (!string.IsNullOrWhiteSpace(this.ParentMSISDN) && !string.IsNullOrWhiteSpace(this.MSISDN))
                        return false;
                    if (!string.IsNullOrWhiteSpace(this.ParentEmail) && !string.IsNullOrWhiteSpace(this.Email))
                        return false;


                    return null;

                }

            }
            
            public UserChannelPermission userChannelPermission { get; set; }

        }

        public class ChangEmailRequest
        {

           
            public string oldEmail { get; set; }
            public string NewEmail { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class MergeAccountRequest
        {


            public string currentEmail { get; set; }
            public string ParentEmail { get; set; }
            public string msisdn { get; set; }
            public bool IsParent { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class SplitAccountRequest
        {


            public string currentEmail { get; set; }
            public string newEmail { get; set; }
            public string msisdn { get; set; }
            public bool IsParent { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class ToParentRequest
        {


            public string email { get; set; }
            public string msisdn { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class FamilyChangEmailRequest
        {


            public string oldEmail { get; set; }
            public string NewEmail { get; set; }
            public string MSISDN { get; set; }
            public string ParentEmail { get; set; }
            public string ChangeType { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class ChangEmailResponse
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }

        public class ChangeNumberRequest
        {


            public string oldmsisdn { get; set; }
            public string newmsisdn { get; set; }
            public bool WaitResponse { get; set; }


        }

        public class ChangeNumberResponse
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }

    }
}
