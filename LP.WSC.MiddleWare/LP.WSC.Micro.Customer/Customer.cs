using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Integration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.General;
using LP.WSC.Core.TaxInvoiceSystem;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.Customer
{
    public class Customer
    {
        public void SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber,int regId,out ResponseCode responseCode)
        {

            using(WSCEntities db=new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                if(registration != null)
                {
                    string MSISDN = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber;
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        CRMWrapper.UpdateCustomer(new UpdateCustomerRequest  { VATDetails = new VATDetails { Address1 = companyAddress, CompanyName = companyName, TRN = taxRegistrationNumber }, contactid = registration.CustomerID });
                        var readCustomerObj =CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid =registration.CustomerID});
                        TaxInvoiceSystemWrapper.Customer(new Core.TaxInvoiceSystemIntegration.CustomerRequest { Address = companyAddress,CompanyName=companyName, CRMCustomerID=registration.CustomerID,Email=registration.Email,MSISDN=MSISDN,TRN=taxRegistrationNumber,Name= readCustomerObj?.Data?.firstname });
                        responseCode = ResponseCode.Success;
                    }
                    else
                    {
                        responseCode = ResponseCode.PhoneNumberNotFound;
                    }
                }
                else
                {
                    responseCode=ResponseCode.EmailIsNullOrEmpty;
                }
            }

        }

    }
}