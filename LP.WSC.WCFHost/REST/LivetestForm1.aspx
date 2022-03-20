<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LivetestForm1.aspx.cs" Inherits="LP.WSC.WCFHost.LivetestForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="jquery.min.js"></script>

    <script>

        var header;
        function Connect() {
            debugger;
            $.ajax({
                beforeSend: function (xhrObj) {
                    if ($("#Url2").val() == "xml") {
                        xhrObj.setRequestHeader("Content-Type", "text/xml");
                    }
                    else
                        xhrObj.setRequestHeader("Content-Type", "application/json");

                },
                type: 'GET',
                url: "http://localhost/TESTAPI/WSCWebAPI.svc/GetData/connect/",
                 headers: {
                    "WSCAPISessionId": header

                 },
                 error: function (XMLHttpRequest, textStatus, errorThrown) {
                     alert("Status: " + textStatus); alert("Error: " + errorThrown);
                 }

            }).success(function (xhr, data, gg) {
                $("#resp").val(gg.responseText);
                $xml = $(gg.responseText);
                if ($xml.find("Result")[0].innerText.length == 36) {
                    
                  
                    header = $xml.find("Result")[0].innerText;
                }

            });

        }

        function DisConnect() {

            $.ajax({
                beforeSend: function (xhrObj) {
                    if ($("#Url2").val() == "xml") {
                        xhrObj.setRequestHeader("Content-Type", "text/xml");
                    }
                    else
                        xhrObj.setRequestHeader("Content-Type", "application/json");

                },
                type: 'GET',
                url: "http://localhost/TESTAPI/WSCWebAPI.svc/GetData/Disconnect",
                headers: {
                    "WSCAPISessionId": header

                }

            }).success(function (xhr, data, gg) {
                $("#resp").val(gg.responseText);
                header = null;

            });

        }

        function CallService() {

            $.ajax({
                beforeSend: function (xhrObj) {

                    if ($("#Url2").val() == "xml") {
                        xhrObj.setRequestHeader("Content-Type", "text/xml");
                    }
                    else
                        xhrObj.setRequestHeader("Content-Type", "application/json");

                },
                type: 'GET',
                url: $("#Url").val(),
                headers: {
                    "WSCAPISessionId": header

                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    alert("Status: " + textStatus); alert("Error: " + errorThrown);
                }

            }).done(function (xhr, data, gg) {
                $("#resp").val(gg.responseText);
            });
        }

    </script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input id="Url" type="text" style="width: 80%" value="http://localhost/TESTAPI/WSCWebAPI.svc/GetData/login/718871441-virgin99" />
            <br />
            <input id="Url2" type="text" value="xml" />
            <button type="button" onclick="Connect()" value="StartNewSession">Connect</button>
            <button type="button" onclick="CallService()" value="Call">Call</button>
            <button type="button" onclick="DisConnect()" value="DisConnect">DisConnect</button>
            <br />
            <textarea id="resp"></textarea>

        </div>
    </form>
</body>
</html>
