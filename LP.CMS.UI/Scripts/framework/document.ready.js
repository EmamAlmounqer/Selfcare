$(document).ready(function () {
    //prevent back and forward => :
    //history.pushState(null, null, $(location).attr('href'));
    //window.addEventListener('popstate', function () {
    //    history.pushState(null, null, $(location).attr('href'));
    //});
    eKendo.form.bindKeydownEventForWindow();
    kendo.culture(CurrentCulture);//CurrentCulture is global variable set in layout.cshtml file
    ConfigureAJAXSetup();//loading mask on requests start
    initializeSpineSignalRHubs();
    //GetClientTimeZoneInfo();
});
function ConfigureAJAXSetup() {
    $.ajaxSetup({
        cache: false,
        beforeSend: function (e, req) {
            //to avoid show ajax loading in the following requests:
            var matchCount = req.url.indexOf('signalr') + req.url.indexOf('/Login/DoLogin');
            if (matchCount == -2) {
                if (isNaN(cmsTools.numberOfAjaxes)) cmsTools.numberOfAjaxes = 0;
                cmsTabs.showLoadingMask();
                cmsTools.numberOfAjaxes++;
            }
        },
        complete: function (e, result) {
            cmsTools.numberOfAjaxes--;
            if (cmsTools.numberOfAjaxes <= 0 || isNaN(cmsTools.numberOfAjaxes)) {
                cmsTools.numberOfAjaxes = 0;
                cmsTabs.hideLoadingMask();
            }
        },
        statusCode: {
            9991: function (data1, data2) {
            }
        }
    });
}
function alert(message) { cmsAlertify.alert(message); }
function initializeSpineSignalRHubs() {
    //return;
    $.connection.hub.stateChanged(function (change) {
        if (change.newState === $.signalR.connectionState.reconnecting) {
            eKendo.setConnectionLedColor('yellow');
        }
        else if (change.newState === $.signalR.connectionState.connected) {
            eKendo.setConnectionLedColor('green');
            $.connection.cMSHub.server.notifyNewLogin(cmsTools.readCookie('cmsUserName'));
        }
        else if (change.newState === $.signalR.connectionState.connecting) {
            eKendo.setConnectionLedColor('blue');
        }
        else if (change.newState === $.signalR.connectionState.disconnected) {
            eKendo.setConnectionLedColor('red');
            if (cmsLayout.isSessionExpired == false) {
                setTimeout(function () {
                    $.connection.hub.start();
                }, 5000);
            }
        }
    });
    //initialize SignalR Hub
    $.connection.hub.error(function (error) { console.log('SignalR error: ' + error); $.connection.hub.start(); });
    //Finally...start hub connection
    $.connection.hub.start();
    //You can turn logging on client side to see all incoming calls from server to client.
    //$.connection.hub.logging = true;
}
function GetClientTimeZoneInfo() {
    var currentDate = new Date().toString();
    var daylightName = currentDate.indexOf('(') > -1 ? currentDate.match(/\([^\)]+\)/)[0].replace('(', '').replace(')', '') : '';
    if (daylightName == '') {
        var resultArray = [];
        var currentYear = new Date().getFullYear();
        for (var i = 0; i < 21; i++) {
            currentYear--;
            getDaysTimeZoneOffset(new Date(currentYear, 1, 1, 0, 0, 0, 0), resultArray, 0);
        }
        currentYear = new Date().getFullYear();
        for (var i = 0; i < 21; i++) {
            getDaysTimeZoneOffset(new Date(currentYear, 1, 1, 0, 0, 0, 0), resultArray, 0);
            currentYear++;
        } document.cookie = 'DaysTimeZoneOffset=' + JSON.stringify(resultArray) + ';';
    } document.cookie = 'ClientTimeZoneName=' + daylightName + ';';
}
function getDaysTimeZoneOffset(date, resultArray, dayOffset) {
    var dayOfYear = 0;
    for (var i = 0; i < 12; i++) {
        var r = date.getDaysInMonth(i);
        $.each(r, function (k, v) {
            dayOfYear++;
            var currentOffset = (v.getTimezoneOffset() * -1);
            if (dayOffset !== currentOffset) {
                resultArray.push({ y: v.getFullYear(), d: dayOfYear, o: currentOffset });
                dayOffset = currentOffset;
            }
        });
    }
}