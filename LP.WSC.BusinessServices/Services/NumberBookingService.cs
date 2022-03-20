using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessServices.BusinessClasses;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Text;
using VMSA.Common.AuditLog;
using WCF.Validation.Engine;

namespace LP.WSC.BusinessServices.Services
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    [CustomInspectorBehavior]
    public class NumberBookingService : INumberBookingService
    {
        #region Properties of NumberBookingService (1)

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }

        #endregion Properties of NumberBookingService (1)

        #region Methods of NumberBookingService (15)

        [ParameterValidator]
        public booleanResult cancelReservation(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("MSISDN", MSISDN);


            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        boolResult = operation.cancelReservation(MSISDN);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "cancelReservation");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }
        [ParameterValidator]
        public booleanResult cancelReservationByBookingCode(string BookingCode)
        {
            var param = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var outParam = new Dictionary<string, object>();
            param.Add("BookingCode", BookingCode);


            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        boolResult = operation.cancelReservationByBookingCode(BookingCode);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "cancelReservationByBookingCode");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }

        [ParameterValidator]
        public CommitResult commitReservation(string bookingCode, string ALIAS, string paymenttypeid, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID objDocument)
        {

            var param = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var outParam = new Dictionary<string, object>();
            param.Add("bookingCode", bookingCode);
            param.Add("ALIAS", ALIAS);
            param.Add("paymenttypeid", paymenttypeid);
            param.Add("isCashOnDelivery", requiredDelivery);
            param.Add("address", address);
            param.Add("landmark", landmark);
            param.Add("preferableTime", preferableTime);
            CommitResult commitResult = new DataContracts.CommitResult();
            using (Audit audit = new Audit(param, () => commitResult))
            {
                try
                {

                    using (NBOperations operation = new NBOperations(ModelState))
                    {

                        commitResult = operation.commitReservation(bookingCode, ALIAS, paymenttypeid, requiredDelivery, landmark, address, buildingNumber, idExpiryDate, preferableTime, objDocument);

                        outParam.Add("commitResult", commitResult);
                        audit.NotifyOutputParameters(outParam, "", "commitReservation");
                    
                    }
                    return commitResult;
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    commitResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return commitResult;
                }

                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    commitResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return commitResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    commitResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return commitResult;
                }
                catch (FaultException ex)
                {
                    LPLogger.Error(ex);
                    commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    commitResult.Response.ErrorMessage = ex.Message;

                    return commitResult;
                }

                //catch (DbEntityValidationException e)
                //{
                //    //StringBuilder sb = new StringBuilder();
                //    //foreach (var eve in e.EntityValidationErrors)
                //    //{
                //    //    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                //    //     eve.Entry.Entity.GetType().Name, eve.Entry.State);
                //    //    sb.Append(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                //    //     eve.Entry.Entity.GetType().Name, eve.Entry.State));
                //    //    foreach (var ve in eve.ValidationErrors)
                //    //    {
                //    //        sb.Append(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                //    //            ve.PropertyName, ve.ErrorMessage));
                //    //    }
                //    //}
                //    LPLogger.Error(e);
                //    //LPLogger.Information(sb.ToString());
                //    commitResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    returnParam.ErrorMessage = e.Message;

                //    return commitResult;
                //}
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    commitResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //commitResult.Response.ErrorMessage = ex.Message;

                    return commitResult;
                }
            }
        }

        [ParameterValidator]
        public booleanResult ConfirmCommitReservation(string orderId, string status)
        {

            var param = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var outParam = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);
            booleanResult stringResult = new booleanResult();
            using (Audit audit = new Audit(param, () => stringResult))
            {
                try
                {

                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        stringResult = operation.ConfirmCommitReservation(orderId, status);

                        outParam.Add("stringResult", stringResult);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmCommitReservation");
                    
                    }
                    return stringResult;
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    stringResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return stringResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    stringResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return stringResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    stringResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return stringResult;
                }
                catch (FaultException ex)
                {
                    stringResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    stringResult.Response.ErrorMessage = ex.Message;

                    return stringResult;
                }
                //catch (DbEntityValidationException e)
                //{
                //    //StringBuilder sb = new StringBuilder();
                //    //foreach (var eve in e.EntityValidationErrors)
                //    //{
                //    //    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                //    //     eve.Entry.Entity.GetType().Name, eve.Entry.State);
                //    //    sb.Append(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                //    //     eve.Entry.Entity.GetType().Name, eve.Entry.State));
                //    //    foreach (var ve in eve.ValidationErrors)
                //    //    {
                //    //        sb.Append(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                //    //            ve.PropertyName, ve.ErrorMessage));
                //    //    }
                //    //}
                //    LPLogger.Error(e);
                //    //LPLogger.Information(sb.ToString());
                //    stringResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    stringResult.Response.ErrorMessage = e.Message;

                //    return stringResult;
                //}
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    stringResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //stringResult.Response.ErrorMessage = ex.Message;

                    return stringResult;
                }
            }
        }

        [ParameterValidator]
        public booleanResult extendReservation(string bookingCode, string salutation, string name, string nationality, string ID, string IDType, string existingMSISDN, string email, string address, string city, string lang, string province, string subscriptionType)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("salutation", salutation);
            param.Add("name", name);
            param.Add("nationality", nationality);
            param.Add("ID", ID);
            param.Add("IDType", IDType);
            param.Add("existingMSISDN", existingMSISDN);
            param.Add("email", email);
            param.Add("address", address);
            param.Add("city", city);
            param.Add("bookingCode", bookingCode);
            param.Add("lang", lang);
            param.Add("province", province);
            param.Add("subscriptionType", subscriptionType);
            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        boolResult = operation.extendReservation(bookingCode, salutation, name, nationality, ID, IDType, existingMSISDN, email, address, city, lang, province, subscriptionType);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "extendReservation");
                    
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }

        [ParameterValidator]
        public booleanResult ExtendReservations(string bookingCode, int ExtendDays)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("bookingCode", bookingCode);
            param.Add("ExtendDays", ExtendDays);
            booleanResult returnParam = null;
            booleanResult BookingCodeObj = new booleanResult();
            using (Audit audit = new Audit(param, () => BookingCodeObj))
            {
              
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        BookingCodeObj = operation.ExtendReservations(bookingCode, ExtendDays);
                        outParam.Add("BookingCodeObj", BookingCodeObj);
                        audit.NotifyOutputParameters(outParam, "", "ExtendReservations");
                    
                        return BookingCodeObj;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return BookingCodeObj;
                }
                catch (UnAuthorizedException ex)
                {
                    LPLogger.Error(ex);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return BookingCodeObj;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return BookingCodeObj;
                }
                catch (FaultException ex)
                {
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BookingCodeObj.Response.ErrorMessage = ex.Message;

                    return BookingCodeObj;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //BookingCodeObj.Response.ErrorMessage = ex.Message;

                    return BookingCodeObj;
                }
            }
        }

        [ParameterValidator]

        public AvailableNumbersResponse GetAvailableNumbersByVanityLevel(string VanityLevel)
        {
            DateTime dbef = DateTime.Now;
            AvailableNumbersResponse returnParam = new AvailableNumbersResponse();

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("VanityLevel", VanityLevel.ToString());
            AvailableNumbersResponse availableNumbers = new AvailableNumbersResponse();
            using (Audit audit = new Audit(param, () => availableNumbers))
            {
               
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        availableNumbers = operation.GetAvailableNumbersByVanityLevel(VanityLevel);
                        DateTime dafter = DateTime.Now;
                        //LPLogger.Information("GetAVService:" + dafter.Subtract(dbef).ToString());
                        outParam.Add("availableNumbers", availableNumbers);
                        audit.NotifyOutputParameters(outParam, "", "availableNumbers");
                    
                        return availableNumbers;
                    }
                    //return returnParam;

                }
                catch (SessionTimeOutException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return availableNumbers;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return availableNumbers;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return availableNumbers;
                }
                catch (FaultException ex)
                {
                    LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    ////param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //returnParam.Response.ErrorMessage = ex.Message;

                    return availableNumbers;
                }

            }
        }

        [ParameterValidator]
        public AvailableNumbersResponse getFeelingLuckyNumber()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            AvailableNumbersResponse availableNumbers = new AvailableNumbersResponse();
            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => availableNumbers))
            {
           
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        availableNumbers = operation.getFeelingLuckyNumber();
                        outParam.Add("availableNumbers", availableNumbers);
                        audit.NotifyOutputParameters(outParam, "", "getFeelingLuckyNumber");
                    
                        return availableNumbers;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return availableNumbers;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return availableNumbers;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return availableNumbers;
                }
                catch (FaultException ex)
                {
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    availableNumbers.Response.ErrorMessage = ex.Message;

                    return availableNumbers;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //availableNumbers.Response.ErrorMessage = ex.Message;

                    return availableNumbers;
                }
            }
        }

        [ParameterValidator]
        public LookUpResponse getLookUps(string lang)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("lang", lang);
            LookUpResponse LookUps = new LookUpResponse();
            using (Audit audit = new Audit(param, () => LookUps))
            {
              
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        LookUps = operation.getLookUps(lang);
                        outParam.Add("LookUps", LookUps);
                        audit.NotifyOutputParameters(outParam, "", "getLookUps");
                    
                        return LookUps;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    LookUps.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return LookUps;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    LookUps.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return LookUps;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    LookUps.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return LookUps;
                }
                catch (FaultException ex)
                {
                    LookUps.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LookUps.Response.ErrorMessage = ex.Message;

                    return LookUps;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    LookUps.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //LookUps.Response.ErrorMessage = ex.Message;

                    return LookUps;
                }
            }
        }

        [ParameterValidator]
        public CitiesResponce GetCities(string Lang)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("Lang", Lang);
            CitiesResponce Cities = new CitiesResponce();
            using (Audit audit = new Audit(param, () => Cities))
            {

                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Cities = operation.GetCities(Lang);
                        outParam.Add("Cities", Cities);
                        audit.NotifyOutputParameters(outParam, "", "GetCities");

                        return Cities;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Cities.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Cities;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Cities.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Cities;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Cities.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Cities;
                }
                catch (FaultException ex)
                {
                    Cities.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Cities.Response.ErrorMessage = ex.Message;

                    return Cities;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Cities.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //LookUps.Response.ErrorMessage = ex.Message;

                    return Cities;
                }
            }
        }

        [ParameterValidator]
        public ReservationByBookingCode GetReservationByBookingCode(string bookingCode)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("bookingCode", bookingCode);
            ResponseResult returnParam = null;
            ReservationByBookingCode ReservationByBookingCodeObj = new ReservationByBookingCode();
            using (Audit audit = new Audit(param, () => ReservationByBookingCodeObj))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        ReservationByBookingCodeObj = operation.GetReservedNumberByBookingCode(bookingCode);
                      
                        outParam.Add("ReservationByBookingCodeObj", ReservationByBookingCodeObj);
                        audit.NotifyOutputParameters(outParam, "", "GetReservationByBookingCode");
                       
                        return ReservationByBookingCodeObj;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return ReservationByBookingCodeObj;
                }
                catch (UnAuthorizedException ex)
                {
                    LPLogger.Error(ex);
                    ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return ReservationByBookingCodeObj;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return ReservationByBookingCodeObj;
                }
                catch (FaultException ex)
                {
                    ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ReservationByBookingCodeObj.Response.ErrorMessage = ex.Message;

                    return ReservationByBookingCodeObj;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //ReservationByBookingCodeObj.Response.ErrorMessage = ex.Message;

                    return ReservationByBookingCodeObj;
                }
            }
        }

        [ParameterValidator]
        public ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("bookedNumberID", bookedNumberID);
            ResponseResult returnParam = null;
            ReservationByBookedNumberID ReservationByBookedNumberIDObj = new ReservationByBookedNumberID();
            using (Audit audit = new Audit(param, () => ReservationByBookedNumberIDObj))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        ReservationByBookedNumberIDObj = operation.GetReservedNumberByBookedNumberID(bookedNumberID);

                        outParam.Add("ReservationByBookingCodeObj", ReservationByBookedNumberIDObj);
                        audit.NotifyOutputParameters(outParam, "", "GetReservationByBookingCode");

                        return ReservationByBookedNumberIDObj;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return ReservationByBookedNumberIDObj;
                }
                catch (UnAuthorizedException ex)
                {
                    LPLogger.Error(ex);
                    ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return ReservationByBookedNumberIDObj;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return ReservationByBookedNumberIDObj;
                }
                catch (FaultException ex)
                {
                    ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ReservationByBookedNumberIDObj.Response.ErrorMessage = ex.Message;

                    return ReservationByBookedNumberIDObj;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //ReservationByBookingCodeObj.Response.ErrorMessage = ex.Message;

                    return ReservationByBookedNumberIDObj;
                }
            }
        }



        [ParameterValidator]
        public ReservationResponse GetReservedNumber(string idNumber, idType idType, string bookingCode,string DealerCode)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("idNumber", idNumber);
            param.Add("idType", idType);
            param.Add("bookingCode", bookingCode);
            param.Add("DealerCode", DealerCode);
            ResponseResult returnParam = null;
            ReservationResponse ReservationResponse = new ReservationResponse();
            using (Audit audit = new Audit(param, () => ReservationResponse))
            {
                
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        ReservationResponse = operation.GetReservedNumber(idNumber, idType, bookingCode, DealerCode);

                        outParam.Add("ReservationResponse", ReservationResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetReservedNumber");

                        return ReservationResponse;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return ReservationResponse;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    ReservationResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return ReservationResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return ReservationResponse;
                }
                catch (FaultException ex)
                {
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ReservationResponse.Response.ErrorMessage = ex.Message;

                    return ReservationResponse;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //ReservationResponse.Response.ErrorMessage = ex.Message;

                    return ReservationResponse;
                }
            }
        }

        [ParameterValidator]
        public ReservationInfoResponse GetReservedNumbers(string idNumber, idType idType)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("idNumber", idNumber);
            param.Add("idType", idType);
            ReservationInfoResponse Response = new ReservationInfoResponse();
            using (Audit audit = new Audit(param, () => Response))
            {
                
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Response = operation.GetReservedNumbers(idNumber, idType);

                        outParam.Add("Response", Response);
                        audit.NotifyOutputParameters(outParam, "", "GetReservedNumbers");

                        return Response;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Response.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Response;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Response.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Response;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Response.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Response;
                }
                catch (FaultException ex)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Response.Response.ErrorMessage = ex.Message;

                    return Response;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Response.Response.ErrorMessage = ex.Message;

                    return Response;
                }
            }
        }

        [ParameterValidator]
        public stringResult initialReservation(string MSISDN, string vanityLevel)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("MSISDN", MSISDN);
            param.Add("vanityLevel", vanityLevel.ToString());
            stringResult boolResult = new stringResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        boolResult = operation.initialReservation(MSISDN, vanityLevel);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "initialReservation");
                    
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }

        [ParameterValidator]
        public booleanResult PayForReservedNumber(string BookingCode, string ReceiptNumber)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("BookingCode", BookingCode);
            param.Add("ReceiptNumber", ReceiptNumber);
            booleanResult returnParam = null;
            booleanResult BookingCodeObj = new booleanResult();
            using (Audit audit = new Audit(param, () => BookingCodeObj))
            {
            
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        BookingCodeObj = operation.PayForReservedNumber(BookingCode, ReceiptNumber);
                        outParam.Add("BookingCodeObj", BookingCodeObj);
                        audit.NotifyOutputParameters(outParam, "", "PayForReservedNumber");
                    
                        return BookingCodeObj;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return BookingCodeObj;
                }
                catch (UnAuthorizedException ex)
                {
                    LPLogger.Error(ex);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return BookingCodeObj;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return BookingCodeObj;
                }
                catch (FaultException ex)
                {
                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BookingCodeObj.Response.ErrorMessage = ex.Message;

                    return BookingCodeObj;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    BookingCodeObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //BookingCodeObj.Response.ErrorMessage = ex.Message;

                    return BookingCodeObj;
                }
            }
        }

        [ParameterValidator]
        public booleanResult ReturnVanityNumber(string reservationCode)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("reservationCode", reservationCode);
            ResponseResult returnParam = null;
            booleanResult Result = new booleanResult();
            using (Audit audit = new Audit(param, () => Result))
            {
             
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Result = operation.ReturnVanityNumber(reservationCode);
                        outParam.Add("Result", Result);
                        audit.NotifyOutputParameters(outParam, "", "ReturnVanityNumber");
                    
                        return Result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
            }
        }

        [ParameterValidator]
        public booleanResult ReturnVanityNumberWithReason(string reservationCode, string returnByUser, string returnReason)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("reservationCode", reservationCode);
            ResponseResult returnParam = null;
            booleanResult Result = new booleanResult();
            using (Audit audit = new Audit(param, () => Result))
            {

                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Result = operation.ReturnVanityNumberWithReason(reservationCode, returnByUser, returnReason);
                        outParam.Add("Result", Result);
                        audit.NotifyOutputParameters(outParam, "", "ReturnVanityNumber");

                        return Result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
            }
        }
        public ReturnReasonResult GetReturnReasons()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            ReturnReasonResult ReturnReasonResultObj = new ReturnReasonResult();
            using (Audit audit = new Audit(param, () => ReturnReasonResultObj))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        ReturnReasonResultObj = operation.GetReturnReasons();

                        outParam.Add("ReturnReasonResultObj", ReturnReasonResultObj);
                        audit.NotifyOutputParameters(outParam, "", "ReturnReason");

                        return ReturnReasonResultObj;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    ReturnReasonResultObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return ReturnReasonResultObj;
                }
                catch (UnAuthorizedException ex)
                {
                    LPLogger.Error(ex);
                    ReturnReasonResultObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return ReturnReasonResultObj;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    ReturnReasonResultObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return ReturnReasonResultObj;
                }
                catch (FaultException ex)
                {
                    ReturnReasonResultObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ReturnReasonResultObj.Response.ErrorMessage = ex.Message;

                    return ReturnReasonResultObj;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    ReturnReasonResultObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //ReservationByBookingCodeObj.Response.ErrorMessage = ex.Message;

                    return ReturnReasonResultObj;
                }
            }
        }
        [ParameterValidator]
        public SearchNumbersResponse searchAvailableNumber(string searchNumber)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("searchNumber", searchNumber);
            SearchNumbersResponse availableNumbers = new SearchNumbersResponse();
            using (Audit audit = new Audit(param, () => availableNumbers))
            {
               
                try
                {

                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        availableNumbers = operation.searchAvailableNumberByVanityLevel(searchNumber);
                        outParam.Add("availableNumbers", availableNumbers);
                        audit.NotifyOutputParameters(outParam, "", "searchAvailableNumber");
                    
                        return availableNumbers;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return availableNumbers;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return availableNumbers;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return availableNumbers;
                }
                catch (FaultException ex)
                {
                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    availableNumbers.Response.ErrorMessage = ex.Message;

                    return availableNumbers;
                }
                catch (Exception ex)
                {
                    LPLogger.Information(ex.Message + " searchAvailableNumber");
                    LPLogger.Error(ex);
                    LPLogger.Information("end searchAvailableNumber");
                    //   // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    availableNumbers.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //availableNumbers.Response.ErrorMessage = ex.Message;

                    return availableNumbers;
                }
            }

        }

        [ParameterValidator]
        public booleanResult UpdateBookingStatus(string BookingCode)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("BookingCode", BookingCode);
            ResponseResult returnParam = null;
            booleanResult Result = new booleanResult();
            using (Audit audit = new Audit(param, () => Result))
            {
             
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Result = operation.UpdateBookingStatus(BookingCode);
                        outParam.Add("Result", Result);
                        audit.NotifyOutputParameters(outParam, "", "UpdateBookingStatus");
                    
                        return Result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
            }
        }

        #endregion Methods of NumberBookingService (15)

        public booleanResult SendSMS(string desMSISDN, string message, bool isLatin)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("desMSISDN", desMSISDN);
            param.Add("message", message);
            param.Add("isLatin", isLatin);
            ResponseResult returnParam = null;
            booleanResult Result = new booleanResult();
            using (Audit audit = new Audit(param, () => Result))
            {
                
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Result = operation.sendSMSWithLimited(desMSISDN, message, isLatin);
                        outParam.Add("Result", Result);
                        audit.NotifyOutputParameters(outParam, "", "SendSMS");
                    
                        return Result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
         

                    return Result;
                }
            }
        }

        [ParameterValidator]
        public booleanResult UpdateRedemptionStatus(string BookingCode, string DealerCode, RedemptionChannel Channel)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("BookingCode", BookingCode);
            ResponseResult returnParam = null;
            booleanResult Result = new booleanResult();
            using (Audit audit = new Audit(param, () => Result))
            {

                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        Result = operation.UpdateRedemptionStatus(BookingCode, DealerCode,Channel);
                        outParam.Add("Result", Result);
                        audit.NotifyOutputParameters(outParam, "", "UpdateRedemptionStatus");

                        return Result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
            }
        }

        [ParameterValidator]
        public booleanResult ResendBookingCodes(string idNumber, string email)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("idNumber", idNumber);
            param.Add("email", email);
            ResponseResult returnParam = null;
            var result = new booleanResult();
            using (Audit audit = new Audit(param, () => result))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        result = operation.ResendBookingCodes(idNumber,email);
                        outParam.Add("Result", result);
                        audit.NotifyOutputParameters(outParam, "", "ResendBookingCodes");
                        return result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return result;
                }
                catch (FaultException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return result;
                }
            }
        }


        [ParameterValidator]
        public booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("recordid", recordid);
            param.Add("status", status);
            ResponseResult returnParam = null;
            var result = new booleanResult();
            using (Audit audit = new Audit(param, () => result))
            {
                try
                {
                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        result = operation.UpdateWorkFlowTransactionsesStatus(recordid, status);
                        outParam.Add("Result", result);
                        audit.NotifyOutputParameters(outParam, "", "UpdateWorkFlowTransactionsesStatus");
                        return result;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return result;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return result;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return result;
                }
                catch (FaultException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    //       // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //Result.Response.ErrorMessage = ex.Message;

                    return result;
                }
            }
        }



         [ParameterValidator]
        public WorkFlowTransactionsResponse GetAllFlowTransactionses(int numberOfRecord)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            var listOfWorkFlow = new WorkFlowTransactionsResponse();
            using (Audit audit = new Audit(param, () => listOfWorkFlow))
            {

                try
                {

                    using (NBOperations operation = new NBOperations(ModelState))
                    {
                        listOfWorkFlow = operation.GetAllFlowTransactionses(numberOfRecord);
                        outParam.Add("listOfWorkFlow", listOfWorkFlow);
                        audit.NotifyOutputParameters(outParam, "", "GetAllFlowTransactionses");

                        return listOfWorkFlow;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    listOfWorkFlow.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return listOfWorkFlow;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    listOfWorkFlow.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return listOfWorkFlow;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    listOfWorkFlow.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return listOfWorkFlow;
                }
                catch (FaultException ex)
                {
                    listOfWorkFlow.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    listOfWorkFlow.Response.ErrorMessage = ex.Message;

                    return listOfWorkFlow;
                }
                catch (Exception ex)
                {
                    LPLogger.Information(ex.Message + " searchAvailableNumber");
                    LPLogger.Error(ex);
                    LPLogger.Information("end searchAvailableNumber");
                    //   // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    listOfWorkFlow.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //availableNumbers.Response.ErrorMessage = ex.Message;

                    return listOfWorkFlow;
                }
            }
        }



    }
}
