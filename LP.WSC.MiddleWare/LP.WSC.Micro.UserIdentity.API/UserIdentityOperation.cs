using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.UserIdentity;
using System;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using System.Linq;
using System.Configuration;
using RestSharp;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace LP.WSC.Micro.UserIdentity.API
{
    public class OCRImagesAttr
    {
        public string FrontPageDocument { get; set; }
        public string BackPageDocument { get; set; }
    }

    public class UserIdentityOperation : OperationBase
    {
        public OCRDataResponse OCRData(string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature)
        {
            OCRDataResponse Result = new OCRDataResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                //if (string.IsNullOrEmpty(Signature))
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                //    return Result;
                //}

                if (db.UserIdentity.Any(x => x.RegId == regId))
                {
                    if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                        return Result;
                    }

                    DataAccess.UserIdentity identity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                    identity.IDNumber = IDNumber;
                    identity.IDType = IDType;
                    identity.FirstName = FirstName;
                    identity.SecondName = SecondName;
                    identity.ThirdName = ThirdName;
                    identity.LastName = LastName;
                    identity.NationalityID = NationalityID;
                    identity.NationalityName = NationalityName;
                    identity.DateOfBirth = DateOfBirth;
                    identity.ExpiryDate = ExpiryDate;
                    identity.Gender = Gender;

                    if (!string.IsNullOrEmpty(Signature))
                    {
                        if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.SignatureOnID))
                        {
                            IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == identity.ID && x.Type == (int)IdentityImageType.SignatureOnID);
                            image.Base64String = Signature;
                        }
                        else
                        {
                            db.IdentityImages.Add(new IdentityImages()
                            {
                                Type = (int)IdentityImageType.SignatureOnID,
                                Base64String = Signature,
                                UserIdentityID = identity.ID
                            });
                        }
                    }


                    db.SaveChanges();
                }
                else
                {
                    var userIdentityObj = new DataAccess.UserIdentity
                    {
                        IDNumber = IDNumber,
                        IDType = IDType,
                        FirstName = FirstName,
                        SecondName = SecondName,
                        ThirdName = ThirdName,
                        LastName = LastName,
                        NationalityID = NationalityID,
                        NationalityName = NationalityName,
                        DateOfBirth = DateOfBirth,
                        ExpiryDate = ExpiryDate,
                        Gender = Gender,
                        RegId = regId
                    };
                    db.UserIdentity.Add(userIdentityObj);
                    db.SaveChanges();

                    if (!string.IsNullOrEmpty(Signature))
                    {
                        db.IdentityImages.Add(new IdentityImages()
                        {
                            Type = (int)IdentityImageType.SignatureOnID,
                            Base64String = Signature,
                            UserIdentityID = userIdentityObj.ID
                        });
                    }

                    db.SaveChanges();
                }
            }


            //Boolean CheckEligibilityOCR = Convert.ToBoolean(ConfigurationManager.AppSettings["CheckEligibilityOCR"]);
            //if (CheckEligibilityOCR)
            //{
            //    string CheckEligibilityAPIURL = ConfigurationManager.AppSettings["CheckEligibilityAPIURL"];
            //    CheckEligibilityResponse checkEligibilityResult = null;
            //    var checkEligibilityClient = new RestClient(CheckEligibilityAPIURL);
            //    var checkEligibilityRequest = new RestRequest(Method.GET);
            //    checkEligibilityRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            //    checkEligibilityRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            //    checkEligibilityRequest.AddHeader("Content-Type", "application/json");
            //    checkEligibilityRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            //    checkEligibilityRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            //    checkEligibilityRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            //    checkEligibilityRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
            //    IRestResponse confirmationResponse = checkEligibilityClient.Execute(checkEligibilityRequest);
            //    if (confirmationResponse.IsSuccessful)
            //    {
            //        checkEligibilityResult = Newtonsoft.Json.JsonConvert.DeserializeObject<CheckEligibilityResponse>(confirmationResponse.Content);
            //    }
            //    else
            //    {
            //        checkEligibilityResult = new CheckEligibilityResponse();
            //        checkEligibilityResult.IsEligible = false;
            //    }
            //}


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public OCRImagesResponse OCRImages(string FrontPageDocument, string BackPageDocument)
        {

            OCRImagesResponse Result = new OCRImagesResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (string.IsNullOrEmpty(FrontPageDocument))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                    return Result;
                }

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }


                if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.FrontPageDocument))
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.FrontPageDocument);
                    image.Base64String = FrontPageDocument;
                }
                else
                {
                    db.IdentityImages.Add(new IdentityImages()
                    {
                        Type = (int)IdentityImageType.FrontPageDocument,
                        Base64String = FrontPageDocument,
                        UserIdentityID = userIdentity.ID
                    });
                }

                if (!string.IsNullOrEmpty(BackPageDocument))
                {
                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.BackPageDocument))
                    {
                        IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.BackPageDocument);
                        image.Base64String = BackPageDocument;
                    }
                    else
                    {
                        db.IdentityImages.Add(new IdentityImages()
                        {
                            Type = (int)IdentityImageType.BackPageDocument,
                            Base64String = BackPageDocument,
                            UserIdentityID = userIdentity.ID
                        });
                    }
                }

                db.SaveChanges();
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public SignatureResponse Signature(string UserSignature)
        {

            SignatureResponse Result = new SignatureResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (string.IsNullOrEmpty(UserSignature))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                    return Result;
                }

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }

                if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature))
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature);
                    image.Base64String = UserSignature;
                }
                else
                {
                    db.IdentityImages.Add(new IdentityImages()
                    {
                        Type = (int)IdentityImageType.UserSignature,
                        Base64String = UserSignature,
                        UserIdentityID = userIdentity.ID
                    });
                }

                db.SaveChanges();
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public CheckEligiiblityStatusResponse CheckEligiiblityStatus()
        {
            CheckEligiiblityStatusResponse Result = new CheckEligiiblityStatusResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity != null)
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature);
                    //if (image != null)
                    //{
                    //    IRestResponse response = null;
                    //    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCheckEligibilityURL"]);
                    //    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CheckEligibilityApiURL"], Method.POST);
                    //    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    //    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    //    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    //    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    //    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    //    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    //    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    //    string IDNumber = userIdentity.IDNumber;
                    //    string IDType = userIdentity.IDType.ToString();
                    //    string NationalityID = userIdentity.NationalityID.ToString();
                    //    string CityId = "1"; //need to modify
                    //    request.AddParameter("IDNumber", IDNumber, ParameterType.QueryString);
                    //    request.AddParameter("IDType", IDType, ParameterType.QueryString);
                    //    request.AddParameter("NationalityID", NationalityID, ParameterType.QueryString);
                    //    request.AddParameter("CityId", CityId, ParameterType.QueryString);



                    //    response = client.Execute(request);
                    //    CheckEligibilityResponse eligibilityresult = JsonConvert.DeserializeObject<CheckEligibilityResponse>(response.Content);

                    //    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    //    {
                    //        Result.IsEligible = eligibilityresult.IsEligible;
                    //    }
                    //    else
                    //    {

                    //    }


                    //}
                    //else
                    //{
                    //    //Result.Response = (new ValidationMsg())[ResponseCode.].Result;
                    //    return Result;
                    //}

                    Result.IsEligible = true;
                    Result.IdType = userIdentity.IDType.ToString();
                    Result.Nationalitydescription = userIdentity.NationalityName;
                    Result.IdNumber = userIdentity.IDNumber;

                    int age = 0;
                    if (userIdentity.DateOfBirth.HasValue)
                        age = DateTime.Now.AddYears(-userIdentity.DateOfBirth.Value.Year).Year;
                    Result.Age = age.ToString();
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoIdentityData].Result;
                    return Result;
                }
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


        public List<GovernoratesAreasResponse> GetGovernoratesAreas(out ResponseResult ListResult)
        {
            List<GovernoratesAreasResponse> Result = new List<GovernoratesAreasResponse>();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                List<Governorates> governorates = db.Governorates.ToList();

                foreach (var gov in governorates)
                {
                    GovernoratesAreasResponse obj = new GovernoratesAreasResponse();
                    obj.Code = gov.Code;
                    obj.Name = gov.Name;
                    obj.Areas = new List<Area>();

                    foreach (var area in gov.GovernorateAreas)
                    {
                        obj.Areas.Add(new Area()
                        {
                            Code = area.Code,
                            Name = area.Name
                        });
                    }
                    Result.Add(obj);
                }

            }

            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


        public SubmitAddressResponse SubmitAddress(string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor, string Direction)
        {
            SubmitAddressResponse Result = new SubmitAddressResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }


                int governorateID = 0;
                int areaID = 0;

                if (db.GovernorateAreas.Any(x => x.Code == AreaID))
                {
                    GovernorateAreas governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.Code == AreaID);
                    areaID = governorateAreas.ID;
                    governorateID = governorateAreas.GovernorateID;
                }

                if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                {
                    IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID);
                    address.GovernorateID = governorateID;
                    address.AreaID = areaID;
                    address.Block = Block;
                    address.Street = Street;
                    address.Building = Building;
                    address.Floor = (string.IsNullOrEmpty(Floor) ? address.Floor : Floor);
                    address.Direction = (string.IsNullOrEmpty(Direction) ? address.Direction : Direction);
                }
                else
                {
                    db.IdentityAddresses.Add(new IdentityAddresses()
                    {
                        UserIdentityID = userIdentity.ID,
                        GovernorateID = governorateID,
                        AreaID = areaID,
                        Block = Block,
                        Street = Street,
                        Building = Building,
                        Floor = Floor,
                        Direction = Direction
                    });
                }

                db.SaveChanges();
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }
    }
}