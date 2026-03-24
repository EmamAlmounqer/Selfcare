using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using SubscribeRequest = LP.WSC.Core.POPlanServices.SubscribeRequest;
using Service = LP.WSC.Core.POPlanServices.Service;


namespace LP.WSC.Micro.GetPlans.API.V8
{
    public class GetPlansOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        // Friendi KSA pack categories: Data (8, 3,10,30), Call (8, 1,13,4,29,32), Combo (7, 3,1,13,4,10,30,32,29)
        private string DATA_SERVICE_TYPES = System.Configuration.ConfigurationManager.AppSettings["AvailablePacks_DataServiceTypes"] ?? "3,10,30";
        private string CALL_SERVICE_TYPES = System.Configuration.ConfigurationManager.AppSettings["AvailablePacks_CallServiceTypes"] ?? "1,13,4,29,32";
        private string COMBO_SERVICE_TYPES = System.Configuration.ConfigurationManager.AppSettings["AvailablePacks_ComboServiceTypes"] ?? "3,1,13,4,10,30,32,29";
        private int PACK_TYPE_COMBO = int.Parse(System.Configuration.ConfigurationManager.AppSettings["AvailablePacks_PackTypeCombo"] ?? "7");
        private int PACK_TYPE_SINGLE = int.Parse(System.Configuration.ConfigurationManager.AppSettings["AvailablePacks_PackTypeSingle"] ?? "8");

        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds, string pluginCode, int pluginId, bool includingMVIVA)
        {
            PackDetailsResponse Results = new PackDetailsResponse();

            int regId = 0;
            Booked_Numbers number = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Results;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                               && x.BookedNumber == MSISDN
                                                                               && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Results;
                }
            }


            GetPlans getPlansObj = new GetPlans();
            string responseCode = "-1";
            Results = getPlansObj.GetPackDetails(MSISDN, SeviceIds, regId, number.ProductCode, pluginCode, pluginId, includingMVIVA, out responseCode);
            if (Results != null && responseCode == "000")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == "-1")
                Results.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            if (responseCode == "-2")
                Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            if (responseCode == "-3")
                Results.Response = (new ValidationMsg())[ResponseCode.MSISDNNOTELIGIBLE].Result;
            if (responseCode == "001")
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == "-999")
                Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            return Results;
        }

        /// <summary>
        /// AvailablePacks is used for onboarding - customer may not have MSISDN or regId yet.
        /// When logged in with MSISDN, uses customer context; otherwise returns generic plans for ProductCodes.
        /// </summary>
        public AvailablePacksCombinedResponse AvailablePacks(AvailablePacksRequest request)
        {
            var combinedResponse = new AvailablePacksCombinedResponse();
            int regId = -1;
            string MSISDN = null;
            string productCodesFromNumber = null;

            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    MSISDN = request.MSISDN;
                    if (string.IsNullOrEmpty(MSISDN) && ClientContext.Instance["BookedNumber"] != null)
                        MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        using (WSCEntities db = new WSCEntities())
                        {
                            var userNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && p.BookingStatus == 1);
                            if (userNumber != null)
                                productCodesFromNumber = userNumber.ProductCode;
                            else
                                MSISDN = null;
                        }
                    }
                    else
                        MSISDN = null;
                }
                catch
                {
                    regId = -1;
                    MSISDN = null;
                }
            }

            string productCodes = !string.IsNullOrWhiteSpace(request.ProductCodes) ? request.ProductCodes : productCodesFromNumber ?? "";
            if (string.IsNullOrWhiteSpace(productCodes))
            {
                combinedResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                return combinedResponse;
            }

            LP.WSC.Micro.GetPlans.API.V8.GetPlans getPlansObj = new LP.WSC.Micro.GetPlans.API.V8.GetPlans();
            string filterVal = request.PlanSearchFilters?.Filter;
            string sortVal = request.Sort;
            int packTypeVal = request.PackType ?? 0;
            bool fetchAll = (packTypeVal == 0);

            if (fetchAll)
            {
                string rcCombo, rcData, rcCall;
                var comboPacks = getPlansObj.AvailablePacks(MSISDN, productCodes, COMBO_SERVICE_TYPES, PACK_TYPE_COMBO, filterVal, sortVal, regId, request.IsEligibleForMviva, out rcCombo);
                var dataPacks = getPlansObj.AvailablePacks(MSISDN, productCodes, DATA_SERVICE_TYPES, PACK_TYPE_SINGLE, filterVal, sortVal, regId, request.IsEligibleForMviva, out rcData);
                var callPacks = getPlansObj.AvailablePacks(MSISDN, productCodes, CALL_SERVICE_TYPES, PACK_TYPE_SINGLE, filterVal, sortVal, regId, request.IsEligibleForMviva, out rcCall);

                if (rcCombo == "-1" || rcData == "-1" || rcCall == "-1")
                {
                    combinedResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                    return combinedResponse;
                }

                combinedResponse.combo = new availablePacksResponse { Packs = getPlansObj.ApplyFilters(comboPacks, request) };
                combinedResponse.data = new availablePacksResponse { Packs = getPlansObj.ApplyFilters(dataPacks, request) };
                combinedResponse.call = new availablePacksResponse { Packs = getPlansObj.ApplyFilters(callPacks, request) };
                combinedResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                string serviceTypes = request.ServiceTypes;
                if (packTypeVal == PACK_TYPE_COMBO && string.IsNullOrWhiteSpace(serviceTypes))
                    serviceTypes = COMBO_SERVICE_TYPES;

                string responseCode = "-1";
                var packs = getPlansObj.AvailablePacks(MSISDN, productCodes, serviceTypes, packTypeVal, filterVal, sortVal, regId, request.IsEligibleForMviva, out responseCode);

                if (responseCode == "-1")
                {
                    combinedResponse.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                    return combinedResponse;
                }

                var filtered = getPlansObj.ApplyFilters(packs, request);

                var emptyPacks = new availablePacksResponse { Packs = new List<availablePacks>() };
                if (packTypeVal == PACK_TYPE_COMBO)
                {
                    combinedResponse.combo = new availablePacksResponse { Packs = filtered };
                    combinedResponse.data = emptyPacks;
                    combinedResponse.call = emptyPacks;
                }
                else if (packTypeVal == PACK_TYPE_SINGLE)
                {
                    bool isData = IsDataCategory(serviceTypes);
                    if (isData)
                    {
                        combinedResponse.data = new availablePacksResponse { Packs = filtered };
                        combinedResponse.combo = emptyPacks;
                        combinedResponse.call = emptyPacks;
                    }
                    else
                    {
                        combinedResponse.call = new availablePacksResponse { Packs = filtered };
                        combinedResponse.combo = emptyPacks;
                        combinedResponse.data = emptyPacks;
                    }
                }
                else
                {
                    combinedResponse.combo = new availablePacksResponse { Packs = filtered };
                    combinedResponse.data = emptyPacks;
                    combinedResponse.call = emptyPacks;
                }

                if (responseCode == "000")
                    combinedResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == "-999")
                    combinedResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            return combinedResponse;
        }

        private static bool IsDataCategory(string serviceTypes)
        {
            if (string.IsNullOrWhiteSpace(serviceTypes)) return false;
            var dataIds = new HashSet<int> { 3, 10, 30 };
            var ids = serviceTypes.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => { int v; return int.TryParse(s.Trim(), out v) ? v : (int?)null; })
                .Where(v => v.HasValue).Select(v => v.Value);
            return ids.Any(id => dataIds.Contains(id));
        }    
    }
}