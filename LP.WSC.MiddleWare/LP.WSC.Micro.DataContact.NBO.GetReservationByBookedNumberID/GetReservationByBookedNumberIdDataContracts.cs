using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContact.NBO.GetReservationByBookedNumberID
{
    [Serializable]
    [DataContract]
    public class ReservationByBookedNumberID : ReturnResponse
    {
        [DataMember]
        public int UserBookedNumberId { get; set; }
        [DataMember]
        public string BookedNumber { get; set; }
        [DataMember]
        public Nullable<int> Salutation { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string IDNumber { get; set; }
        [DataMember]
        public Nullable<int> IDType { get; set; }
        [DataMember]
        public string CurrentMSISDN { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Aaddress { get; set; }
        [DataMember]
        public Nullable<int> City { get; set; }
        [DataMember]
        public Nullable<int> ReservationStatus { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ReservationTime { get; set; }
        [DataMember]
        public Nullable<int> BookingStatus { get; set; }
        [DataMember]
        public string NumberBookingCode { get; set; }
        [DataMember]
        public Nullable<int> VanityLevelId { get; set; }
        [DataMember]
        public Nullable<System.DateTime> BookingExpiryDate { get; set; }
        [DataMember]
        public string Language { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ExtendReservationTime { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CommitReservationTime { get; set; }
        [DataMember]
        public Nullable<int> Nationality { get; set; }
        [DataMember]
        public Nullable<int> Province { get; set; }
        [DataMember]
        public string UserIP { get; set; }
        [DataMember]
        public Nullable<int> PaymentTransactionId { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CancelReservationTime { get; set; }
        [DataMember]
        public Nullable<System.DateTime> RedemptionTime { get; set; }
        [DataMember]
        public string CancellationUser { get; set; }
        [DataMember]
        public string CancellationReason { get; set; }
        [DataMember]
        public string RedeemBy { get; set; }
        [DataMember]
        public Nullable<int> RedemptionChannel { get; set; }
        [DataMember]
        public Nullable<System.DateTime> TerminationTime { get; set; }
        [DataMember]
        public string ExpectedSubscriptionType { get; set; }

    }
}
