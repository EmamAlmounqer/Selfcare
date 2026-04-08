using LP.StoreFront.Core.DataContract;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
//using Microsoft.Practices.ObjectBuilder2;
using StoreFront.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.ServiceModel;
using Channels = LP.StoreFront.Core.DataContract.Channels;
using TreeItems = LP.StoreFront.Core.DataContract.TreeItems;
using Type = LP.StoreFront.Core.DataContract.Type;

namespace LP.Storefront.Core
{
    /// <summary>
    /// 
    /// </summary>
    public class StoreFrontOperations
    {
        #region readonly fields
        private static readonly string _homePageCardsSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.WebHomePage")) ? "WebHomePage" : ConfigurationManager.AppSettings.Get("Sub.WebHomePage");
        private static readonly string _changePlanCardsSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.ChangePlan")) ? "ChangePlan" : ConfigurationManager.AppSettings.Get("Sub.ChangePlan");
        private static readonly string _prepaidPlansSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.PrepaidPlans")) ? "PrepaidPlans" : ConfigurationManager.AppSettings.Get("Sub.PrepaidPlans");
        private static readonly string _postpaidPlansSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.PostpaidPlans")) ? "PostpaidPlans" : ConfigurationManager.AppSettings.Get("Sub.PostpaidPlans");

