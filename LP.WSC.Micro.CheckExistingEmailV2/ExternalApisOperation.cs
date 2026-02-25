using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.ExternalApis;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Transactions;
using static LP.WSC.Micro.ExternalApisV2.Helpers;

namespace LP.WSC.Micro.ExternalApisV2
{
    public class ExternalApisOperation
    {
        private static readonly bool _isRemovable = Convert.ToBoolean(ConfigurationManager.AppSettings["MakeOfferRemovabale"]);

        ExternalApis ExternalApisObj = new ExternalApis();
        private static bool SkipRefundProcess = Convert.ToBoolean(ConfigurationManager.AppSettings["SkipRefundProcess"]);
        public static GetPromoCodeResponse GetPromoCodeByID(int id)
        {
            GetPromoCodeResponse result = new GetPromoCodeResponse();
            using (WSCEntities db = new WSCEntities())
            {
                PromoCode a = db.PromoCode.Include("ExtraPromoCode").Where(x => x.ID == id).FirstOrDefault();
                if (a != null)
                {
                    result.PromoCode = new GetPromoCodeModel
                    {
                        Code = a.Code,
                        ExpiryDate = a.ExpiryDate,
                        ID = a.ID,
                        NumberOfUses = a.MaxNumberOfUses,
                        PluginCode = a.PluginCode,
                        PluginID = a.PromoID,
                        StatusID = a.Status,
                        StatusText = Enum.GetName(typeof(PromoStausEnum), (PromoStausEnum)a.Status),
                        Deeplink = a.Deeplink,
                        Permission = a.Permission

                    };

                    if (a.ExtraPromoCode != null && a.ExtraPromoCode.Count > 0)
                    {
                        result.PromoCode.ExtraPromoCode = new List<DataContact.ExternalApis.ExtraPromoCode>();
                        foreach (var promo in a.ExtraPromoCode)
                        {
                            DataContact.ExternalApis.ExtraPromoCode _extraPromoCode = new DataContact.ExternalApis.ExtraPromoCode();
                            _extraPromoCode.PluginCode = promo.PluginCode;
                            _extraPromoCode.PluginID = promo.PromoID ?? 0;
                            result.PromoCode.ExtraPromoCode.Add(_extraPromoCode);

                        }
                    }
                }
                var redeemedQuery = db.RedeemedPromotion;
                var DealerAppredeemedQuery = db.DealerAppReservePromo;

                var bookedQuery = db.Booked_Numbers;
                result.PromoCode.ActualNumberOfUses = (redeemedQuery.Where(x => x.PromoCodeID == id).Count() + DealerAppredeemedQuery.Where(x => x.PromoCode == a.Code && x.IsRedeem).Count());

                result.PromoCode.PromoCustomers = (from r in redeemedQuery
                                                   join aa in bookedQuery on r.BookedNumberID equals aa.ID
                                                   where r.PromoCodeID == id
                                                   select new PromoCustomerModel
                                                   {
                                                       Email = aa.Email,
                                                       RedumptionTime = r.RedumptionTime
                                                   }).ToList();
            }
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }

        public static SavePromoCodesResponse SavePromoCodes(List<PromoCodeEditModel> promoCodes)
        {
            SavePromoCodesResponse result = new SavePromoCodesResponse();
            if (promoCodes == null || promoCodes.Count == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            //----------------------------------------------------------------------------
            result.DuplicatedCodes = new List<string>();
            List<string> codes = promoCodes.Select(x => x.Code).ToList();
            var duplicates = codes.GroupBy(i => i).Where(g => g.Count() > 1).Select(g => g.Key);
            if (duplicates.Count() > 0)
            {
                result.DuplicatedCodes.AddRange(duplicates.ToList());
                result.Response = (new ValidationMsg())[ResponseCode.ThereAreDuplicatedPromoCodes].Result;
                return result;
            }
            //bool needReturnIDs = promoCodes.Count > 20;
            //----------------------------------------------------------------------------
            using (WSCEntities db = new WSCEntities())
            {
                db.Configuration.AutoDetectChangesEnabled = false;
                var dbQuery = db.PromoCode;
                List<string> dbDuplicatedCodes = db.PromoCode.Where(x => codes.Contains(x.Code)).Select(x => x.Code).ToList();
                if (dbDuplicatedCodes.Count > 0)
                {
                    result.DuplicatedCodes.AddRange(dbDuplicatedCodes.ToList());
                    result.Response = (new ValidationMsg())[ResponseCode.ThereAreDuplicatedPromoCodes].Result;
                }
                else//start save
                {
                    if (!db.PromoType.Any(x => x.ID == 1)) { db.PromoType.Add(new PromoType { ID = 1, TypeDescription = "Code Promo" }); db.SaveChanges(); }
                    List<List<PromoCodeEditModel>> promoCodeslist = new List<List<PromoCodeEditModel>>(); int nSize = 1000;
                    for (int i = 0; i < promoCodes.Count; i += nSize) { promoCodeslist.Add(promoCodes.GetRange(i, Math.Min(nSize, promoCodes.Count - i))); }
                    foreach (List<PromoCodeEditModel> list in promoCodeslist)
                    {
                        using (TransactionScope scope = new TransactionScope())
                        {
                            List<PromoCode> insertedList = new List<PromoCode>();
                            List<LP.WSC.DataAccess.ExtraPromoCode> insertedExtraList = new List<LP.WSC.DataAccess.ExtraPromoCode>();
                            list.ForEach(p =>
                            {
                                insertedList = new List<PromoCode>();
                                insertedList.Add(new PromoCode
                                {
                                    PromoTypeID = 1,
                                    Status = p.StatusID > 0 ? p.StatusID : 1,
                                    Code = p.Code,
                                    ExpiryDate = p.ExpiryDate,
                                    MaxNumberOfUses = p.NumberOfUses,
                                    PluginCode = p.PluginCode,
                                    PromoID = p.PluginID,
                                    Deeplink = p.Deeplink,
                                    IsRemovable = _isRemovable,
                                    Permission = p.Permission,

                                });
                                db.PromoCode.AddRange(insertedList);
                                db.SaveChanges();
                                if (p.Deeplink != null && !string.IsNullOrEmpty(p.Deeplink))
                                {
                                    //--------------We need to Ad t as ads and Events 

                                    //---------------ADS------------
                                    List<PromotionalAds> AllpromoAds = db.PromotionalAds.ToList();
                                    PromotionalAds promoADD = AllpromoAds.FirstOrDefault(x => x.PluginCode == p.PluginCode && x.PromotionId == p.PluginID);
                                    if (promoADD == null)
                                    {
                                        int lastId = db.PromotionalAds.OrderByDescending(x => x.ID).FirstOrDefault().ID;
                                        PromotionalAds WarbaAD = new PromotionalAds();
                                        WarbaAD.Action = System.Configuration.ConfigurationManager.AppSettings["WarbaADSAction"];
                                        WarbaAD.PluginCode = p.PluginCode;
                                        WarbaAD.PromotionId = p.PluginID;
                                        WarbaAD.StartDate = DateTime.Now;
                                        WarbaAD.EndDate = p.ExpiryDate;
                                        WarbaAD.PromoNature = "Warba";
                                        WarbaAD.Brand = "Virgin";
                                        WarbaAD.ID = lastId + 1;
                                        db.PromotionalAds.Add(WarbaAD);
                                        db.SaveChanges();
                                    }
                                    //------------Events------------
                                    AvailableEventsLookUps warbaEvent = new AvailableEventsLookUps();
                                    warbaEvent.EventName = System.Configuration.ConfigurationManager.AppSettings["WarbaEventName"];
                                    warbaEvent.plugincode = p.PluginCode;
                                    warbaEvent.promoId = p.PluginID;
                                    warbaEvent.Type = "FreePlan";
                                    warbaEvent.PromoNature = "Warba";
                                    db.AvailableEventsLookUps.Add(warbaEvent);
                                    db.SaveChanges();


                                }
                                //db.SaveChanges();
                                PromoCode SPromo = db.PromoCode.FirstOrDefault(x => x.Code == p.Code && x.PromoID == p.PluginID);

                                if (p.ExtraPromoCode != null)
                                {
                                    insertedExtraList = new List<DataAccess.ExtraPromoCode>();
                                    foreach (var Extra in p.ExtraPromoCode)
                                    {
                                        insertedExtraList.Add(new LP.WSC.DataAccess.ExtraPromoCode
                                        {
                                            PromoCodeId = SPromo.ID,
                                            PromoID = Extra.PluginID,
                                            PluginCode = Extra.PluginCode

                                        });
                                    }

                                    db.ExtraPromoCode.AddRange(insertedExtraList);
                                    db.SaveChanges();
                                }
                            });



                            scope.Complete();
                        }
                    }
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
            }
            //if (result.Response.IsSuccess == true) result.InsertedCodes = promoCodes;
            return result;
        }

        public static booleanResult EditPromoCode(PromoCodeEditModel promoCode)
        {
            booleanResult result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                if (db.PromoCode.Any(x => x.ID != promoCode.ID && x.Code.ToLower() == promoCode.Code.ToLower()))
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ThisPromoCodeIsAlreadyUsed].Result;
                }
                else
                {
                    PromoCode entity = db.PromoCode.Include("ExtraPromoCode").FirstOrDefault(x => x.ID == promoCode.ID);
                    if (entity == null)
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.ThisPromoCodeWasDeleted].Result;
                    }
                    else
                    {
                        entity.Code = promoCode.Code;
                        entity.ExpiryDate = promoCode.ExpiryDate;
                        entity.PluginCode = promoCode.PluginCode;
                        entity.PromoID = promoCode.PluginID;
                        entity.MaxNumberOfUses = promoCode.NumberOfUses;
                        entity.Deeplink = promoCode.Deeplink;
                        entity.Permission = promoCode.Permission;
                        if (promoCode.StatusID > 0) entity.Status = promoCode.StatusID;
                        if (promoCode.ExtraPromoCode != null && promoCode.ExtraPromoCode.Count > 0)
                        {
                            if (entity.ExtraPromoCode != null && entity.ExtraPromoCode.Count > 1)
                            {
                                List<int> ExtraIds = entity.ExtraPromoCode.Select(x => x.Id).ToList();
                                List<LP.WSC.DataAccess.ExtraPromoCode> extra = db.ExtraPromoCode.Where(x => ExtraIds.Contains(x.Id)).ToList();
                                db.ExtraPromoCode.RemoveRange(extra);
                                db.SaveChanges();
                            }

                            foreach (var Extrapromo in promoCode.ExtraPromoCode)
                            {
                                DataAccess.ExtraPromoCode Extra = new DataAccess.ExtraPromoCode()
                                {
                                    PluginCode = Extrapromo.PluginCode,
                                    PromoID = Extrapromo.PluginID,
                                    PromoCodeId = entity.ID

                                };
                                db.ExtraPromoCode.Add(Extra);

                            }
                        }
                        entity.Permission = promoCode.Permission;
                        db.SaveChanges();
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
            }
            return result;
        }

