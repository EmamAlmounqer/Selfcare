using CallDeliveryAPIs.CarryDataContracts;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallDeliveryAPIs
{
    public class _Province
    {
        private string key_Province = System.Configuration.ConfigurationManager.AppSettings["key_Province"];
        private string URL_Province = System.Configuration.ConfigurationManager.AppSettings["URL_Province"];
        private bool Switch_Between_Courier = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["Switch_Between_Courier"]);


        private bool StcAllowedCOD = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["StcAllowedCOD"]);



        public int GetProvinceID(string lat, string lng, bool COD)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                ProvinceObject oProvinceObject = new ProvinceObject();
                var url = URL_Province + "latlng=" + lat + "," + lng + "&" + "key=" + key_Province;
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await GetRequest(url);
                    return msg;
                });
                oProvinceObject = JsonConvert.DeserializeObject<ProvinceObject>(response.Result);
                if (oProvinceObject.status.ToUpper() == "OK")
                {
                    string shortname = string.Empty;
                    string localityname = string.Empty;
                    string Country = string.Empty;
                    foreach (var item in oProvinceObject.results)
                    {

                        var address = item.address_components.FirstOrDefault(z => z.short_name.ToLower().Contains("al ain"));
                        if (address == null)
                        {
                            var address_components = item.address_components.FirstOrDefault(z => z.types.Contains("administrative_area_level_1"));
                            var locality_components = item.address_components.FirstOrDefault(z => z.types.Contains("locality"));
                            var Country_components = item.address_components.FirstOrDefault(z => z.types.Contains("country"));
                            if (address_components != null)
                                shortname = address_components.short_name;
                            if (locality_components != null)
                                localityname = locality_components.short_name;
                            if (Country_components != null)
                                Country = Country_components.short_name;
                            break;
                        }

                        else
                        {
                            shortname = address.short_name;
                            break;
                        }
                    }
                    if (Switch_Between_Courier == true)
                    {
                        string LaseDeliverydoneby = db.DeliveryLookUPs.FirstOrDefault(x => x.Key == "LastDeliveryDoneBy").Value;
                        if (LaseDeliverydoneby == CourierType.STC.ToString())
                        {
                            var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower() || p.ArabicDescription == shortname.ToLower());
                            if (Province_id != null)
                            {
                                return Province_id.Id;
                            }
                            else
                            {
                                Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == localityname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                if (Province_id != null)
                                {
                                    return Province_id.Id;
                                }
                                else
                                {
                                    Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower() || p.ArabicDescription == shortname.ToLower());
                                    if (Province_id != null)
                                    {
                                        return Province_id.Id;
                                    }
                                }
                            }
                        }
                        else
                        {
                            var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower() || p.ArabicDescription == shortname.ToLower());
                            if (Province_id != null)
                            {
                                return Province_id.Id;
                            }
                        }
                    }

                    else
                    {

                        if (StcAllowedCOD)
                        {
                            var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower() || p.ArabicDescription == shortname.ToLower());
                            if (Province_id != null)
                            {
                                return Province_id.Id;
                            }
                            else
                            {
                                Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == localityname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                if (Province_id != null)
                                {
                                    return Province_id.Id;
                                }
                                //else
                                //{
                                //    Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower());
                                //    if (Province_id != null)
                                //    {
                                //        return Province_id.Id;
                                //    }
                                //}
                            }
                        }
                        else
                        {
                            if (COD)
                            {
                                var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                if (Province_id != null)
                                {
                                    return Province_id.Id;
                                }
                                else
                                {
                                    Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == localityname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                    if (Province_id != null)
                                    {
                                        return Province_id.Id;
                                    }
                                    else
                                    {
                                        return -1;
                                    }
                                }

                            }
                            else
                            {
                                //var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower());
                                //if (Province_id != null)
                                //{
                                //    return Province_id.Id;
                                //}
                                //else
                                //{
                                var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                if (Province_id != null)
                                {
                                    return Province_id.Id;
                                }
                                else
                                {
                                    Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == localityname.ToLower() || p.ArabicDescription == shortname.ToLower());
                                    if (Province_id != null)
                                    {
                                        return Province_id.Id;
                                    }
                                    else
                                    {
                                        return -1;
                                    }
                                }
                                //}
                            }
                        }


                        //    var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower());
                        //    if (Province_id != null)
                        //    {
                        //        return Province_id.Id;
                        //    }
                        //    else
                        //    {
                        //        if (SetSTC == true)
                        //        {
                        //            Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower());
                        //            if (Province_id != null)
                        //            {
                        //                return Province_id.Id;
                        //            }
                        //        }
                        //        else
                        //        {


                        //            Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == localityname.ToLower());
                        //            if (Province_id != null)
                        //            {
                        //                return Province_id.Id;
                        //            }
                        //            else
                        //            {
                        //                Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == Country.ToLower());
                        //                if (Province_id != null)
                        //                {
                        //                    return Province_id.Id;
                        //                }
                        //            }
                        //        }
                        //    }
                    }
                }
                return -1;
            }
        }


        private async Task<string> GetRequest(string URL)
        {
            Uri geturi = new Uri(URL);
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            System.Net.Http.HttpResponseMessage responseGet = await client.GetAsync(geturi);
            string response = await responseGet.Content.ReadAsStringAsync();
            return response;
        }
    }
}