        private static readonly string _mainNameKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("MainNameKey")) ? "main_category_{0}_name" : ConfigurationManager.AppSettings.Get("MainNameKey");
        private static readonly string _mainNameColor = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("MainNameColor")) ? "main_category_{0}_color" : ConfigurationManager.AppSettings.Get("MainNameColor");
        private static readonly string _mainIconKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("MainIconKey")) ? "main_category_{0}_icon" : ConfigurationManager.AppSettings.Get("MainIconKey");

        private static readonly string _subNameKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("SubNameKey")) ? "subcategory_{0}_name" : ConfigurationManager.AppSettings.Get("SubNameKey");
        private static readonly string _subNameColor = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("SubNameColor")) ? "subcategory_{0}_color" : ConfigurationManager.AppSettings.Get("SubNameColor");
        private static readonly string _subDescriptionKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("SubDescriptionKey")) ? "subcategory_{0}_description" : ConfigurationManager.AppSettings.Get("SubDescriptionKey");
        private static readonly string _subDescriptionColorKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("SubDescriptionColor")) ? "subcategory_{0}_DescriptionColor" : ConfigurationManager.AppSettings.Get("SubDescriptionColor");

        private static readonly string _cardDetail_ImageKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("CardDetail_ImageKey")) ? "card_{0}_image" : ConfigurationManager.AppSettings.Get("CardDetail_ImageKey");
        private static readonly string _cardDetail_BannerBackground = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("CardDetail_BannerBackground")) ? "card_{0}_BannerBackgroundColor" : ConfigurationManager.AppSettings.Get("CardDetail_BannerBackground");

        private static readonly string _card_Title = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Card_Title")) ? "card_{0}_title" : ConfigurationManager.AppSettings.Get("Card_Title");
        private static readonly string _card_Description1 = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Card_Description1")) ? "card_{0}_Description1" : ConfigurationManager.AppSettings.Get("Card_Description1");
        private static readonly string _card_Description2 = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Card_Description2")) ? "card_{0}_Description2" : ConfigurationManager.AppSettings.Get("Card_Description2");

        private static readonly string _maxNumberAllowedInChangePlan = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Key.MaxNumberAllowedInChangePlan")) ? "MaxNumberAllowedInChangePlan" : ConfigurationManager.AppSettings.Get("Key.MaxNumberAllowedInChangePlan");
        private static readonly string _webHomePageCardsNumber = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Key.WebHomePageCardsNumber")) ? "WebHomePageCardsNumber" : ConfigurationManager.AppSettings.Get("Key.WebHomePageCardsNumber");

        private static readonly bool _permitAccessFromExternalSystems = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("PermitAccessFromExternalSystems"));

        #endregion
        #region channels and permissions
        private static string Systems = System.Configuration.ConfigurationManager.AppSettings["Systems"];
        /// <summary>
        /// returns channel, system permission and system name
        /// </summary>
        private static Tuple<string, bool, string> GetPermissionAndChannel()
        {
            // returns permission for the system and channel
            string channel = string.Empty, system = String.Empty, brand = string.Empty;
            bool permission = true;

            if (OperationContext.Current.IncomingMessageHeaders.FindHeader("System", "http://tempuri.org") != -1)
            {
                system = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("System", "http://tempuri.org");

                List<string> systemList = Systems.ToStringList();
                bool systemPermission = systemList.Any(x => x.Contains(system));
                if (!systemPermission)
                    permission = false;
            }
            else
            {
                if (!_permitAccessFromExternalSystems)
                    permission = false;
            }
            if (OperationContext.Current.IncomingMessageHeaders.FindHeader("Channel", "http://tempuri.org") != -1)
                channel = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("Channel", "http://tempuri.org");

            return Tuple.Create(channel, permission, system);
        }
        #endregion
        #region MainCategoy
        /// <summary>
        /// will call by SupportTool to recieve All MainCategories depend on BrandId
        /// </summary>
        /// <param name="brandId">represent Id for Virgin, Friendi or Both</param>
        /// <returns>list of main categories with details</returns>
        public static GetMainCategoriesResponse GetMainCategories(int brandId)
        {
            GetMainCategoriesResponse response = new GetMainCategoriesResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.MainCategories.Where(x => x.BrandId == brandId).Select(x => new MainCategory()
                {
                    Id = x.Id,
                    Name = x.Name,
                    BrandId = x.BrandId,
                    Order = x.Order,
                    IsHidden = x.IsHidden,
                    IsDeleted = x.IsDeleted,
                    DisplayInStoreFront = x.DisplayInStoreFront,
                    DeletionDate = x.DeletionDate.Value,
                    DeeplLink = x.DeepLink,
                    DisplayInChangePlan = x.DisplayInChangePlan,
                    DisplayOnlyToNonLoggedInUsers = x.DisplayForNONLoggedInUsers.Value
                }).ToList();

                response.List.ForEach(x => x.NameKey = string.Format(_mainNameKey, x.Id));
                response.List.ForEach(x => x.NameColor = string.Format(_mainNameColor, x.Id));
                response.List.ForEach(x => x.Icon = string.Format(_mainIconKey, x.Id));

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;

            }
        }
        /// <summary>
        /// called by support tool to add new main category
        /// </summary>
        /// <param name="request">contains main category data</param>
        public static AddResponse AddMainCategory(MainCategoryRequest request)
        {
            AddResponse response = new AddResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (string.IsNullOrEmpty(request.Name))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidName].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                MainCategories main = new MainCategories()
                {
                    BrandId = request.BrandId,
                    DeepLink = request.DeepLink,
                    Name = request.Name,
                    DisplayInStoreFront = request.DisplayInStorefront,
                    DisplayInChangePlan = request.DisplayInChangePlan,
                    DisplayForNONLoggedInUsers = request.DisplayOnlyToNonLoggedInUsers,
                    IsHidden = request.IsHidden,
                    Order = db.MainCategories.Count() + 1,
                };
                db.MainCategories.Add(main);
                db.SaveChanges();

                response.Id = main.Id;
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// called by support tool to update main category data
        /// </summary>
        /// <param name="request">contains new main category details</param>
        public static booleanResult UpdateMainCategory(MainCategoryRequest request)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.Id <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (string.IsNullOrEmpty(request.Name))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidName].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                MainCategories main = db.MainCategories.Where(x => x.Id == request.Id).FirstOrDefault();
                if (main == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MainCategoryNotFound].Result;
                    return response;
                }
                main.Name = request.Name;
                main.DeepLink = request.DeepLink;
                main.BrandId = (int)LP.StoreFront.Core.DataContract.Brands.Virgin;
                main.DisplayInStoreFront = request.DisplayInStorefront;
                main.DisplayInChangePlan = request.DisplayInChangePlan;

                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// sort main categories depend on mainCategoryList
        /// </summary>
        /// <param name="mainCategoryList">contains main category Id list</param>
        public static booleanResult SortMainCategories(List<int> mainCategoryList)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                List<MainCategories> main = db.MainCategories.ToList();
                main.ForEach(x => x.Order = mainCategoryList.IndexOf(x.Id) + 1);
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// update IsHidden from true to false or vice versa
        /// </summary>
        public static booleanResult ChangeMainCategoryVisibility(int mainCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (mainCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                MainCategories main = db.MainCategories.Where(x => x.Id == mainCategoryId).FirstOrDefault();
                if (main == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MainCategoryNotFound].Result;
                    return response;
                }
                main.IsHidden = !main.IsHidden;
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// Called by support tool to delete main category by update IsDeleted to 
        /// false and DeletionDate to be DateTime.Now and each SubCategory linked with it
        /// and return List of SubCategory that couldn't be deleted because they already 
        /// linked with other main category
        /// </summary>
        /// <param name="Id">main category Id</param>
        /// <returns>list of Id of SubCategory</returns>
        public static DeleteMainCategoriesResponse DeleteMainCategory(int Id)
        {
            DeleteMainCategoriesResponse response = new DeleteMainCategoriesResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (Id <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                // Main Category Deletion
                MainCategories main = db.MainCategories.Where(x => x.Id == Id && !x.IsDeleted).FirstOrDefault();
                if (main == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MainCategoryNotFound].Result;
                    return response;
                }
                main.DeletionDate = DateTime.Now;
                main.IsDeleted = true;

                // All relations BETWEEN  subcategories AND MAIN    
                var SubCategoryOrderinglst = main.SubCategoryOrdering.Where(x => !x.IsDeleted).ToList();
                SubCategoryOrderinglst.ForEach(x => x.DeletionDate = DateTime.Now);
                SubCategoryOrderinglst.ForEach(x => x.IsDeleted = true);

                // that link with current main
                var SubCategoryIdlist = SubCategoryOrderinglst.Select(ax => ax.SubCategoryId).ToList();

                // will not be deleted
                var listOfSubToBeExcluded = db.SubCategoryOrdering.Where(x => SubCategoryIdlist.Any(y => y == x.SubCategoryId) && x.MainCategoryId != main.Id).ToList();

                // var finallist = main.SubCategoryOrdering.Except(listOfSubToBeExcluded);
                var finallist = SubCategoryOrderinglst.Where(x => !listOfSubToBeExcluded.Any(y => x.SubCategoryId == y.SubCategoryId)).ToList();
                finallist.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                finallist.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                var listOfSubToBeDeleted = finallist.Select(x => x.SubCategories).Where(x => !x.IsDeleted).ToList();
                listOfSubToBeDeleted.ForEach(x => x.DeletionDate = DateTime.Now);
                listOfSubToBeDeleted.ForEach(x => x.IsDeleted = true);

                // all cards linked with sub categories that should be deleted
                // delete the relations
                var cardsOrderingToBeDeleted = listOfSubToBeDeleted.SelectMany(x => x.CardsOrdering).ToList();
                cardsOrderingToBeDeleted.ForEach(x => x.DeletionDate = DateTime.Now);
                cardsOrderingToBeDeleted.ForEach(x => x.IsDeleted = true);

                var lstofsubids = listOfSubToBeDeleted.SelectMany(x => x.CardsOrdering.Select(a => a.SubCategoryId)).ToList();

                var dislstofsubids = lstofsubids.Distinct();
                var cardIdlst = cardsOrderingToBeDeleted.Select(x => x.CardId).ToList();
                var cardsToBeExcluded = db.CardsOrdering.Where(x => !x.SubCategories.IsDeleted && cardIdlst.Contains(x.CardId) && !dislstofsubids.Any(z => x.SubCategoryId == z)).ToList();

                var cardstodeleted = cardsOrderingToBeDeleted.Where(x => !cardsToBeExcluded.Any(y => y.CardId == x.CardId)).ToList();

                // all cards
                // var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrderingToBeDeleted.Select(y=>y.SubCategoryId).Contains(x.SubCategoryId)).ToList();
                response.List = listOfSubToBeExcluded.Select(x => x.SubCategoryId).ToList();

                cardstodeleted.ForEach(x => x.DeletionDate = DateTime.Now);
                cardstodeleted.ForEach(x => x.IsDeleted = true);

                var cardlst = cardstodeleted.Select(x => x.Cards).ToList();
                cardlst.ForEach(y => y.DeletionDate = DateTime.Now);
                cardlst.ForEach(y => y.IsDeleted = true);

                var ListToBeDeletedForCardDetails = cardlst.SelectMany(x => x.CardDetails).Where(x => !x.IsDeleted).ToList();
                ListToBeDeletedForCardDetails.ForEach(x => x.DeletionDate = DateTime.Now);
                ListToBeDeletedForCardDetails.ForEach(x => x.IsDeleted = true);

                db.SaveChanges();
            }
            response.IsSuccess = true;
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        /// <summary>
        /// restore main category by update IsDeleted to be false and DeletionDate to be null
        /// </summary>
        public static booleanResult RestoreCategory(int mainCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (mainCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                // restore main category
                MainCategories main = db.MainCategories.Where(x => x.Id == mainCategoryId).FirstOrDefault();
                if (main == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MainCategoryNotFound].Result;
                    return response;
                }
                main.IsDeleted = false;
                main.DeletionDate = null;

                main.SubCategoryOrdering.Where(x => x.IsDeleted && !x.MainCategories.IsDeleted).ForEach(x => x.DeletionDate = null);
                main.SubCategoryOrdering.Where(x => x.IsDeleted && !x.MainCategories.IsDeleted).ForEach(x => x.IsDeleted = false);

                var SubCategoryIdlist = main.SubCategoryOrdering.Select(ax => ax.SubCategoryId).ToList();

                // will not be deleted
                //var listOfSubToBeExcluded = db.SubCategoryOrdering.Where(x => SubCategoryIdlist.Any(y => y == x.SubCategoryId) && x.MainCategoryId != main.Id).ToList();

                // var finallist = main.SubCategoryOrdering.Except(listOfSubToBeExcluded);
                //var finallist = main.SubCategoryOrdering.Where(x => !listOfSubToBeExcluded.Any(y => x.SubCategoryId == y.SubCategoryId)).ToList();
                //finallist.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                //finallist.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                var listOfSubToBeDeleted = main.SubCategoryOrdering.Select(x => x.SubCategories).ToList();
                listOfSubToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                listOfSubToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                // all cards linked with sub categories that should be deleted
                // delete the relations
                var cardsOrderingToBeDeleted = listOfSubToBeDeleted.SelectMany(x => x.CardsOrdering).ToList();
                //var lstofsubids = listOfSubToBeDeleted.SelectMany(x => x.CardsOrdering.Select(a => a.SubCategoryId)).ToList();

                //var dislstofsubids = lstofsubids.Distinct();
                //var cardIdlst = cardsOrderingToBeDeleted.Select(x => x.CardId).ToList();
                //var cardsToBeExcluded = db.CardsOrdering.Where(x => !x.SubCategories.IsDeleted && cardIdlst.Contains(x.CardId) && !dislstofsubids.Any(z => x.SubCategoryId == z)).ToList();

                //var cardstodeleted = cardsOrderingToBeDeleted.Where(x => !cardsToBeExcluded.Any(y => y.CardId == x.CardId));

                // all cards
                // var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrderingToBeDeleted.Select(y=>y.SubCategoryId).Contains(x.SubCategoryId)).ToList();

                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                var cardlst = cardsOrderingToBeDeleted.Select(x => x.Cards).ToList();
                cardlst.Where(x => x.IsDeleted).ForEach(y => y.DeletionDate = null);
                cardlst.Where(x => x.IsDeleted).ForEach(y => y.IsDeleted = false);

                var ListToBeDeletedForCardDetails = cardlst.SelectMany(x => x.CardDetails).ToList();
                ListToBeDeletedForCardDetails.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                ListToBeDeletedForCardDetails.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult AttachToListOfMainCategory(List<int> mainCategoryIds, int subCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (subCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                var subOrdering = db.SubCategoryOrdering.Where(x => x.SubCategoryId == subCategoryId);
                db.SubCategoryOrdering.RemoveRange(subOrdering);
                if (mainCategoryIds != null && mainCategoryIds.Count() > 0)
                {
                    foreach (var id in mainCategoryIds)
                    {
                        var lst = db.SubCategoryOrdering.Where(x => x.MainCategoryId == id).ToList();
                        SubCategoryOrdering subCategory = new SubCategoryOrdering();
                        subCategory.SubCategoryId = subCategoryId;
                        subCategory.MainCategoryId = id;
                        subCategory.Order = lst != null && lst.Count() > 0 ? lst.Where(x => x.SubCategoryId == subCategoryId).FirstOrDefault() != null ? lst.Where(x => x.SubCategoryId == subCategoryId).FirstOrDefault().Order : lst.Select(x => x.Order).Max() + 1 : 1;

                        db.SubCategoryOrdering.Add(subCategory);
                    }
                }
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public static booleanResult AttachToMainCategory(int mainCategoryId, List<int> subCategoryIds)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (mainCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                MainCategories main = db.MainCategories.Where(x => x.Id == mainCategoryId).FirstOrDefault();
                int maxOrder = main.SubCategoryOrdering.ToList() != null && main.SubCategoryOrdering.Count() > 0 ? main.SubCategoryOrdering.ToList().Select(x => x.Order).Max() : 0;

                foreach (var id in subCategoryIds)
                {
                    SubCategoryOrdering subCategory = new SubCategoryOrdering();
                    subCategory.SubCategoryId = id;
                    subCategory.MainCategoryId = mainCategoryId;
                    subCategory.Order = subCategoryIds.IndexOf(id) + maxOrder + 1; ;

                    db.SubCategoryOrdering.Add(subCategory);
                }
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        #endregion

        #region SubCategory
        /// <summary>
        /// will call by SupportTool to recieve All SubCategories depend on BrandId
        /// </summary>
        /// <param name="brandId">represent Id for Virgin, Friendi or Both</param>
        /// <returns>list of sub categories with details</returns>
        public static GetSubCategoriesResponse GetSubCategories(int brandId)
        {
            GetSubCategoriesResponse response = new GetSubCategoriesResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.SubCategories.Where(x => x.BrandId == brandId).Select(x => new SubCategory()
                {
                    Id = x.Id,
                    Name = x.Name,
                    BrandId = x.BrandId,
                    Description = x.Description,
                    DeletionDate = x.DeletionDate.Value,
                    IsDeleted = x.IsDeleted,
                    IsHidden = x.IsHidden,
                    IsCTAEnabled = x.IsCTAEnabled,
                    CTA = x.CTAId.HasValue ? x.CTAValues.CTA : null,
                    CTAId = x.CTAId,
                    DisplayInStoreFront = x.DisplayInStoreFront,
                    NumberOfCardsForApp = x.NumberOfCardsForApp,
                    NumberOfCardsForWeb = x.NumberOfCardsForWeb,
                    DeepLink = x.DeepLink
                }).ToList();

                response.List.ForEach(x => x.NameKey = string.Format(_subNameKey, x.Id));
                response.List.ForEach(x => x.NameColor = string.Format(_subNameColor, x.Id));
                response.List.ForEach(x => x.DescriptionKey = string.Format(_subDescriptionKey, x.Id));

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;

            }
        }
        public static AddResponse AddSubCategory(SubCategoryRequest request)
        {
            AddResponse response = new AddResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }

            if (request.Name == _homePageCardsSub || request.Name == _changePlanCardsSub || request.Name == _prepaidPlansSub)
            {
                response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                int NumberOfWebCardsForEachSub = Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.Web).FirstOrDefault().Value);
                int NumberOfAppCardsForEachSub = Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.App).FirstOrDefault().Value);

                SubCategories category = new SubCategories()
                {
                    Name = request.Name,
                    BrandId = request.BrandId,
                    Description = request.Description,
                    IsCTAEnabled = request.IsCTAEnabled,
                    CTAId = request.CTAId.HasValue ? request.CTAId.Value : (int?)null,
                    DisplayInStoreFront = request.DisplayInStoreFront,
                    NumberOfCardsForApp = request.NumberOfCardsForApp == 0 ? NumberOfAppCardsForEachSub : request.NumberOfCardsForApp,
                    NumberOfCardsForWeb = request.NumberOfCardsForWeb == 0 ? NumberOfWebCardsForEachSub : request.NumberOfCardsForWeb,
                    DeepLink = request.DeepLink
                };
                db.SubCategories.Add(category);
                db.SaveChanges();

                response.Id = category.Id;
            }

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult UpdateSubCategory(SubCategoryRequest request)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.Id <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories category = db.SubCategories.Where(x => x.Id == request.Id).FirstOrDefault();
                if (category == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }
                if (request.Name == _homePageCardsSub)
                {
                    var configuration = db.ChannelsConfiguration.Where(x => x.BrandId == request.BrandId && x.Key == _webHomePageCardsNumber);
                    configuration.ForEach(x => x.Value = request.NumberOfCardsForWeb.ToString());
                }
                if (request.Name == _homePageCardsSub || request.Name == _changePlanCardsSub)
                {
                    var configuration = db.ChannelsConfiguration.Where(x => x.BrandId == request.BrandId && x.Key == _maxNumberAllowedInChangePlan);
                    configuration.ForEach(x => x.Value = request.NumberOfCardsForApp.ToString());
                }

                //if (category.Name == _homePageCardsSub || category.Name == _changePlanCardsSub)
                //{
                //    category.NumberOfCardsForWeb = request.NumberOfCardsForWeb;

                //    //response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                //    //return response;
                //}
                category.Name = request.Name;
                category.BrandId = request.BrandId;
                category.Description = request.Description;
                category.IsCTAEnabled = request.IsCTAEnabled;
                category.CTAId = request.CTAId.HasValue ? request.CTAId.Value : (int?)null;
                category.DisplayInStoreFront = request.DisplayInStoreFront;
                category.NumberOfCardsForApp = request.NumberOfCardsForApp == 0 ? Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.App).FirstOrDefault().Value) : request.NumberOfCardsForApp;
                category.NumberOfCardsForWeb = request.NumberOfCardsForWeb == 0 ? Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.Web).FirstOrDefault().Value) : request.NumberOfCardsForWeb;
                category.DeepLink = request.DeepLink;

                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult ChangeSubCategoryVisibility(int subCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (subCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories sub = db.SubCategories.Where(x => x.Id == subCategoryId).FirstOrDefault();
                if (sub == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }

                if (sub.Name == _homePageCardsSub || sub.Name == _changePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                sub.IsHidden = !sub.IsHidden;
                sub.DisplayInStoreFront = !sub.DisplayInStoreFront;
                sub.SubCategoryOrdering.ForEach(x => x.IsHidden = !x.IsHidden);
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult SortSubCategories(List<int> subCategoryList, int mainCtegoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (mainCtegoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                List<SubCategoryOrdering> subList = db.SubCategoryOrdering.Where(x => x.MainCategoryId == mainCtegoryId).ToList();

                List<SubCategoryOrdering> subCategoryOrdering = db.SubCategoryOrdering.Where(x => x.MainCategoryId == mainCtegoryId).ToList();
                List<SubCategoryOrdering> subCategoryOrderingToBeDeleted = subCategoryOrdering.Where(x => !subCategoryList.Any(y => x.SubCategoryId == y)).ToList();
                db.SubCategoryOrdering.RemoveRange(subCategoryOrderingToBeDeleted);


                subList.ForEach(x => x.Order = subCategoryList.IndexOf(x.SubCategoryId) + 1);
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static DeleteSubCategoryResponse DeleteSubCategory(int Id)
        {
            // insert datetime.now into deletionDate and IsDeleted equal to true for sub category
            // insert datetime.now into deletionDate and IsDeleted equal to true for card list 
            // do the checking if there is plan related to other sub category 
            // if exist return list of cards that could not be deleted
            DeleteSubCategoryResponse response = new DeleteSubCategoryResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (Id <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories subCategory = db.SubCategories.Where(x => x.Id == Id && !x.IsDeleted).FirstOrDefault();
                if (subCategory == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }
                if (subCategory.Name == _homePageCardsSub || subCategory.Name == _changePlanCardsSub || subCategory.Name == _prepaidPlansSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                subCategory.DeletionDate = DateTime.Now;
                subCategory.IsDeleted = true;

                subCategory.SubCategoryOrdering.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                subCategory.SubCategoryOrdering.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                subCategory.CardsOrdering.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                subCategory.CardsOrdering.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                var cardsOrderingToBeDeleted = subCategory.CardsOrdering.ToList();
                var lstofsubids = subCategory.Id;

                var cardIdlst = cardsOrderingToBeDeleted.Select(x => x.CardId).ToList();
                var cardsToBeExcluded = db.CardsOrdering.Where(x => !x.SubCategories.IsDeleted && cardIdlst.Contains(x.CardId) && lstofsubids != x.SubCategoryId).ToList();

                response.CardList = cardsToBeExcluded.Select(x => x.CardId).Distinct().ToList();
                var cardstodeleted = cardsOrderingToBeDeleted.Where(x => !cardsToBeExcluded.Any(y => y.CardId == x.CardId));

                cardstodeleted.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                cardstodeleted.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                var cardlst = cardstodeleted.Select(x => x.Cards).ToList();
                cardlst.Where(x => !x.IsDeleted).ForEach(y => y.DeletionDate = DateTime.Now);
                cardlst.Where(x => !x.IsDeleted).ForEach(y => y.IsDeleted = true);

                var ListToBeDeletedForCardDetails = cardlst.SelectMany(x => x.CardDetails).ToList();
                ListToBeDeletedForCardDetails.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                ListToBeDeletedForCardDetails.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult RestoreSubCategory(int subCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (subCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories subCategory = db.SubCategories.Where(x => x.Id == subCategoryId && x.IsDeleted == true).FirstOrDefault();
                if (subCategory == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }

                if (subCategory.Name == _homePageCardsSub || subCategory.Name == _changePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                subCategory.DeletionDate = null;
                subCategory.IsDeleted = false;

                var SubCategoryOrderingList = subCategory.SubCategoryOrdering.Where(x => x.IsDeleted && !x.MainCategories.IsDeleted).ToList();
                SubCategoryOrderingList.Where(x => x.IsDeleted && !x.MainCategories.IsDeleted).ForEach(x => x.DeletionDate = null);
                SubCategoryOrderingList.Where(x => x.IsDeleted && !x.MainCategories.IsDeleted).ForEach(x => x.IsDeleted = false);

                SubCategoryOrderingList.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                SubCategoryOrderingList.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                var cardsOrderingToBeDeleted = subCategory.CardsOrdering.ToList();
                var lstofsubids = subCategory.Id;

                var cardIdlst = cardsOrderingToBeDeleted.Select(x => x.CardId).ToList();
                //var cardsToBeExcluded = db.CardsOrdering.Where(x => !x.SubCategories.IsDeleted && cardIdlst.Contains(x.CardId) && lstofsubids != x.SubCategoryId).ToList();

                //var cardstodeleted = cardsOrderingToBeDeleted.Where(x => !cardsToBeExcluded.Any(y => y.CardId == x.CardId));

                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                var cardlst = cardsOrderingToBeDeleted.Select(x => x.Cards).ToList();
                cardlst.Where(x => x.IsDeleted).ForEach(y => y.DeletionDate = null);
                cardlst.Where(x => x.IsDeleted).ForEach(y => y.IsDeleted = false);

                var ListToBeDeletedForCardDetails = cardlst.SelectMany(x => x.CardDetails).ToList();
                ListToBeDeletedForCardDetails.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                ListToBeDeletedForCardDetails.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                db.SaveChanges();

            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult AttachToSubCategory(int subCategoryId, List<int> cardIdList)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (subCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories sub = db.SubCategories.Where(x => x.Id == subCategoryId).FirstOrDefault();
                if (sub == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }
                int maxOrder = sub.CardsOrdering.ToList() != null && sub.CardsOrdering.Count() > 0 ? sub.CardsOrdering.Select(x => x.Order).ToList().Max() : 0;
                //   sub.CardsOrdering = cardIdList.Select(x => new CardsOrdering() { CardId = x, Order = cardIdList.IndexOf(x) + maxOrder }).ToList();
                foreach (var id in cardIdList)
                {
                    CardsOrdering cardsOrdering = new CardsOrdering();
                    cardsOrdering.SubCategoryId = subCategoryId;
                    cardsOrdering.CardId = id;
                    cardsOrdering.Order = cardIdList.IndexOf(id) + maxOrder + 1;
                    db.CardsOrdering.Add(cardsOrdering);
                }
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult AttachToListOfSubCategory(List<int> subCategoryIds, int cardId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (cardId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                var cardOrdering = db.CardsOrdering.Where(x => x.CardId == cardId && (x.SubCategories.Name != _changePlanCardsSub && x.SubCategories.Name != _homePageCardsSub));
                db.CardsOrdering.RemoveRange(cardOrdering);
                if (subCategoryIds != null && subCategoryIds.Count() > 0)
                {
                    foreach (var id in subCategoryIds)
                    {
                        var cards = db.CardsOrdering.Where(x => x.SubCategoryId == id).ToList();
                        CardsOrdering cardsOrdering = new CardsOrdering();
                        cardsOrdering.SubCategoryId = id;
                        cardsOrdering.CardId = cardId;
                        cardsOrdering.Order = cards != null && cards.Count() > 0 ? cards.Where(x => x.CardId == cardId).FirstOrDefault() != null ? cards.Where(x => x.CardId == cardId).FirstOrDefault().Order : cards.Max(x => x.Order) + 1 : 1;
                        db.CardsOrdering.Add(cardsOrdering);
                    }
                }
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion

        #region Cards
        public static GetCardsResponse GetCards(int brandId)
        {
            GetCardsResponse response = new GetCardsResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            List<Card> CardList = new List<Card>();//datacontact
            using (SFEntities db = new SFEntities())
            {
                response.Cards = db.Cards.Where(x => x.BrandId == brandId).Select(x => new Card()
                {
                    Id = x.Id,
                    BrandId = x.BrandId,
                    CardShapeId = x.CardShapId,
                    IsHidden = x.IsHidden,
                    IsChangePlanCard = x.IsChangePlanCard,
                    IsWebHomePageCard = x.IsWebHomePageCard,
                    ChannelId = x.ChannelId,
                    IsDeleted = x.IsDeleted,
                    DeletionDate = x.DeletionDate.Value,
                    IsSuggestedPrepaidPlan = x.IsSuggestedPrepaidPlan.HasValue ? x.IsSuggestedPrepaidPlan : (bool?)null,
                    IsSuggestedPostpaidPlan = x.IsSuggestedPostpaidPlan.HasValue ? x.IsSuggestedPostpaidPlan : (bool?)null,
                    CardVisibilityList = x.CardVisibility.Select(p => p.VisibilityTypeId).ToList(),
                    CardList = x.CardDetails.Select(y => new CardDetail()
                    {
                        Id = y.Id,
                        ServiceIds = y.ServiceIds,
                        CTA = y.CTAId.HasValue ? y.CTAValues.CTA : null,
                        CTAId = y.CTAId,
                        SubscriptionPerid = y.SubscriptionPeriod,
                        CardTypeId = y.CardTypeId,
                        IsHidden = y.IsHidden,
                        ImageSizeId = y.ImageSizeId,
                        Description1 = y.Description1,
                        GBs = y.GBs.Value,
                        Minutes = y.Minutes,
                        Description2 = y.Description2,
                        eSIM = y.IsEsim.Value,
                        IsWebImage = y.IsWebImage.Value,
                        Number = y.Number,
                        Order = y.Order.Value,
                        PackCode = y.PackCode,
                        ProductCode = y.ProductCode.Value,
                        PlanName = y.PlanName,
                        PlanType = y.PlanType,
                        Title = y.Title,
                        Vanity = y.Vanity.Value,
                        Price = y.Price.Value,
                        DiscountedPrice = y.DiscountedPrice.Value,
                        DiscountedPercent = y.DiscountedPercent.Value,
                        DiscountedAmount = y.DiscountedAmount.Value,
                        IsDeleted = y.IsDeleted,
                        DeletionDate = y.DeletionDate.Value,
                        PredefinedAmount = y.PredefinedAmount.Value,
                        Offers = y.OffersForCards.Select(w => w.OfferDetail).ToList(),
                        DigitalServices = y.DigitalServicesForCards.Select(zx => zx.DigitalServiceId).ToList(),//*****
                        EnableOptima = y.EnableOptima.HasValue ? y.EnableOptima.Value : (bool?)null,
                    }).ToList()
                }).ToList();

                response.Cards.Where(x => x.CardShapeId == (int)VirginCardShapes.SingleBanner || x.CardShapeId == (int)FriendiCardShapes.SingleBanner || x.CardShapeId == (int)VirginCardShapes.SwipeBanner || x.CardShapeId == (int)FriendiCardShapes.SwipeBanner || x.CardShapeId == (int)VirginCardShapes.SliderBanner || x.CardShapeId == (int)FriendiCardShapes.SliderBanner).SelectMany(y => y.CardList).ForEach(x => x.Description1Key = string.Format(_card_Description1, x.Id));
                response.Cards.Where(x => x.CardShapeId == (int)VirginCardShapes.SingleBanner || x.CardShapeId == (int)FriendiCardShapes.SingleBanner || x.CardShapeId == (int)VirginCardShapes.SwipeBanner || x.CardShapeId == (int)FriendiCardShapes.SwipeBanner || x.CardShapeId == (int)VirginCardShapes.SliderBanner || x.CardShapeId == (int)FriendiCardShapes.SliderBanner).SelectMany(y => y.CardList).ForEach(x => x.ImageKey = string.Format(_cardDetail_ImageKey, x.Id));
                response.Cards.SelectMany(y => y.CardList).Where(n => !String.IsNullOrEmpty(n.Description2)).ForEach(x => x.Description2Key = string.Format(_card_Description2, x.Id));
                response.Cards.Where(x => x.CardShapeId == (int)VirginCardShapes.SingleBanner || x.CardShapeId == (int)FriendiCardShapes.SingleBanner || x.CardShapeId == (int)VirginCardShapes.SwipeBanner || x.CardShapeId == (int)FriendiCardShapes.SwipeBanner || x.CardShapeId == (int)VirginCardShapes.SliderBanner || x.CardShapeId == (int)FriendiCardShapes.SliderBanner).SelectMany(y => y.CardList).ForEach(x => x.BannerBackgroundColor = string.Format(_cardDetail_BannerBackground, x.Id));
                response.Cards.SelectMany(y => y.CardList).Where(n => !String.IsNullOrEmpty(n.Title)).ForEach(x => x.Title_Key = string.Format(_card_Title, x.Id));
                response.Cards.SelectMany(y => y.CardList).Where(n => n.CardTypeId == (int)VirginCardTypes.PredefinedDenominationCard || n.CardTypeId == (int)FriendiCardTypes.PredefinedDenominationCard).ForEach(x => x.ImageKey = string.Format(_cardDetail_ImageKey, x.Id));

            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static AddResponse AddCard(CardRequest request)
        {
            // add iswebhomepagecard
            AddResponse response = new AddResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (request.CardShapeId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidCardShapeId].Result;
                return response;
            }
            if (request.CardDetailList.Any(x => x.ImageSizeId <= 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidImageSizeId].Result;
                return response;
            }
            if (request.CardDetailList.Any(x => x.CardTypeId <= 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidCardTypeId].Result;
                return response;
            }
            if (request.ChannelId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidChannel].Result;
                return response;
            }

            using (SFEntities db = new SFEntities())
            {
                // check on number of change plan cards
                int maxNumberAllowedInChangePlan = Convert.ToInt32(db.ChannelsConfiguration.Where(x => x.BrandId == request.BrandId && x.Key == "MaxNumberAllowedInChangePlan").FirstOrDefault().Value);
                // not assume only single cards to be displayed
                if ((request.ChannelId == (int)Channels.Both || request.ChannelId == (int)Channels.App) && request.IsChangePlanCards)
                {
                    int numberOfChangePlanCards = db.Cards.Where(x => x.IsChangePlanCard == true).Count();
                    if (numberOfChangePlanCards == maxNumberAllowedInChangePlan)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouExceedsMaxNumberOfChangePlanCards].Result;
                        return response;
                    }

                }
                Cards card = new Cards()
                {
                    BrandId = request.BrandId,
                    CardShapId = request.CardShapeId,
                    IsWebHomePageCard = request.IsWebHomePageCards,
                    IsChangePlanCard = request.IsChangePlanCards,
                    IsHidden = request.IsHidden,
                    ChannelId = request.ChannelId,
                    IsSuggestedPrepaidPlan = request.IsSuggestedPrepaidPlan,
                    IsSuggestedPostpaidPlan = request.IsSuggestedPostpaidPlan,
                    CardVisibility = request.VisibilityTypeList != null && request.VisibilityTypeList.Count > 0 ? request.VisibilityTypeList.Select(x => new CardVisibility() { CardId = request.Id, VisibilityTypeId = x }).ToList() : null,
                    CardDetails = request.CardDetailList.Select(a => new CardDetails()
                    {
                        ServiceIds = a.ServiceIds,
                        CTAId = a.CTAId,
                        SubscriptionPeriod = a.SubscriptionPerid,
                        CardTypeId = a.CardTypeId,
                        IsHidden = a.IsHidden,
                        ImageSizeId = a.ImageSizeId,
                        Description1 = a.Description1,
                        GBs = a.GBs,
                        Minutes = a.Minutes,
                        Description2 = a.Description2,
                        IsEsim = a.eSIM,
                        IsWebImage = a.IsWebImage,
                        Number = a.Number,
                        Order = request.CardDetailList.IndexOf(a) + 1,
                        PackCode = a.PackCode,
                        ProductCode = a.ProductCode,
                        PlanName = a.PlanName,
                        PlanType = a.PlanType,
                        Title = a.Title,
                        Vanity = a.Vanity,
                        IsDeleted = a.IsDeleted,
                        DeletionDate = a.IsDeleted ? DateTime.Now : (DateTime?)null,
                        Price = a.Price,
                        DiscountedAmount = a.DiscountedAmount,
                        DiscountedPrice = a.DiscountedPrice,
                        DiscountedPercent = a.DiscountedPercent,
                        PredefinedAmount = a.PredefinedAmount,
                        OffersForCards = a.Offers != null && a.Offers.Count() > 0 ? a.Offers.Select(w => new OffersForCards() { OfferDetail = w }).ToList() : null,
                        DigitalServicesForCards = a.DigitalServices != null && a.DigitalServices.Count() > 0 ? a.DigitalServices.Select(t => new DigitalServicesForCards() { DigitalServiceId = t }).ToList() : null,
                        EnableOptima = a.EnableOptima
                    }).ToList(),
                };
                if (request.SubCategoryId > 0)
                {
                    var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == request.SubCategoryId).ToList();
                    CardsOrdering cardsOrdering = new CardsOrdering()
                    {
                        SubCategoryId = request.SubCategoryId,
                        Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                    };
                    card.CardsOrdering.Add(cardsOrdering);
                }
                if (card.IsWebHomePageCard)
                {
                    SubCategories homeCardSub = db.SubCategories.Where(x => x.Name == _homePageCardsSub).FirstOrDefault();
                    if (homeCardSub != null)
                    {
                        var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == homeCardSub.Id).ToList();
                        CardsOrdering cardsOrdering = new CardsOrdering()
                        {
                            SubCategoryId = homeCardSub.Id,
                            Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                        };
                        card.CardsOrdering.Add(cardsOrdering);
                    }
                }
                if (card.IsChangePlanCard)
                {
                    SubCategories changePlansCardSub = db.SubCategories.Where(x => x.Name == _changePlanCardsSub).FirstOrDefault();
                    if (changePlansCardSub != null)
                    {
                        var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == changePlansCardSub.Id).ToList();
                        CardsOrdering cardsOrdering = new CardsOrdering()
                        {
                            SubCategoryId = changePlansCardSub.Id,
                            Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                        };
                        card.CardsOrdering.Add(cardsOrdering);
                    }
                }
                Cards cardId = db.Cards.Add(card);
                db.SaveChanges();


                response.Id = cardId.Id;
            }

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult UpdateCard(CardRequest request)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (request.BrandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (request.Id <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (request.CardShapeId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidCardShapeId].Result;
                return response;
            }
            if (request.CardDetailList.Any(x => x.ImageSizeId <= 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidImageSizeId].Result;
                return response;
            }
            if (request.CardDetailList.Any(x => x.CardTypeId <= 0))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidCardTypeId].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                var card = db.Cards.Where(x => x.Id == request.Id).FirstOrDefault();
                if (card == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CardNotFound].Result;
                    return response;
                }
                bool changePlanCard = default;

                if ((request.IsChangePlanCards && !card.IsChangePlanCard) || (!request.IsChangePlanCards && card.IsChangePlanCard)) changePlanCard = true;

                // check on number of change plan cards
                int maxNumberAllowedInChangePlan = Convert.ToInt32(db.ChannelsConfiguration.Where(x => x.BrandId == request.BrandId && x.Key == "MaxNumberAllowedInChangePlan").FirstOrDefault().Value);
                if (changePlanCard && request.IsChangePlanCards)
                {
                    int numberOfChangePlanCards = db.Cards.Where(x => x.IsChangePlanCard == true && x.Id != request.Id).Count();
                    if (numberOfChangePlanCards == maxNumberAllowedInChangePlan)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouExceedsMaxNumberOfChangePlanCards].Result;
                        return response;
                    }
                }

                if (!request.IsWebHomePageCards)
                {
                    var data = db.CardsOrdering.Where(x => x.SubCategories.Name == _homePageCardsSub && x.CardId == card.Id).FirstOrDefault();
                    if (data != null)
                    {
                        db.CardsOrdering.Remove(data);
                        card.IsWebHomePageCard = false;
                    }
                }
                if (changePlanCard && !request.IsChangePlanCards)
                {
                    var data = db.CardsOrdering.Where(x => x.SubCategories.Name == _changePlanCardsSub && x.CardId == card.Id).FirstOrDefault();
                    if (data != null)
                    {
                        db.CardsOrdering.Remove(data);
                        card.IsChangePlanCard = false;
                    }
                }
                if (request.IsWebHomePageCards && !card.IsWebHomePageCard)
                {
                    SubCategories homeCardSub = db.SubCategories.Where(x => x.Name == _homePageCardsSub && x.BrandId == request.BrandId).FirstOrDefault();
                    if (homeCardSub != null)
                    {
                        var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == homeCardSub.Id).ToList();
                        CardsOrdering cardsOrdering = new CardsOrdering()
                        {
                            SubCategoryId = homeCardSub.Id,
                            Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                        };
                        card.CardsOrdering.Add(cardsOrdering);
                    }
                }
                if (changePlanCard && (request.IsChangePlanCards && !card.IsChangePlanCard))
                {
                    SubCategories changePlansCardSub = db.SubCategories.Where(x => x.Name == _changePlanCardsSub && x.BrandId == request.BrandId).FirstOrDefault();
                    if (changePlansCardSub != null)
                    {
                        var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == changePlansCardSub.Id).ToList();
                        CardsOrdering cardsOrdering = new CardsOrdering()
                        {
                            SubCategoryId = changePlansCardSub.Id,
                            Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                        };
                        card.CardsOrdering.Add(cardsOrdering);
                    }
                }

                //var digitalServicesForCardsList = card.CardDetails.SelectMany(x => x.DigitalServicesForCards);
                //var offersForCardsList = card.CardDetails.SelectMany(x => x.OffersForCards);
                //db.DigitalServicesForCards.RemoveRange(digitalServicesForCardsList);
                //db.OffersForCards.RemoveRange(offersForCardsList);
                //  db.CardDetails.RemoveRange(card.CardDetails);//*****

                card.BrandId = request.BrandId;
                card.CardShapId = request.CardShapeId;
                card.IsWebHomePageCard = request.IsWebHomePageCards;
                card.IsChangePlanCard = request.IsChangePlanCards;
                card.IsHidden = request.IsHidden;
                card.ChannelId = request.ChannelId;
                card.IsSuggestedPrepaidPlan = request.IsSuggestedPrepaidPlan;
               // card.IsSuggestedPostpaidPlan = request.IsSuggestedPostpaidPlan;

                //check ids list and check the list from the databse
                // do comparing
                // if db list has additional ids will delete additional ids
                //// id list has additional ids will add them 
                ///update the rest

                var detailsToBeDeleted = card.CardDetails.Where(x => !request.CardDetailList.Any(y => y.Id == x.Id)).ToList();

                var digitalServicesForCardsList = detailsToBeDeleted.SelectMany(x => x.DigitalServicesForCards);
                var offersForCardsList = detailsToBeDeleted.SelectMany(x => x.OffersForCards);
                db.DigitalServicesForCards.RemoveRange(digitalServicesForCardsList);
                db.OffersForCards.RemoveRange(offersForCardsList);
                db.CardDetails.RemoveRange(detailsToBeDeleted);

                db.CardVisibility.RemoveRange(card.CardVisibility);
                card.CardVisibility = request.VisibilityTypeList != null && request.VisibilityTypeList.Count > 0 ? request.VisibilityTypeList.Select(x => new CardVisibility() { CardId = request.Id, VisibilityTypeId = x }).ToList() : null;

                foreach (var detail in request.CardDetailList)
                {
                    if (detail.Id > 0)
                    {
                        var digitalServicesToBeDeleted = card.CardDetails.Where(x => x.Id == detail.Id).SelectMany(x => x.DigitalServicesForCards);
                        var offerToBeDeleted = card.CardDetails.Where(x => x.Id == detail.Id).SelectMany(x => x.OffersForCards);
                        db.DigitalServicesForCards.RemoveRange(digitalServicesForCardsList);
                        db.OffersForCards.RemoveRange(offersForCardsList);

                        var oldDetails = card.CardDetails.Where(x => x.Id == detail.Id).FirstOrDefault();
                        oldDetails.ServiceIds = detail.ServiceIds;
                        oldDetails.CTAId = detail.CTAId.HasValue ? detail.CTAId.Value : (int?)null;
                        oldDetails.SubscriptionPeriod = detail.SubscriptionPerid;
                        oldDetails.CardTypeId = detail.CardTypeId;
                        oldDetails.IsHidden = detail.IsHidden;
                        oldDetails.ImageSizeId = detail.ImageSizeId;
                        oldDetails.Description1 = detail.Description1;
                        oldDetails.GBs = detail.GBs;
                        oldDetails.Minutes = detail.Minutes;
                        oldDetails.Description2 = detail.Description2;
                        oldDetails.IsEsim = detail.eSIM;
                        oldDetails.IsWebImage = detail.IsWebImage;
                        oldDetails.Number = detail.Number;
                        oldDetails.Order = request.CardDetailList.IndexOf(detail) + 1;
                        oldDetails.PackCode = detail.PackCode;
                        oldDetails.ProductCode = detail.ProductCode;
                        oldDetails.PlanName = detail.PlanName;
                        oldDetails.PlanType = detail.PlanType;
                        oldDetails.Title = detail.Title;
                        oldDetails.Vanity = detail.Vanity;
                        oldDetails.IsDeleted = detail.IsDeleted;
                        oldDetails.DeletionDate = detail.IsDeleted ? DateTime.Now : (DateTime?)null;
                        oldDetails.Price = detail.Price;
                        oldDetails.DiscountedPrice = detail.DiscountedPrice;
                        oldDetails.DiscountedAmount = detail.DiscountedAmount;
                        oldDetails.DiscountedPercent = detail.DiscountedPercent;
                        oldDetails.PredefinedAmount = detail.PredefinedAmount;
                        oldDetails.OffersForCards = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.Select(w => new OffersForCards() { OfferDetail = w }).ToList() : null;
                        oldDetails.DigitalServicesForCards = detail.DigitalServices != null && detail.DigitalServices.Count() > 0 ? detail.DigitalServices.Select(t => new DigitalServicesForCards() { DigitalServiceId = t }).ToList() : null;
                        oldDetails.EnableOptima = detail.EnableOptima;

                    }
                    else if (detail.Id == 0)
                    {
                        var data = new CardDetails()
                        {
                            ServiceIds = detail.ServiceIds,
                            CTAId = detail.CTAId.HasValue ? detail.CTAId.Value : (int?)null,
                            SubscriptionPeriod = detail.SubscriptionPerid,
                            CardTypeId = detail.CardTypeId,
                            IsHidden = detail.IsHidden,
                            ImageSizeId = detail.ImageSizeId,
                            Description1 = detail.Description1,
                            GBs = detail.GBs,
                            Minutes = detail.Minutes,
                            Description2 = detail.Description2,
                            IsEsim = detail.eSIM,
                            IsWebImage = detail.IsWebImage,
                            Number = detail.Number,
                            Order = request.CardDetailList.IndexOf(detail) + 1,
                            PackCode = detail.PackCode,
                            ProductCode = detail.ProductCode,
                            PlanName = detail.PlanName,
                            PlanType = detail.PlanType,
                            Title = detail.Title,
                            Vanity = detail.Vanity,
                            IsDeleted = detail.IsDeleted,
                            DeletionDate = detail.IsDeleted ? DateTime.Now : (DateTime?)null,
                            Price = detail.Price,
                            DiscountedPrice = detail.DiscountedPrice,
                            DiscountedAmount = detail.DiscountedAmount,
                            DiscountedPercent = detail.DiscountedPercent,
                            PredefinedAmount = detail.PredefinedAmount,
                            OffersForCards = detail.Offers != null && detail.Offers.Count() > 0 ? detail.Offers.Select(w => new OffersForCards() { OfferDetail = w }).ToList() : null,
                            DigitalServicesForCards = detail.DigitalServices != null && detail.DigitalServices.Count() > 0 ? detail.DigitalServices.Select(t => new DigitalServicesForCards() { DigitalServiceId = t }).ToList() : null,
                            EnableOptima = detail.EnableOptima
                        };
                        card.CardDetails.Add(data);
                    }
                }


                if (request.SubCategoryId > 0)
                {
                    var orderList = db.CardsOrdering.Where(x => x.SubCategoryId == request.SubCategoryId).ToList();
                    CardsOrdering cardsOrdering = new CardsOrdering()
                    {
                        SubCategoryId = request.SubCategoryId,
                        Order = orderList != null && orderList.Count() > 0 ? orderList.Max(x => x.Order) + 1 : 1
                    };
                    card.CardsOrdering.Add(cardsOrdering);
                }

                db.SaveChanges();
            }

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult ChangeCardVisibility(int cardId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (cardId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                Cards card = db.Cards.Where(x => x.Id == cardId).FirstOrDefault();
                if (card == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CardNotFound].Result;
                    return response;
                }
                card.IsHidden = !card.IsHidden;
                card.CardsOrdering.ForEach(x => x.IsHidden = !x.IsHidden);
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult SortCards(List<int> cardIdList, int subCategoryId)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (subCategoryId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                List<CardsOrdering> cardsOrdering = db.CardsOrdering.Where(x => x.SubCategoryId == subCategoryId && !x.IsDeleted).ToList();
                List<CardsOrdering> cardsOrderingToBeDeleted = cardsOrdering.Where(i => !cardIdList.Any(y => i.CardId == y)).ToList();
                db.CardsOrdering.RemoveRange(cardsOrderingToBeDeleted);
                cardsOrdering.ForEach(x => x.Order = cardIdList.IndexOf(x.CardId) + 1);
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult DeleteCard(int cardId)
        {
            // insert datetime.now into deletionDate and IsDeleted equal to true for card
            // do the checking if there is plan related to other sub category 
            // delete with all relations
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (cardId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                Cards card = db.Cards.Where(x => x.Id == cardId && x.IsDeleted == false).FirstOrDefault();
                if (card == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CardNotFound].Result;
                    return response;
                }
                card.DeletionDate = DateTime.Now;
                card.IsDeleted = true;


                card.CardsOrdering.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                card.CardsOrdering.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);
                card.CardDetails.Where(x => !x.IsDeleted).ForEach(y => y.DeletionDate = DateTime.Now);
                card.CardDetails.Where(x => !x.IsDeleted).ForEach(y => y.IsDeleted = true);

                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult RestoreCard(int cardId)
        {
            // insert datetime.now into deletionDate and IsDeleted equal to true for card
            // do the checking if there is plan related to other sub category 
            // delete with all relations
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (cardId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                Cards card = db.Cards.Where(x => x.Id == cardId).FirstOrDefault();
                if (card == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CardNotFound].Result;
                    return response;
                }
                card.DeletionDate = null;
                card.IsDeleted = false;

                var cardsOrderingList = card.CardsOrdering.Where(x => x.IsDeleted && !x.SubCategories.IsDeleted).ToList();
                cardsOrderingList.ForEach(x => x.DeletionDate = null);
                cardsOrderingList.ForEach(x => x.IsDeleted = false);

                var cardDetailsList = cardsOrderingList.SelectMany(x => x.Cards.CardDetails).ToList();

                card.CardDetails.Where(x => x.IsDeleted).ForEach(y => y.DeletionDate = null);
                card.CardDetails.Where(x => x.IsDeleted).ForEach(y => y.IsDeleted = false);


                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion

        #region ChangePlanCards Services
        /// <summary>
        /// Called by SelfeCare to get ChangePlan Cards for app channel
        /// </summary>
        public static GetChangePlanCardsResponse GetChangePlanCards(int brandId)
        {
            GetChangePlanCardsResponse response = new GetChangePlanCardsResponse();
            // channel, syste, permission and system name
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (brandId == (int)LP.StoreFront.Core.DataContract.Brands.Both)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                int channelId = permissionAndChannel.Item1 == LP.StoreFront.Core.DataContract.Channels.Web.ToString() ? (int)LP.StoreFront.Core.DataContract.Channels.Web : (int)LP.StoreFront.Core.DataContract.Channels.App;

                SubCategories changePlanSub = db.SubCategories.Where(x => x.Name == _changePlanCardsSub && x.BrandId == brandId).FirstOrDefault();
                int maxNumberAllowedInChangePlan = channelId == (int)Channels.Web ? changePlanSub.NumberOfCardsForWeb : changePlanSub.NumberOfCardsForApp;

                response.Cards = changePlanSub
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden && x.Cards.IsChangePlanCard && x.Cards.BrandId == brandId).OrderBy(x => x.Order)
                    .Take(maxNumberAllowedInChangePlan)
                    .Select(x => new Card()
                    {
                        Id = x.Id,
                        CardShapeId = x.Cards.CardShapId,
                        Shape = x.Cards.CardShapes.Shape,
                        IsHidden = x.IsHidden,
                        Order = x.Order,
                        CardList = x.Cards.CardDetails.Select(q => new CardDetail()
                        {
                            ImageKey = string.Format(_cardDetail_ImageKey, q.Id),
                            BannerBackgroundColor = x.Cards.CardShapId == (int)VirginCardShapes.SingleBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SingleBanner ? string.Format(_cardDetail_BannerBackground, q.Id) : null,
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = q.CTAId.HasValue ? q.CTAValues.CTA : null,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize != null ? q.ImageSize.Size : null,
                            Minutes = q.Minutes.HasValue ? q.Minutes : null,
                            Number = string.IsNullOrEmpty(q.Number) ? null : q.Number,
                            Order = q.Order.Value,
                            WebImage = q.IsWebImage.HasValue ? q.IsWebImage.Value : (bool?)null,//***
                            PackCode = String.IsNullOrEmpty(q.PackCode) ? null : q.PackCode,
                            PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                            Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                            ProductCode = q.ProductCode.Value,
                            PlanType = string.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                            Price = q.Price.HasValue ? q.Price : null,
                            Offers = q.OffersForCards.Select(m => m.OfferDetail).ToList(),
                            CardId = q.CardId,
                            NameListForDigitalServices = q.DigitalServicesForCards.Select(m => m.DigitalServices.Service).ToList(),
                        }).ToList()
                    }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion

        #region WebHomePageCards Services
        /// <summary>
        /// called by SelfCare for only web channel to get home page cards depend on brand
        /// </summary>
        public static GetWebHomePageCardsResponse GetWebHomePageCards(int brandId)
        {
            GetWebHomePageCardsResponse response = new GetWebHomePageCardsResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (brandId == (int)LP.StoreFront.Core.DataContract.Brands.Both)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                SubCategories home = db.SubCategories.Where(x => x.Name == _homePageCardsSub && x.BrandId == brandId).FirstOrDefault();
                int webHomePageCardsNumber = home.NumberOfCardsForWeb;

                if (home == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }

                response.Cards = home
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden && x.Cards.IsWebHomePageCard && x.Cards.BrandId == brandId).OrderBy(x => x.Order)
                    .Take(webHomePageCardsNumber)
                    .Select(x => new Card()
                    {
                        Id = x.CardId,
                        Order = x.Order,
                        CardShapeId = x.Cards.CardShapId,
                        Shape = x.Cards.CardShapes.Shape,
                        CardList = x.Cards.CardDetails.Where(b => !b.IsDeleted && !b.IsHidden).OrderBy(v => v.Order).Select(q => new CardDetail()
                        {
                            Title_Key = x.Cards.CardShapId == (int)VirginCardTypes.DefaultBanner || x.Cards.CardShapId == (int)FriendiCardTypes.DefaultBanner || x.Cards.CardShapId == (int)VirginCardTypes.CustomisedPlanBanner || x.Cards.CardShapId == (int)FriendiCardTypes.CustomisedPlanBanner ? string.Format(_card_Title, q.Id) : null,
                            Description1Key = x.Cards.CardShapId == (int)VirginCardTypes.DefaultBanner || x.Cards.CardShapId == (int)FriendiCardTypes.DefaultBanner || x.Cards.CardShapId == (int)VirginCardTypes.CustomisedPlanBanner || x.Cards.CardShapId == (int)FriendiCardTypes.CustomisedPlanBanner ? string.Format(_card_Description1, q.Id) : null,
                            Description2Key = x.Cards.CardShapId == (int)VirginCardTypes.CustomisedPlanBanner || x.Cards.CardShapId == (int)FriendiCardTypes.CustomisedPlanBanner ? string.Format(_card_Description2, q.Id) : null,
                            ImageKey = string.Format(_cardDetail_ImageKey, q.Id),
                            BannerBackgroundColor = x.Cards.CardShapId == (int)VirginCardShapes.SingleBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SingleBanner || x.Cards.CardShapId == (int)VirginCardShapes.SwipeBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SwipeBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SliderBanner || x.Cards.CardShapId == (int)VirginCardShapes.SliderBanner ? string.Format(_cardDetail_BannerBackground, q.Id) : null,
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = q.CTAId.HasValue ? q.CTAValues.CTA : null,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize != null ? q.ImageSize.Size : null,
                            Minutes = q.Minutes.HasValue ? q.Minutes : null,
                            Number = string.IsNullOrEmpty(q.Number) ? null : q.Number,
                            Order = q.Order.Value,
                            IsWebImage = q.IsWebImage.HasValue ? q.IsWebImage.Value : (bool?)null,//***
                            PackCode = String.IsNullOrEmpty(q.PackCode) ? null : q.PackCode,
                            PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                            Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                            ProductCode = q.ProductCode.Value,
                            PlanType = string.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                            Price = q.Price.HasValue ? q.Price : null,
                            Offers = q.OffersForCards.Select(m => m.OfferDetail).ToList(),
                            NameListForDigitalServices = q.DigitalServicesForCards.Select(m => m.DigitalServices.Service).ToList(),
                        }).ToList()
                    }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion

        #region Lookups Services
        /// <summary>
        /// calls by support tool to get system lookups 
        /// </summary>
        public static LookupsReponse GetLookups(int brandId)
        {
            LookupsReponse response = new LookupsReponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.Lookups = new List<Lookup>() {
                new Lookup()
                {
                    Name= "ImageSize",
                    List= db.ImageSize.Where(x=>!x.IsDeleted && x.BrandId==brandId).Select(x=>new Value(){Id=x.Id,Name=x.Size }).ToList()
                },
                new Lookup()
                {
                    Name= "CardShapes",
                    List= db.CardShapes.Where(x=>!x.IsDeleted&& x.BrandId==brandId).Select(x=>new Value(){Id=x.Id,Name=x.Shape }).ToList()
                },
                new Lookup()
                {
                    Name= "CardTypes",
                    List= db.CardTypes.Where(x=>!x.IsDeleted&& x.BrandId==brandId).Select(x=>new Value(){Id=x.Id,Name=x.Type }).ToList()
                },
                new Lookup()
                {
                    Name= "Brand",
                    List= db.Brands.Select(x=>new Value(){Id=x.Id,Name=x.Brand }).ToList()
                },
                new Lookup()
                {
                    Name= "Channels",
                    List= db.Channels.Select(x=>new Value(){Id=x.Id,Name=x.Channel }).ToList()
                },
                new Lookup()
                {
                    Name= "DigitalServices",
                    List= db.DigitalServices.Where(x=>!x.IsDeleted).Select(x=>new Value(){Id=x.Id,Name=x.Service }).ToList()
                },
                new Lookup()
                {
                    Name= "CTAForSubCategory",
                    List= db.CTAValues.Where(x=>!x.IsDeleted && x.ItemId == (int)TreeItems.SubCategory).Select(x=>new Value(){Id=x.Id,Name=x.CTA }).ToList()
                },
                new Lookup()
                {
                    Name= "CTAForCards",
                    List= db.CTAValues.Where(x=>!x.IsDeleted && x.ItemId == (int)TreeItems.Card).Select(x=>new Value(){Id=x.Id,Name=x.CTA }).ToList()
                },
                new Lookup()
                {
                    Name= "VisibilityTypesForCards",
                    List= db.VisibilityTypesForCards.Select(x=>new Value(){Id=x.Id,Name=x.Name }).ToList()
                }
                };
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion

        #region StoreFrontTree
        /// <summary>
        /// This service will call by SupportTool and SelfCare the result depend on system
        /// it will effect on the number of cards and the deletion and hidden status
        /// </summary>
        /// <param name="brandId">Virgin or Friendi</param>
        /// <param name="codes">contains the product codes for the requested plan cards</param>
        /// <param name="visibilityType">for card</param>
        /// <param name="displayToNonLoggedInUsers">to main categories</param>
        /// <param name="TypeCodes">V, PP, GP, ..etc</param>

        public static StoreFrontTreeResponse GetStoreFrontTree(int brandId, string codes, int? visibilityType, string TypeCodes, bool displayToNonLoggedInUsers = false)
        {
            //this service will be called by support tool and SC
            StoreFrontTreeResponse response = new StoreFrontTreeResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            bool isSupportTool = permissionAndChannel.Item3 != StoreFront.Core.DataContract.Systems.SelfCare.ToString();


            // when the call by SelfCare number of cards will depend on channel
            int channelId = permissionAndChannel.Item1.ToLower() == LP.StoreFront.Core.DataContract.Channels.Web.ToString().ToLower() ? (int)LP.StoreFront.Core.DataContract.Channels.Web : (int)LP.StoreFront.Core.DataContract.Channels.App;
            
            using (SFEntities db = new SFEntities())
            {
                var result = db.Database.SqlQuery<StoreFrontTree_Result>("exec StoreFrontTree @ChannelId,@BrandId,@IsSupportTool, @NONLoggedInUsers, @ProductCodes, @VisibilityTypeForCard, @TypeCode  ", new SqlParameter("ChannelId", channelId), new SqlParameter("BrandId", brandId), new SqlParameter("IsSupportTool", isSupportTool), new SqlParameter("NONLoggedInUsers", displayToNonLoggedInUsers), new SqlParameter("@ProductCodes", codes), new SqlParameter("@VisibilityTypeForCard", visibilityType), new SqlParameter("@TypeCode", TypeCodes )).ToList();
                response.MainCategory = result.Where(x => x.IsMain.HasValue && x.IsMain.Value).OrderBy(x => x.Main_Order.Value).Select(x => new Tree.MainCategory()
                {
                    Id = x.Main_Id.Value,
                    DeepLink = x.Main_DeepLink,
                    Name = x.Main_Name,
                    Order = x.Main_Order.Value,
                    NameKey = string.Format(_mainNameKey, x.Main_Id.Value),
                    NameColor = string.Format(_mainNameColor, x.Main_Id.Value),
                    Icon = string.Format(_mainIconKey, x.Main_Id.Value),
                    BrandId = x.Main_BrandId.Value,
                    DisplayInStoreFront = x.Main_DisplayInStoreFront.Value,
                    DisplayInChangePlan = x.Main_DisplayInChangePlan.Value,
                    IsHidden = x.Main_IsHidden.Value,
                    DeletionDate = x.Main_DeletionDate,
                    IsDeleted = x.Main_IsDeleted.Value,
                    SubCategoryList = result.Where(v => v.IsSub.HasValue && v.IsSub.Value && v.Sub_MainCategoryId.HasValue && v.Sub_MainCategoryId.Value == x.Main_Id.Value).OrderBy(w => w.Sub_Order.Value).Select(y => new Tree.SubCategory()
                    {
                        Id = y.Sub_Id.Value,
                        Name = y.Sub_Name,
                        NameKey = string.Format(_subNameKey, y.Sub_Id.Value),
                        NameColor = string.Format(_subNameColor, y.Sub_Id.Value),
                        Order = y.Sub_Order.HasValue ? y.Sub_Order.Value : 0,
                        CTA = y.Sub_CTA,
                        Description = y.Sub_Description,
                        DescriptionKey = string.Format(_subDescriptionKey, y.Sub_Id.Value),
                        DescriptionColor = string.Format(_subDescriptionColorKey, y.Sub_Id.Value),
                        Vanity = null,
                        IsCTAEnabled = y.Sub_IsCTAEnabled.Value,
                        DisplayInStoreFront = y.Sub_DisplayInStoreFront.Value,
                        BrandId = y.Sub_BrandId.Value,
                        DeletionDate = y.Sub_DeletionDate,
                        IsDeleted = y.Sub_IsDeleted.Value,
                        IsHidden = y.Sub_IsHidden.Value,
                        NumberOfCardsForApp = y.Sub_NumberOfCardsForApp.Value,
                        NumberOfCardsForWeb = y.Sub_NumberOfCardsForWeb.Value,
                        DeepLink = y.sub_DeepLink,
                        Cards = result
                        .Where(r => r.IsCard.HasValue && r.IsCard.Value && r.Card_Id.HasValue
                        && r.Card_SubCategoryId.HasValue && y.Sub_Id.HasValue && r.Card_SubCategoryId.Value == y.Sub_Id.Value)
                        .OrderBy(w => w.Card_Order.Value)
                        .Select(a => new Tree.Cards()
                        {
                            Id = a.Card_Id.HasValue ? a.Card_Id.Value : 0,
                            CardShapeId = a.Card_ShapId.HasValue ? a.Card_ShapId.Value : 0,
                            Shape = !String.IsNullOrEmpty(a.Card_Shape) ? a.Card_Shape : null,
                            Order = a.Card_Order.HasValue ? a.Card_Order.Value : 0,
                            IsHidden = a.Card_IsHidden.HasValue && a.Card_IsHidden.Value,
                            IsDeleted = a.Card_IsDeleted.HasValue && a.Card_IsDeleted.Value,
                            DeletionDate = a.Card_DeletionDate.HasValue ? a.Card_DeletionDate.Value : DateTime.Now,
                            CardList = result.Where(b => b.IsDetail.HasValue && b.IsDetail.Value
                            && b.Detail_Id.HasValue && b.Detail_CardId.Value == a.Card_Id.Value)
                            .OrderBy(w => w.Detail_Order.Value).Select(q => new Tree.CardDetail()
                            {
                                Id = q.Detail_Id.HasValue ? q.Detail_Id.Value : 0,
                                CTA = q.Detail_CTA,
                                Description1 = q.Detail_Description1,
                                //Description1Key = (q.Detail_CardTypeId.Value == (int)VirginCardTypes.CustomisedPlanBanner || q.Detail_CardTypeId.Value == (int)FriendiCardTypes.CustomisedPlanBanner || q.Detail_CardTypeId.Value == (int)VirginCardTypes.DefaultBanner || q.Detail_CardTypeId.Value == (int)FriendiCardTypes.DefaultBanner) && !string.IsNullOrEmpty(q.Detail_Description1) ? string.Format(_card_Description1, q.Detail_Id.Value) : null,
                                Description1Key = !string.IsNullOrEmpty(q.Detail_Description1) ? string.Format(_card_Description1, q.Detail_Id.Value) : null,
                                Description2 = q.Detail_Description2,
                                Description2Key = !String.IsNullOrEmpty(q.Detail_Description2) ? string.Format(_card_Description2, q.Detail_Id.Value) : null,
                                ImageKey = (a.Card_ShapId.Value == (int)VirginCardShapes.SingleBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SingleBanner || a.Card_ShapId.Value == (int)VirginCardShapes.SwipeBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SwipeBanner || a.Card_ShapId.Value == (int)VirginCardShapes.SliderBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SliderBanner) || (q.Detail_CardTypeId.Value == (int)VirginCardTypes.PredefinedDenominationCard || q.Detail_CardTypeId.Value == (int)FriendiCardTypes.PredefinedDenominationCard) ? string.Format(_cardDetail_ImageKey, q.Detail_Id.Value) : null,
                                BannerBackgroundColor = a.Card_ShapId.Value == (int)VirginCardShapes.SingleBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SingleBanner || a.Card_ShapId.Value == (int)VirginCardShapes.SwipeBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SwipeBanner || a.Card_ShapId.Value == (int)VirginCardShapes.SliderBanner || a.Card_ShapId.Value == (int)FriendiCardShapes.SliderBanner ? string.Format(_cardDetail_BannerBackground, q.Detail_Id.Value) : null,
                                ImageSize = string.IsNullOrEmpty(q.Detail_ImageSize) ? null : q.Detail_ImageSize,
                                PlanName = q.Detail_PlanName,
                                eSIM = q.Detail_IsEsim.HasValue ? q.Detail_IsEsim.Value : (bool?)null,
                                PackCode = q.Detail_PackCode,
                                Title = q.Detail_Title,
                                Title_Key = !string.IsNullOrEmpty(q.Detail_Title) ? string.Format(_card_Title, q.Detail_Id.Value) : null,
                                PlanType = q.Detail_PlanType,
                                Number = string.IsNullOrEmpty(q.Detail_Number) ? null : q.Detail_Number,
                                Order = q.Detail_Order.HasValue ? q.Detail_Order.Value : default,
                                WebImage = q.Detail_IsWebImage.HasValue ? q.Detail_IsWebImage.Value : (bool?)null,
                                Type = string.IsNullOrEmpty(q.Detail_CardType) ? null : q.Detail_CardType,
                                CardTypeId = q.Detail_CardTypeId.HasValue ? q.Detail_CardTypeId.Value : 0,
                                SubscriptionPerid = q.Detail_SubscriptionPeriod.HasValue ? q.Detail_SubscriptionPeriod : default,
                                Vanity = q.Detail_Vanity.HasValue ? q.Detail_Vanity.Value : default,
                                GBs = q.Detail_GBs.HasValue ? q.Detail_GBs : null,
                                ImageSizeId = q.Detail_ImageSizeId.HasValue ? q.Detail_ImageSizeId.Value : (int?)null,
                                Minutes = q.Detail_Minutes.HasValue ? q.Detail_Minutes : null,
                                IsWebImage = q.Detail_IsWebImage.HasValue && q.Detail_IsWebImage.Value,
                                ProductCode = q.Detail_ProductCode.HasValue ? q.Detail_ProductCode.Value : default,
                                ServiceIds = q.Detail_ServiceIds,
                                PredefinedAmount = q.Detail_PredefinedAmount.HasValue ? q.Detail_PredefinedAmount.Value : default,
                                Price = q.Detail_Price.HasValue ? q.Detail_Price.Value : (decimal?)null,
                                Offers = result.Where(n => n.IsOffer.HasValue && n.IsOffer.Value && n.Offer_CardDetailId == q.Detail_Id).Select(m => m.Offer).ToList() != null && result.Where(n => n.IsOffer.HasValue && n.IsOffer.Value && n.Offer_CardDetailId == q.Detail_Id).Select(m => m.Offer).ToList().Count() > 0 ? result.Where(n => n.IsOffer.HasValue && n.IsOffer.Value && n.Offer_CardDetailId == q.Detail_Id).Select(m => m.Offer).ToList() : null,
                                DigitalServicesIdList = result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service_Id.Value).ToList(),
                                DigitalServices = result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service).ToList() != null && result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service).ToList().Count() > 0 ? result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service).ToList() : null,
                                EnableOptima = q.Detail_EnableOptima.HasValue ? q.Detail_EnableOptima.Value : (bool?)null
                            }).ToList()
                        }).Where(xy => xy.CardList.Count() > 0).ToList()
                    }).ToList()
                }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        public static GetChannelConfigurationsResponse GetChannelConfigurations()
        {
            GetChannelConfigurationsResponse response = new GetChannelConfigurationsResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.ChannelsConfiguration.Select(x => new ChannelConfiguration()
                {
                    Id = x.Id,
                    BrandId = x.BrandId,
                    ChaneelId = x.ChannelId,
                    Key = x.Key,
                    Value = x.Value,
                }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static booleanResult UpdateConfigurations(ConfigurationRequest request)
        {
            booleanResult response = new booleanResult();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                var configuration = db.ChannelsConfiguration.Where(x => x.Id == request.Id).FirstOrDefault();
                configuration.Value = request.Value;
                db.SaveChanges();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetVanityDetailsResponse GetVanityDetails()
        {
            GetVanityDetailsResponse response = new GetVanityDetailsResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.VanityDetails.Select(x => new VanityDetail()
                {
                    VanityID = x.VanityID,
                    Name = x.Name
                }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetSubCategoryByIdResponse GetSubCategoryById(int id, string codes, int? visibilityType)
        {
            GetSubCategoryByIdResponse response = new GetSubCategoryByIdResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }

            using (SFEntities db = new SFEntities())
            {
                bool isSupportTool = permissionAndChannel.Item3 != StoreFront.Core.DataContract.Systems.SelfCare.ToString();

                var data = db.SubCategories.Where(x => x.Id == id).FirstOrDefault();

                if (data == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }

                if (!isSupportTool && (data.IsDeleted || data.IsHidden))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }
                List<int> list = codes.ToIntegerList();
                response.Id = data.Id;
                response.Name = data.Name;
                response.NameKey = string.Format(_subNameKey, data.Id);
                response.NameColor = string.Format(_subNameColor, data.Id);
                response.Description = data.Description;
                response.DescriptionKey = string.Format(_subDescriptionKey, data.Id);
                response.DescriptionColor = string.Format(_subDescriptionColorKey, data.Id);
                response.CTA = data.CTAId != null ? data.CTAValues.CTA : null;
                response.Cards = data.CardsOrdering.Where(x => (!isSupportTool && !x.IsHidden && !x.IsDeleted && !x.Cards.IsDeleted && !x.Cards.IsHidden &&
                (x.Cards.CardVisibility.Where(vis => vis.VisibilityTypeId == visibilityType).Count() > 0 || x.Cards.CardVisibility.Count() == 0)) || isSupportTool)
                    .OrderBy(x => x.Order).Select(x => new Card()
                    {
                        Id = x.CardId,
                        Order = x.Order,
                        Shape = x.Cards.CardShapes.Shape,
                        CardShapeId = x.Cards.CardShapId,
                        BrandId = x.Cards.BrandId,
                        ChannelId = x.Cards.ChannelId,
                        CardList = x.Cards.CardDetails.Where(t => (!isSupportTool && !t.IsHidden && !t.IsDeleted && (t.ProductCode.HasValue && (t.ProductCode == 0 || (t.ProductCode.Value > 0 && list.Contains(t.ProductCode.Value))))) || isSupportTool).Select(q => new CardDetail()
                        {
                            Id = q.Id,
                            ImageKey = string.Format(_cardDetail_ImageKey, q.Id),
                            BannerBackgroundColor = x.Cards.CardShapId == (int)VirginCardShapes.SingleBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SingleBanner ? string.Format(_cardDetail_BannerBackground, q.Id) : null,
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            Type = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = q.CTAId.HasValue ? q.CTAValues.CTA : null,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description1Key = !string.IsNullOrEmpty(q.Description1) ? string.Format(_card_Description1, q.Id) : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize?.Size,
                            Minutes = q.Minutes.HasValue ? q.Minutes : null,
                            Number = string.IsNullOrEmpty(q.Number) ? null : q.Number,
                            Order = q.Order.Value,
                            WebImage = q.IsWebImage.HasValue ? q.IsWebImage.Value : (bool?)null,//***
                            PackCode = String.IsNullOrEmpty(q.PackCode) ? null : q.PackCode,
                            PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                            Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                            Title_Key = !string.IsNullOrEmpty(q.Title) ? string.Format(_card_Title, q.Id) : null,
                            ProductCode = q.ProductCode.Value,
                            PlanType = string.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                            Price = q.Price.HasValue ? q.Price : null,
                            Offers = q.OffersForCards != null && q.OffersForCards.Count() > 0 ? q.OffersForCards.Select(m => m.OfferDetail).ToList() : null,
                            NameListForDigitalServices = q.DigitalServicesForCards != null && q.DigitalServicesForCards.Count() > 0 ? q.DigitalServicesForCards.Select(m => m.DigitalServices.Service).ToList() : null,
                        }).ToList()
                    }).Where(x => x.CardList.Count() > 0).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetCardShapesResponse GetCardShapes(int brandId)
        {
            GetCardShapesResponse response = new GetCardShapesResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.Shapes = (from shape in db.CardShapes.Where(x => x.BrandId == brandId)
                                   select new Shape
                                   {
                                       Id = shape.Id,
                                       Name = shape.Shape,
                                       Types = shape.ShapeTypeAssociation.Select(v => new Type()
                                       {
                                           Id = v.TypeId,
                                           Name = v.CardTypes.Type,
                                       }).ToList()
                                   }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetLastMainIdResponse GetLastMainId()
        {
            GetLastMainIdResponse response = new GetLastMainIdResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.MainId = db.MainCategories.Max(x => x.Id);
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public static GetAttachedListByIdResponse GetAttachedSubByCardId(int id)
        {
            GetAttachedListByIdResponse response = new GetAttachedListByIdResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.CardsOrdering.Where(x => x.CardId == id && x.SubCategories.Name != _changePlanCardsSub && x.SubCategories.Name != _homePageCardsSub).Select(x => x.SubCategoryId).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetAttachedListByIdResponse GetAttachedMainBySubId(int id)
        {
            GetAttachedListByIdResponse response = new GetAttachedListByIdResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.List = db.SubCategoryOrdering.Where(x => x.SubCategoryId == id).Select(x => x.MainCategoryId).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static GetChannelsResponse GetChannels(int brandId)
        {
            GetChannelsResponse response = new GetChannelsResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                response.Channels = (from channel in db.Channels
                                     select new Channel
                                     {
                                         Name = channel.Channel,
                                         Shapes = channel.ChannelShapeAssociation.Where(x => x.BrandId == brandId).Select(v => new Shape()
                                         {
                                             Id = v.CardShapes.Id,
                                             Name = v.CardShapes.Shape,
                                         }).ToList()
                                     }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public static GetPrepaidPlanCardsResponse GetPrepaidPlans(int brandId, string codes)
        {
            GetPrepaidPlanCardsResponse response = new GetPrepaidPlanCardsResponse();
            // channel, syste, permission and system name
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (brandId == (int)LP.StoreFront.Core.DataContract.Brands.Both)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                int channelId = permissionAndChannel.Item1 == LP.StoreFront.Core.DataContract.Channels.Web.ToString() ? (int)LP.StoreFront.Core.DataContract.Channels.Web : (int)LP.StoreFront.Core.DataContract.Channels.App;

                SubCategories prepaidPlanSub = db.SubCategories.Where(x => x.Name == _prepaidPlansSub && x.BrandId == brandId).FirstOrDefault();
                int maxNumberAllowedInPrepaidPlan = channelId == (int)Channels.Web ? prepaidPlanSub.NumberOfCardsForWeb : prepaidPlanSub.NumberOfCardsForApp;
                List<int> list = codes.ToIntegerList();

                response.Cards = prepaidPlanSub
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden && (x.Cards.IsSuggestedPrepaidPlan.HasValue && x.Cards.IsSuggestedPrepaidPlan.Value) && x.Cards.BrandId == brandId).OrderBy(x => x.Order)
                    .Take(maxNumberAllowedInPrepaidPlan)
                    .Select(x => new Card()
                    {
                        Id = x.Id,
                        CardShapeId = x.Cards.CardShapId,
                        Shape = x.Cards.CardShapes.Shape,
                        IsHidden = x.IsHidden,
                        Order = x.Order,
                        CardList = x.Cards.CardDetails.Where(d => d.ProductCode == 0 || (d.ProductCode > 0 && list.Contains(d.ProductCode.Value))).Select(q => new CardDetail()
                        {
                            ImageKey = string.Format(_cardDetail_ImageKey, q.Id),
                            BannerBackgroundColor = x.Cards.CardShapId == (int)VirginCardShapes.SingleBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SingleBanner ? string.Format(_cardDetail_BannerBackground, q.Id) : null,
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = q.CTAId.HasValue ? q.CTAValues.CTA : null,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize != null ? q.ImageSize.Size : null,
                            Minutes = q.Minutes.HasValue ? q.Minutes : null,
                            Number = string.IsNullOrEmpty(q.Number) ? null : q.Number,
                            Order = q.Order.Value,
                            WebImage = q.IsWebImage.HasValue ? q.IsWebImage.Value : (bool?)null,//***
                            PackCode = String.IsNullOrEmpty(q.PackCode) ? null : q.PackCode,
                            PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                            Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                            ProductCode = q.ProductCode.Value,
                            PlanType = string.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                            Price = q.Price.HasValue ? q.Price : null,
                            Offers = q.OffersForCards.Select(m => m.OfferDetail).ToList(),
                            NameListForDigitalServices = q.DigitalServicesForCards.Select(m => m.DigitalServices.Service).ToList(),
                            EnableOptima = q.EnableOptima
                        }).ToList()
                    }).Where(v => v.CardList.Count() > 0).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        public static EligibleProductCodesResponse EligibleProductCodes(int code)
        {
            EligibleProductCodesResponse response = new EligibleProductCodesResponse();
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }

            using (SFEntities db = new SFEntities())
            {
                var result = db.EligibleProductCodes.Where(x => x.Value == code).FirstOrDefault();
                response.Codes = result.Codes;
                response.Key = result.Key;
                response.Value = result.Value;
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public static GetPostpaidPlanCardsResponse GetPostpaidPlans(int brandId, string codes)
        {
            GetPostpaidPlanCardsResponse response = new GetPostpaidPlanCardsResponse();
            // channel, syste, permission and system name
            Tuple<string, bool, string> permissionAndChannel = GetPermissionAndChannel();
            if (!permissionAndChannel.Item2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidSystem].Result;
                return response;
            }
            if (brandId <= 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.BrandIdShouldBeGreaterThanZERO].Result;
                return response;
            }
            if (brandId == (int)LP.StoreFront.Core.DataContract.Brands.Both)
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidBrand].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                int channelId = permissionAndChannel.Item1 == LP.StoreFront.Core.DataContract.Channels.Web.ToString() ? (int)LP.StoreFront.Core.DataContract.Channels.Web : (int)LP.StoreFront.Core.DataContract.Channels.App;

                SubCategories postpaidPlanSub = db.SubCategories.Where(x => x.Name == _postpaidPlansSub && x.BrandId == brandId).FirstOrDefault();
                int maxNumberAllowedInPostpaidPlan = channelId == (int)Channels.Web ? postpaidPlanSub.NumberOfCardsForWeb : postpaidPlanSub.NumberOfCardsForApp;
                List<int> list = codes.ToIntegerList();

                response.Cards = postpaidPlanSub
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden /*&& (x.Cards.IsSuggestedPostpaidPlan.HasValue && x.Cards.IsSuggestedPostpaidPlan.Value)*/ && x.Cards.BrandId == brandId
                    && (x.Cards.CardDetails.Where(d => d.ProductCode == 0 || (d.ProductCode > 0 && list.Contains(d.ProductCode.Value)))).Count() > 0
                    ).OrderBy(x => x.Order)
                    .Take(maxNumberAllowedInPostpaidPlan)
                    .Select(x => new Card()
                    {
                        Id = x.Id,
                        CardShapeId = x.Cards.CardShapId,
                        Shape = x.Cards.CardShapes.Shape,
                        IsHidden = x.IsHidden,
                        Order = x.Order,
                        CardList = x.Cards.CardDetails.Where(d => d.ProductCode == 0 || (d.ProductCode > 0 && list.Contains(d.ProductCode.Value))).Select(q => new CardDetail()
                        {
                            ImageKey = string.Format(_cardDetail_ImageKey, q.Id),
                            BannerBackgroundColor = x.Cards.CardShapId == (int)VirginCardShapes.SingleBanner || x.Cards.CardShapId == (int)FriendiCardShapes.SingleBanner ? string.Format(_cardDetail_BannerBackground, q.Id) : null,
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = q.CTAId.HasValue ? q.CTAValues.CTA : null,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize != null ? q.ImageSize.Size : null,
                            Minutes = q.Minutes.HasValue ? q.Minutes : null,
                            Number = string.IsNullOrEmpty(q.Number) ? null : q.Number,
                            Order = q.Order.Value,
                            WebImage = q.IsWebImage.HasValue ? q.IsWebImage.Value : (bool?)null,//***
                            PackCode = String.IsNullOrEmpty(q.PackCode) ? null : q.PackCode,
                            PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                            Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                            ProductCode = q.ProductCode.Value,
                            PlanType = string.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                            Price = q.Price.HasValue ? q.Price : null,
                            Offers = q.OffersForCards.Select(m => m.OfferDetail).ToList(),
                            NameListForDigitalServices = q.DigitalServicesForCards.Select(m => m.DigitalServices.Service).ToList(),
                            EnableOptima = q.EnableOptima
                        }).ToList()
                    }).Where(v => v.CardList.Count() > 0).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public static GetBannersResponse GetBannerList()
        {
            GetBannersResponse response = new GetBannersResponse();
            List<BannerDTO> banners = new List<BannerDTO>();

            using (SFEntities db = new SFEntities())
            {

                banners = db
                    .Banners
                    .Select(x => new BannerDTO()
                    {
                        UID = x.UId,
                        Action = x.CTA,
                        Extras = x.BannerDetails.Where(d => d.BannerId == x.Id).Select(d => new BannerDetailsDTO()
                        {
                            ValidTill = d.ValidTill,
                            CampaignId = d.CampaignId,
                            HighlightColor = d.HighlightColor,
                            ReferralBonus = d.ReferralBonus,
                            Limit = d.Limit,
                            TermsUrl = d.TermsUrl,
                            Category = d.Category,
                            Tag = d.Tag,
                            AvailableFrom = d.AvailableFrom,
                            PlanIds = d.PlanIds,
                            ProductCode = d.ProductCode
                        }).FirstOrDefault()
                    }).ToList();                
            response.BannerList = banners;
            }

            return response;
        }

        public static GetBrowsePlansResponse GetBrowsePlansList()
        {
            GetBrowsePlansResponse response = new GetBrowsePlansResponse();
            List<BrowsePlansDTO> list = new List<BrowsePlansDTO>();

            using (SFEntities db = new SFEntities())
            {

                list = db
                    .BrowsePlans
                    .Select(x => new BrowsePlansDTO()
                    {                        
                        ProductCode = x.ProductCode,
                        Price = x.Price                        
                    }).ToList();
                response.BrowsePlanList = list;
            }

            return response;
        }

        public static GetPopularPlansResponse GetPopularPlansList(int screenId)
        {
            GetPopularPlansResponse response = new GetPopularPlansResponse();
            List<PopularPlansDTO> list = new List<PopularPlansDTO>();
            using (SFEntities db = new SFEntities())
            {
                list = (
                    from p in db.PopularPlans
                    join o in db.PopularPlansOrdering
                        on p.Id equals o.PlanId   // FK here
                    where o.ScreenId == screenId
                    orderby o.Order ascending
                    select new PopularPlansDTO()
                    {
                        Id = p.Id,
                        ProductCode = p.ProductCode,
                        BundleId = p.BundleId,
                        PlanCode = p.PlanCode,
                        PackTag = p.PackTag,
                        SmartTags = p.SmartTags,

                        Plans = db.PopularPlansDetails
                            .Where(d => d.BundleId == p.BundleId)
                            .Select(d => new PopularPlansDetailsDTO
                            {
                                Id = d.Id,
                                BundleId = d.BundleId,
                                PlanID = d.PlanID
                            }).ToList()
                    }
                ).ToList();

                response.PopularPlanList = list;
            }

            return response;
        }
    }
}