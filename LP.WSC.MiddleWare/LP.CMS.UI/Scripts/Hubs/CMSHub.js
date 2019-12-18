$.connection.cMSHub.client.notifyNewLogin = function (loggerName) {
    //cmsAlertify.signalRLog(String.format(JSDict.others.NewLogger, loggerName));
}
//$.connection.cMSHub.client.notifyNewBook = function (snum, tripId, tckt, pinfo, refrnc) {
//    if ($('#TripID').length > 0 && $('#TripID').val() == tripId) {
//        var seatContainer = $('#Seat' + snum);
//        seatContainer.removeClass('tempbookedSeat').addClass('bookedSeat').attr('title', 'مقعد محجوز');
//        seatContainer.attr('tckt', tckt);
//        if (pinfo != '') seatContainer.attr('pinfo', pinfo);
//        if (refrnc != '') seatContainer.attr('ref', refrnc);
//        cmsAlertify.signalRLog('تم حجز المقعد رقم ' + snum);
//    }
//}
//$.connection.cMSHub.client.notifyOpenRequestTrip = function (date, time) {
//    if (typeof window['PassengerLayoutReference'] != 'object') {
//        cmsAlertify.signalRLog('تم طلب فتح رحلة جديدة في ' + date + ' - ' + time);
//        if (typeof window['RecentBusTripsWedgit'] == 'object') {
//            RecentBusTripsWedgit.loadGrid2();
//        } if (typeof window['recentBusTrips'] == 'object') {
//            recentBusTrips.loadGrid2();
//        }
//    }
//}
//$.connection.cMSHub.client.notifyResponseOpenTrip = function () {
//    if (typeof window['RecentBusTripsWedgit'] == 'object') {
//        RecentBusTripsWedgit.loadGrid2();
//    } if (typeof window['recentBusTrips'] == 'object') {
//        recentBusTrips.loadGrid2();
//    }
//}
//$.connection.cMSHub.client.notifySellSeatTicket = function () {
//    if (typeof window['recentBusTrips'] == 'object' && $('#PassengerLayoutReference').length > 0) {
//        recentBusTrips.loadGrid3();
//        cmsAlertify.signalRLog('تم عرض تذكرة للبيع');
//    }
//}
//$.connection.cMSHub.client.notifyBuySeatTicket = function (tckt) {
//    if (typeof window['recentBusTrips'] == 'object' && $('#PassengerLayoutReference').length > 0) {
//        recentBusTrips.loadGrid2(); recentBusTrips.loadGrid3();
//        cmsAlertify.signalRLog('تم شراء تذكرة رقم ' + tckt);
//    }
//}