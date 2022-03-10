using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.NBO.GetReservationByBookedNumberID
{
  [ServiceContract]
    public interface ISCGetReservationByBookedNumberID
    {
        [OperationContract]
      ReservationByBookedNumberID GetReservationByBookedNumberID(int bookedNumberID);

    }
}