        public static SearchPromoCodesResponse SearchPromoCodes(List<Tuple<int?, string>> plugins, int? numberOfUses, string code, int pageSize, int pageIndex, string sortBy, DateTime? fromExpiryDate, DateTime? toExpiryDate, bool getActualNumberOfUses)
        {
            SearchPromoCodesResponse result = new SearchPromoCodesResponse();
            using (WSCEntities context = new WSCEntities())
            {
                IQueryable<PromoCode> query = context.PromoCode;
                if (plugins != null && plugins.Count > 0)
                {
                    List<Expression<Func<PromoCode, bool>>> predicates = new List<Expression<Func<PromoCode, bool>>>();
                    foreach (Tuple<int?, string> tuple in plugins)
                    {
                        if (tuple.Item1.HasValue && !string.IsNullOrEmpty(tuple.Item2)) predicates.Add(x => x.PromoID == tuple.Item1.Value && x.PluginCode == tuple.Item2);
                        else if (!tuple.Item1.HasValue && !string.IsNullOrEmpty(tuple.Item2)) predicates.Add(x => x.PluginCode == tuple.Item2);
                        else if (tuple.Item1.HasValue && string.IsNullOrEmpty(tuple.Item2)) predicates.Add(x => x.PromoID == tuple.Item1.Value);
                    }
                    if (predicates.Count > 0)
                    {
                        Expression<Func<PromoCode, bool>> firstPredicate = predicates[0];
                        if (predicates.Count > 1)
                        {
                            for (int i = 1; i < predicates.Count; i++)
                            {
                                firstPredicate = Expression.Lambda<Func<PromoCode, bool>>(Expression.Or(firstPredicate.Body, new ExpressionParameterReplacer(predicates[i].Parameters, firstPredicate.Parameters).Visit(predicates[i].Body)), firstPredicate.Parameters);
                            }
                        }
                        query = query.Where(firstPredicate);
                    }
                }
                if (numberOfUses.HasValue)
                {
                    query = query.Where(x => x.MaxNumberOfUses == numberOfUses.Value);
                }
                if (!string.IsNullOrEmpty(code))
                {
                    query = query.Where(x => x.Code.ToLower().Contains(code.ToLower()));
                }
                if (fromExpiryDate.HasValue)
                {
                    query = query.Where(x => x.ExpiryDate >= fromExpiryDate.Value);
                }
                if (toExpiryDate.HasValue)
                {
                    query = query.Where(x => x.ExpiryDate <= toExpiryDate.Value);
                }
                result.RecordsCount = query.Count();
                query = query.OrderBy(x => x.Code);
                if (!string.IsNullOrEmpty(sortBy))
                {
                    string sortMember = "id"; string sortDirection = "asc";
                    var sortingArray = sortBy.Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
                    if (sortingArray.Length == 1) { sortMember = sortingArray[0].ToLower(); }
                    else if (sortingArray.Length == 2) { sortMember = sortingArray[0].ToLower(); sortDirection = sortingArray[1].ToLower(); }
                    bool isAscending = sortDirection == "asc";
                    switch (sortMember)
                    {
                        case "id": query = isAscending ? query.OrderBy(r => r.ID) : query.OrderByDescending(r => r.ID); break;
                        case "code": query = isAscending ? query.OrderBy(r => r.Code) : query.OrderByDescending(r => r.Code); break;
                        case "plugincode": query = isAscending ? query.OrderBy(r => r.PluginCode) : query.OrderByDescending(r => r.PluginCode); break;
                        case "promoid": query = isAscending ? query.OrderBy(r => r.PromoID) : query.OrderByDescending(r => r.PromoID); break;
                        case "expirydate": query = isAscending ? query.OrderBy(r => r.ExpiryDate) : query.OrderByDescending(r => r.ExpiryDate); break;
                        case "status": query = isAscending ? query.OrderBy(r => r.Status) : query.OrderByDescending(r => r.Status); break;
                        case "maxnumberofuses": query = isAscending ? query.OrderBy(r => r.MaxNumberOfUses) : query.OrderByDescending(r => r.MaxNumberOfUses); break;
                        default: query = query.OrderByDescending(r => r.ID); break;
                    }
                }
                if (pageSize > 0)
                {
                    query = query.Skip(pageSize * pageIndex).Take(pageSize);
                }

                IQueryable<RedeemedPromotion> usedPromoQuery = context.RedeemedPromotion;
                IQueryable<DealerAppReservePromo> DealerAppusedPromoQuery = context.DealerAppReservePromo;
                result.PromoCodes = (from a in query
                                     select new PromoCodeModel
                                     {
                                         Code = a.Code,
                                         ExpiryDate = a.ExpiryDate,
                                         ID = a.ID,
                                         NumberOfUses = a.MaxNumberOfUses,
                                         PluginCode = a.PluginCode,
                                         PluginID = a.PromoID,
                                         StatusID = usedPromoQuery.Where(x => x.PromoCodeID == a.ID).Count() == 0 ? 1 : usedPromoQuery.Where(x => x.PromoCodeID == a.ID).Count() == a.MaxNumberOfUses ? 3 : 2,
                                         ActualNumberOfUses = getActualNumberOfUses ? (usedPromoQuery.Where(x => x.PromoCodeID == a.ID).Count() + DealerAppusedPromoQuery.Where(x => x.PromoCode == a.Code && x.IsRedeem).Count()) : 0,
                                         Deeplink = a.Deeplink,
                                         ExtraPromoCode = new List<DataContact.ExternalApis.ExtraPromoCode>()
                                         {
                                             new DataContact.ExternalApis.ExtraPromoCode()
                                             {
                                                 PluginCode=a.ExtraPromoCode.Select(x=>x.PluginCode).FirstOrDefault(),
                                                 PluginID=a.ExtraPromoCode.Select(x=>x.PromoID).FirstOrDefault()??0,
                                             }
                                         },
                                         Permission = a.Permission,



                                     }).ToList();
                result.PromoCodes.ForEach(x => x.StatusText = Enum.GetName(typeof(PromoStausEnum), (PromoStausEnum)x.StatusID));
            }
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }

