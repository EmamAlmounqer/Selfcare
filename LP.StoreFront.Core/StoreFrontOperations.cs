using LP.StoreFront.Core.DataContract;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using RestSharp.Extensions;
using StoreFront.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.ServiceModel;
using System.Xml.Linq;
using System.Xml.Serialization;
using Channels = LP.StoreFront.Core.DataContract.Channels;

namespace LP.Storefront.Core
{
    /// <summary>
    /// 
    /// </summary>
    public class StoreFrontOperations
    {
        private static readonly string HomePageCardsSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.WebHomePage")) ? "WebHomePage" : ConfigurationManager.AppSettings.Get("Sub.WebHomePage");
        private static readonly string ChangePlanCardsSub = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("Sub.ChangePlan")) ? "ChangePlan" : ConfigurationManager.AppSettings.Get("Sub.ChangePlan");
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
            //else
            //{
            //    permission = false;
            //}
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
                    DisplayInChangePlan = x.DisplayInChangePlan
                }).ToList();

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
                    IsHidden = request.IsHidden,
                    Order = request.Order,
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

                // All relations with subcategories
                main.SubCategoryOrdering.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                main.SubCategoryOrdering.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                main.SubCategoryOrdering.Select(y => y.SubCategories).Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                main.SubCategoryOrdering.Select(y => y.SubCategories).Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                var SubCategoryOrderingId = main.SubCategoryOrdering.Select(ax => ax.SubCategoryId);

                // will not be deleted
                var listOfSubToBeExcluded = db.SubCategoryOrdering.Where(x => SubCategoryOrderingId.Any(y => y == x.SubCategoryId) && x.MainCategoryId != main.Id).ToList();

                var ListToBeDeletedForSubCategory = main.SubCategoryOrdering.Where(y => listOfSubToBeExcluded.Any(a => y.SubCategoryId != a.SubCategoryId)).ToList();
                ListToBeDeletedForSubCategory.Select(x => x.SubCategories).ForEach(y => y.IsDeleted = true);
                ListToBeDeletedForSubCategory.Select(x => x.SubCategories).ForEach(y => y.DeletionDate = DateTime.Now);

                /********************************/
                //check if 

                // all cards linked with sub categories that should be deleted
                // delete the relations
                var cardsOrderingToBeDeleted = db.CardsOrdering.Where(x => ListToBeDeletedForSubCategory.Any(y => y.SubCategoryId == y.SubCategoryId)).ToList();
                cardsOrderingToBeDeleted.Where(x => !x.IsDeleted).ForEach(x => x.DeletionDate = DateTime.Now);
                cardsOrderingToBeDeleted.Where(x => !x.IsDeleted).ForEach(x => x.IsDeleted = true);

                // all cards
                var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrderingToBeDeleted.Any(y => y.SubCategoryId != y.SubCategoryId)).ToList();
                response.List = cardsToBeExcluded.Select(x => x.SubCategoryId).ToList();

                var ListToBeDeletedForCards = cardsOrderingToBeDeleted.Where(y => cardsToBeExcluded.Any(a => y.SubCategoryId != a.SubCategoryId)).ToList();
                ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.IsDeleted = true);
                ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.DeletionDate = DateTime.Now);

                // represents Ids that linked into current main category
                // var subCategoryIdList = db.SubCategoryOrdering.Where(x => subCategoryIdlst.Any(y => y == x.SubCategoryId) && x.MainCategoryId != main.Id).ToList();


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

                main.SubCategoryOrdering.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                main.SubCategoryOrdering.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                main.SubCategoryOrdering.Select(y => y.SubCategories).Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                main.SubCategoryOrdering.Select(y => y.SubCategories).Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);

                //restore subcategory
                var SubCategoryOrderingId = main.SubCategoryOrdering.Select(ax => ax.SubCategoryId);

                // will not be deleted
                var listofsubtobeexcluded = db.SubCategoryOrdering.Where(x => SubCategoryOrderingId.Any(y => y == x.SubCategoryId) && x.MainCategoryId != main.Id).ToList();

                var ListToBeDeletedForSubCategory = main.SubCategoryOrdering.Where(y => listofsubtobeexcluded.Any(a => y.SubCategoryId != a.SubCategoryId)).ToList();
                ListToBeDeletedForSubCategory.Select(x => x.SubCategories).ForEach(y => y.IsDeleted = false);
                ListToBeDeletedForSubCategory.Select(x => x.SubCategories).ForEach(y => y.DeletionDate = null);

                // restore cards
                // all cards linked with sub categories that should be deleted
                // delete the relations
                var cardsOrderingToBeDeleted = db.CardsOrdering.Where(x => ListToBeDeletedForSubCategory.Any(y => y.SubCategoryId == y.SubCategoryId)).ToList();
                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);
                cardsOrderingToBeDeleted.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);

                // all cards
                var tobeExcluded = db.CardsOrdering.Where(x => cardsOrderingToBeDeleted.Any(y => y.SubCategoryId != y.SubCategoryId)).ToList();

                var ListToBeDeletedForCards = cardsOrderingToBeDeleted.Where(y => tobeExcluded.Any(a => y.SubCategoryId != a.SubCategoryId)).ToList();
                ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.IsDeleted = false);
                ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.DeletionDate = null);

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
                foreach (var id in mainCategoryIds)
                {
                    var lst = db.SubCategoryOrdering.Where(x => x.MainCategoryId == id).ToList();
                    SubCategoryOrdering subCategory = new SubCategoryOrdering();
                    subCategory.SubCategoryId = subCategoryId;
                    subCategory.MainCategoryId = id;
                    subCategory.Order = lst != null && lst.Count() > 0 ? lst.Select(x => x.Order).Max() + 1 : 1;

                    db.SubCategoryOrdering.Add(subCategory);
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
                    CTA = x.CTA,
                    DisplayInStoreFront = x.DisplayInStoreFront,
                    NumberOfCardsForApp = x.NumberOfCardsForApp,
                    NumberOfCardsForWeb = x.NumberOfCardsForWeb,
                }).ToList();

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

            if (request.Name == HomePageCardsSub || request.Name == ChangePlanCardsSub)
            {
                response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                return response;
            }
            using (SFEntities db = new SFEntities())
            {
                int NumberOfWebCardsForEachSub= Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.Web).FirstOrDefault().Value);
                int NumberOfAppCardsForEachSub= Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.App).FirstOrDefault().Value);
                
                SubCategories category = new SubCategories()
                {
                    Name = request.Name,
                    BrandId = request.BrandId,
                    Description = request.Description,
                    IsCTAEnabled = request.IsCTAEnabled,
                    CTA = request.CTA,
                    DisplayInStoreFront = request.DisplayInStoreFront,
                    NumberOfCardsForApp = request.NumberOfCardsForApp == 0 ? NumberOfAppCardsForEachSub : request.NumberOfCardsForApp,
                    NumberOfCardsForWeb = request.NumberOfCardsForWeb == 0 ? NumberOfWebCardsForEachSub :  request.NumberOfCardsForWeb,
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
                if (request.Name == HomePageCardsSub || request.Name == ChangePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }

                if (category.Name == HomePageCardsSub || category.Name == ChangePlanCardsSub)
                {
                    category.NumberOfCardsForWeb = request.NumberOfCardsForWeb;
                    db.SaveChanges();

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }
                category.Name = request.Name;
                category.BrandId = request.BrandId;
                category.Description = request.Description;
                category.IsCTAEnabled = request.IsCTAEnabled;
                category.CTA = request.CTA;
                category.DisplayInStoreFront = request.DisplayInStoreFront;
                category.NumberOfCardsForApp = request.NumberOfCardsForApp == 0 ? Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.App).FirstOrDefault().Value) : request.NumberOfCardsForApp;
                category.NumberOfCardsForWeb = request.NumberOfCardsForWeb == 0 ? Convert.ToInt16(db.ChannelsConfiguration.Where(x => x.Key == "NumberOfCardsForEachSub" && x.ChannelId == (int)Channels.Web).FirstOrDefault().Value) : request.NumberOfCardsForWeb;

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

                if (sub.Name == HomePageCardsSub || sub.Name == ChangePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                sub.IsHidden = !sub.IsHidden;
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
                SubCategories subCategory = db.SubCategories.Where(x => x.Id == Id && x.IsDeleted == false).FirstOrDefault();
                if (subCategory == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.SubCategoryNotFound].Result;
                    return response;
                }
                if (subCategory.Name == HomePageCardsSub || subCategory.Name == ChangePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                subCategory.DeletionDate = DateTime.Now;
                subCategory.IsDeleted = true;

                subCategory.SubCategoryOrdering.Where(x => x.IsDeleted == false).ForEach(x => x.DeletionDate = DateTime.Now);
                subCategory.SubCategoryOrdering.Where(x => x.IsDeleted == false).ForEach(x => x.IsDeleted = true);

                subCategory.CardsOrdering.Where(x => x.IsDeleted == false).ForEach(x => x.DeletionDate = DateTime.Now);
                subCategory.CardsOrdering.Where(x => x.IsDeleted == false).ForEach(x => x.IsDeleted = true);

                var cardsOrdering = subCategory.CardsOrdering;
                var cardsOrderingList = subCategory.CardsOrdering.Select(x => x.SubCategoryId).ToList();
                var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrderingList.Any(y => y != x.SubCategoryId)).ToList();
                var cardsToBeExcludedIdList = cardsToBeExcluded.Select(x => x.CardId).ToList();
                response.CardList = cardsToBeExcludedIdList;

                if (cardsToBeExcludedIdList != null && cardsToBeExcludedIdList.Count() > 0)
                {
                    var ListToBeDeletedForCards = subCategory.CardsOrdering.Where(x => cardsToBeExcludedIdList.Any(y => y != x.CardId)).ToList();
                    ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.DeletionDate = DateTime.Now);
                    ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.IsDeleted = true);

                }
                else
                {
                    cardsOrdering.Select(x => x.Cards).ForEach(y => y.DeletionDate = DateTime.Now);
                    cardsOrdering.Select(x => x.Cards).ForEach(y => y.IsDeleted = true);
                }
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

                if (subCategory.Name == HomePageCardsSub || subCategory.Name == ChangePlanCardsSub)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CannotDoThisAction].Result;
                    return response;
                }
                subCategory.DeletionDate = null;
                subCategory.IsDeleted = false;

                subCategory.SubCategoryOrdering.Where(x => x.IsDeleted == true).ForEach(x => x.DeletionDate = null);
                subCategory.SubCategoryOrdering.Where(x => x.IsDeleted == true).ForEach(x => x.IsDeleted = false);

                subCategory.CardsOrdering.Where(x => x.IsDeleted == true).ForEach(x => x.DeletionDate = null);
                subCategory.CardsOrdering.Where(x => x.IsDeleted == true).ForEach(x => x.IsDeleted = false);

                //var cardsOrdering = subCategory.CardsOrdering.Select(x => x.SubCategoryId).ToList();
                //var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrdering.Any(y => y != x.SubCategoryId)).ToList();
                //var cardsToBeExcludedIdList = cardsToBeExcluded.Select(x => x.CardId).ToList();

                //var ListToBeDeletedForCards = subCategory.CardsOrdering.Where(x => cardsToBeExcludedIdList.Any(y => y != x.CardId)).ToList();
                //ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.IsDeleted = false);
                //ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.DeletionDate = null);

                var cardsOrdering = subCategory.CardsOrdering;
                var cardsOrderingList = subCategory.CardsOrdering.Select(x => x.SubCategoryId).ToList();
                var cardsToBeExcluded = db.CardsOrdering.Where(x => cardsOrderingList.Any(y => y != x.SubCategoryId)).ToList();
                var cardsToBeExcludedIdList = cardsToBeExcluded.Select(x => x.CardId).ToList();

                if (cardsToBeExcludedIdList != null && cardsToBeExcludedIdList.Count() > 0)
                {
                    var ListToBeDeletedForCards = subCategory.CardsOrdering.Where(x => cardsToBeExcludedIdList.Any(y => y != x.CardId)).ToList();
                    ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.DeletionDate = null);
                    ListToBeDeletedForCards.Select(x => x.Cards).ForEach(y => y.IsDeleted = false);
                }
                else
                {
                    cardsOrdering.Select(x => x.Cards).ForEach(y => y.DeletionDate = null);
                    cardsOrdering.Select(x => x.Cards).ForEach(y => y.IsDeleted = false);
                }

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
                foreach (var id in subCategoryIds)
                {
                    var cards = db.CardsOrdering.Where(x => x.SubCategoryId == id).ToList();
                    CardsOrdering cardsOrdering = new CardsOrdering();
                    cardsOrdering.SubCategoryId = id;
                    cardsOrdering.CardId = cardId;
                    cardsOrdering.Order = cards != null && cards.Count() > 0 ? cards.Max(x => x.Order) + 1 : 1;
                    db.CardsOrdering.Add(cardsOrdering);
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
                    CardList = x.CardDetails.Select(y => new CardDetail()
                    {
                        Id = y.Id,
                        ServiceIds = y.ServiceIds,
                        CTA = y.CTA,//**
                        SubscriptionPerid = y.SubscriptionPeriod,
                        CardTypeId = y.CardTypeId,//****
                        IsHidden = y.IsHidden,
                        ImageSizeId = y.ImageSizeId,//***
                        Description1 = y.Description1,//***
                        GBs = y.GBs.Value,
                        Minutes = y.Minutes,
                        Description2 = y.Description2,//***
                        eSIM = y.IsEsim.Value,
                        IsWebImage = y.IsWebImage.Value,//*****
                        Number = y.Number,//****
                        Order = y.Order.Value,//***
                        PackCode = y.PackCode,
                        ProductCode = y.ProductCode.Value,//****
                        PlanName = y.PlanName,//***
                        PlanType = y.PlanType,//***
                        Title = y.Title,
                        Vanity = y.Vanity.Value,
                        Price = y.Price.Value,
                        DiscountedPrice = y.DiscountedPrice.Value,
                        DiscountedPercent = y.DiscountedPercent.Value,
                        DiscountedAmount = y.DiscountedAmount.Value,
                        Offers = y.OffersForCards.Select(w => w.OfferDetail).ToList(),
                        DigitalServices = y.DigitalServicesForCards.Select(zx => zx.DigitalServiceId).ToList(),//*****

                    }).ToList()
                }).ToList();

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
                    CardDetails = request.CardDetailList.Select(a => new CardDetails()
                    {
                        ServiceIds = a.ServiceIds,
                        CTA = a.CTA,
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
                        OffersForCards = a.Offers != null && a.Offers.Count() > 0 ? a.Offers.Select(w => new OffersForCards() { OfferDetail = w }).ToList() : null,
                        DigitalServicesForCards = a.DigitalServices != null && a.DigitalServices.Count() > 0 ? a.DigitalServices.Select(t => new DigitalServicesForCards() { DigitalServiceId = t }).ToList() : null,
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
                    SubCategories homeCardSub = db.SubCategories.Where(x => x.Name == HomePageCardsSub).FirstOrDefault();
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
                    SubCategories changePlansCardSub = db.SubCategories.Where(x => x.Name == ChangePlanCardsSub).FirstOrDefault();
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
                // check on number of change plan cards
                int maxNumberAllowedInChangePlan = Convert.ToInt32(db.ChannelsConfiguration.Where(x => x.BrandId == request.BrandId && x.Key == "MaxNumberAllowedInChangePlan").FirstOrDefault().Value);
                // not assume only single cards to be displayed
                if (request.IsChangePlanCards)
                {
                    int numberOfChangePlanCards = db.Cards.Where(x => x.IsChangePlanCard == true).Count();
                    if (numberOfChangePlanCards == maxNumberAllowedInChangePlan)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouExceedsMaxNumberOfChangePlanCards].Result;
                        return response;
                    }
                }
                var card = db.Cards.Where(x => x.Id == request.Id).FirstOrDefault();

                if (card == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.CardNotFound].Result;
                    return response;
                }

                var digitalServicesForCardsList = card.CardDetails.SelectMany(x => x.DigitalServicesForCards);
                var offersForCardsList = card.CardDetails.SelectMany(x => x.OffersForCards);
                db.DigitalServicesForCards.RemoveRange(digitalServicesForCardsList);
                db.OffersForCards.RemoveRange(offersForCardsList);
                db.CardDetails.RemoveRange(card.CardDetails);
                if (!request.IsWebHomePageCards)
                   db.CardsOrdering.Remove(card.CardsOrdering.Where(x => x.SubCategories.Name == HomePageCardsSub).FirstOrDefault());
                
                if (!request.IsChangePlanCards)
                   db.CardsOrdering.Remove(card.CardsOrdering.Where(x => x.SubCategories.Name == ChangePlanCardsSub).FirstOrDefault());

                db.SaveChanges();

                card.BrandId = request.BrandId;
                card.CardShapId = request.CardShapeId;
                card.IsWebHomePageCard = request.IsWebHomePageCards;
                card.IsChangePlanCard = request.IsChangePlanCards;
                card.IsHidden = request.IsHidden;
                card.ChannelId = request.ChannelId;

               
                card.CardDetails = request.CardDetailList.Select(a => new CardDetails()
                {
                    ServiceIds = a.ServiceIds,
                    CTA = a.CTA,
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
                    DiscountedPrice = a.DiscountedPrice,
                    DiscountedAmount = a.DiscountedAmount,
                    DiscountedPercent = a.DiscountedPercent,
                    OffersForCards = a.Offers != null && a.Offers.Count() > 0 ? a.Offers.Select(w => new OffersForCards() { OfferDetail = w }).ToList() : null,
                    DigitalServicesForCards = a.DigitalServices != null && a.DigitalServices.Count() > 0 ? a.DigitalServices.Select(t => new DigitalServicesForCards() { DigitalServiceId = t }).ToList() : null,

                }).ToList();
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
                    SubCategories homeCardSub = db.SubCategories.Where(x => x.Name == HomePageCardsSub).FirstOrDefault();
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
                    SubCategories changePlansCardSub = db.SubCategories.Where(x => x.Name == ChangePlanCardsSub).FirstOrDefault();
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

                card.CardsOrdering.Where(x => x.IsDeleted).ForEach(x => x.DeletionDate = null);
                card.CardsOrdering.Where(x => x.IsDeleted).ForEach(x => x.IsDeleted = false);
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

                SubCategories changePlanSub = db.SubCategories.Where(x => x.Name == ChangePlanCardsSub && x.BrandId == brandId).FirstOrDefault();
                int maxNumberAllowedInChangePlan = channelId ==(int)Channels.Web ? changePlanSub.NumberOfCardsForWeb : changePlanSub.NumberOfCardsForApp;

                response.Cards = changePlanSub
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden && x.Cards.IsChangePlanCard && x.Cards.BrandId == brandId).OrderBy(x => x.Order)
                    .Take(maxNumberAllowedInChangePlan)
                    .Select(x => new Card()
                    {
                        Id = x.Id,
                        CardShapeId = x.Cards.CardShapId,
                        Shape=x.Cards.CardShapes.Shape,
                        IsHidden = x.IsHidden,
                        Order=x.Order,
                        CardList = x.Cards.CardDetails.Select(q => new CardDetail()
                        {
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue ? q.DiscountedPercent : null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = String.IsNullOrEmpty(q.CTA) ? null : q.CTA,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize.Size,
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
                SubCategories home =  db.SubCategories.Where(x => x.Name == HomePageCardsSub && x.BrandId == brandId).FirstOrDefault();
                int webHomePageCardsNumber = home.NumberOfCardsForWeb;

                response.Cards = home
                    .CardsOrdering.Where(x => !x.IsDeleted && !x.IsHidden && x.Cards.IsWebHomePageCard && x.Cards.BrandId == brandId).OrderBy(x => x.Order)
                    .Take(webHomePageCardsNumber)
                    .Select(x => new Card()
                    {
                        Id = x.Id,
                        Order = x.Order,
                        CardShapeId = x.Cards.CardShapId,
                        Shape = x.Cards.CardShapes.Shape,
                        CardList = x.Cards.CardDetails.Where(b => !b.IsDeleted && !b.IsHidden).OrderBy(v=>v.Order).Select(q => new CardDetail()
                        {
                            
                            DiscountedAmount = q.DiscountedAmount.HasValue ? q.DiscountedAmount : null,
                            DiscountedPercent = q.DiscountedPercent.HasValue? q.DiscountedPercent:null,
                            DiscountedPrice = q.DiscountedPrice.HasValue ? q.DiscountedPrice : null,
                            CardTypeId = q.CardTypeId,
                            CardType = string.IsNullOrEmpty(q.CardTypes.Type) ? null : q.CardTypes.Type,
                            CTA = String.IsNullOrEmpty(q.CTA) ? null : q.CTA,
                            eSIM = q.IsEsim.HasValue ? q.IsEsim.Value : (bool?)null,
                            SubscriptionPerid = q.SubscriptionPeriod.HasValue ? q.SubscriptionPeriod : null,
                            Vanity = q.Vanity.HasValue ? q.Vanity.Value : default,
                            Description1 = !string.IsNullOrEmpty(q.Description1) ? q.Description1 : null,
                            Description2 = !string.IsNullOrEmpty(q.Description2) ? q.Description1 : null,
                            GBs = q.GBs.HasValue ? q.GBs : null,
                            ImageSize = q.ImageSize.Size,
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
        /// <param name="chennel">Web or App</param>
        /// <param name="system">SupportTool or SelfCare</param>
        public static StoreFrontTreeResponse GetStoreFrontTree(int brandId)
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
            int channelId = permissionAndChannel.Item1 == LP.StoreFront.Core.DataContract.Channels.Web.ToString() ? (int)LP.StoreFront.Core.DataContract.Channels.Web : (int)LP.StoreFront.Core.DataContract.Channels.App;

            using (SFEntities db = new SFEntities())
            {
                var result = db.Database.SqlQuery<StoreFrontTree_Result2>("exec StoreFrontTree @ChannelId,@BrandId,@IsSupportTool WITH RECOMPILE ", new SqlParameter("ChannelId", channelId), new SqlParameter("BrandId", brandId), new SqlParameter("IsSupportTool", isSupportTool)).ToList();

                response.List = result.Where(x => x.IsMain.HasValue && x.IsMain.Value).Select(x => new Tree.MainCategory()
                {
                    Id = x.Main_Id.Value,
                    Name = x.Main_Name,
                    BrandId = x.Main_BrandId.Value,
                    DeeplLink = x.Main_DeepLink,
                    DisplayInStoreFront = x.Main_DisplayInStoreFront.Value,
                    Order = x.Main_Order.Value,
                    IsHidden = x.Main_IsHidden.Value,
                    DeletionDate = x.Main_DeletionDate,
                    IsDeleted = x.Main_IsDeleted.Value,
                    SubCategoryList = result.Where(v => v.IsSub.HasValue && v.IsSub.Value && v.Sub_MainCategoryId.HasValue && v.Sub_MainCategoryId.Value == x.Main_Id.Value).Select(y => new Tree.SubCategory()
                    {
                        Id = y.Sub_Id.Value,
                        CTA = y.Sub_CTA,
                        IsCTAEnabled = y.Sub_IsCTAEnabled.Value,
                        DisplayInStoreFront = y.Sub_DisplayInStoreFront.Value,
                        BrandId = y.Sub_BrandId.Value,
                        DeletionDate = y.Sub_DeletionDate,
                        Description = y.Sub_Description,
                        IsDeleted = y.Sub_IsDeleted.Value,
                        IsHidden = y.Sub_IsHidden.Value,
                        Name = y.Sub_Name,
                        NumberOfCardsForApp = y.Sub_NumberOfCardsForApp.Value,
                        NumberOfCardsForWeb = y.Sub_NumberOfCardsForWeb.Value,
                        Order = y.Sub_Order.HasValue ? y.Sub_Order.Value : 0,
                        Cards = result
                        .Where(r => r.IsCard.HasValue && r.IsCard.Value && r.Card_Id.HasValue
                        && r.Card_SubCategoryId.HasValue && y.Sub_Id.HasValue && r.Card_SubCategoryId.Value == y.Sub_Id.Value)
                        .Select(a => new Tree.Cards()
                        {
                            Id = a.Card_Id.HasValue ? a.Card_Id.Value : 0,
                            CardShapeId = a.Card_ShapId.HasValue ? a.Card_ShapId.Value : 0,
                            CardShape = !String.IsNullOrEmpty(a.Card_Shape) ? a.Card_Shape : null,
                            Order = a.Card_Order.HasValue ? a.Card_Order.Value : 0,
                            IsHidden = a.Card_IsHidden.HasValue ? a.Card_IsHidden.Value : false,
                            IsDeleted = a.Card_IsDeleted.HasValue ? a.Card_IsDeleted.Value : false,
                            DeletionDate = a.Card_DeletionDate.HasValue ? a.Card_DeletionDate.Value : DateTime.Now,

                            CardList = result.Where(b => b.IsDetail.HasValue && b.IsDetail.Value
                            && b.Detail_Id.HasValue && b.Detail_CardId.Value == a.Card_Id.Value).Select(q => new Tree.CardDetail()
                            {
                                Id = q.Detail_Id.HasValue ? q.Detail_Id.Value : 0,
                                Type = string.IsNullOrEmpty(q.Detail_CardType) ? null : q.Detail_CardType,
                                WebImage = q.Detail_IsWebImage.HasValue ? q.Detail_IsWebImage.Value : (bool?)null,
                                CTA = q.Detail_CTA,
                                CardTypeId = q.Detail_CardTypeId.HasValue ? q.Detail_CardTypeId.Value : 0,
                                eSIM = q.Detail_IsEsim.HasValue ? q.Detail_IsEsim.Value : (bool?)null,
                                SubscriptionPerid = q.Detail_SubscriptionPeriod.HasValue ? q.Detail_SubscriptionPeriod : default,
                                Vanity = q.Detail_Vanity.HasValue ? q.Detail_Vanity.Value : default,
                                Description1 = q.Detail_Description1,
                                Description2 = q.Detail_Description2,
                                GBs = q.Detail_GBs.HasValue ? q.Detail_GBs : null,
                                ImageSizeId = q.Detail_ImageSizeId.HasValue ? q.Detail_ImageSizeId.Value : (int?)null,
                                ImageSize = string.IsNullOrEmpty(q.Detail_ImageSize)? null : q.Detail_ImageSize,
                                Minutes = q.Detail_Minutes.HasValue ? q.Detail_Minutes : null,
                                Number = q.Detail_Number,
                                Order = q.Detail_Order.HasValue ? q.Detail_Order.Value : default,
                                IsWebImage = q.Detail_IsWebImage.HasValue && q.Detail_IsWebImage.Value,
                                PackCode = q.Detail_PackCode,
                                PlanName = q.Detail_PlanName,
                                Title = q.Detail_Title,
                                ProductCode = q.Detail_ProductCode.HasValue ? q.Detail_ProductCode.Value : default,
                                PlanType = q.Detail_PlanType,
                                ServiceIds = q.Detail_ServiceIds,
                                Price = q.Detail_Price.HasValue ? q.Detail_Price.Value : (decimal?)null,
                                Offers = result.Where(n => n.IsOffer.HasValue && n.IsOffer.Value && n.Offer_CardDetailId == q.Detail_Id).Select(m => m.Offer).ToList(),
                                DigitalServices = result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service_Id.Value).ToList(),
                                NameListForDigitalServices = result.Where(n => n.IsService.HasValue && n.IsService.Value && n.Service_CardDetailId == q.Detail_Id).Select(m => m.Service).ToList(),
                            }).ToList()

                        }).ToList()
                    }).ToList()
                }).ToList();

                var main = db.MainCategories.Where(x => x.BrandId == brandId);
                //if (!isSupportTool)
                //    main = main.Where(x => !x.IsDeleted && !x.IsHidden && x.DisplayInStoreFront);
                #region one statement
                //var a= db.MainCategories.Where(x => x.BrandId == brandId).OrderBy(x => x.Order).Select(x => new Tree.MainCategory()
                //{
                //    Id = x.Id,
                //    Name = x.Name,
                //    BrandId = x.BrandId,
                //    DeeplLink = x.DeepLink,
                //    DisplayInStoreFront = x.DisplayInStoreFront,
                //    Order = x.Order,
                //    IsHidden = x.IsHidden,
                //    DeletionDate = x.DeletionDate,
                //    IsDeleted = x.IsDeleted,
                //    SubCategoryList = x.SubCategoryOrdering.OrderBy(e => e.Order).Select(y => new Tree.SubCategory()
                //    {
                //        Id = y.Id,
                //        CTA = y.SubCategories.CTA,
                //        IsCTAEnabled = y.SubCategories.IsCTAEnabled,
                //        DisplayInStoreFront = y.SubCategories.DisplayInStoreFront,
                //        BrandId = y.SubCategories.BrandId,
                //        DeletionDate = y.SubCategories.DeletionDate,
                //        Description = y.SubCategories.Description,
                //        IsDeleted = y.SubCategories.IsDeleted,
                //        IsHidden = y.SubCategories.IsHidden,
                //        Name = y.SubCategories.Name,
                //        NumberOfCardsForApp = y.SubCategories.NumberOfCardsForApp,
                //        NumberOfCardsForWeb = y.SubCategories.NumberOfCardsForWeb,

                //        Cards = y.SubCategories.CardsOrdering.Where(r => r.IsDeleted == false)
                //        .Select(ra => new Tree.Cards()
                //        {
                //            Id = ra.Id,
                //            CardShapeId = ra.Cards.CardShapId,
                //            Order = ra.Order,
                //            IsHidden = ra.Cards.IsHidden,
                //            IsDeleted = ra.IsDeleted,
                //            DeletionDate = ra.DeletionDate.HasValue ? ra.DeletionDate.Value : DateTime.MinValue,
                //            CardList = ra.Cards.CardDetails.Select(q => new Tree.CardDetail()
                //            {
                //                WebImage = q.IsWebImage.Value,
                //                CTA = q.CTA,
                //                CardTypeId = q.CardTypeId,
                //                eSIM = q.IsEsim.Value,
                //                SubscriptionPerid = q.SubscriptionPeriod,
                //                Vanity = q.Vanity.Value,
                //                Description1 = q.Description1,
                //                Description2 = q.Description2,
                //                GBs = q.GBs,
                //                ImageSizeId = q.ImageSizeId,
                //                Minutes = q.Minutes,
                //                Number = q.Number,
                //                Order = q.Order.Value,
                //                IsWebImage = q.IsWebImage.Value,
                //                PackCode = q.PackCode,
                //                PlanName = q.PlanName,
                //                Title = q.Title,
                //                ProductCode = q.ProductCode.Value,
                //                PlanType = q.PlanType,
                //                ServiceIds = q.ServiceIds,
                //                Price = q.Price.Value,
                //               // DigitalServices = q.DigitalServicesForCards.Select(f => f.DigitalServiceId).AsQueryable(),
                //            }).AsQueryable().Take(y.SubCategories.NumberOfCardsForApp)

                //        }).AsQueryable()
                //    }).AsQueryable()
                //}).AsQueryable();

                //var b = a.ToList();
                //var sublist= db.SubCategoryOrdering.Where(x=>a.Select(b=>b.SubCategoryList.Select(v=>v.Id).Any(n=>x.SubCategoryId)))
                //a =a.Select(v=>v.SubCategoryList.Select(n=>n.Cards.ForEach(v=>v.ta)))
                #endregion
                #region

                //List<Tree.MainCategory> mainCategoryList = new List<Tree.MainCategory>();

                //foreach (var mainCategoryData in main.OrderBy(x => x.Order))
                //{
                //    Tree.MainCategory mainCategory = new Tree.MainCategory();
                //    mainCategory.Id = mainCategoryData.Id;
                //    mainCategory.Name = mainCategoryData.Name;
                //    mainCategory.BrandId = mainCategoryData.BrandId;
                //    mainCategory.DeeplLink = mainCategoryData.DeepLink;
                //    mainCategory.DisplayInStoreFront = mainCategoryData.DisplayInStoreFront;
                //    mainCategory.Order = mainCategoryData.Order;
                //    mainCategory.IsHidden = mainCategoryData.IsHidden;
                //    mainCategory.DeletionDate = mainCategoryData.DeletionDate;
                //    mainCategory.IsDeleted = mainCategoryData.IsDeleted;

                //    List<Tree.SubCategory> subCategoryList = new List<Tree.SubCategory>();

                //    var subCategoryOrderingData = mainCategoryData.SubCategoryOrdering
                //        .Where(x =>
                //         !isSupportTool ? !x.IsHidden && !x.IsDeleted && (x.SubCategories.BrandId == brandId || x.SubCategories.BrandId == (int)LP.StoreFront.Core.DataContract.Brands.Both) : x.SubCategories.BrandId == brandId || x.SubCategories.BrandId == (int)LP.StoreFront.Core.DataContract.Brands.Both
                //        );
                //    foreach (var subCategoryData in subCategoryOrderingData)
                //    {
                //        Tree.SubCategory subCategory = new Tree.SubCategory();
                //        subCategory.Id = subCategoryData.SubCategoryId;
                //        subCategory.CTA = subCategoryData.SubCategories.CTA;
                //        subCategory.IsCTAEnabled = subCategoryData.SubCategories.IsCTAEnabled;
                //        subCategory.DisplayInStoreFront = subCategoryData.SubCategories.DisplayInStoreFront;
                //        subCategory.BrandId = subCategoryData.SubCategories.BrandId;
                //        subCategory.DeletionDate = subCategoryData.SubCategories.DeletionDate;
                //        subCategory.Description = subCategoryData.SubCategories.Description;
                //        subCategory.IsDeleted = subCategoryData.SubCategories.IsDeleted;
                //        subCategory.IsHidden = subCategoryData.SubCategories.IsHidden;
                //        subCategory.Name = subCategoryData.SubCategories.Name;
                //        subCategory.Order = subCategoryData.Order;
                //        subCategory.NumberOfCardsForApp = subCategoryData.SubCategories.NumberOfCardsForApp;
                //        subCategory.NumberOfCardsForWeb = subCategoryData.SubCategories.NumberOfCardsForWeb;

                //        int numberOfCards = !isSupportTool && channelId == (int)LP.StoreFront.Core.DataContract.Channels.Web ? subCategory.NumberOfCardsForWeb : subCategory.NumberOfCardsForApp;

                //        List<Tree.Cards> cardList = new List<Tree.Cards>();

                //        var subCategoriesData = subCategoryData.SubCategories.CardsOrdering
                //            .Where(x =>
                //                                    x.Cards.ChannelId == (int)Channels.Both ? x.Cards.ChannelId == (int)Channels.Both || x.Cards.ChannelId == (int)Channels.App || x.Cards.ChannelId == (int)Channels.Web : x.Cards.ChannelId == channelId
                //            &&
                //         !isSupportTool ? !x.Cards.IsHidden && !x.IsDeleted && x.Cards.BrandId == brandId : (!x.Cards.IsHidden || x.Cards.IsHidden) && (!x.IsDeleted || x.IsDeleted) && (x.Cards.ChannelId == (int)Channels.Both ? x.Cards.ChannelId == (int)Channels.Both || x.Cards.ChannelId == (int)Channels.App || x.Cards.ChannelId == (int)Channels.Web : x.Cards.ChannelId == channelId
                //            )
                //            ).OrderBy(m => m.Order).Take(numberOfCards);

                //        foreach (var cardData in subCategoriesData)
                //        {
                //            Tree.Cards card = new Tree.Cards();

                //            card.Id = cardData.Id;
                //            card.CardShapeId = cardData.Cards.CardShapId;
                //            card.CardShape = cardData.Cards.CardShapes.Shape;
                //            card.Order = cardData.Order;
                //            card.IsHidden = cardData.Cards.IsHidden;
                //            card.IsDeleted = cardData.IsDeleted;
                //            card.ChannelId = cardData.Cards.ChannelId;

                //            card.DeletionDate = cardData.DeletionDate.HasValue ? cardData.DeletionDate.Value : DateTime.MinValue;
                //            card.CardList = cardData.Cards.CardDetails
                //                .Where(v => !isSupportTool ? !v.IsHidden && !v.IsDeleted : (v.IsHidden == false || v.IsHidden == true) && (v.IsDeleted == false || v.IsDeleted == true)

                //                )
                //                .Select(q => new Tree.CardDetail()
                //                {
                //                    Id = q.Id,
                //                    WebImage = q.IsWebImage.Value,
                //                    CTA = q.CTA,
                //                    CardTypeId = q.CardTypeId,
                //                    eSIM = q.IsEsim.Value,
                //                    SubscriptionPerid = q.SubscriptionPeriod,
                //                    Vanity = q.Vanity.Value,
                //                    Description1 = String.IsNullOrEmpty(q.Description1) ? null : q.Description1,
                //                    Description2 = String.IsNullOrEmpty(q.Description2) ? null : q.Description2,
                //                    GBs = q.GBs,
                //                    ImageSizeId = q.ImageSizeId,
                //                    ImageSize = q.ImageSize == null ? null : q.ImageSize.Size,
                //                    Minutes = q.Minutes,
                //                    Number = String.IsNullOrEmpty(q.Number) ? null : q.Number,
                //                    Order = q.Order.Value,
                //                    IsWebImage = q.IsWebImage.Value,
                //                    PackCode = q.PackCode,
                //                    PlanName = String.IsNullOrEmpty(q.PlanName) ? null : q.PlanName,
                //                    Title = String.IsNullOrEmpty(q.Title) ? null : q.Title,
                //                    ProductCode = q.ProductCode.Value,
                //                    PlanType = String.IsNullOrEmpty(q.PlanType) ? null : q.PlanType,
                //                    ServiceIds = q.ServiceIds,
                //                    Price = q.Price,
                //                    Type = q.CardTypes.Type,
                //                    DigitalServices = q.DigitalServicesForCards.Select(f => f.DigitalServiceId).ToList(),
                //                    Offers = q.OffersForCards.Select(c => c.OfferDetail).ToList(),
                //                    NameListForDigitalServices = q.DigitalServicesForCards.Select(f => f.DigitalServices.Service).ToList()
                //                }).ToList();
                //            cardList.Add(card);
                //        }
                //        subCategory.Cards = cardList;
                //        subCategoryList.Add(subCategory);
                //    }
                //    mainCategory.SubCategoryList = subCategoryList;

                //    mainCategoryList.Add(mainCategory);
                //}

                //response.List = mainCategoryList;
                #endregion



            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
        #endregion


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
                    BrandId = x.BrandId,
                    ChaneelId = x.BrandId,
                    Key = x.Key,
                    Value = x.Value,
                }).ToList();
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }




    }
}