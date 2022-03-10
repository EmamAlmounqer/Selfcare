
using System.ServiceModel;
using RemindersSchedulerServices.SCGetAllWorkFlowTransactions;
using RemindersSchedulerServices.SCGetReservationByBookedNumberID;
using RemindersSchedulerServices.SCUpdateWFTransactionsStatus;

namespace RemindersSchedulerServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface INumberBookingProxy
    {
        [OperationContract]
        ReservationByBookedNumberID GetReservationByBookedNumberID(int bookedNumber_ID);
        [OperationContract]
        WorkFlowTransactionsResponse GetAllFlowTransactionses(int numberOfRecord);
        [OperationContract]
        booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status);


        // TODO: Add your service operations here
    }

}