        public booleanResult CheckExistingEmail(string email)
        {
            booleanResult Response = new booleanResult();
            ExternalApis CheckExistingEmailObj = new ExternalApis();
            bool result = CheckExistingEmailObj.CheckEmail(email);
            if (result)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public DetailsResponse GetDetails(string Param, int ID)
        {
            DetailsResponse Response = new DetailsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            Response = ExternalApisObj.GetDetails(Param, ID);
            if (Response.Response.IsSuccess == true)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public FlowStatusesResponse FlowStatuses(string email)
        {
            FlowStatusesResponse Response = new FlowStatusesResponse();
            string Email = string.Empty;
            ExternalApis ExternalApisObj = new ExternalApis();

            Response = ExternalApisObj.FlowStatuses(email);

            return Response;
        }


        public SavedPlanResponse GetSavesdPlan(string MSISDN)
        {
            SavedPlanResponse Response = new SavedPlanResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetSavesdPlan(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public BookedNumberResponse GetUserBookedNumbers(string Email)
        {
            BookedNumberResponse Response = new BookedNumberResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetUserBookedNumbers(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public BookedNumberResponseV2 GetUserBookedNumbersV2(string Email)
        {
            BookedNumberResponseV2 Response = new BookedNumberResponseV2();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetUserBookedNumbersV2(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public UpdateEmailRequestResponse UpdateEmailRequest(string NewEmail, string OldEmail)
        {
            UpdateEmailRequestResponse Response = new UpdateEmailRequestResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = ExternalApisObj.UpdateEmailRequest(NewEmail, OldEmail);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public GetSavedRequestMNPResponse GetSavedRequestMNP(string Email)
        {
            GetSavedRequestMNPResponse Response = new GetSavedRequestMNPResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetSavedRequestMNP(Email, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.youDontHaveAnyNumberReservedToMNP].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.theEmailDoesNotHaveInitialMNP].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.SignatureIdNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public CustomerDetailsResponse GetCustomerDetails(string Email)
        {
            CustomerDetailsResponse Response = new CustomerDetailsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetCustomerDetails(Email, out responseCode);

            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public CheckOperation checkRequestedOperation(string email)
        {
            CheckOperation Response = new CheckOperation();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            Response = ExternalApisObj.checkRequestedOperation(email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public RandomNumberResponse GetRandomNumber(string email)
        {
            RandomNumberResponse Response = new RandomNumberResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            Response = ExternalApisObj.GetRandomNumber(email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public RegisterResponse Register(string email, string productCode)
        {
            RegisterResponse booleanResultobj = new RegisterResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.Register(email, "", "", productCode, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult Terminatenumber(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            ExternalApisObj.Terminatenumber(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult Redeemnumber(string MSISDN, string token, string deviceIdentifier)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            ExternalApisObj.Redeemnumber(MSISDN, token, deviceIdentifier, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        {
            GetEmailByMsisdinResponse booleanResultobj = new GetEmailByMsisdinResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.GetEmailByMsisdin(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult VerifiEmailAddress(string email)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            booleanResultobj.Response.IsSuccess = ExternalApisObj.VerifiEmailAddress(email);
            if (booleanResultobj.Response.IsSuccess == true)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request)
        {
            NotifiDLGeneratorResponse booleanResultobj = new NotifiDLGeneratorResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = 0;
            booleanResultobj = ExternalApisObj.NotificationDeepLinkingGenerator(request, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult UpdateSavedMNP(string email, int status)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            bool result = ExternalApisObj.UpdateSavedMNP(email, status);
            if (result)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetActiveCreditCardIDsByMSISDNsResponse GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
            response.CreditCardIDs = ExternalApisObj.GetActiveCreditCardIDsByMSISDNs(MSISDNs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public GetActiveCreditCardIDsByMSISDNsResponse GetCreditCardIDsByMSISDNs(List<string> MSISDNs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
            response.CreditCardIDs = ExternalApisObj.GetCreditCardIDsByMSISDNs(MSISDNs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        /// <summary>
        /// Getting a credit cards ids by emails
        /// </summary>
        /// <param name="emails">Emails for searching</param>
        /// <returns></returns>
        public GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails)
        {
            var externalApis = new ExternalApis();
            var creditCardIDsWithEmails = externalApis.GetCreditCardIDsByEmails(emails);
            var response = new GetCreditCardIDsByEmailsResponse()
            {
                CreditCardIDs = creditCardIDsWithEmails,
                Response = new ValidationMsg()[ResponseCode.Success].Result
            };
            return response;
        }

        public DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorById(int operationId, string email)
        {
            DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorByIdResponseobj = new DeepLinkingGeneratorByIdResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            DeepLinkingGeneratorByIdResponseobj.URL = ExternalApisObj.DeepLinkingGeneratorById(operationId, email, out responseCode);
            if (responseCode == 0)
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return DeepLinkingGeneratorByIdResponseobj;
        }

        public GetMSISDNsByCreditCardIDsResponse GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
            response.CreditCardIDs = ExternalApisObj.GetMSISDNsByCreditCardIDs(CreditCardIDs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }

        public booleanResult SIMActivated(string MSISDN, string IMSI, string dealerCode)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int code = -1;
            bool result = ExternalApisObj.SIMActivated(MSISDN, IMSI, dealerCode, out code);
            if (code == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (code == -2)
            {

                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.DealerCodeOutOfRange].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;

        }


        public booleanResult CancelCommitedNumber(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;

            ExternalApisObj.CancelCommitedNumber(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public GetDeiveryInfoResponse GetDeiveryInfomation(string email)
        {
            GetDeiveryInfoResponse getDeiveryInfoResponseobj = new GetDeiveryInfoResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            getDeiveryInfoResponseobj = ExternalApisObj.GetDeiveryInfomation(email, out responseCode);
            if (responseCode == 0)
            {
                getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            return getDeiveryInfoResponseobj;
        }

        public booleanResult ExtendInitialNumberToChange(string email)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;

            ExternalApisObj.ExtendInitialNumberToChange(email, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoReserveNumberToChange].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public booleanResult TerminationAccount(string email, string terminationReason = "")
        {
            booleanResult Response = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            bool result = ExternalApisObj.TerminationAccount(email, out responseCode, terminationReason);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ActiveNumberWasNotTerminated].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
        public GetOngoingDeliveryResponse GetOngoingDeliveryData()
        {
            GetOngoingDeliveryResponse GetOngoingDeliveryResponseobj = new GetOngoingDeliveryResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            GetOngoingDeliveryResponseobj = ExternalApisObj.GetOngoingDeliveryData();
            GetOngoingDeliveryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return GetOngoingDeliveryResponseobj;
        }

        public RegisterResponse Register(string email, string contactNumber, string productCode)
        {
            RegisterResponse booleanResultobj = new RegisterResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj.CustomerId = ExternalApisObj.RegisterWithContact(email, "", "", contactNumber, productCode, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            responseCode = ExternalApisObj.CancelScheduledActions(email, ScheduledAction);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        //public booleanResult UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    ExternalApis ExternalApisObj = new ExternalApis();
        //    int responseCode = -1;
        //    bool result = ExternalApisObj.UpdateCustomerIdStatus(updateIDRequest, out responseCode);
        //    if (responseCode == 0 && result)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == 1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.documentDoesNotExist].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}


        public booleanResult AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            if (ExternalApisObj.AddHomeScreenNotification(notificationId, email, startDate, endDate))
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public UsageHistoryResponse GetUsageHistorySummary(string msisdn, DateTime fromDate, DateTime toDate)
        {
            UsageHistoryResponse UsageHistoryResponseobj = new UsageHistoryResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            UsageHistoryResponseobj.UsageHistory = ExternalApisObj.GetUsageHistorySummary(msisdn, fromDate, toDate);

            UsageHistoryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return UsageHistoryResponseobj;
        }

        public UsageHistoryResponse GetUsageHistorySummaryForPayAsYouGo(string msisdn, DateTime fromDate, DateTime toDate)
        {
            UsageHistoryResponse UsageHistoryResponseobj = new UsageHistoryResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            UsageHistoryResponseobj.UsageHistory = ExternalApisObj.GetUsageHistorySummaryForPayAsYouGo(msisdn, fromDate, toDate);

            UsageHistoryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return UsageHistoryResponseobj;
        }


        public PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate)
        {
            PaymentHistoryLogs getPaymentTransactionsHistoryeobj = new PaymentHistoryLogs();
            ResponseCode responseCode = new ResponseCode();
            getPaymentTransactionsHistoryeobj = ExternalApisObj.GetPaymentTransactionsHistory(email, fromDate, toDate, out responseCode);
            getPaymentTransactionsHistoryeobj.Response = (new ValidationMsg())[responseCode].Result;
            return getPaymentTransactionsHistoryeobj;
        }



        public CustomerAge GetCustomerAge(string email)
        {
            CustomerAge customerageobj = new CustomerAge();
            int age = 0;
            ResponseCode responseCode = new ResponseCode();
            ExternalApisObj.GetCustomerAge(email, out age, out responseCode);
            customerageobj.Age = age;
            customerageobj.Response = (new ValidationMsg())[responseCode].Result;
            return customerageobj;

        }

        public GetMSISDNsByCreditCardIDsResponse GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        {
            ExternalApis ExternalApisObj = new ExternalApis();
            GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
            response.CreditCardIDs = ExternalApisObj.GetActiveMSISDNsByCreditCardIDs(CreditCardIDs);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }


        public booleanResult UpdateServiceStatus(ServiceStatusObj serviceStatusObj)
        {
            booleanResult response = new booleanResult();
            ResponseCode responseCode;
            ExternalApisObj.UpdateServiceStatus(serviceStatusObj.transactionID, serviceStatusObj.status, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        public CustomerPromoCodesResponse GetCustomerPromoCodes(string email)
        {
            CustomerPromoCodesResponse customerPromoCodesObj = new CustomerPromoCodesResponse();
            ResponseCode responseCode = new ResponseCode();
            customerPromoCodesObj = ExternalApisObj.GetCustomerPromoCodes(email, out responseCode);
            customerPromoCodesObj.Response = (new ValidationMsg())[responseCode].Result;
            return customerPromoCodesObj;
        }

        public CustomerScheduledActionResponse GetCustomerScheduledActions(string email)
        {
            CustomerScheduledActionResponse customerScheduledActionObj = new CustomerScheduledActionResponse();
            ResponseCode responseCode = new ResponseCode();
            customerScheduledActionObj = ExternalApisObj.GetCustomerScheduledActions(email, out responseCode);
            customerScheduledActionObj.Response = (new ValidationMsg())[responseCode].Result;
            return customerScheduledActionObj;
        }

        public booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate)
        {
            booleanResult booleanResultObj = new booleanResult();
            ResponseCode responseCode = new ResponseCode();
            ExternalApisObj.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate, out responseCode);
            booleanResultObj.Response = (new ValidationMsg())[responseCode].Result;


            return booleanResultObj;
        }

        /// <summary>
        /// Get registration info
        /// If registration is not exist - register
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Registered customer info</returns>
        public GetRegistrationInfoResponse GetRegistrationInfo(string email)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            var response = externalApi.GetRegistrationInfo(email, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        /// <summary>
        /// Get number info
        /// </summary>
        /// <param name="msisdn">Phone number</param>
        /// <returns>Phone number info</returns>
        public GetNumberInfoResponse GetNumberInfo(string msisdn)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            var response = externalApi.GetNumberInfo(msisdn, out responseCode);
            response.Response = (new ValidationMsg())[responseCode].Result;
            return response;
        }

        /// <summary>
        /// Reserve special number for customer
        /// </summary>
        /// <param name="email">Email</param>
        /// <param name="msisdn">Phone number</param>
        /// <param name="vanityLevel">Vanity level</param>
        /// <returns>Reservation response</returns>
        public ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.ReserveNumber(email, msisdn, vanityLevel, out responseCode);
            var response = new ReserveNumberResponse
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }

        /// <summary>
        /// check is the Account Recovery in mode
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>booleanResult response</returns>
        public booleanResult IsAccountRecovery(string email)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.IsAccountRecovery(email, out responseCode);
            booleanResult response = new booleanResult
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }


        /// <summary>
        /// to retrieve the customer platform (Android, iOS)
        /// </summary>
        /// <param name="email">email address</param>
        /// <returns></returns>
        public GetCustomerChannelResponse GetCustomerChannel(string email)
        {
            var externalApi = new ExternalApis();
            GetCustomerChannelResponse response = new GetCustomerChannelResponse();
            response.ChannelId = externalApi.GetCustomerChannel(email);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public booleanResult SendVerificationCode(string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.SendVerificationCode(email);
            return response;
        }

        public SendVerificationCodeForVVIPCustomerResponse SendVerificationCodeForVVIPCustomer(string email)
        {
            var externalApi = new ExternalApis();
            SendVerificationCodeForVVIPCustomerResponse response = new SendVerificationCodeForVVIPCustomerResponse();
            response = externalApi.SendVerificationCodeForVVIPCustomer(email);
            return response;
        }


        public booleanResult VVIPSignUp(string msisdn, string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.VVIPSignUp(msisdn, email);
            return response;
        }



        public booleanResult UpdateProduct(string productCode, string email)
        {
            var externalApi = new ExternalApis();
            booleanResult response = new booleanResult();
            response = externalApi.UpdateProduct(productCode, email);
            return response;
        }


        public TerminationAccounts TerminationAccounts(List<AccountDetails> accounts)
        {
            var externalApi = new ExternalApis();
            TerminationAccounts response = new TerminationAccounts();
            response.TerminationResult = externalApi.TerminationAccounts(accounts);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public booleanResult CancelReservation(string MSISDN)
        {
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            externalApi.CancelReservation(MSISDN);
            booleanResult response = new booleanResult
            {
                Response = (new ValidationMsg())[responseCode].Result
            };
            return response;
        }

        public booleanResult HandleSRETrigger(string MSISDN, string trigertype, string triggerKey)
        {
            booleanResult Result = new booleanResult();
            if (trigertype == TriggerType.BeforeRenew.ToString())
            {

                int regId = 0;

                using (WSCEntities db = new WSCEntities())
                {

                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        regId = (int)bookedNumber.RegId;
                        var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

                        if (threshold != null && threshold.IsActive == 1)
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.AutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                            //return Result;
                        }

                        else
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.WithoutAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                        }

                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", bookedNumber.Email);
                        return Result;
                    }
                }
            }
            else if (trigertype == TriggerType.Renew.ToString())
            {

                int regId = 0;

                using (WSCEntities db = new WSCEntities())
                {

                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        regId = (int)bookedNumber.RegId;
                        var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

                        if (threshold != null && threshold.IsActive == 1)
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-withAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            //return Result;
                        }

                        else
                        {
                            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-WithoutAutoTopup");
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        }
                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", bookedNumber.Email);
                        return Result;
                    }
                }
            }
            LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "0");
            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Result;


        }

        public void OnbordingRefund(string email)
        {
            LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
            Core.CASService.BusinessBaseResponse NumberChangeResult = null;
            if (!SkipRefundProcess)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);


                    if (registration != null)
                    {
                        int regId = registration.ID;

                        var bookednumbers = db.Booked_Numbers.Where(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                        if (bookednumbers.All(x => x.RegId == regId && x.BookingStatus == 1))
                        {
                            throw new Exception("NUmber is Active or in use");
                        }
                        var inActivenumbers = bookednumbers.Where(x => x.BookingStatus == 0);

                        foreach (var bookednumber in inActivenumbers)
                        {
                            if (bookednumber.ReservationStatus == (int)ReservationType.commit)

                                CancelCommitedNumber(bookednumber.BookedNumber);
                            else
                                CancelReservation(bookednumber.BookedNumber);

                            //CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                        }

                        if (!bookednumbers.Any(x => x.BookingStatus == 1))
                        {
                            UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);

                            if (usercreditcard != null)
                                usercreditcard.IsActive = false;

                            CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);

                            registration.IsActive = false;
                            registration.TerminationDate = DateTime.Now;
                            registration.AccountStatus = (int)AccountStatus.Terminated;
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        throw new Exception("Email is not valid");
                    }


                }
            }
        }

        public FatherAccountId GetFatherAccountId(string Email)
        {
            FatherAccountId Response = new FatherAccountId();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetFatherAccountId(Email, out responseCode);

            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest request)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.ValidateAndRegisterFamily(request, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }
            else if (responseCode == -7)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
            }
            else if (responseCode == -8)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public booleanResult CancelDealerRegistertion(string MSISDN)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.CancelDealerRegistertion(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }
            else if (responseCode == -7)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
            }
            else if (responseCode == -8)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public booleanResult ChangeEmail(string OldEmail, string NewEmail)
        {
            booleanResult booleanResultobj = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.ChangeEmail(OldEmail, NewEmail, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.ThisEmailIsAlreadyInUse].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }

            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }

            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        public CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber)
        {
            CreditCardDetailsResponse booleanResultobj = new CreditCardDetailsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            booleanResultobj = ExternalApisObj.GetCreditCardDetails(CRMAccountNumber, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
            }

            else if (responseCode == -5)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            else if (responseCode == -6)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
            }

            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        //public booleanResult MNPStatus(string MSISDN, int statusId)
        //{
        //    booleanResult Results = new booleanResult();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers UpdateBookedNumberStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP==true);
        //        if(UpdateBookedNumberStatus!=null)
        //        {
        //            UpdateBookedNumberStatus.MNPStatusID = statusId;
        //            db.SaveChanges();
        //            switch (statusId)
        //            {

        //                case 2:
        //                    HttpClientContext.Add("ResponseCode", "Rejected");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                case 3:
        //                    HttpClientContext.Add("ResponseCode", "Activated");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                case 1:
        //                    HttpClientContext.Add("ResponseCode", "Accepted");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                default:
        //                    HttpClientContext.Add("ResponseCode", "8");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //            }
        //            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //        }
        //        else
        //        {

        //            Results.Response= (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //        }

        //}

        //    return Results;
        //}

        //public void MNPStatus(string MSISDN, int statusId)
        //{
        //    booleanResult Results = new booleanResult();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers UpdateBookedNumberStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true);
        //        if (UpdateBookedNumberStatus != null)
        //        {
        //            UpdateBookedNumberStatus.MNPStatusID = statusId;
        //            UpdateBookedNumberStatus.MNPStatusUpdateTime = DateTime.Now;
        //            db.SaveChanges();
        //            switch (statusId)
        //            {

        //                case 2:
        //                    HttpClientContext.Add("ResponseCode", "Rejected");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                case 3:
        //                    HttpClientContext.Add("ResponseCode", "Activated");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                case 5:
        //                    HttpClientContext.Add("ResponseCode", "Accepted");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //                default:
        //                    HttpClientContext.Add("ResponseCode", "Pending");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //            }
        //           // Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //        }
        //        //else
        //        //{

        //        //   // Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //        //}

        //    }

        //   // return Results;
        //}

        public booleanResult CancelInitialReservation(string MSISDN, string Email)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.CancelInitialReservation(MSISDN, Email);

            return response;
        }

        public booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.ExtendNumberReservation(MSISDN, Email, ExtensionPeriodinDays);


            return response;
        }

        public BookedNumberResponseV2 GetAllUserBookedNumbers(string Email)
        {
            BookedNumberResponseV2 Response = new BookedNumberResponseV2();
            ExternalApis ExternalApisObj = new ExternalApis();
            int result = -1;
            Response.ListResult = ExternalApisObj.GetAllUserBookedNumbers(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        //public BookedNumberResponseV2 GetAllUserBookedNumbersV2(string Email)
        //{
        //    BookedNumberResponseV2 Response = new BookedNumberResponseV2();
        //    ExternalApis ExternalApisObj = new ExternalApis();
        //    int result = -1;
        //    Response.ListResult = ExternalApisObj.GetAllUserBookedNumbersV2(Email, out result);
        //    if (result == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        public booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays)
        {
            booleanResult response = new booleanResult();
            var responseCode = new ResponseCode();
            var externalApi = new ExternalApis();
            response = externalApi.ReBookExpiredNumber(expiredNumber, email, extensionPeriodinDays);

            return response;
        }


        public static GetOnboardingFulfillmentsResponse GetOnboardingFulfillments(string email)
        {

            GetOnboardingFulfillmentsResponse results = new GetOnboardingFulfillmentsResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            results = ExternalApisObj.GetOnboardingFulfillments(email, out responseCode);

            if (responseCode == 0)
            {
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                results.Response = (new ValidationMsg())[ResponseCode.thisNumberAlreadyActivated].Result;
            }
            else if (responseCode == -5)
            {
                results.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
            }
            else
            {
                results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return results;



        }

        public static booleanResult InvalidateFulfilledOnboarding(string Email, string OnboardingItemType, string Key)
        {
            booleanResult results = new booleanResult();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            results = ExternalApisObj.InvalidateFulfilledOnboarding(Email, OnboardingItemType, Key, out responseCode);

            if (responseCode == 0)
            {
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidOnboardingItemType].Result;
            }
            else
            {
                results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return results;
        }

        public static DevicePropertiesResponse GetDevicePropertyByDeviceId(string deviceId)
        {
            DevicePropertiesResponse results = new DevicePropertiesResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            results = ExternalApisObj.GetDevicePropertyByDeviceId(deviceId, out responseCode);

            if (responseCode == 0)
            {
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidOnboardingItemType].Result;
            }
            else
            {
                results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return results;
        }

        public static DevicePropertiesResponse GetDevicePropertyByEmail(string Email)
        {
            DevicePropertiesResponse results = new DevicePropertiesResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            results = ExternalApisObj.GetDevicePropertyByEmail(Email, out responseCode);

            if (responseCode == 0)
            {
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                results.Response = (new ValidationMsg())[ResponseCode.InvalidOnboardingItemType].Result;
            }
            else
            {
                results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return results;
        }

        public static CustomerDetailsAllStatusResponse GetCustomerDetailsAllStatus(string Email)
        {
            CustomerDetailsAllStatusResponse Response = new CustomerDetailsAllStatusResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            Response = ExternalApisObj.GetCustomerDetailsAllStatus(Email, out responseCode);

            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public static GetEligibilityDetails GetEligibilityDetails(string Email, DateTime FromDate, DateTime ToDate)
        {
            GetEligibilityDetails Response = new GetEligibilityDetails();
            Response.UsersDetail = new List<UserDetail>();
            List<UserDetail> results = new List<UserDetail>();
            List<Registration> UsersDetails;
            List<CustomerContactInfo> ContactInfo = new List<CustomerContactInfo>();
            WSCEntities db = new WSCEntities();

            if (!string.IsNullOrWhiteSpace(Email))
            {
                UsersDetails = db.Registration.Where(x => x.Email == Email && x.IsActive == true).ToList();
                List<int> Regids = UsersDetails.Select(x => x.ID).ToList();
                ContactInfo = db.CustomerContactInfo.Where(x => Regids.Contains(x.RegId)).ToList();

            }
            else if (ToDate != default(DateTime) && FromDate != default(DateTime))
            {
                ContactInfo = db.CustomerContactInfo.Where(x => x.SubmitTime >= FromDate && x.SubmitTime <= ToDate).ToList();
                List<int> Regids = ContactInfo.Select(x => x.RegId).ToList();
                UsersDetails = db.Registration.Where(x => Regids.Contains(x.ID)).ToList();

            }
            else
            {
                ToDate = FromDate.AddDays(30);
                ContactInfo = db.CustomerContactInfo.Where(x => x.SubmitTime >= FromDate && x.SubmitTime <= ToDate).ToList();
                List<int> Regids = ContactInfo.Select(x => x.RegId).ToList();
                UsersDetails = db.Registration.Where(x => Regids.Contains(x.ID)).ToList();

            }

            foreach (Registration user in UsersDetails)
            {
                try
                {
                    List<Booked_Numbers> Numberdetails = db.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                    if (Numberdetails != null && Numberdetails.Count > 0)
                    {

                        UserDetail result = new UserDetail();

                        Booked_Numbers LastBookedNumber = Numberdetails.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.IsPrimary == true /* && x.ProductCode == "1"*/);
                        result.BookedNumber = LastBookedNumber.BookedNumber;
                        result.BookingDate = LastBookedNumber.ReservationTime.ToString();
                        result.Email = user.Email;

                        result.CustomerID = user.CustomerID;
                        POPlanServices Client = new POPlanServices();
                        var POFamilyProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                        result.OnboardingType = POFamilyProdact.Any(x => x.ProductCode == Convert.ToInt32(LastBookedNumber.ProductCode)) ? "Family" : "Normal";

                        ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == user.ID && x.BookedNumberID == LastBookedNumber.ID && x.IsValid == true);
                        if (simDetails != null)
                        {
                            if (simDetails.IMSI != null) result.SIMType = "normal";
                            if (simDetails.IsESIM == true) result.SIMType = "eSIM";

                        }

                        result.ReservationState = ((ReservationType)Enum.ToObject(typeof(ReservationType), LastBookedNumber.ReservationStatus)).ToString();
                        if (LastBookedNumber.BookingStatus == 1)
                        {
                            result.ActivationState = "Active";
                            result.ActivationType = LastBookedNumber.ActivationState == 2 ? "customer app" : "dealer app";
                            result.ActivationDate = LastBookedNumber.RedemptionTime.ToString();
                        }
                        else result.ActivationState = "NotActive";
                        //------------------Payment Details--------------------
                        if (LastBookedNumber.ServicePaymentId != null)
                        {
                            result.PaymentDetails = new PaymentDetails();
                            var PaymentDetails = db.ServicePayment.FirstOrDefault(x => x.ID == LastBookedNumber.ServicePaymentId);
                            result.PaymentDetails.Amount = PaymentDetails.Amount ?? 0;
                            result.PaymentDetails.date = PaymentDetails.CreationDate;
                            result.PaymentDetails.PaymentMethod = user.ChannelID == "Web" ? "Web" : "app";
                        }
                        if (LastBookedNumber.DeliveryRequestId != null)
                        {
                            DeliveryRequest CustomerDeliveryDetails = db.DeliveryRequest.OrderByDescending(x => x.RequestDateTime).FirstOrDefault(x => x.RegID == user.ID && x.ID == LastBookedNumber.DeliveryRequestId);

                            if (CustomerDeliveryDetails.AmountToCollect != 0)
                            {
                                result.PaymentDetails = new PaymentDetails();
                                result.PaymentDetails.Amount = CustomerDeliveryDetails.AmountToCollect ?? 0;
                                result.PaymentDetails.date = CustomerDeliveryDetails.RequestDateTime;
                                result.PaymentDetails.PaymentMethod = "COD";

                            }


                            if (CustomerDeliveryDetails != null)
                            {
                                result.DeliveryDetails = new DeliveryDetails();
                                result.DeliveryDetails.DeliveryCity = new DeliveryCoordinates();
                                result.DeliveryDetails.DeliveryCity.latitude = Convert.ToDouble(CustomerDeliveryDetails.Latitude);
                                result.DeliveryDetails.DeliveryCity.longitude = Convert.ToDouble(CustomerDeliveryDetails.Longitude);


                                if (CustomerDeliveryDetails.TripEndedDateTime != null && CustomerDeliveryDetails.DeliveryStatusId == 5)
                                    result.DeliveryDetails.SimDeliveryStatus = "Delivered";
                                else if (CustomerDeliveryDetails.DeliveryStatusId == 4 || CustomerDeliveryDetails.CustomerCancelationTime != null || CustomerDeliveryDetails.DeliveryClosingReason != null)
                                    result.DeliveryDetails.SimDeliveryStatus = "Canceled";
                                else
                                    result.DeliveryDetails.SimDeliveryStatus = "Not yet";

                                if (CustomerDeliveryDetails.DeliveryClosingReason == 7 && CustomerDeliveryDetails.CustomerCancelationReason == "CanNotGetETA")
                                    result.DeliveryDetails.DeliveryCoverage = false;
                                else
                                    result.DeliveryDetails.DeliveryCoverage = true;


                            }
                            else
                            {
                                result.DeliveryDetails = null;
                            }
                        }

                        if (user.CustomerEligibililty != null)
                        {
                            result.EligibilityDetail = new EligibilityDetail();
                            result.EligibilityDetail.CityID = user.CustomerEligibililty.CityID;
                            result.EligibilityDetail.IDNumber = user.CustomerEligibililty.IDNumber;
                            result.EligibilityDetail.IDType = user.CustomerEligibililty.IDType;
                            result.EligibilityDetail.IsEligible = user.CustomerEligibililty.IsEligibile ?? false;
                            result.EligibilityDetail.NationalityID = user.CustomerEligibililty.NationalityID;
                        }

                        CustomerContactInfo info = ContactInfo.OrderByDescending(x => x.SubmitTime).FirstOrDefault(x => x.RegId == user.ID);
                        if (info != null)
                        {
                            result.ContactNumber = info.ContactNumber;
                            result.Name = info.Name;
                            result.Date = info.SubmitTime ?? default(DateTime);
                        }

                        // Add delivery Details 



                        results.Add(result);


                    }
                }
                catch
                {
                    //Response.UsersDetail = results;
                    //Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return Response;
                }

            }
            Response.UsersDetail = results;
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;

        }

        public static PaymentTransactionsLogs GetPaymentTransactions(string FromDate, string ToDate, string MSISDN)
        {
            PaymentTransactionsLogs Response = new PaymentTransactionsLogs();
            ExternalApis oExternalApis = new ExternalApis();
            int responseCode = -1;
            Response = oExternalApis.GetPaymentTransactions(FromDate, ToDate, MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


        #region Methods :: OffersDetails
        public static GetOffersDetailsResponse GetOffersDetails()
        {
            GetOffersDetailsResponse oGetOffersDetailsResponse = new GetOffersDetailsResponse();
            ExternalApis externalApi = new ExternalApis();
            oGetOffersDetailsResponse = externalApi.GetOffersDetails();
            return oGetOffersDetailsResponse;
        }

        public static booleanResult AddOfferDetails(int promotionId, string pluginCode, string offerType, string groupName, string preRequisite, bool isAdvertising, string navigationKey)
        {
            booleanResult response = new booleanResult();
            ExternalApis externalApi = new ExternalApis();
            response = externalApi.AddOfferDetails(promotionId, pluginCode, offerType, groupName, preRequisite, isAdvertising, navigationKey);
            return response;
        }

        public static booleanResult DeleteOfferDetails(int PromotionId)
        {
            booleanResult response = new booleanResult();
            ExternalApis externalApi = new ExternalApis();
            response = externalApi.DeleteOfferDetails(PromotionId);
            return response;
        }

        #endregion


        public static booleanResult BlockSIM(string MSISDN, bool block)
        {
            int result = 0;
            booleanResult Result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                if (BookedNumberDetails != null)
                {
                    if (block)
                    {

                        if (BookedNumberDetails.LostSIMsLogs.Count() == 0 || BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == true)
                        {
                            NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                            if (result == 0)
                            {
                                //if (BookedNumberDetails.LostSIMsLogs.Count() == 0  )
                                //{
                                LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = BookedNumberDetails.ID, CreationDate = DateTime.Now, IsReplaced = false };
                                db.LostSIMsLogs.Add(log);
                                //}
                                //else
                                //{
                                //    BookedNumberDetails.LostSIMsLogs.FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced =false;
                                //}

                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;


                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                return Result;
                            }
                        }
                        else
                        {

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                    else
                    {

                        if (BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == false)
                        {
                            NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                            if (result == 0)
                            {
                                BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced = true;

                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;


                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                }
                else
                {

                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;

                }
            }
        }
        public static UpdateUserIdentityResponse UpdateUserIdentity(UserIdentitys UserIdentity)
        {
            UpdateUserIdentityResponse Result = new UpdateUserIdentityResponse();

            using (WSCEntities db = new WSCEntities())
            {
                Registration oRegistration = db.Registration.FirstOrDefault(x => x.Email == UserIdentity.Email);
                if (oRegistration == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
                else
                {
                    var oUserIdentity = db.UserIdentity.FirstOrDefault(x => (int)x.RegId == oRegistration.ID);
                    if (oUserIdentity == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                    else
                    {
                        if (!Enum.IsDefined(typeof(IdType), UserIdentity.IDType))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
                            return Result;
                        }

                        if (string.IsNullOrEmpty(UserIdentity.NationalityID))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidNationalityID].Result;
                            return Result;
                        }
                        oUserIdentity.IDNumber = UserIdentity.IDNumber;
                        oUserIdentity.IDType = UserIdentity.IDType;
                        oUserIdentity.FirstName = UserIdentity.FirstName;
                        oUserIdentity.SecondName = UserIdentity.SecondName;
                        oUserIdentity.ThirdName = UserIdentity.ThirdName;
                        oUserIdentity.LastName = UserIdentity.LastName;
                        oUserIdentity.NationalityID = UserIdentity.NationalityID;
                        oUserIdentity.NationalityName = UserIdentity.NationalityName;
                        oUserIdentity.DateOfBirth = UserIdentity.DateOfBirth;
                        oUserIdentity.ExpiryDate = UserIdentity.ExpiryDate;
                        oUserIdentity.Gender = UserIdentity.Gender;
                        oUserIdentity.PACINumber = UserIdentity.PACINumber;
                        oUserIdentity.ContactNumber = UserIdentity.ContactNumber;
                        oUserIdentity.Provider = UserIdentity.Provider ?? 0;
                        oUserIdentity.Channel = UserIdentity.Channel;

                        var oIdentityAddresses = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == oUserIdentity.ID);
                        if (oIdentityAddresses != null && UserIdentity.IdentityAddress != null)
                        {
                            oIdentityAddresses.GovernorateID = UserIdentity.IdentityAddress.GovernorateID;
                            oIdentityAddresses.AreaID = UserIdentity.IdentityAddress.AreaID;
                            oIdentityAddresses.Area = UserIdentity.IdentityAddress.Area;
                            oIdentityAddresses.Block = UserIdentity.IdentityAddress.Block;
                            oIdentityAddresses.Street = UserIdentity.IdentityAddress.Street;
                            oIdentityAddresses.Building = UserIdentity.IdentityAddress.Building;
                            oIdentityAddresses.Floor = UserIdentity.IdentityAddress.Floor;
                            oIdentityAddresses.Direction = UserIdentity.IdentityAddress.Direction;
                        }
                        db.SaveChanges();

                        if (UserIdentity.Documents != null)
                        {
                            foreach (DataContact.ExternalApis.Documents Doc in UserIdentity.Documents)
                            {
                                if (oUserIdentity.IdentityImages.FirstOrDefault(x => x.Type == Doc.TypeID) != null)
                                {
                                    oUserIdentity.IdentityImages.FirstOrDefault(x => x.Type == Doc.TypeID).Base64String = Doc.Base64String;
                                }
                                else
                                {
                                    oUserIdentity.IdentityImages.Add(new IdentityImages()
                                    {
                                        Base64String = Doc.Base64String,
                                        Type = Doc.TypeID,
                                        UserIdentityID = oUserIdentity.ID
                                    });
                                }
                            }
                            db.SaveChanges();
                        }
                        #region CRM
                        List<Core.CRMIntegration.Documents> UserDocuments = new List<Core.CRMIntegration.Documents>();
                        if (UserIdentity.Documents != null)
                        {
                            foreach (var image in UserIdentity.Documents)
                                UserDocuments.Add(new Core.CRMIntegration.Documents { DocumentType = Enum.GetName(typeof(Core.Utilites.IdentityImageType), image.TypeID), Key = image.Base64String });
                        }
                        CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                        {
                            contactid = oRegistration.CustomerID,
                            emailaddress = oRegistration.Email,
                            mobilephone = oUserIdentity.ContactNumber,
                            firstname = oUserIdentity.FirstName,
                            lastname = oUserIdentity.LastName,
                            idnumber = oUserIdentity.IDNumber,
                            idtype = oUserIdentity.IDType.ToString(),
                            nationality = oUserIdentity.NationalityName,
                            GenderCode = oUserIdentity.Gender.GetValueOrDefault().ToString(),
                            birthdate = oUserIdentity.DateOfBirth.GetValueOrDefault(),
                            expirydate = oUserIdentity.ExpiryDate.GetValueOrDefault(),
                            PaciBuildingNumber = oUserIdentity.PACINumber,
                            issueddate = Convert.ToDateTime(oUserIdentity.DateOfBirth),
                            Document = UserDocuments,
                           // Governerate = oIdentityAddresses?.Governorates.Name,
                           // Area = oIdentityAddresses?.GovernorateAreas.Name,
                            BlockNumber = oIdentityAddresses?.Block,
                            BuildingNumber = oIdentityAddresses?.Building,
                            FloorNumber = oIdentityAddresses?.Floor,
                            StreetName = oIdentityAddresses?.Street,
                           // address = oIdentityAddresses?.Governorates.Name + " - " + oIdentityAddresses?.GovernorateAreas.Name + " - " + oIdentityAddresses?.Street,
                        });
                        #endregion
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
            }


            return Result;
        }


        public DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorForSupportTool(string screenName, string operationType, List<@params> Param)
        {
            DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorByIdResponseobj = new DeepLinkingGeneratorByIdResponse();
            ExternalApis ExternalApisObj = new ExternalApis();
            int responseCode = -1;
            DeepLinkingGeneratorByIdResponseobj.URL = ExternalApisObj.DeepLinkingGeneratorForSupportTool(screenName, operationType, Param, out responseCode);
            if (responseCode == 0)
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return DeepLinkingGeneratorByIdResponseobj;
        }

        public DenominationsResponse GetDenominations(string brand)
        {
            DenominationsResponse response = new DenominationsResponse();
            using (WSCEntities db = new WSCEntities())
            {

                response.List = db.PromotionDenominations.Where(y => y.Brand == brand)
                    .Select(x => new DataContact.ExternalApis.Denomination()
                    {
                        Id = x.id,
                        Value = x.Value.Value,
                        Brand = x.Brand
                    }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }



        public booleanResult CancelOnboarding(string Email, string MSISDN)
        {

            string deviceId = string.Empty;
            string Url = string.Empty;
            string userIp = (string)HttpClientContext.Get("UserIP");
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            POPlanServices planServices = new POPlanServices();
           booleanResult result = new booleanResult();
            var lstpayment = new List<PaymentItem>();
            string plansList = string.Empty;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Booked_Numbers UserCommitNumber = new Booked_Numbers();
                    if (!string.IsNullOrEmpty(Email))
                    {
                        UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email &&
                       (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) &&
                       x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                    }
                    else
                    {
                         UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN &&
                        (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) &&
                        x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                    }
                    if (UserCommitNumber != null)
                    {
                        NumberBookingAPIs.UnReserveNumber(UserCommitNumber.BookedNumber);
                        var AuthPayment = db.ServicePayment.Where(x => x.MSISDN == UserCommitNumber.BookedNumber && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                        if (AuthPayment == null)
                        {
                            var childNumber = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == UserCommitNumber.RegId);
                            if (childNumber != null)
                            {
                                AuthPayment = db.ServicePayment.Where(x => x.RegId == childNumber.MainRegId && (x.PaymentStatus == null || x.PaymentStatus != (int)Core.wsPaymentGateWay.PaymentStatus.Void) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard)).OrderByDescending(x => x.ID).FirstOrDefault();
                            }
                        }
                        try
                        {
                            if (AuthPayment != null)
                            {
                                var userServicePaymentId = AuthPayment.ID;
                                PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                                UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                UpdateAuthorizeRequest.AuthID = AuthPayment.PAYID;
                                UpdateAuthorizeRequest.Subscribername = null;
                                UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                UpdateAuthorizeRequest.Channel = null;
                                UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + UserCommitNumber.BookedNumber + "_Void";
                                UpdateAuthorizeRequest.Ownertelno = null;
                                UpdateAuthorizeRequest.Ownertown = null;
                                UpdateAuthorizeRequest.Device = null;
                                UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                UpdateAuthorizeRequest.IsSuccess = false;
                                UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                AuthPayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                            }
                        }
                        catch
                        {

                        }
                        var IsThereActiveNumber=db.Booked_Numbers.Any(x => x.RegId== UserCommitNumber.RegId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == UserCommitNumber.RegId && p.IsActive);
                        UserCommitNumber.ReservationStatus = (int)ReservationType.cancel;
                        UserCommitNumber.CancelReservationTime = DateTime.Now;
                        UserCommitNumber.ServicePaymentId = null;
                        var regId = UserRegistrationDetails.ID;
                        if (UserCommitNumber.IsMNP)
                        {
                            UserCommitNumber.MNPStatusID = (int)eMNPStatus.Cancel;
                            UserCommitNumber.IsHidden = true;
                        }
                        if (!IsThereActiveNumber)
                        {
                            UserRegistrationDetails.Email = "";

                            if (UserRegistrationDetails.CustomerEligibililtyID != null)
                            {
                                db.CustomerEligibililty.RemoveRange(db.CustomerEligibililty.Where(x => x.ID == UserRegistrationDetails.CustomerEligibililtyID).AsEnumerable());
                                UserRegistrationDetails.CustomerEligibililtyID = null;
                            }
                            db.CustomerContactInfo.RemoveRange(db.CustomerContactInfo.Where(x => x.RegId == regId).AsEnumerable());
                            var cardTRemove = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();
                            if (cardTRemove.Count > 0)
                                db.UserCreditCard.RemoveRange(cardTRemove);
                            var sessionID=db.WSCSessionData.FirstOrDefault(x => x.APIKey == "Email" && x.APIValue == UserCommitNumber.Email)?.SessionID;
                            if (sessionID!=null)
                            {
                                db.WSCSessionData.RemoveRange(db.WSCSessionData.Where(x => x.SessionID == sessionID).AsEnumerable());
                                db.WSCSession.Remove(db.WSCSession.FirstOrDefault(x => x.ID == sessionID));
                            }
                        }
                        db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID).AsEnumerable());
                        db.ESimDetails.RemoveRange(db.ESimDetails.Where(x => x.RegID == regId && x.BookedNumberID == UserCommitNumber.ID).AsEnumerable());

                        
                        db.CustomerFlowStatusFlags.RemoveRange(db.CustomerFlowStatusFlags.Where(x => x.RegId == regId).AsEnumerable());
                        var absherDetails = db.AbsherDetails.Where(x => x.RegID == regId && x.IsValid == true).ToList();
                        foreach (var item in absherDetails)
                        {
                            item.IsValid = false;
                        }

                        db.SaveChanges();
                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.BookingCancelled].Result;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }

            }
            return result;
        }
    }
}


