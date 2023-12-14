using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.AppRating;
using LP.WSC.Core.SessionsManagement;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using System.Configuration;
using System.Collections.Generic;
using LP.WSC.Core.Utilites;
using RestSharp;
using LP.WSC.Micro.DataContract.GetCurrentBalance;
using Newtonsoft.Json;

namespace LP.WSC.Micro.AppRating.API
{
    public class AppRatingOperation : OperationBase
    {

        private static int AppRatingPeriodinDays = Convert.ToInt16(ConfigurationManager.AppSettings["AppRatingPeriodinDays"]);
        private static string DismissesAction = ConfigurationManager.AppSettings["DismissesAction"];
        private static string RateAction = ConfigurationManager.AppSettings["RateAction"];
        public SubmitUserRateResponse SubmitUserAction(string Action)
        {
            SubmitUserRateResponse Results = new SubmitUserRateResponse();
            Results.ShowRatingPopup = false;
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration oRegistration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    if (oRegistration != null)
                    {

                        bool AddRateTransaction = false;
                        var oUsersAppRate = db.UsersAppRate.FirstOrDefault(x => x.RegID == regId);
                        AddRateTransaction = oUsersAppRate == null ? true : oUsersAppRate.DateTime.Date.AddDays(AppRatingPeriodinDays) < DateTime.Now.Date;
                        if (AddRateTransaction)
                        {
                            string TransactionsTypes = ConfigurationManager.AppSettings["TransactionsTypes"].ToString();
                            var TransactionsTypesList = TransactionsTypes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                            Dictionary<string, string> TransactionsDictionary = new Dictionary<string, string>();
                            foreach (var item in TransactionsTypesList)
                            {
                                TransactionsDictionary.Add(item[0], item[1]);
                            }
                            string TransactionCount = TransactionsDictionary.FirstOrDefault(x => x.Key == Action.ToLower()).Value;
                            if (!string.IsNullOrEmpty(TransactionCount))
                            {
                                if (Convert.ToInt32(TransactionCount) == 1)
                                {
                                    Results.ShowRatingPopup = true;
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                                var oUsersAppRatingTransactions = db.UsersAppRatingTransactions.FirstOrDefault(x => x.RegID == regId && x.Transaction == Action);
                                if (oUsersAppRatingTransactions != null)
                                {
                                    if (oUsersAppRatingTransactions.Counter == Convert.ToInt32(TransactionCount))
                                    {
                                        Results.ShowRatingPopup = true;
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Results;
                                    }
                                    else
                                    {
                                        Results.ShowRatingPopup = false;
                                        oUsersAppRatingTransactions.Counter++;
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Results;
                                    }
                                }
                                else
                                {
                                    oUsersAppRatingTransactions = new UsersAppRatingTransactions();
                                    oUsersAppRatingTransactions.DateTime = DateTime.Now;
                                    oUsersAppRatingTransactions.Transaction = Action;
                                    oUsersAppRatingTransactions.RegID = regId;
                                    oUsersAppRatingTransactions.Counter = 1;
                                    db.UsersAppRatingTransactions.Add(oUsersAppRatingTransactions);
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                            }
                        }
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        return Results;
                    }

                }
            }
            return Results;
        }


        public booleanResult SubmitUserRate(string Action, string UserRate)
        {
            booleanResult Results = new booleanResult();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration oRegistration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    if (oRegistration != null)
                    {
                        if (Action == DismissesAction || Action == RateAction)
                        {
                            var UserAppRate = db.UsersAppRate.FirstOrDefault(x => x.RegID == regId && x.Type == Action);
                            if (UserAppRate != null)
                            {
                                UserAppRate.DateTime = DateTime.Now;
                                UserAppRate.UserRate = UserRate;
                            }
                            else
                            {
                                UserAppRate = new UsersAppRate();
                                UserAppRate.RegID = regId;
                                UserAppRate.Type = Action;
                                UserAppRate.UserRate = UserRate;
                                UserAppRate.DateTime = DateTime.Now;
                            }

                            db.UsersAppRatingTransactions.Where(x => x.RegID == regId).ToList().ForEach(x => x.Counter = 0);
                            db.SaveChanges();


                        }
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        return Results;
                    }

                }
            }
            return Results;
        }

    }


}