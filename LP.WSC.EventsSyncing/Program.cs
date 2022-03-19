using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Vertica.Data.VerticaClient;
using LP.WSC.Core;
using LP.WSC.DataAccess;

namespace LP.WSC.EventsSyncing
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Sync.Sync_DWH_Events();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something Went Wrong while Sync_DWH_Events -- " + ex.Message);
                throw ex;
            }
        }
    }

    class Sync
    {
        internal static void Sync_DWH_Events()
        {
            List<DataAccess.DWH_Events> DWH_Events = Get_DWH_Events();
            List<int> PO_Services = GetPOServices();

            if (DWH_Events != null && DWH_Events.Count() > 0)
            {

                //List<DataAccess.DWH_Events> DWH_Events_Plans_Excluded = DWH_Events.Where(e => !PO_Services.Contains(e.dev_event_id)).ToList();

                using (WSCEntities db = new WSCEntities())
                {
                    List<DataAccess.DWH_Events> SC_Events = db.DWH_Events.ToList();

                    foreach (DataAccess.DWH_Events eventcharge in DWH_Events)
                    {
                        DataAccess.DWH_Events SC_Event = SC_Events.Where(e => e.dev_event_id == eventcharge.dev_event_id).FirstOrDefault();
                        if (SC_Event != null && SC_Event.dev_event_id != 0) //Existing 
                        {
                            SC_Event.dev_price = eventcharge.dev_price;
                            SC_Event.dev_category_6 = eventcharge.dev_category_6;
                            SC_Event.IncludedInPaymentHistory = PO_Services.Contains(eventcharge.dev_event_id) ? false : true;
                        }
                        else //New 
                        {
                            eventcharge.IncludedInPaymentHistory = PO_Services.Contains(eventcharge.dev_event_id) ? false : true;
                            SC_Events.Add(eventcharge);
                        }
                    }
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something Went Wrong while saving changes to SC DB -- " + ex.Message);
                        throw ex;
                    }
                }
            }
        }

        static List<int> GetPOServices()
        {
            try
            {
                Core.POPlanServices.PlanServiceClient client = new Core.POPlanServices.PlanServiceClient();
                return client.GetServices(new Core.POPlanServices.ServiceRequest
                {
                    ServiceChargingType = new List<Core.POPlanServices.eServiceChargingType> {
                    { Core.POPlanServices.eServiceChargingType.Booster },
                    { Core.POPlanServices.eServiceChargingType.RenewableBundle },
                    { Core.POPlanServices.eServiceChargingType.NonRenewableBundle }
                }
                }).Where(e => e.EventId != 0).Select(s => s.EventId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something Went Wrong while GetPOServices -- " + ex.Message);
                throw ex;
            }
        }

        static List<DataAccess.DWH_Events> Get_DWH_Events()
        {
            List<DataAccess.DWH_Events> DWH_Events = new List<DataAccess.DWH_Events>();

            try
            {
                VerticaConnection DWHConnection = new VerticaConnection();
                DWHConnection.ConnectionString = ConfigurationManager.AppSettings["DWH_ConnectionString"];

                DWHConnection.Open();

                VerticaCommand command = DWHConnection.CreateCommand();
                command.CommandText = "SELECT * FROM public.frnd_stg_dim_event ";
                VerticaDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DWH_Events.Add(
                            new DataAccess.DWH_Events
                            {
                                dev_event_id = int.Parse(reader[0].ToString()),
                                dev_price = decimal.Parse(reader[1].ToString()),
                                dev_event_name = reader[2].ToString(),
                                //dev_conversion = decimal.Parse(reader[3].ToString()),
                                dev_event_desc = reader[4].ToString(),
                                dev_event_type = reader[7].ToString(),
                                dev_bundle_type = reader[12].ToString(),
                                dev_event_subtype = reader[13].ToString(),
                                dev_category_1 = reader[15].ToString(),
                                dev_category_2 = reader[16].ToString(),
                                dev_category_3 = reader[17].ToString(),
                                dev_category_4 = reader[18].ToString(),
                                dev_category_5 = reader[19].ToString(),
                                dev_category_6 = reader[20].ToString()
                            });
                    }
                }

                reader.Close();

                DWHConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something Went Wrong while Get_DWH_Events -- " + ex.Message);
                throw ex;
            };

            return DWH_Events;
        }
    }
}
