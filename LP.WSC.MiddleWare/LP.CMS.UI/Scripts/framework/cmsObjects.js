function detailToolbar(configration) {
    var me = this;
    var validator = null;
    me.Config = {
        deleteBtn: true, newBtn: true, openBtn: true, saveBtn: true, refreshBtn: true, reportBtn: false,
        filterBtn: true, firstBtn: true, prevBtn: true, nextBtn: true, lastBtn: true, searchBtn: true,
        formID: null, ModelName: null, primaryID: null, ControlerName: null, toolbarDiv: null, IdValue: null, detailGrids: [],
        multiTabStripID: null, searchTextField: null, openingScreenMode: 1,
        //Action Names---------------------
        openActionURL: null, searchActionURL: null, saveActionURL: null, deleteActionURL: null,
        cancelActionURL: null, navigationActionURL: null, advanceSearchActionURL: null, printUrlAction: null,
        //extra functions--------------------------------
        extraAfterNewFunction: null, extraAfterLoadFunction: null, extraBeforeLoadFunction: null,
        extraAfterSaveFunction: null, extraBeforeSaveFunction: null, extraAfterDeleteFunction: null,
        extraAfterFilterFunction: null, extraBeforeFilterFunction: null, extraBeforeApplyFilterFunction: null,
        //for grids---------------------
        extraOnBuildGridParameters: null,
        signalRModifiedGrids: [],
    };
    me.Init = function () {
        $.extend(me.Config, configration);
        if ($("#" + me.Config.formID).find("img").length == 1) {
            $("#" + me.Config.formID).prepend('<div id="' + me.Config.formID + 'ImageContainer" class="floatRight" style="border: 1px solid green;margin-bottom: -61px;"></div>');
        }
        me.Config.toolbarDiv = "container" + me.Config.formID;
        var tabStripID = "tabstrip" + me.Config.formID;
        if ($("#" + tabStripID).children().length > 0) me.Config.multiTabStripID = tabStripID;
        if (me.Config.searchTextField == null) me.Config.searchTextField = me.Config.primaryID;
        me.Config.openActionURL = BaseUrl + me.Config.ControlerName + "/Open";
        me.Config.searchActionURL = BaseUrl + me.Config.ControlerName + "/Search";
        me.Config.saveActionURL = BaseUrl + me.Config.ControlerName + "/Save";
        me.Config.deleteActionURL = BaseUrl + me.Config.ControlerName + "/Delete";
        me.Config.navigationActionURL = BaseUrl + me.Config.ControlerName + "/Navigation";
        me.Config.advanceSearchActionURL = BaseUrl + me.Config.ControlerName + "/AdvanceSearch";
        me.Config.printUrlAction = BaseUrl + me.Config.ControlerName + "/ExportToPDF";
        me.HtmlBuilder.BuildToolbar();
        me.HtmlBuilder.buildOpenAutoCompleteKendo();
        me.HtmlBuilder.BulidCustomComboBoxValidator();
        me.HtmlBuilder.BindToolbarButtonEvents();
        me.Grid.BuildGridParameters();
        $("#" + me.Config.toolbarDiv).kendoTooltip({ filter: "button[title]" });
        if (cmsTools.isTouchDevice() || cmsTools.isTablet()
            || cmsTools.isTabletMobile() || cmsTools.isMobileBrowser()) {
            $('[title]').removeAttr('title');
        }
    }
    me.HtmlBuilder = {
        createToolbarButton: function (className, title) {
            var htmlButton = '<button type="button" class="btn-default btn-sm ' + className + '"  title="' + title + '"><span class="ICONCLASS"></span></button>';
            var iconClass = "";
            switch (className) {
                case "toolbar_newBtn": iconClass = "glyphicon glyphglyphicon glyphicon-file"; break;
                case "toolbar_cloneBtn": iconClass = "fa fa-copy"; break;
                case "toolbar_openBtn": iconClass = "glyphicon glyphglyphicon glyphicon-folder-open"; break;
                case "toolbar_searchBtn": iconClass = "glyphicon glyphglyphicon glyphicon-ok"; break;
                case "toolbar_saveBtn": iconClass = "glyphicon glyphglyphicon glyphicon-floppy-disk"; break;
                case "toolbar_firstBtn": iconClass = "glyphicon glyphicon-fast-" + (cmsTools.isArabic() ? "forward" : "backward"); break;
                case "toolbar_prevBtn": iconClass = "glyphicon glyphicon-step-" + (cmsTools.isArabic() ? "forward" : "backward"); break;
                case "toolbar_nextBtn": iconClass = "glyphicon glyphicon-step-" + (cmsTools.isArabic() ? "backward" : "forward"); break;
                case "toolbar_lastBtn": iconClass = "glyphicon glyphicon-fast-" + (cmsTools.isArabic() ? "backward" : "forward"); break;
                case "toolbar_deleteBtn": iconClass = "glyphicon glyphglyphicon glyphicon-trash"; break;
                case "toolbar_refreshBtn": iconClass = "glyphicon glyphglyphicon glyphicon-refresh"; break;
                case "toolbar_filterBtn": iconClass = "k-sprite k-icon k-i-funnel"; htmlButton = htmlButton.replace("span", "i").replace("/span", "/i"); break;
                case "toolbar_reApplyFilterBtn": iconClass = "glyphicon glyphicon-flash"; htmlButton = htmlButton.replace("toolbar_reApplyFilterBtn", "hide toolbar_reApplyFilterBtn"); break;
                case "toolbar_cancelFilterBtn": iconClass = "k-icon k-i-funnel-clear"; htmlButton = htmlButton.replace("toolbar_cancelFilterBtn", "hide toolbar_cancelFilterBtn"); break;
                case "toolbar_applyFilterBtn": iconClass = "glyphicon glyphicon-flash"; htmlButton = htmlButton.replace("toolbar_applyFilterBtn", "hide toolbar_applyFilterBtn"); break;
                case "toolbar_reportBtn": iconClass = "glyphicon glyphglyphicon glyphicon-download"; break;
            }
            htmlButton = htmlButton.replace("ICONCLASS", iconClass);
            if (className == "toolbar_searchBtn") {
                var searchBox = '<div id="divSearch' + me.Config.formID + '" style="display: none;"><input id="textBoxSearch'
                    + me.Config.formID + '" style="width:100%"/>' + htmlButton + "</div>";
                return searchBox;
            }
            return htmlButton;
        },
        createFilterResultCountDiv: function () {
            if (!me.Config.filterBtn) { return ""; } var div = "";
            if (cmsTools.isArabic()) div += '<div class="filterResultCount ' + me.Config.toolbarDiv + '" style="display:none;float:left"><span class="filterResultOpenedIndex"></span><span>&nbsp;' + JSDict.toolBar.of + '&nbsp;</span><span class="RecordsCount" ></span></div>';
            else div += '<div class="filterResultCount ' + me.Config.toolbarDiv + '" style="display:none;float:right"><span class="filterResultOpenedIndex"></span><span>&nbsp;' + JSDict.toolBar.of + '&nbsp;</span><span class="RecordsCount"></span></div>';
            return div;
        },
        BuildToolbar: function () {
            $('#' + me.Config.formID).prepend('<div id="' + me.Config.toolbarDiv + '"></div>'); var htmlBtns = '';
            if (me.Config.newBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_newBtn", JSDict.toolBar.New);
            //if (me.Config.newBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_cloneBtn", JSDict.toolBar.Clone);
            if (me.Config.openBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_openBtn", JSDict.toolBar.Open);
            if (me.Config.searchBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_searchBtn", JSDict.toolBar.OK);
            if (me.Config.saveBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_saveBtn", JSDict.toolBar.Save);
            if (me.Config.firstBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_firstBtn", JSDict.toolBar.First);
            if (me.Config.prevBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_prevBtn", JSDict.toolBar.Previous);
            if (me.Config.nextBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_nextBtn", JSDict.toolBar.Next);
            if (me.Config.lastBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_lastBtn", JSDict.toolBar.Last);
            if (me.Config.deleteBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_deleteBtn", JSDict.toolBar.Delete);
            if (me.Config.refreshBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_refreshBtn", JSDict.toolBar.Refresh);
            if (me.Config.filterBtn) {
                htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_filterBtn", JSDict.toolBar.Filter);
                htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_reApplyFilterBtn", JSDict.toolBar.ReApplyFilter);
                htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_cancelFilterBtn", JSDict.toolBar.CancelFilter);
                htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_applyFilterBtn", JSDict.toolBar.ApplyFilter);
            }
            if (me.Config.reportBtn) htmlBtns += me.HtmlBuilder.createToolbarButton("toolbar_reportBtn", JSDict.telerikReport.print);
            $('#' + me.Config.toolbarDiv).append(htmlBtns).addClass('ToolbarContainer');
            $('#' + me.Config.toolbarDiv + '.ToolbarContainer').after(me.HtmlBuilder.createFilterResultCountDiv());
        },
        buildOpenAutoCompleteKendo: function () {
            var $searchTextBox = $("#textBoxSearch" + me.Config.formID);
            var autocomplete = $searchTextBox.data('kendoAutoComplete');
            if (!cmsTools.isEmpty(autocomplete)) autocomplete.destroy();
            $searchTextBox.kendoAutoComplete({
                filter: "startswith", minLength: 1, delay: 400,
                dataTextField: me.Config.searchTextField, dataValueField: me.Config.primaryID,
                select: me.EventHandler.autoCompleteEventHandler,
                dataSource: {
                    transport: {
                        read: {
                            dataType: "json", url: me.Config.searchActionURL,
                            data: function () { return me.Core.GetSearchAccessParams($searchTextBox.val()) }
                        }
                    }, serverFiltering: true
                }
            });
            $searchTextBox.parent().addClass('autocomplete-searchbox');
            $("#divSearch" + me.Config.formID).bind("keydown", function (e) {
                if (e.keyCode === 13) {
                    var autoComplete = $("#textBoxSearch" + me.Config.formID).data('kendoAutoComplete');
                    if (autoComplete._isSelect == false) me.EventHandler.searchBtnEventHandler();
                    autoComplete._isSelect = false;
                }
            });
        },
        BulidCustomComboBoxValidator: function () {
            me.validator = $("#" + me.Config.formID).kendoValidator(
                {
                    rules: {
                        //upload: function(input) {
                        //    if (input[0].type == "file") {
                        //        return input.closest(".k-upload").find(".k-file").length;
                        //    }
                        //    return true;
                        //},
                        valueDoesntExist: function (input) {
                            if (input.is("[data-role=combobox]")) {
                                if (cmsTools.isEmpty($(input).data('kendoComboBox').value())) {
                                    return true;
                                }
                                return !eKendo.comboBox.GetSelectedObject($(input).data('kendoComboBox')).length == 0;
                            }
                            return true;
                        },
                        valueIsEmpty: function (input) {
                            if (input.is('textarea') || input.attr('type') == 'text' || input.attr('type') == 'file') {
                                if (!cmsTools.isEmpty(input.attr('data-val-required')) || input.is('required'))
                                    if (!cmsTools.isEmpty(input.val()) && cmsTools.isEmpty(input.val().trim())) {
                                        return false;
                                    }
                            }
                            return true;
                        }
                    },
                    messages: {
                        valueDoesntExist: JSDict.Messages.DoesNotExist,
                        valueIsEmpty: JSDict.Messages.valueIsEmpty
                    }
                }).data("kendoValidator");
        },
        BindToolbarButtonEvents: function () {
            var DivObj = $('#' + me.Config.toolbarDiv);
            DivObj.children('.toolbar_saveBtn').click(me.EventHandler.saveBtnEventHandler);
            DivObj.children('.toolbar_newBtn').click(me.EventHandler.newBtnEventHandler);
            DivObj.children('.toolbar_cloneBtn').click(me.EventHandler.cloneBtnEventHandler);
            DivObj.children('.toolbar_deleteBtn').click(me.EventHandler.deleteBtnEventHandler);
            DivObj.children('.toolbar_openBtn').click(me.EventHandler.toggleSearchBoxBtnEventHandler);
            DivObj.children('.toolbar_firstBtn').click(me.EventHandler.firstBtnEventHandler);
            DivObj.children('.toolbar_prevBtn').click(me.EventHandler.prevBtnEventHandler);
            DivObj.children('.toolbar_nextBtn').click(me.EventHandler.nextBtnEventHandler);
            DivObj.children('.toolbar_lastBtn').click(me.EventHandler.lastBtnEventHandler);
            DivObj.children('.toolbar_refreshBtn').click(me.EventHandler.refreshBtnEventHandler);
            DivObj.children('.toolbar_openHelpBtn').click(me.EventHandler.helpBtnEventHandler);
            DivObj.children('.toolbar_filterBtn').click(me.EventHandler.filterBtnEventHandler);
            DivObj.children('.toolbar_applyFilterBtn').click(me.EventHandler.ApplyFilterBtnEventHandler);
            DivObj.children('.toolbar_reApplyFilterBtn').click(me.EventHandler.reApplyFilterBtnEventHandler);
            DivObj.children('.toolbar_cancelFilterBtn').click(me.EventHandler.cancelFilterBtnEventHandler);
            DivObj.find('.toolbar_searchBtn').click(me.EventHandler.searchBtnEventHandler);
            DivObj.find('.toolbar_reportBtn').click(me.EventHandler.reportBtnEventHandler);
        }
    }
    me.Core = {
        isValidID: function (recordID) {
            return recordID != null && recordID > 0;
        },
        getPrimaryIDValue: function () {
            var recordID = me.Config.IdValue;
            if (!recordID) recordID = 0;
            if (recordID == "0") recordID = 0;
            if (recordID == "") recordID = 0;
            return recordID;
        },
        GetDeleteParams: function (recordID) {
            return JSON.stringify({
                id: recordID
            });
        },
        GetSearchAccessParams: function (text) {
            return {
                text: text,
            };
        },
        GetListScreenParams: function (viewFileName) {
            return {
                fileName: viewFileName
            };
        },
        GetAuditScreenParams: function (historyTableName) {
            return {
                table: me.Config.historyTable,
                id: me.Core.getPrimaryIDValue()
            };
        },
        GetNavigationAccessParams: function (operater) {
            return JSON.stringify({
                Operator: operater,
                id: me.Core.getPrimaryIDValue()
            });
        },
        GetOpenAccessParams: function (valueOfID, operater) {
            if (!valueOfID) valueOfID = 0; if (valueOfID == "0") valueOfID = 0;
            return JSON.stringify({
                id: valueOfID
            });
        },
        GetAdvanceSearchAccessParams: function (dirtyFields) {
            return JSON.stringify({
                dirtyFields: dirtyFields
            });
        },
        OpenRecord: function (recordID) {
            if (me.Filter.InFilterMode) me.EventHandler.cancelFilterBtnEventHandler();
            if (me.Core.isValidID(recordID)) me.Core.GetByID(recordID);
            else me.Core.openDefaultRecord();
        },
        openDefaultRecord: function () {
            if (!me.Config.newBtn) {
                switch (me.Config.openingScreenMode) {
                    default: me.EventHandler.lastBtnEventHandler(); break;
                    case 1: me.EventHandler.lastBtnEventHandler(); break;
                    case 2: me.EventHandler.firstBtnEventHandler(); break;
                    case 3: me.EventHandler.newBtnEventHandler(); break;
                }
            } else { me.EventHandler.newBtnEventHandler(); }
        },
        GetByID: function (recordID, message, type) {
            if (!me.Core.isValidID(recordID)) {
                cmsAlertify.error(String.format(JSDict.Messages.NotFoundMsg, me.Config.ModelName));
                return;
            }
            if (!message && !type) { message = JSDict.Messages.OpenedSuccessfully; type = 'log'; }
            $.ajax({
                url: me.Config.openActionURL, type: "POST", contentType: 'application/json', data: me.Core.GetOpenAccessParams(recordID),
                success: function (result) {
                    if (result == "RecordNotFound") {
                        cmsAlertify.error(String.format(JSDict.Messages.NotFoundMsg, me.Config.ModelName));
                        me.Core.openDefaultRecord();
                    } else {
                        var formatedMessage = String.format(message, me.Config.ModelName, recordID);
                        me.Form.callLoadData(result, formatedMessage, type);
                        if (me.Filter.isFilteredEnabled) me.Filter.ChangeCounter();
                    }
                    $("#divSearch" + me.Config.formID).hide();
                    if (me.Filter.isFilteredEnabled) {
                        var indexOfItem = me.Filter.ResultSearchIDs.indexOf(recordID, 0);
                        if (indexOfItem != -1) { me.Filter.currentIndex = indexOfItem; me.Filter.ChangeCounter(); }
                    }
                }, error: function (result) { alert(result); }
            });
        },
    }
    me.Form = {
        loadImageFile: function (clear) {
            return;
            if ($('#' + me.Config.formID).find("img").length != 1) return;
            var img = $($('#' + me.Config.formID).find("img")[0]);
            var input = $("#" + img.attr("id").replace("_Image", ""));
            var imgContainer = $("#" + me.Config.formID + "ImageContainer");
            var file = $($('#' + me.Config.formID).find("input[type=file]")[0]);
            imgContainer.html(""); imgContainer.prepend(img[0]);
            input.css("height", "0px").css("visibility", "hidden");
            if (clear == true) {
                img.hide(); input.val(null); file.val(null);
                file.removeClass("fieldChanged");
                input.removeClass("fieldChanged");
            }
            else {
                var imgName = input.val();
                if (cmsTools.isEmpty(imgName)) { img.hide() }
                else {
                    imgContainer.append('<br/><a class="k-button" file="' + imgName + '" onclick="eKendo.form.logicalDeleteImage(this)"><span class="k-icon k-si-close"></span></a>');
                    img.attr("src", SysImagesURL + imgName); img.show();
                }
            }
        },
        closeTabWhenNoDataRetreived: function () {
            if (!me.Config.newBtn) {
                if (!cmsTools.isEmpty(me.Config.wizardID)) {
                    $('#' + me.Config.wizardID + '.fuelux .wizard').wizard('selectedItem', { step: me.Config.wizardMainStep });
                    cmsAlertify.alert(JSDict.Messages.NoDataToDisplayWizard);
                }
                else { cmsTabs.closeCurrentActiveTab(me.Config.formID); cmsAlertify.alert(JSDict.Messages.NoDataToDisplay); }
            }
            else {
                cmsAlertify.error(JSDict.Messages.NoDataToDisplay);
                me.EventHandler.newBtnEventHandler();
            }
        },
        hasFormChanged: function () {
            if ($('#' + me.Config.formID).find("input[type=hidden].formHasBeenChanged").length > 0) {
                $('#' + me.Config.formID).find("input[type=hidden].formHasBeenChanged").remove();
                return true;
            } return false;
        },
        noChangeOnScreen: function () {
            var gridsNoChange = me.Grid.gridsHaveChanges();
            var formNoChange = $('#' + me.Config.formID).find(".fieldChanged").length == 0;
            if (formNoChange && gridsNoChange) { cmsAlertify.info(JSDict.Messages.NoChangeToSave); return true }
            return false;
        },
        ResetFormFieldsOnly: function ($form) {
            $form.find('label[id]').text('');
            $form.find('span.k-tooltip-validation').hide();
            $form.find('form,input,div,textarea').each(function (index, cmp) {
                if (!$(cmp).hasClass("pageSizeNumaric")) {
                    var dataRole = $(this).attr('data-role');
                    if (dataRole == null) {
                        if ($(this).attr('type') == "checkbox") $(this).prop("checked", false);
                        else $(this).val(null);
                    }
                }
            });
        },
        LoadViewFields: function (formID, model, isReset) {
            if (cmsTools.isEmpty(model)) { $.each($("[id^=" + formID + "]"), function (key, value) { $(value).val(''); }); return; }
            if (!cmsTools.isEmpty(model.toJSON)) { model = model.toJSON(); }
            if ($('#' + formID).is('form')) { me.Form.ResetFormFieldsOnly($('#' + formID)); }
            $.each(model, function (key, value) {
                if ($("#" + formID + "_" + key).length == 0) return;
                var dataField = $("#" + formID + "_" + key + '[data-role]', "#" + me.Config.formID);
                if (dataField.length > 0) {
                    if (dataField.attr('data-role') == "combobox") me.ComboBox.load(dataField.data().handler, model, (isReset != true ? value : ''));
                    else if (dataField.attr('data-role') == "datepicker") dataField.data().handler.value(isReset != true ? cmsTools.GetDateTimeAsIs(value) : '');
                    else dataField.data().handler.value(isReset != true ? value : '');
                } else {
                    if ($("#" + formID + "_" + key).is('label')) $("#" + formID + "_" + key).html(isReset != true ? value : '');
                    else if ($("#" + formID + "_" + key).attr('cms-InputDatatype') == "datetime") {
                        $("#" + formID + "_" + key).val(eKendo.dateTime.formatDateTime(isReset != true ? value : ''))
                    } else if ($("#" + formID + "_" + key).attr('cms-InputDatatype') == "date") {
                        $("#" + formID + "_" + key).val(eKendo.dateTime.formatDate(isReset != true ? value : ''))
                    } else if ($("#" + formID + "_" + key).is('input[type=checkbox]')) {
                        $("#" + formID + "_" + key).prop("checked", (isReset != true ? (value == true ? true : false) : ''));
                        $("#" + formID + "_" + key).prop("checked", (isReset != true ? (value == true ? true : false) : ''));
                    } else { $("#" + formID + "_" + key).val(isReset != true ? value : ''); }
                }
            });
            me.Form.HighlightChangedFields($('#' + me.Config.formID), true);
            me.Form.loadImageFile(false);
        },
        callLoadData: function (model, message, type) {
            if (model && model != "RecordNotFound" && me.Core.isValidID(model[me.Config.primaryID])) {
                if (message && type) cmsAlertify.log(message, type);
                if (jQuery.isFunction(me.Config.extraBeforeLoadFunction)) me.Config["extraBeforeLoadFunction"](model);
                me.Form.LoadViewFields(me.Config.formID, model);
                me.Config.IdValue = model[me.Config.primaryID];
                me.Grid.load(model.GridsData);
                if (jQuery.isFunction(me.Config.extraAfterLoadFunction)) me.Config["extraAfterLoadFunction"](model);
                return;
            } else { me.Form.closeTabWhenNoDataRetreived(); }
        },
        //ADDED BY OSAMA
        HighlightChangedFields: function (DivFormObj, clearFields) {
            var k_inputSpanFields = DivFormObj.find('span.k-input');
            var k_inputFields = DivFormObj.find('input.k-input[type=text]');
            var input_checkboxFields = DivFormObj.find('input[type=checkbox],input[type=radio]');
            var form_controlFields = DivFormObj.find('input.form-control[type=text],input.form-control[type=email],input.form-control[type=file],textarea.form-control');
            if (clearFields) {
                for (var i = 0; i < k_inputFields.length; i++) { $(k_inputFields[i]).removeClass("fieldChanged"); $(k_inputFields[i]).removeAttr("original-value"); }
                for (var i = 0; i < form_controlFields.length; i++) { $(form_controlFields[i]).removeClass("fieldChanged"); $(form_controlFields[i]).removeAttr("original-value"); }
                for (var i = 0; i < k_inputSpanFields.length; i++) { $(k_inputSpanFields[i]).removeClass("fieldChanged"); $(k_inputSpanFields[i]).removeAttr("original-value"); }
                for (var i = 0; i < input_checkboxFields.length; i++) { $(input_checkboxFields[i]).parent().removeClass("fieldChanged"); $(input_checkboxFields[i]).removeAttr("original-value"); }
            }
            //to add attr original-value for numeric textboxes only because they have issue(SERP-4608) on IE
            $.each(DivFormObj.find('input[data-role=numerictextbox]'), function (key, input) { $(input).attr("original-value", $(input).val()); });
            //-----------------------------------------------------------------------------
            //1- for numeric/datetime/combos text boxes // class = "k-input"
            k_inputFields.on('focus', function () {
                //1-dateTimePicker fields
                if ($(this).attr("id") != undefined && ($(this).attr("data-role") == "datepicker" || $(this).attr("data-role") == "timepicker") || $(this).attr("data-role") == "timepicker") {
                    if ($(this).attr("original-value") == undefined) $(this).attr("original-value", $(this).val());
                    $(this).on('input', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    $(this).on('change', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    $(this).on('focusout', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                }
                //2-Numeric fields
                else if ($(this).attr("id") != undefined && $(this).attr("data-role") == "numerictextbox") {
                    if ($(this).attr("original-value") == undefined) $(this).attr("original-value", $(this).val());
                    $(this).on('input', function () {
                        if ($(this).attr("original-value") != $(this).val()) { $(this).addClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).addClass("fieldChanged"); }
                        else { $(this).removeClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).removeClass("fieldChanged"); }
                    });
                    $(this).on('change', function () {
                        if ($(this).attr("original-value") != $(this).val()) { $(this).addClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).addClass("fieldChanged"); }
                        else { $(this).removeClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).removeClass("fieldChanged"); }
                    });
                }
                //3- combos fields
                else if ($(this).attr("id") == undefined && $(this).attr("role") == "combobox") {
                    if ($(this).attr("original-value") == undefined) $(this).attr("original-value", $(this).val());
                    $(this).on('input', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    $(this).on('focusout', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    $(this).on('change', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    var originINPUT = $(this);
                    $(this).parent().parent().parent().on('change', function () { if (originINPUT.attr("original-value") == originINPUT.val()) originINPUT.removeClass("fieldChanged"); else originINPUT.addClass("fieldChanged"); });
                }
            });
            //2- for text textboxes // class = "form-control"
            form_controlFields.on('focus', function () {
                if ($(this).attr("id") != undefined && $(this).attr("readonly") == undefined) {
                    if ($(this).attr("original-value") == undefined) $(this).attr("original-value", $(this).val());
                    $(this).on('input', function () { if ($(this).attr("original-value") == $(this).val()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                    $(this).on('change', function () {
                        if ($(this).attr("original-value") != $(this).val()) { $(this).addClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).addClass("fieldChanged"); }
                        else { $(this).removeClass("fieldChanged"); $($(this).parent().find(".k-formatted-value")[0]).removeClass("fieldChanged"); }
                    });
                }
            });
            //3- for dropdownlist span class = "k-input" BY THE SPAN PARENT NUMBER 3 (DIV)
            k_inputSpanFields.parent().parent().parent().on('focusin', function () {
                var originSpan = $($(this).find('span.k-input')[0]);
                if (originSpan != null && originSpan != undefined) {
                    if (originSpan.attr("original-value") == undefined) originSpan.attr("original-value", originSpan.text());
                    $(this).on('focusout', function () { if (originSpan.attr("original-value") == originSpan.text()) originSpan.removeClass("fieldChanged"); else originSpan.addClass("fieldChanged"); });
                    $(this).on('change', function () { if (originSpan.attr("original-value") == originSpan.text()) originSpan.removeClass("fieldChanged"); else originSpan.addClass("fieldChanged"); });
                }
            });
            //4- for checkboxes and radios
            input_checkboxFields.parent().on('focusin', function () {
                var origincheckBox = $($(this).find('input[type=checkbox],input[type=radio]')[0]);
                if (origincheckBox != undefined && origincheckBox.attr("id") != undefined) {
                    if (origincheckBox.attr("original-value") == undefined) origincheckBox.attr("original-value", origincheckBox.is(':checked'));
                    $(this).on('change', function () { if (origincheckBox.attr("original-value") == origincheckBox.is(':checked').toString()) $(this).removeClass("fieldChanged"); else $(this).addClass("fieldChanged"); });
                }
            });
        },
        HighlightChangedFieldsAfterClone: function () {
            var DivFormObj = $('#' + me.Config.formID);
            DivFormObj.find("*").removeAttr("original-value");
            var k_inputSpanFields = DivFormObj.find('span.k-input');
            var k_inputFields = DivFormObj.find('input.k-input[type=text]:not(.pageSizeNumaric)');
            var input_checkboxFields = DivFormObj.find('input[type=checkbox],input[type=radio]');
            var form_controlFields = DivFormObj.find('input.form-control[type=text],input.form-control[type=email],input[type=file],textarea.form-control');
            var ddlFields = DivFormObj.find('input[data-role=dropdownlist]:not(input[disabled="disabled"])');
            var disabledFields = DivFormObj.find('input[readonly=true],input[readonly="readonly"]');
            for (var i = 0; i < k_inputFields.length; i++) {
                if ($(k_inputFields[i]).val() != "") $(k_inputFields[i]).addClass("fieldChanged");
                $(k_inputFields[i]).attr("original-value", "");
            }
            for (var i = 0; i < form_controlFields.length; i++) {
                if (form_controlFields[i].id.indexOf("_Upload")) {
                    if ($("#" + form_controlFields[i].id.replace("_Upload", "")).val() != "")
                        $(form_controlFields[i]).addClass("fieldChanged");
                }
                else if ($(form_controlFields[i]).val() != "") $(form_controlFields[i]).addClass("fieldChanged");
                $(form_controlFields[i]).attr("original-value", "");
            }
            for (var i = 0; i < k_inputSpanFields.length; i++) {
                if ($(k_inputSpanFields[i]).val() != "") $(k_inputSpanFields[i]).addClass("fieldChanged");
                $(k_inputSpanFields[i]).attr("original-value", "");
            }
            for (var i = 0; i < ddlFields.length; i++) {
                if ($(ddlFields[i]).val() != "") $($(ddlFields.parent()[i]).find('span.k-input')).addClass("fieldChanged");
                $($(ddlFields.parent()[i]).find('span.k-input')).attr("original-value", JSDict.toolBar.SelectPlaceholder);
            }
            for (var i = 0; i < disabledFields.length; i++) {
                $(disabledFields[i]).removeClass("fieldChanged");
            }
            for (var i = 0; i < input_checkboxFields.length; i++) {
                if ($(input_checkboxFields[i]).is(':checked').toString() == "true" || $(input_checkboxFields[i]).val() == "True") {
                    $(input_checkboxFields[i]).parent().addClass("fieldChanged");
                    $(input_checkboxFields[i]).attr("original-value", "false");
                }
            }
        },
        // reset form date and hide validation messges and reset the grids
        ResetForm: function ($form) {
            $form.find('label[id]').text('');
            $form.find('span.k-tooltip-validation').hide();
            $form.find('form,input,div,textarea').each(function (index, cmp) {
                if (!$(cmp).hasClass("pageSizeNumaric")) {
                    var dataRole = $(this).attr('data-role');
                    if (dataRole == null) {
                        if ($(this).attr('type') == "checkbox") {
                            $(this).prop("checked", false);
                        } else {
                            $(this).val(null);
                        }
                    }
                    else {
                        if (dataRole != "grid" && $(this).data() && $(this).data().handler && $(this).data().handler.value != null) {
                            if (dataRole == "combobox") me.ComboBox.reset($(this).data().handler);
                            else if (dataRole == "dropdownlist") {
                                $(this).data().handler.dataSource.read();
                                $(this).data().handler.value(null);
                            }
                            else $(this).data().handler.value(null);
                        }
                    }
                }
            });
            //ADDED BY OSAMA---------------------
            me.Form.HighlightChangedFields($('#' + me.Config.formID), true);
        },
    }
    me.EventHandler = {
        newBtnEventHandler: function (e) {
            me.Form.ResetForm($('#' + me.Config.formID));
            me.Config.IdValue = null; me.Grid.load();
            if (me.Filter.isFilteredEnabled) me.Filter.ResetFilter();
            if ($.isFunction(me.Config.extraAfterNewFunction)) me.Config["extraAfterNewFunction"]();
            me.Form.loadImageFile(true);
        },
        firstBtnEventHandler: function () {
            if (me.Filter.NavigatebetweenFiltredIDsByFuncName(me.Filter.navigationActions.first)) return;
            $.ajax({
                url: me.Config.navigationActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetNavigationAccessParams("First"),
                success: function (result) {
                    me.Form.callLoadData(result, String.format(JSDict.Messages.OpenedFirst, me.Config.ModelName));
                    if (me.Filter.isFilteredEnabled) me.Filter.currentIndex = 0;
                }, error: function (result) { alert(result); }
            });
        },
        lastBtnEventHandler: function () {
            if (me.Filter.NavigatebetweenFiltredIDsByFuncName(me.Filter.navigationActions.last)) return;
            $.ajax({
                url: me.Config.navigationActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetNavigationAccessParams("Last"),
                success: function (result) {
                    me.Form.callLoadData(result, String.format(JSDict.Messages.OpenedLast, me.Config.ModelName));
                }, error: function (result) { alert(result); }
            });
        },
        prevBtnEventHandler: function () {
            if (me.Filter.NavigatebetweenFiltredIDsByFuncName(me.Filter.navigationActions.Prevoius)) return;
            $.ajax({
                url: me.Config.navigationActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetNavigationAccessParams("Previous"),
                success: function (result) {
                    me.Form.callLoadData(result, String.format(JSDict.Messages.OpenedPrevious, me.Config.ModelName));
                    if (me.Filter.isFilteredEnabled) me.Filter.currentIndex--;
                }, error: function (result) { alert(result); }
            });
        },
        nextBtnEventHandler: function () {
            if (me.Filter.NavigatebetweenFiltredIDsByFuncName(me.Filter.navigationActions.Next)) return;
            $.ajax({
                url: me.Config.navigationActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetNavigationAccessParams("Next"),
                success: function (result) {
                    me.Form.callLoadData(result, String.format(JSDict.Messages.OpenedNext, me.Config.ModelName));
                    if (me.Filter.isFilteredEnabled) me.Filter.currentIndex++;
                }, error: function (result) { alert(result); }
            });
        },
        refreshBtnEventHandler: function () {
            var ID = me.Core.getPrimaryIDValue();
            if (ID > 0) me.Core.GetByID(ID, JSDict.Messages.OpenedRefresh);
        },
        saveBtnEventHandler: function () {
            if (!me.validator.validate()) {
                if (me.Config.multiTabStripID != null) cmsTools.SetFocusOnTabError(me.Config.multiTabStripID);
                else cmsTools.SetFocusOnError(me.Config.formID);
                $("#" + me.Config.formID).find("input[type=file]").parent().find("span.k-tooltip-validation").show();
                cmsAlertify.error(JSDict.Messages.ValidationError); return;
            }
            if (me.Form.noChangeOnScreen()) return;
            var ID = me.Core.getPrimaryIDValue(); var requestData = {};
            var isNewCreated = true; if (ID > 0) isNewCreated = false;
            var modelObj = $('#' + me.Config.formID).serializeObject();
            if (jQuery.isFunction(me.Config.extraBeforeSaveFunction)) modelObj = me.Config.extraBeforeSaveFunction(jQuery.extend({}, modelObj));
            requestData[[me.Config.formID]] = modelObj;
            requestData = me.Grid.getModifiedRecords(requestData);
            $.ajax({
                url: me.Config.saveActionURL, type: "POST", contentType: 'application/json', data: JSON.stringify(requestData),
                success: function (result) {
                    if (result.Msg == undefined) {
                        //append new hidden field in form to indecate that the form has been changed
                        if ($('#' + me.Config.formID).find(".fieldChanged").length > 0) $('#' + me.Config.formID).append("<input type='hidden' class='formHasBeenChanged'>");
                        me.Form.callLoadData(result, String.format(JSDict.Messages.SavedMessage, me.Config.ModelName), 'success');
                        if ($.isFunction(me.Config.extraAfterSaveFunction)) me.Config["extraAfterSaveFunction"](result, isNewCreated);
                        //remove the hidden field in form which indecate that the form has been changed
                        $('#' + me.Config.formID).find("input[type=hidden].formHasBeenChanged").remove();
                    } else if (result.Title == "ConcurrencyError") {
                        cmsAlertify.alert(result.Msg, function () { me.EventHandler.refreshBtnEventHandler() });
                    }
                    else alert(result.Msg);
                }, error: function (result) { alert(result); }
            });
        },
        deleteBtnEventHandler: function () {
            var recordID = me.Core.getPrimaryIDValue();
            if (recordID == 0) {
                alert(String.format(JSDict.Messages.PreventDelete, me.Config.ModelName), JSDict.Messages.ErrorOnDelete);
                return false;
            }
            cmsAlertify.confirm(String.format(JSDict.Messages.DeleteConfirmMessage, me.Config.ModelName), function (e) {
                var lastUpdatedDate = $("#" + me.Config.formID + "_LastUpdatedDateString").val();
                $.ajax({
                    url: me.Config.deleteActionURL, type: "POST", contentType: 'application/json', data: me.Core.GetDeleteParams(recordID),
                    success: function (result) {
                        if (result != "Success") { cmsAlertify.alert(result.Msg); return; }
                        cmsAlertify.success(String.format(JSDict.Messages.DeleteMessage, me.Config.ModelName));
                        if (me.Filter.isFilteredEnabled) me.Filter.DeleteFromResultSearchIDsArray();
                        else me.EventHandler.nextBtnEventHandler();
                        if (jQuery.isFunction(me.Config.extraAfterDeleteFunction)) { me.Config["extraAfterDeleteFunction"](recordID); }
                    }, error: function (result) { cmsAlertify.alert(result); }
                });
            });
        },
        searchBtnEventHandler: function () {
            var autoComplete = $("#textBoxSearch" + me.Config.formID).data('kendoAutoComplete');
            var valueField = !cmsTools.isEmpty(me.Config.searchTextField) ? me.Config.searchTextField : me.Config.primaryID;
            var currentID = autoComplete.value();
            //if (autoComplete.dataSource.data().length > 0) currentID = autoComplete.dataSource.data()[0][valueField];
            if (cmsTools.isEmpty(currentID) || currentID == 0) me.EventHandler.toggleSearchBoxBtnEventHandler();
            me.Core.GetByID(currentID, JSDict.Messages.OpenedSuccessfully, 'success');
        },
        autoCompleteEventHandler: function (e) {
            e.sender._isSelect = true;
            var dataItem = this.dataItem(e.item.index());
            me.Core.GetByID(dataItem[me.Config.primaryID], JSDict.Messages.OpenedSuccessfully, 'success');
        },
        toggleSearchBoxBtnEventHandler: function () {
            var searchDiv = $("#divSearch" + me.Config.formID)
            if (searchDiv.css('display') != 'none') searchDiv.css('display', 'none');
            else {
                var autoComplete = $("#textBoxSearch" + me.Config.formID).data('kendoAutoComplete');
                $("#textBoxSearch" + me.Config.formID).val(null);
                searchDiv.css('display', 'inline');
                $("#textBoxSearch" + me.Config.formID).focus();
                if (!cmsTools.isEmpty(autoComplete) && me.Filter.isFilteredEnabled == false)
                    autoComplete.dataSource.data().empty();
            }
        },
        filterBtnEventHandler: function () {
            if (jQuery.isFunction(me.Config.extraBeforeFilterFunction)) me.Config["extraBeforeFilterFunction"]();
            var toolbarDiv = $('#' + me.Config.toolbarDiv);
            toolbarDiv.find('.toolbar_applyFilterBtn').removeClass('hide');
            me.Filter.InFilterMode = true;
            me.EventHandler.newBtnEventHandler();
            me.Filter.ResultSearchIDs = [];
            $("#divSearch" + me.Config.formID).hide();
            $('.filterResultCount.' + me.Config.toolbarDiv).hide();
            toolbarDiv.children('.toolbar_filterBtn').addClass('hide').removeClass('showInline');
            toolbarDiv.children('.toolbar_cancelFilterBtn').addClass('showInline').removeClass('hide');
            me.Filter.ToggleActionButtonsOnFilter(true);
            me.Filter.ChangeUiControls(true);
            me.Filter.DisableSomeValidationMessageInFilterMode(true);
            me.Filter.createFilterIcons();
            me.Filter.ToggleDoNotIncludeInFilter_ContainerEnableDisabledControls(me.Filter.InFilterMode);
            me.Form.HighlightChangedFields($('#' + me.Config.formID), true);
            if (jQuery.isFunction(me.Config.extraAfterFilterFunction)) me.Config["extraAfterFilterFunction"]();
        },
        cancelFilterBtnEventHandler: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            me.Filter.InFilterMode = false;
            me.Filter.InCancelFilterMode = true;
            ConntainerDivObj.find('.toolbar_applyFilterBtn').addClass('hide');
            ConntainerDivObj.children('.toolbar_cancelFilterBtn').removeClass('showInline').addClass('hide');
            ConntainerDivObj.children('.toolbar_reApplyFilterBtn').removeClass('showInline').addClass('hide');
            me.Filter.DisableSomeValidationMessageInFilterMode(false);
            me.Filter.ToggleActionButtonsOnFilter(false);
            me.Filter.ChangeUiControls(false);
            me.Filter.removeFilterIcons();
            me.Filter.ToggleDoNotIncludeInFilter_ContainerEnableDisabledControls(me.Filter.InFilterMode);
            me.Filter.ClearFilterUI();
        },
        ApplyFilterBtnEventHandler: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            ConntainerDivObj.find('.toolbar_applyFilterBtn').addClass('hide');
            ConntainerDivObj.find('.toolbar_filterBtn').addClass('hide');
            ConntainerDivObj.children('.toolbar_cancelFilterBtn').removeClass('hide').addClass('showInline');
            ConntainerDivObj.children('.toolbar_reApplyFilterBtn').removeClass('hide').addClass('showInline');
            me.Filter.isFilteredEnabled = true;
            me.Filter.ToggleActionButtonsOnFilter(false);
            me.Filter.DoAdvanceSearch();
        },
        reApplyFilterBtnEventHandler: function () {
            me.Filter.ResultSearchIDs = [];
            me.Filter.DisableSomeValidationMessageInFilterMode(true);
            me.Filter.DoAdvanceSearch(me.Config.currentSearchDirtyFields);
        },
        cloneBtnEventHandler: function (e) {
            if (cmsTools.isEmpty(me.Config.IdValue)) {
                alert(String.format(JSDict.Messages.PreventClone, me.Config.ModelName));
                return false;
            }
            var recordID = me.Config.IdValue; me.Config.IdValue = null;
            var disabledFields = $('#' + me.Config.formID).find("input[type=text][readonly]:not(.includeInClone)");
            for (var i = 0; i < disabledFields.length; i++) { $(disabledFields[i]).val(""); }
            me.Form.HighlightChangedFieldsAfterClone(); me.Grid.loadGridsAfterClone(recordID);
            if ($.isFunction(me.Config.extraAfterNewFunction)) me.Config["extraAfterNewFunction"]();
        },
        reportBtnEventHandler: function () {
            window.open(me.Config.printUrlAction);
        },
    }
    me.ComboBox = {
        reset: function (combo) {
            combo.dataSource.data([]);
            combo.dataSource._filter = undefined;
            combo.value(null);
        },
        load: function (combo, model, value) {
            me.ComboBox.reset(combo);
            if (model.CombosData) {
                var comboItem = model.CombosData[combo.element.attr("name")];
                if (comboItem) { combo.dataSource.add(comboItem); combo.value(value); combo.select(0); }
            } else if (cmsTools.isEmpty(value)) { combo.value(value); combo.dataSource.read({ text: value }); combo.trigger("change"); }
        },
    }
    me.Grid = {
        load: function (GridsData) {
            var ID = me.Core.getPrimaryIDValue();
            if (!GridsData) {
                $.each(me.Config.detailGrids, function (i, id) {
                    var grid = $('#' + id).data('kendoGrid');
                    if (ID > 0) {
                        me.Grid.reset(grid, true);
                        grid.dataSource.read({ filter: [], group: [], page: 1, id: ID });
                    } else me.Grid.reset(grid);
                });
                return;
            }
            $.each(me.Config.detailGrids, function (index, gridID) {
                var grid = $('#' + gridID).data('kendoGrid');
                if (GridsData[gridID]) {
                    me.Grid.reset(grid, true);
                    grid.customTotal = GridsData[gridID].Total;
                    grid.dataSource.data(GridsData[gridID].Data);
                    //if ($.isFunction(window[gridID + "_onDataSourceRequestEnd"]))
                    //{ window[gridID + "_onDataSourceRequestEnd"]({ response: GridsData[gridID] }); }
                } else {
                    if (ID > 0) {
                        me.Grid.reset(grid, true);
                        grid.dataSource.read({ filter: [], group: [], page: 1, id: ID });
                    } else me.Grid.reset(grid);
                }
            });
        },
        reset: function (grid, resetBeforLoad) {
            grid.DirtyDataSource = [];
            grid.DirtyChildsRecords = [];
            grid.dataSource._page = 1;
            grid.dataSource._skip = 0;
            grid.startSequenceOfNewRecords = -1;
            grid.dataSource._filter = undefined;
            grid.dataSource._take = grid.dataSource._pageSize;
            grid.headerId = me.Config.formID + '_' + me.Config.primaryID;
            if (grid.dataSource.originalSort) grid.dataSource._sort = grid.dataSource.originalSort;
            grid.dataSource.transport.options.read.data = me["getGridParameters_" + grid.element.attr("id")];
            eKendo.grid.columns.autoResize({ sender: grid });
            grid.resetBeforLoad = resetBeforLoad;
            grid.dataSource.data([]);//to call databound event
        },
        resetBeforeClone: function (grid) {
            grid.DirtyDataSource = [];
            grid.DirtyChildsRecords = [];
            grid.dataSource._page = 1;
            grid.dataSource._skip = 0;
            grid.startSequenceOfNewRecords = -1;
            grid.dataSource._filter = undefined;
            grid.dataSource._take = grid.dataSource._pageSize;
            if (grid.dataSource.originalSort) grid.dataSource._sort = grid.dataSource.originalSort;
            grid.dataSource.data([]);//to call databound event
        },
        loadGridsAfterClone: function (originID) {
            if (me.Config.detailGrids == null || me.Config.detailGrids.length == 0) return;
            var editableGrids = [];
            $.each(me.Config.detailGrids, function (i, gridID) {
                if ($("#" + gridID).find("button.k-grid-add").length > 0)
                    editableGrids.push(gridID.replace(me.Config.formID, ""));
            }); if (editableGrids.length == 0) return;
            $.ajax({
                url: BaseUrl + me.Config.ControlerName + "/Grids_Clone", type: "POST", contentType: 'application/json',
                data: JSON.stringify({ id: originID, gridIDs: editableGrids }),
                success: function (result) {
                    $.each(me.Config.detailGrids, function (i, gridID) {
                        var grid = $('#' + gridID).data('kendoGrid');
                        gridID = gridID.replace(me.Config.formID, "");
                        var gridData = null; me.Grid.resetBeforeClone(grid);
                        $.each(result, function (objName) { if (objName == gridID) gridData = result[objName] });
                        if (gridData && gridData.length > 0) {
                            var gridModelID = grid.dataSource.options.schema.model.id;
                            $.each(gridData, function (i, model) {
                                model["dirty"] = true; model["IsDeleted"] = false;
                                model[gridModelID] = (grid.DirtyDataSource.length + 1) * -1;
                                grid.DirtyDataSource.push(model);
                            }); var sort = grid.dataSource._sort[0];
                            if (sort.dir == "asc") grid.DirtyDataSource.sort(function (a, b) { return parseFloat(a[sort.field]) - parseFloat(b[sort.field]); });
                            else { grid.DirtyDataSource.sort(function (a, b) { return parseFloat(b[sort.field]) - parseFloat(a[sort.field]); }); }
                            grid.dataSource.data(grid.DirtyDataSource.slice(0, grid.dataSource._pageSize));
                            if (gridData.length > grid.dataSource._pageSize) eKendo.grid.buildPagerButtonsAfterInsert(grid, gridData.length);
                            if ($.isFunction(window[grid.element.attr("id") + "_afterClone"])) window[grid.element.attr("id") + "_afterClone"](grid);
                        }
                    });
                }
            });
        },
        BuildGridParameters: function () {
            $.each(me.Config.detailGrids, function (i, gridID) {
                me["getGridParameters_" + gridID] = function (e) {
                    var grid = $('#' + gridID).data('kendoGrid');
                    grid.customComboBoxValidator = $("#" + gridID).kendoValidator({
                        rules: {
                            valueDoesntExist: function (input) {
                                if (input.is("[data-role=combobox]")) {
                                    if (cmsTools.isEmpty($(input).data('kendoComboBox').value())) return true;
                                    return !eKendo.comboBox.GetSelectedObject($(input).data('kendoComboBox')).length == 0;
                                } return true;
                            },
                            valueIsEmpty: function (input) {
                                if (input.is('textarea') || input.attr('type') == 'text') {
                                    if (!cmsTools.isEmpty(input.attr('data-val-required')) || input.is('required'))
                                        if (!cmsTools.isEmpty(input.val()) && cmsTools.isEmpty(input.val().trim())) return false;
                                } return true;
                            }
                        },
                        messages: {
                            valueDoesntExist: JSDict.Messages.DoesNotExist,
                            valueIsEmpty: JSDict.Messages.valueIsEmpty
                        }
                    }).data("kendoValidator");
                    e["id"] = me.Core.getPrimaryIDValue();
                    grid.headerId = me.Config.formID + '_' + me.Config.primaryID;
                    if (grid.DirtyDataSource && grid.DirtyDataSource.length > 0) {
                        var recordsAsString = "[";
                        $.map(grid.DirtyDataSource, function (a) { recordsAsString += JSON.stringify(a) + ','; });
                        e['dirtyRecords'] = recordsAsString.substring(',', recordsAsString.length - 1) + "]";
                    }
                    if ($.isFunction(me.Config.extraOnBuildGridParameters)) { e = me.Config.extraOnBuildGridParameters(e); }
                    return e;
                }
            });
        },
        getModifiedRecords: function (saveParameters) {
            //get all dirty records from the grids(updated,deleted,added records)
            me.Config.modifiedNestedGridRecords = [];
            $.each(me.Config.detailGrids, function (index, gridID) {
                var obj = []; var childObj = []; var grid = $('#' + gridID).data('kendoGrid');
                if (eKendo.nestedGrid.isParent(grid)) eKendo.nestedGrid.appendNestedData(grid);
                var dirtyRecords = grid.DirtyDataSource ? grid.DirtyDataSource : [];
                for (var i = 0; i < dirtyRecords.length; i++) {
                    if ($.isFunction(dirtyRecords[i].toJSON)) {
                        obj.push(dirtyRecords[i].toJSON());
                        $.each(dirtyRecords[i].toJSON(), function (index, record) { if ($.isPlainObject(record)) delete obj[i][index]; });
                    } else {
                        obj.push(dirtyRecords[i]);
                        $.each(dirtyRecords[i], function (index, record) { if ($.isPlainObject(record)) delete obj[i][index]; });
                    }
                }
                if (obj.length > 0) saveParameters[gridID] = obj;
            }); return saveParameters;
        },
        gridsHaveChanges: function () {
            var noChange = true;
            //get all dirty records from the grids(updated,deleted,added records)
            $.each(me.Config.detailGrids, function (index, gridID) {
                var grid = $('#' + gridID).data('kendoGrid');
                if (grid.DirtyDataSource && grid.DirtyDataSource.length > 0) noChange = false;
                if (grid.DirtyChildsRecords && grid.DirtyChildsRecords.length > 0) noChange = false;
            });
            return noChange;
        }
    }
    me.Window = {
        openListScreen: function (ScreenRoute, screenTitle) {
            $("#MainMenu").data("kendoMenu").close();
            if (!cmsTools.isEmpty($('nav#sideMenu')) && !cmsTools.isEmpty($('nav#sideMenu').data('mmenu'))) { $('nav#sideMenu').data('mmenu').close(); }
            if (cmsTabs.tabItems == null) cmsTabs.tabItems = new Array();
            var abstractUrl = ScreenRoute.replace('\n', '').replace('\r', '');
            var position = ScreenRoute.indexOf("?");
            if (position != -1) abstractUrl = ScreenRoute.slice(0, position);
            var matchIndex = $.inArray(abstractUrl, cmsTabs.tabItems);
            //if screen note opened yet
            if (matchIndex == -1) {
                var routeLength = abstractUrl.split('/').length;
                $.post(ScreenRoute, function (data, textStatus) {
                    if (data.Error != null) {
                        cmsAlertify.log(JSWordsDictionary.Messages.NotFound, 'error');
                    }
                    else {
                        cmsTabs.afterOpenTab(abstractUrl, screenTitle, data.htmlView);
                    }
                });
            }
            else {//if screen already opened
                $("#Main").data("kendoTabStrip").select(matchIndex + 1);
            }
        },
        GetDetailGridTitle: function (girdDIV) {
            if (girdDIV.attr("gridtitle") != undefined && girdDIV.attr("gridtitle") != "") {
                return JSDict.helpEditor.grid + " - " + girdDIV.attr("gridtitle");
            }
            var girdName = "";
            //if (girdDIV.parent().attr("id") != undefined && girdDIV.parent().attr("id") != "")//get tabe name as a grid name
            //{
            //    girdName = girdDIV.parent().parent().find('li[aria-controls="' + girdDIV.parent().attr("id") + '"]:not(.k-first)').text();
            //}
            //else if (girdDIV.parent().parent().attr("id") != undefined && girdDIV.parent().parent().attr("id") != "")//get tabe name as a grid name
            //{
            //    girdName = girdDIV.parent().parent().parent().find('li[aria-controls="' + girdDIV.parent().parent().attr("id") + '"]:not(.k-first)').text();
            //}
            //if (girdName == "") {
            girdName = $((girdDIV.find('div.k-grid-header').find('table').children('thead').children('tr:first').children('th.k-with-icon'))[1]).text();
            if (girdName == "ID" || girdName == "رمز")
                girdName = $((girdDIV.find('div.k-grid-header').find('table').children('thead').children('tr:first').children('th.k-with-icon'))[1]).attr('data-field');

            girdName = girdName.replace("ID", "").replace("رمز", "");
            girdName = girdName.replace("Number", "").replace("رقم", "");
            girdName = girdName.replace("Code", "").replace("كود", "");
            //}
            return JSDict.helpEditor.grid + " - " + girdName;
        },
    }
    me.Tools = {
        getAlertifyMessageID: function (ID, data) {
            if (cmsTools.isEmpty(me.Config.notificationFields) || me.Config.notificationFields.length == 0) {
                return ID;
            }
            else {
                var result = '';
                for (var i = 0; i < me.Config.notificationFields.length; i++) {
                    if (me.Config.notificationFields[i].indexOf('.') > 0) {
                        if (!cmsTools.isEmpty(data[me.Config.notificationFields[i].split('.')[0]][me.Config.notificationFields[i].split('.')[1]])) {
                            result += data[me.Config.notificationFields[i].split('.')[0]][me.Config.notificationFields[i].split('.')[1]] + ' - ';
                        }
                    }
                    else {
                        if (!cmsTools.isEmpty(data[me.Config.notificationFields[i]])) {
                            result += data[me.Config.notificationFields[i]] + ' - ';
                        }
                    }
                }
                result = result.slice(0, -3)
                return result;
            }
        },
        //enable and disable toolbar based on isDisabled flag
        ToogleDisableEnableToolbar: function (isDisabled) {
            var ToolbarContainerDiv = $('#' + me.Config.toolbarDiv);
            if (isDisabled) {
                ToolbarContainerDiv.find(':button').addClass('k-state-disabled').attr('disabled', 'disabled');
            } else {
                ToolbarContainerDiv.find(':button').removeClass('k-state-disabled').removeAttr('disabled');
                if (cmsTools.isEmpty(me.Config.IdValue)) {
                    if (me.Config.firstOpenScreenMode == 3)
                        $('#' + me.Config.formID).find(".toolbar_saveBtn").attr('disabled', 'disabled');
                    else {
                        $('#' + me.Config.toolbarDiv).find(".toolbar_saveBtn").removeAttr('disabled');
                    }
                }
            }
        }
    }
    me.Filter = {
        NavigatebetweenFiltredIDsByFuncName: function (FuncName) {
            if (me.Filter.isFilteredEnabled) { this[FuncName](); return true; }
            return false;
        },
        navigationActions: { first: 'GoToFirst', last: 'GoToLast', Prevoius: 'GoToPrev', Next: 'GoToNext' },
        InFilterMode: false, InCancelFilterMode: false, isFilteredEnabled: false,
        ResultSearchObjects: null, currentIndex: null,
        ResultSearchIDs: [], DisabledFields: [],
        //ADDED BY OSAMA 23/03/2015
        DoAdvanceSearchBySpecificField: function (paramFieldName, paramValue) {
            me.Tools.ToogleDisableEnableToolbar(false);
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            me.Filter.InFilterMode = true;
            me.Filter.ResultSearchIDs = [];
            $("#divSearch" + me.Config.formID).hide();
            $('.filterResultCount.' + me.Config.toolbarDiv).hide();
            ConntainerDivObj.children('.toolbar_filterBtn').addClass('hide').removeClass('showInline');
            ConntainerDivObj.children('.toolbar_cancelFilterBtn').addClass('showInline').removeClass('hide');
            ConntainerDivObj.children('.toolbar_reApplyFilterBtn').removeClass('hide').addClass('showInline');
            me.Filter.ChangeUiControls(true);
            me.Filter.isFilteredEnabled = true;
            //------------------------------------------------------------------------------------------------------------
            var DirtyFields = [];
            DirtyFields.push({ FieldName: paramFieldName, Value: paramValue, valid: true })
            //------------------------------------------------------------------------------------------------------------
            me.Filter.currentIndex = 0
            $.ajax({
                url: me.Config.advanceSearchActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetAdvanceSearchAccessParams(DirtyFields),
                success: function (result) {
                    if (result.length > 0) {
                        if ($.isPlainObject(result[0])) {
                            me.Filter.ResultSearchObjects = result;
                            for (var i = 0; i < result.length; i++) { me.Filter.ResultSearchIDs.push(result[i][me.Config["primaryID"]]) }
                        }
                        else { me.Filter.ResultSearchIDs = result; }
                        if (me.Config.firstOpenScreenMode == 2) me.Filter.currentIndex = 0;
                        else me.Filter.currentIndex = me.Filter.ResultSearchIDs.length - 1;
                        me.Core.GetByID(me.Filter.ResultSearchIDs[me.Filter.currentIndex])
                        var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
                        $('.filterResultCount.' + me.Config.toolbarDiv).find('.RecordsCount').text(me.Filter.ResultSearchIDs.length);
                        $('.filterResultCount.' + me.Config.toolbarDiv).show();
                        me.Filter.AfterGetDataFromFilter();
                        me.Config.currentSearchDirtyFields = DirtyFields;
                        me.Filter.removeFilterIcons(DirtyFields);
                        me.Filter.BuildNewAutoCompleteFilter(result);
                        me.Filter.ToggleActionButtonsOnFilter(false);
                        me.Filter.ChangeUiControls(false);
                        me.Filter.AddSearchIconToDirtyFileds(DirtyFields)
                        me.Filter.DisableSomeValidationMessageInFilterMode(false);
                    }
                    else {
                        me.Filter.ResetFilter();
                        me.Filter.InFilterMode = false;
                        me.Filter.isFilteredEnabled = false;
                        me.EventHandler.newBtnEventHandler();
                    }
                    me.Filter.ChangeCounter()
                },
                error: function (result) { }
            });
        },
        //....................................................................................
        DoAdvanceSearch: function (currentDirtyFields) {
            var DirtyFields = [];
            if (currentDirtyFields != null) DirtyFields = currentDirtyFields;
            else DirtyFields = this.GetDirtyFields();
            if (jQuery.isEmptyObject(DirtyFields)) {
                alert(JSDict.Messages.OneFilterFieldRequired)
                this.ResetFilterWhenNoResult();
                me.Filter.ToggleActionButtonsOnFilter(true);
                return false;
            }
            if (jQuery.isFunction(me.Config.extraBeforeApplyFilterFunction)) {
                DirtyFields = me.Config["extraBeforeApplyFilterFunction"](DirtyFields);
            }
            if (this.ValidateValuesBeforeDoFilter(DirtyFields) == false) {
                if (me.Config.multiTabStripID == null) cmsTools.SetFocusOnError(me.Config.formID);
                else cmsTools.SetFocusOnTabError(me.Config.multiTabStripID);
                //if apply button clicked
                if (!currentDirtyFields) {
                    this.ResetFilterWhenNoResult();
                    this.ToggleActionButtonsOnFilter(true);
                    $('#' + me.Config.toolbarDiv).children('.toolbar_reApplyFilterBtn')
                        .removeClass('showInline').addClass('hide');
                }
                cmsAlertify.error(JSDict.Messages.ValidationError);
                return false;
            }
            me.Filter.currentIndex = 0
            $.ajax({
                url: me.Config.advanceSearchActionURL, type: "POST", contentType: 'application/json',
                data: me.Core.GetAdvanceSearchAccessParams(DirtyFields),
                success: function (result) {
                    if (result.length > 0) {
                        if ($.isPlainObject(result[0])) {
                            me.Filter.ResultSearchObjects = result;
                            for (var i = 0; i < result.length; i++) { me.Filter.ResultSearchIDs.push(result[i][me.Config["primaryID"]]) }
                        }
                        else { me.Filter.ResultSearchIDs = result; }
                        if (me.Config.firstOpenScreenMode == 2) { me.Filter.currentIndex = 0; }
                        else { me.Filter.currentIndex = me.Filter.ResultSearchIDs.length - 1; }
                        me.Core.GetByID(me.Filter.ResultSearchIDs[me.Filter.currentIndex]);
                        var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
                        $('.filterResultCount.' + me.Config.toolbarDiv).find('.RecordsCount').text(me.Filter.ResultSearchIDs.length);
                        $('.filterResultCount.' + me.Config.toolbarDiv).show();
                        me.Filter.AfterGetDataFromFilter();
                        //added by osama
                        me.Config.currentSearchDirtyFields = DirtyFields;
                        me.Filter.BuildNewAutoCompleteFilter(result);
                        if (currentDirtyFields == null) {
                            me.Filter.removeFilterIcons(DirtyFields);
                            me.Filter.ToggleActionButtonsOnFilter(false);
                            me.Filter.ChangeUiControls(false);
                            { me.Filter.AddSearchIconToDirtyFileds(DirtyFields) }
                            me.Filter.DisableSomeValidationMessageInFilterMode(false);
                        }
                    } else {
                        alert(JSDict.Messages.NoRecordsFound);
                        if (currentDirtyFields != null) { me.Filter.ResetFilter(); }
                        else {
                            me.Filter.ResetFilterWhenNoResult();
                            me.Filter.ToggleActionButtonsOnFilter(true);
                        }
                    }
                    me.Filter.ChangeCounter()
                },
                error: function (result) { }
            });
            me.Filter.ToggleDoNotIncludeInFilter_ContainerEnableDisabledControls(!me.Filter.InFilterMode);
        },
        //To enable or disabled if in filter mode or not apply this method when some control Enabeld false in filter mode
        ToggleDoNotIncludeInFilter_ContainerEnableDisabledControls: function (enable) {
            $.each($("#" + me.Config.formID).find('.cms-filter-excluded').find('input,textarea'), function (key, value) {
                if ($(value).data() && $(value).data().handler && $(value).data().handler.enable) {
                    $(value).data().handler.enable(!enable);
                }
                else {
                    if ($(value).attr('disabled') && enable == true) {
                        if (!$(value).attr('disabled-tmp'))
                            $(value).attr('alwaysdisabled', true);
                        $(value).attr('disabled-tmp', 'disabled');
                        if ($(value).attr('disabled-tmp') && enable == false)
                            $(value).attr('disabled', 'disabled').removeAttr('disabled-tmp');
                        else
                            $(value).attr('disabled', enable);
                    }
                    else {
                        if ($(value).attr('disabled-tmp')) {
                            $(value).removeAttr('disabled-tmp');
                            if (!$(value).attr('alwaysdisabled'))
                                $(value).attr('disabled', enable);
                        }
                        else {
                            if (!$(value).attr('alwaysdisabled')) {
                                if (enable == true)
                                    $(value).attr('disabled-tmp', 'disabled');
                                $(value).attr('disabled', enable);
                            }
                        }
                    }
                }
            });
        },
        AddSearchIconToDirtyFileds: function (DirtyFields) {
            if (DirtyFields == null) return;
            var DirtyInputs = [];
            var $form = $('#' + me.Config.formID)
            for (var i = 0; i < DirtyFields.length; i++) {
                if (DirtyFields[i].FieldName.indexOf("_") > -1) { DirtyFields[i].FieldName = DirtyFields[i].FieldName.replace(/_/g, ''); }
                var dirtyInput = $form.find('[name="' + DirtyFields[i].FieldName + '"],[cmsNamefield*="' + DirtyFields[i].FieldName + '"]');
                DirtyInputs.push(dirtyInput);
            }
            me.Filter.createFilterIcons(DirtyInputs, true)
        },
        ValidateValuesBeforeDoFilter: function (DirtyFields) {
            var isValid = true;
            $.each(DirtyFields, function (index, value) {
                switch (value.Type) {
                    case "CMSDateTime":
                        {
                            var valid = kendo.parseDate(value.Value)
                            if (valid == null) {
                                DirtyFields[index].valid = false;
                                isValid = false;
                                return false
                            }
                            break;
                        }

                    case "numeric":
                        {
                            var Input = $('#' + me.Config.formID).find("[name='" + value.FieldName + "']");
                            var Min = Number(Input.attr('data-val-range-min'));
                            var max = Number(Input.attr('data-val-range-max'));
                            if (Number(value.Value) < Min || Number(value.Value) > max) {
                                DirtyFields[index].valid = false;
                                isValid = false;
                                return false
                            }
                            break;
                        }
                    case "CMSDate":
                        {
                            var valid = kendo.parseDate(value.Value)
                            if (valid == null) {
                                DirtyFields[index].valid = false;
                                isValid = false;
                                return false
                            }
                            break;
                        }
                    case "combobox":
                        {
                            var Input = $('#' + me.Config.formID).find("[name='" + value.FieldName + "']");
                            if (!me.validator.validateInput(Input)) {
                                DirtyFields[index].valid = false;
                                isValid = false;
                                return false
                            }
                            break;
                        }

                    default:
                        var HeaderInput = $('#' + me.Config.formID + ' :input[name=' + DirtyFields[0].FieldName + ']')
                        if (HeaderInput.hasClass('CMSHeaderID')) {
                            if (!me.validator.validateInput(HeaderInput)) {
                                DirtyFields[index].valid = false;
                                isValid = false;
                            } else {
                                DirtyFields[index].valid = true;
                            }
                        }
                        break;
                }
            });

            return isValid;
        },
        DisableSomeValidationMessageInFilterMode: function (Disable) {
            var FieldsInputs = $('#' + me.Config.formID).find('.row').find(":input")
            if (Disable) {
                $.each(FieldsInputs, function (index, value) {
                    var CurrentInput = $(value);
                    if (CurrentInput.attr('data-val-required')) {
                        CurrentInput.attr('cms-data-val-required-Disabled', CurrentInput.attr('data-val-required'))
                        CurrentInput.removeAttr('data-val-required');
                    }
                    if (CurrentInput.attr('data-val-length-max')) {
                        CurrentInput.attr("cms-data-val-length-max-Disabled", $(value).attr('data-val-length-max'))
                        CurrentInput.removeAttr('data-val-length-max');
                    }
                    if (CurrentInput.attr('cms-inputdatatype') == "email") {
                        CurrentInput.attr('type', 'text')
                    }
                });
            } else {
                $.each(FieldsInputs, function (index, value) {
                    var CurrentInput = $(value);
                    if (CurrentInput.attr('cms-data-val-required-Disabled')) {
                        CurrentInput.attr('data-val-required', CurrentInput.attr('cms-data-val-required-Disabled'))
                        CurrentInput.removeAttr('cms-data-val-required-Disabled');
                    }
                    if (CurrentInput.attr('cms-data-val-length-max-Disabled')) {
                        CurrentInput.attr("data-val-length-max", $(value).attr('cms-data-val-length-max-Disabled'))
                        CurrentInput.removeAttr('cms-data-val-length-max-Disabled');
                    }

                    if (CurrentInput.attr('cms-inputdatatype') == "email") {
                        CurrentInput.attr('type', 'email')
                    }
                });
            }
        },
        GetDirtyFields: function () {
            var obj = $('#' + me.Config.formID).serializeObject();
            var FieldsInputs = $('#' + me.Config.formID).find('[class*=col-md]').find(':input');
            var DirtyFields = [];
            for (var prop in obj) {
                if (obj.hasOwnProperty(prop)) {
                    //_input for kendo controles
                    if (this.isThisFieldInMainForm(FieldsInputs, prop)) {
                        var fieldName = prop, $input = $(":input[name=" + fieldName + "]", '#' + me.Config.formID);
                        if (!cmsTools.isEmpty(obj[prop]) && ((prop.indexOf('_input') == -1 && $input.attr('data-role') != undefined) || (prop.indexOf('_input') == -1 && $input.attr('data-IncludeInFilter') == "1"))) {
                            DirtyFields[prop] = obj[prop];
                            var type = this.GetFieldType(prop, FieldsInputs);
                            //*******************************************************\\
                            var cmsNamefields = $('#' + me.Config.formID).find('.row').find(":input[name=" + fieldName + "]").attr('cmsNamefield');
                            if (!cmsTools.isEmpty(cmsNamefields)) {
                                var cmsNamefieldsList = cmsNamefields.split(',');
                                if (!cmsTools.isArabic()) { if (cmsNamefieldsList.length > 0) { fieldName = cmsNamefieldsList[0]; } }
                                else { if (cmsNamefieldsList.length > 1) { fieldName = cmsNamefieldsList[1]; } }
                            }
                            //*******************************************************\\
                            DirtyFields.push({ FieldName: fieldName, Value: obj[prop], Type: type, valid: true })
                        }
                    }
                }
            }
            return DirtyFields;
        },
        isThisFieldInMainForm: function (FieldsInputs, FieldName) {
            var isExisted = false;
            $.each(FieldsInputs, function (index, value) {
                if ($(value).attr('name') == FieldName) {
                    isExisted = true;
                    return false;
                }
            });
            return isExisted
        },
        ClearFilterUI: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            ConntainerDivObj.children('.toolbar_filterBtn').removeClass('hide');
            me.Core.openDefaultRecord();
            me.Filter.ResultSearchIDs = [];
            me.Filter.isFilteredEnabled = false;
            $('.filterResultCount.' + me.Config.toolbarDiv).hide();
            $('#' + me.Config.formID).find('.FilterSpan').remove();
            me.HtmlBuilder.buildOpenAutoCompleteKendo();
        },
        GetFieldType: function (prop, FieldsInputs) {
            var InputType = ""

            $.each(FieldsInputs, function (index, value) {
                if ($(value).attr('name') == prop) {
                    if ($(value).attr('cms-InputDatatype') == "datetime") {
                        InputType = "CMSDateTime"
                        return false;
                    }
                    if ($(value).attr('data-role') == "numerictextbox") {
                        InputType = "numeric"
                        return false;
                    }
                    if ($(value).attr('data-role') == "datepicker") {
                        InputType = "CMSDate"
                        return false;
                    }
                    if ($(value).attr('cms-InputDatatype') == "email") {
                        InputType = "CMSEmail"
                        return false;
                    }
                    if ($(value).attr('data-role') == "combobox") {
                        InputType = "combobox";
                        return false;
                    }
                    if ($(value).attr('data-role') == "datetimepicker") {
                        InputType = "KendoDateTime"
                        return false;
                    }
                    // InputType= "string"
                }
            });
            return InputType;
        },
        ResetFilter: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            ConntainerDivObj.children('.toolbar_filterBtn').removeClass('hide');
            //  ConntainerDivObj.children('.ClearFilter_Form_btn').addClass('hide').removeClass('showInline');
            me.Filter.ResultSearchIDs = [];
            me.Filter.isFilteredEnabled = false;
            me.Filter.InFilterMode = false;
            $('.filterResultCount.' + me.Config.toolbarDiv).hide();
            ConntainerDivObj.find('.toolbar_applyFilterBtn').addClass('hide');
            ConntainerDivObj.children('.toolbar_cancelFilterBtn').removeClass('showInline').addClass('hide');
            ConntainerDivObj.children('.toolbar_reApplyFilterBtn').removeClass('showInline').addClass('hide');
            me.Config.currentSearchDirtyFields = null;
            me.HtmlBuilder.buildOpenAutoCompleteKendo();
            me.Filter.removeFilterIcons()
        },
        GoToNext: function () {
            this.currentIndex++;
            if (cmsTools.isEmpty(this.ResultSearchIDs[this.currentIndex])) {
                me.Core.GetByID(this.ResultSearchIDs[this.ResultSearchIDs.length - 1]);
                this.currentIndex = this.ResultSearchIDs.length - 1;
            } else me.Core.GetByID(this.ResultSearchIDs[this.currentIndex]);
        },
        GoToLast: function () {
            me.Core.GetByID(this.ResultSearchIDs[this.ResultSearchIDs.length - 1]);
            this.currentIndex = this.ResultSearchIDs.length - 1;
        },
        GoToFirst: function () {
            me.Core.GetByID(this.ResultSearchIDs[0]);
            this.currentIndex = 0;
        },
        GoToPrev: function () {
            this.currentIndex--;
            if (cmsTools.isEmpty(this.ResultSearchIDs[this.currentIndex])) {
                me.Core.GetByID(this.ResultSearchIDs[0]);
                this.currentIndex = 0;
            } else me.Core.GetByID(this.ResultSearchIDs[this.currentIndex]);
        },
        ChangeCounter: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            if (this.ResultSearchIDs.length == 0) {
                $('.filterResultCount.' + me.Config.toolbarDiv).find('.filterResultOpenedIndex').text(this.currentIndex);
                return;
            }
            $('.filterResultCount.' + me.Config.toolbarDiv).find('.filterResultOpenedIndex').text(this.currentIndex + 1);
            $('.filterResultCount.' + me.Config.toolbarDiv).find('.RecordsCount').text(this.ResultSearchIDs.length);
        },
        GetNonFilteredFields: function () {
            var formObject = $('#' + me.Config.formID);
            var result = $.grep(formObject.find('[name]'), function (field, i) {
                if (!cmsTools.isEmpty(field.attributes.name)) {
                    return field.attributes.name.value.indexOf('.') > 0;
                }
                return false;
            });

            return result
        },
        GetFilteredFields: function () {
            //clear grid rows before get filtered fields to fix issue SERP-4660
            $.each(me.Config.detailGrids, function (index, value) {
                if (me.Filter.InFilterMode == true) {
                    $('#' + value).find(".k-grid-content").find("table").children("tbody").empty();
                }
            });
            var formObject = $('#' + me.Config.formID);
            var result = $.grep(formObject.find(':input[name][type!="hidden"]'), function (field, i) {
                if (!cmsTools.isEmpty(field.attributes.name)) {
                    return field.attributes.name.value.indexOf('.') <= 0 && field.attributes.name.value.indexOf('_') <= 0
                }
                return false;
            });
            return result;
        },
        IsFilteredField: function (field) {
            if (!cmsTools.isEmpty(field)) {
                return field.indexOf('.') <= 0 || $("[name='" + field + "']").attr('cms-InputDatatype') == "DropDownList";
            }
            //   var Control=$('[name='+field+']')
            return false;
        },
        removeFilterIcons: function () {
            var result = me.Filter.DisabledFields
            for (var i = 0; i < result.length; i++) {
                var input = $(result[i]);
                input.attr('readonly', 'readonly')
                if (input.attr('type') == "checkbox") {
                    input.attr('disabled', 'disabled')
                }
            }
            if (cmsTools.isArabic() == false) {
                $('#' + me.Config.formID).find('.FilterLabel-EN').remove();
                $('#' + me.Config.formID).find('.cms-fit-CheckBox-EN').remove();
            }
            if (cmsTools.isArabic() == false) {
                $('#' + me.Config.formID).find('.FilterLabel-EN').remove();
                $('#' + me.Config.formID).find('.cms-fit-CheckBox-EN').remove();
            }
            else {
                $('#' + me.Config.formID).find('.FilterLabel-AR').remove();
                $('#' + me.Config.formID).find('.cms-fit-CheckBox-AR').remove();
            }
            $('#' + me.Config.formID).find('.FilterSpan').remove();
        },
        createFilterIcons: function (DirtyFields, dontEnableDisabledInputs) {
            this.removeFilterIcons(); var FilteredResult = null;
            if (!cmsTools.isEmpty(DirtyFields)) FilteredResult = DirtyFields;
            else FilteredResult = this.GetFilteredFields();
            for (var i = 0; i < FilteredResult.length; i++) {
                var input = $(FilteredResult[i]);
                var parentDiv = input.closest('[class*="col-md-"]');
                if (input.attr("data-IncludeInFilter") == "0" || input.closest('.cms-filter-excluded').length > 0) continue;
                var labelClass = cmsTools.isArabic() ? "FilterLabel-AR" : "FilterLabel-EN"; var spanClass = "";
                if (input.attr('id')) {
                    if (input.attr('data-role') == "numerictextbox") {
                        spanClass = cmsTools.isArabic() ? "cms-fit-AR" : "cms-fit-EN";
                        parentDiv.find('.k-numerictextbox').append("<label class='" + labelClass + "'><span class='glyphicon glyphicon-search " + spanClass + "'></span></label>");
                    }
                    if (input.attr('data-role') == "datetimepicker") {
                        spanClass = cmsTools.isArabic() ? "cms-fit-combobox-AR" : "cms-fit-combobox-EN";
                        parentDiv.find('.k-picker-wrap').append("<label class='" + labelClass + "'><span  class='glyphicon glyphicon-search FilterSpan " + spanClass + "'></span></label>");
                    }
                    if (cmsTools.isEmpty(input.attr('data-role')) && input.is(':checkbox') == false) {
                        if (input.hasClass('CMSHeaderID')) {
                            spanClass = cmsTools.isArabic() ? "cms-fit-Input-HeaderID-AR" : "cms-fit-Input-HeaderID-EN";
                        }
                        else {
                            spanClass = cmsTools.isArabic() ? "cms-fit-Input-AR" : "cms-fit-Input-EN";
                        }
                        input.after("<span class='glyphicon FilterSpan glyphicon-search " + spanClass + "'></span>");
                    }

                    if (input.attr('data-role') == "dropdownlist") {
                        spanClass = cmsTools.isArabic() ? "cms-fit-dropdownlist-AR" : "cms-fit-dropdownlist-EN";

                        parentDiv.find('.k-dropdown').append("<label class='" + labelClass + "'><span class='glyphicon glyphicon-search " + spanClass + "'></span></label>");
                    }
                    if (input.attr('data-role') == "combobox") {
                        spanClass = cmsTools.isArabic() ? "cms-fit-combobox-AR" : "cms-fit-combobox-EN";
                        parentDiv.find('.k-dropdown-wrap').append("<label class='" + labelClass + "' ><span class='glyphicon glyphicon-search " + spanClass + "'></span></label>");
                    }
                    if (input.attr('data-role') == "datepicker") {
                        spanClass = cmsTools.isArabic() ? "cms-fit-combobox-AR" : "cms-fit-combobox-EN";
                        parentDiv.find('.k-picker-wrap').append("<label class='" + labelClass + "'><span  class='glyphicon glyphicon-search FilterSpan " + spanClass + "'></span></label>");
                    }
                    if (input.is(':checkbox')) {
                        spanClass = cmsTools.isArabic() ? "cms-fit-CheckBox-AR" : "cms-fit-CheckBox-EN";
                        input.after("<span class='glyphicon glyphicon-search " + spanClass + "'></span>")
                    }
                }
                if (dontEnableDisabledInputs != true) {
                    if (input.attr('readonly') == "readonly") {
                        this.DisabledFields.push(input);
                        input.removeAttr('readonly');
                    }
                    if (input.attr('type') == "checkbox" && input.attr('disabled') == 'disabled') {
                        this.DisabledFields.push(input);
                        input.removeAttr('disabled');
                    }

                    if (input.data('kendoComboBox')) {
                        input.data('kendoComboBox').enable(true)
                    }
                    if (input.data('kendoDropDownList')) {
                        input.data('kendoDropDownList').enable(true)
                    }

                    if (input.data('kendoDatePicker')) {
                        input.data('kendoDatePicker').enable(true)
                    }
                }
            }
        },
        ResetFilterWhenNoResult: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            ConntainerDivObj.find('.toolbar_applyFilterBtn').removeClass('hide');
            ConntainerDivObj.find('.toolbar_cancelFilterBtn').removeClass('hide').addClass('showInline');
            ConntainerDivObj.find('.toolbar_filterBtn').removeClass('showInline').addClass('hide');
            me.Filter.ResultSearchIDs = [];
            me.Filter.isFilteredEnabled = false;
            me.Filter.ToggleDoNotIncludeInFilter_ContainerEnableDisabledControls(me.Filter.InFilterMode);
        },
        AfterGetDataFromFilter: function () {
            var ConntainerDivObj = $('#' + me.Config.toolbarDiv);
            ConntainerDivObj.find('.toolbar_filterBtn').removeClass('showInline').addClass('hide');
        },
        DeleteFromResultSearchIDsArray: function () {
            var tempArray = me.Filter.ResultSearchIDs;
            me.Filter.ResultSearchIDs = [];
            for (var i = 0; i < tempArray.length; i++) {
                if (i != me.Filter.currentIndex) {
                    me.Filter.ResultSearchIDs.push(tempArray[i]);
                }
            }
            this.BuildNewAutoCompleteFilter()

            if (this.ResultSearchIDs.length == 0) {
                this.ClearFilterUI();
                return;
            }
            if (me.Filter.currentIndex == 0 && me.Filter.ResultSearchIDs.length > 0) {
                me.Filter.currentIndex = -1;
                this.GoToNextRecord();
                return;
            }
            if (me.Filter.ResultSearchIDs.length > 0) {
                this.GoToNextRecord();
                return;
            }
        },
        BuildNewAutoCompleteFilter: function () {
            var $searchTextBox = $("#textBoxSearch" + me.Config.formID);
            var autocomplete = $searchTextBox.data('kendoAutoComplete');
            if (!cmsTools.isEmpty(autocomplete)) autocomplete.destroy();
            var tempArray = [];
            if (cmsTools.isEmpty(me.Filter.ResultSearchObjects)) {
                for (var i = 0; i < me.Filter.ResultSearchIDs.length; i++) {
                    var o = {};
                    o[me.Config.primaryID] = me.Filter.ResultSearchIDs[i].toString()
                    tempArray.push(o);
                }
            } else { tempArray = me.Filter.ResultSearchObjects; }
            $searchTextBox.kendoAutoComplete({
                dataTextField: me.Config.searchTextField, dataValueField: me.Config.primaryID, filter: "startswith", ignoreCase: true,
                select: me.EventHandler.autoCompleteEventHandler, dataSource: { data: tempArray, pageSize: 20 }
            });
            $searchTextBox.parent().addClass('autocomplete-searchbox');
        },
        // enable/disable main functility in toolbar in filter mode
        ToggleActionButtonsOnFilter: function (doEnable) {
            var obj = $('#' + me.Config.toolbarDiv);
            if (doEnable) {
                $('#' + me.Config.formID).find('.k-grid-toolbar .k-grid-add').addClass('disabledButton').addClass('k-cms-grid-add').removeClass('k-grid-add')
                $('#' + me.Config.formID).find('.k-grid-toolbar .k-grid-import').addClass('disabledButton').addClass('k-cms-grid-import').removeClass('k-grid-import')
                obj.children('.toolbar_reApplyFilterBtn').removeClass('showInline').addClass('hide')
                obj.children('.toolbar_newBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_cloneBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_openBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_firstBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_prevBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_nextBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_lastBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_deleteBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.CancelRecord_Form_btn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_refreshBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.children('.toolbar_saveBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                obj.find('.toolbar_searchBtn').addClass('k-state-disabled').attr('disabled', 'disabled')
                var formButtons = $('#' + me.Config.formID).find('button.form-control:enabled');
                $.each(formButtons, function (index, value) {
                    $(value).prop('disabled', true);
                    $(value).addClass('k-state-disabled temporary-disabled');
                });
                var formUpload = $('#' + me.Config.formID).find('[data-role=upload]');
                $.each(formUpload, function (index, value) {
                    $(value).prop('disabled', true);
                    $(value).parent().prop('disabled', true);
                    $(value).parent().addClass('k-state-disabled temporary-disabled');
                });
            }
            else {
                $('#' + me.Config.formID).find('.k-grid-toolbar .k-cms-grid-add').removeClass('disabledButton').removeClass('k-cms-grid-add').addClass('k-grid-add')
                $('#' + me.Config.formID).find('.k-grid-toolbar .k-cms-grid-import').removeClass('disabledButton').removeClass('k-cms-grid-import').addClass('k-grid-import')
                obj.children('.toolbar_newBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_cloneBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_openBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_firstBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_prevBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_nextBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_lastBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_deleteBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.CancelRecord_Form_btn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_refreshBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.children('.toolbar_saveBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.find('.toolbar_searchBtn').removeClass('k-state-disabled').removeAttr('disabled')
                obj.find('[disabled-tmp]').removeAttr('disabled-tmp').attr('disabled', 'disabled');
                var formButtons = $('#' + me.Config.formID).find('button.form-control.temporary-disabled');
                $.each(formButtons, function (index, value) {
                    $(value).prop('disabled', false);
                    $(value).removeClass('k-state-disabled');
                    $(value).removeClass('temporary-disabled');
                });
                var formUpload = $('#' + me.Config.formID).find('[data-role=upload]');
                $.each(formUpload, function (index, value) {
                    $(value).prop('disabled', false);
                    $(value).parent().prop('disabled', false);
                    $(value).parent().removeClass('k-state-disabled');
                    $(value).parent().removeClass('temporary-disabled');
                });
            }
        },
        ResetFilterfterSave: function () {
            me.Filter.ResetFilter();
        },
        //call ChangeControls function with bass kendo widgit type
        ChangeUiControls: function (toKendoControls) {
            this.ChangeControls("kendoDropDownList", 'cms-InputDatatype="DropDownList"', toKendoControls)
            this.ChangeControls("kendoComboBox", 'cms-InputDatatype="kendoComboBox"', toKendoControls)
            this.ChangeControls("kendoDatePicker", 'cms-InputDatatype="datetime"', toKendoControls)
            this.ChangeControls("kendoDatePicker", 'cms-InputDatatype="date"', toKendoControls)
            this.ChangeControls("kendoNumericTextBox", 'cms-InputDatatype="integer"', toKendoControls, "#", 0)
            this.ChangeControls("kendoNumericTextBox", 'cms-InputDatatype="BigInteger"', toKendoControls, "n0", 0)
            this.ChangeControls("kendoNumericTextBox", 'cms-InputDatatype="Double"', toKendoControls, "n2", 2)
            this.ChangeControls("kendoDateTimePicker", 'data-role="datetimepicker"', toKendoControls)
        },
        // this function to change read only text box to kendo widgits and chane form input to use it in filter mode
        ChangeControls: function (kendoControlName, Htmlattribute, toKendoControls, format, decimals) {
            var Form = $('#' + me.Config.formID);
            var DisabledFields = Form.find("[" + Htmlattribute + "]");
            if (toKendoControls) {
                for (var i = 0; i < DisabledFields.length; i++) {
                    if (this.IsFilteredField(DisabledFields[i].name)) {
                        var HtmlControl = $(DisabledFields[i]);
                        HtmlControl.removeAttr("input-data").removeAttr('readonly').removeClass('form-control');
                        var id = HtmlControl.attr('id')
                        if (kendoControlName == "kendoDropDownList") {
                            this.ChangeToKendoDropDownList(id, HtmlControl.attr('FullURL'));
                        } else if (kendoControlName == "kendoComboBox") {
                            this.ChangeToKendoComboBox(id, HtmlControl.attr('FullURL'));
                        } else if (kendoControlName == "kendoDateTimePicker") {
                            this.ChangeFromkendoDateTimePickerToKendoDatePicker(id);
                        } else {
                            $('#' + id)[kendoControlName]({ decimals: decimals, format: format, placeholder: JSDict.toolBar.NumricPlaceHolder });
                        }
                    }
                }
            } else {
                if (Form.find('[input-data="inputReadonly"][' + Htmlattribute + "]").length == 0) {
                    for (var j = 0; j < DisabledFields.length; j++) {
                        if (this.IsFilteredField(DisabledFields[j].name)) {
                            var ReadOnnlyHtml = Form.find('input[name="' + $(DisabledFields[j]).attr('name') + '"]');
                            var ParentDiv = $(DisabledFields[j]).closest('div');
                            if (!ParentDiv.hasClass("cms-filter-excluded")) {
                                this.RemoveKendoNumericTextBox(DisabledFields[j], kendoControlName);
                                this.RemoveKendoComboBox(DisabledFields[j], kendoControlName);
                                this.RemovekendoDropDownList(DisabledFields[j], kendoControlName);
                                this.RemoveKendoDatePicker(DisabledFields[j], kendoControlName);
                                this.ChangeFromkendoDatePickerToKendoDateTimePicker(DisabledFields[j]);
                                if (ReadOnnlyHtml.attr('data-role') != "datetimepicker")
                                    ParentDiv.append(ReadOnnlyHtml.css('display', 'block').css('width', '').attr("readonly", true)
                                        .removeAttr('class').removeAttr('data-role').addClass('form-control'));
                                ParentDiv.find("label > span").parent().remove();
                            }
                        }
                    }
                }
            }
        },
        //change from KendoComboBox widgit to read only text box
        RemoveKendoComboBox: function (Control, kendoControlName) {
            if (kendoControlName == "kendoComboBox") {
                if ($(Control).data("kendoComboBox")) {
                    $(Control).data("kendoComboBox").destroy();
                }
                $(Control).closest('.k-combobox').remove();
            }
        },
        //change from ekendoDropDownList widgit to read only text box
        RemovekendoDropDownList: function (Control, kendoControlName) {
            if (kendoControlName == "kendoDropDownList") {
                if ($(Control).data("kendoDropDownList")) {
                    $(Control).data("kendoDropDownList").destroy();
                }
                $(Control).closest('.k-dropdown').remove();
            }
        },
        //change from KendoDatePicker widgit to read only text box
        RemoveKendoDatePicker: function (Control, kendoControlName) {
            if (kendoControlName == "kendoDatePicker") {
                if ($(Control).data("kendoDatePicker")) {
                    $(Control).data("kendoDatePicker").destroy();
                }
                $(Control).closest('.k-datepicker').remove();
            }
        },
        //change from KendoNumericTextBox widgit to read only text box
        RemoveKendoNumericTextBox: function (Control, kendoControlName) {
            if (kendoControlName == "kendoNumericTextBox") {
                if ($(Control).data("kendoNumericTextBox")) {
                    $(Control).data("kendoNumericTextBox").destroy();
                }
                $(Control).closest('.k-numerictextbox').remove();
            }
        },
        //change from read only text box KendoComboBox widgit
        ChangeToKendoComboBox: function (id, Url) {
            $('#' + id)["kendoComboBox"]({
                filter: "contains", highlightFirst: true, autoBind: false, dataTextField: "Text", dataValueField: "Value",
                placeholder: JSDict.toolBar.SelectPlaceholder,
                dataSource: {
                    serverFiltering: true,
                    transport: {
                        read: {
                            url: BaseUrl + Url,
                            data: function (e) {
                                if (e.filter && e.filter.filters && e.filter.filters[0]) {
                                    return { text: e.filter.filters[0].value };
                                } else { return { text: "" }; }
                            }
                        }
                    }
                }
            });
        },
        ChangeToKendoDropDownList: function (id, Url) {
            $('#' + id)["kendoDropDownList"]({
                dataTextField: "Text", dataValueField: "Value", autoBind: false,
                optionLabel: JSDict.toolBar.SelectPlaceholder,
                dataSource: { transport: { read: { dataType: "json", url: BaseUrl + Url } }, serverFiltering: true }
            });
        },
        ChangeFromkendoDateTimePickerToKendoDatePicker: function (id) {
            if ($('#' + id).data("kendoDateTimePicker")) {
                $('#' + id).data("kendoDateTimePicker").destroy();
            }
            var input = $('#' + id);
            var ParentDiv = $('#' + id).closest('div');
            $('#' + id).closest('.k-datetimepicker').remove();
            // $('#' + id).next('span.k-select').remove();
            ParentDiv.prepend(input)

            $('#' + id).kendoDatePicker();
            input.closest('.k-datepicker').removeClass('k-input')
        },
        ChangeFromkendoDatePickerToKendoDateTimePicker: function (input) {
            if ($(input).data('kendoDateTimePicker'))
                return;

            var oldInput = input;
            var ParentDiv = $(input).closest('div');

            if ($(input).attr('data-role') == "datetimepicker")
                if ($(input).data("kendoDatePicker")) {
                    $(input).data("kendoDatePicker").destroy();
                    ParentDiv.find('.k-datepicker').remove();
                    ParentDiv.find('.k-datetimepicker').remove();
                }

            ParentDiv.prepend(oldInput)
            $(oldInput).kendoDateTimePicker();
            $(oldInput).closest('.k-datetimepicker').removeClass('k-input')
        }
    };
    me.Init();
}
var toolbar = {
    resizeCardViews: function () {
        //setTimeout(function () {
        //    if (cmsTools.isMobileView() || cmsTools.isTabletView()) {//window.innerWidth < 600
        //        $.each($('div.card-view'), function (i, v) { $(v).css('width', '48%'); $(v).css('height', '65%'); });
        //    } else { $.each($('div.card-view'), function (i, v) { $(v).css('width', '18%'); }); }
        //}, 50);
    },
    ComboBox: {
        reset: function (combo) {
            combo.dataSource.data([]);
            combo.dataSource._filter = undefined;
            combo.value(null);
        },
        load: function (combo, model, value) {
            toolbar.ComboBox.reset(combo);
            if (model.CombosData) {
                var comboItem = model.CombosData[combo.element.attr("name")];
                if (comboItem) { combo.dataSource.add(comboItem); combo.value(value); combo.select(0); }
            } else if (cmsTools.isEmpty(value)) { combo.value(value); combo.dataSource.read({ text: value }); combo.trigger("change"); }
        },
    },
    loadImageFile: function (formID, clear, distinationKey) {
        if ($('#' + formID).find("img").length != 1) return;
        var img = $($('#' + formID).find("img")[0]);
        var input = $("#" + img.attr("id").replace("_Image", ""));
        var imgContainer = $("#" + formID + "ImageContainer");
        var file = $($('#' + formID).find("input[type=file]")[0]);
        imgContainer.html(""); imgContainer.prepend(img[0]);
        input.css("height", "0px").css("visibility", "hidden");
        if (clear == true) {
            img.hide(); input.val(null); file.val(null);
        }
        else {
            var imgName = input.val();
            if (cmsTools.isEmpty(imgName)) { img.hide() }
            else {
                imgContainer.append('<br/><a class="k-button" file="' + imgName + '" onclick="eKendo.form.logicalDeleteImage(this)"><span class="k-icon k-si-close"></span></a>');
                if (imgName.indexOf('/Images/') != -1) { img.attr("src", BaseUrl + imgName.substring(1, imgName.length)); }
                else { img.attr("src", distinationKey + imgName); } img.show();
            }
        }
    },
    loadImageView: function (formID, value, distinationKey) {
        if ($('#' + formID).find("img").length != 1) return;
        var img = $($('#' + formID).find("img")[0]);
        if (value.indexOf('/Images/') != -1) { img.attr("src", BaseUrl + value.substring(1, value.length)); }
        else { img.attr("src", BaseUrl + "Images/" + distinationKey + "/s-" + value); }
    },
    LoadViewFields: function (formID, model) {
        if (cmsTools.isEmpty(model)) { $.each($("[id^=" + formID + "]"), function (key, value) { $(value).val(''); }); return; }
        if (!cmsTools.isEmpty(model.toJSON)) { model = model.toJSON(); }
        if ($('#' + formID).is('form')) { toolbar.ResetFormFieldsOnly($('#' + formID)); }
        $.each(model, function (key, value) {
            if ($("#" + formID + "_" + key).length == 0) return;
            var dataField = $("#" + formID + "_" + key + '[data-role]', "#" + formID);
            if (dataField.length > 0) {
                if (dataField.attr('data-role') == "combobox") toolbar.ComboBox.load(dataField.data().handler, model, (value));
                else if (dataField.attr('data-role') == "datepicker") dataField.data().handler.value(cmsTools.GetDateTimeAsIs(value));
                else dataField.data().handler.value(value);
            } else {
                if ($("#" + formID + "_" + key).is('label')) $("#" + formID + "_" + key).html(value);
                else if ($("#" + formID + "_" + key).attr('cms-InputDatatype') == "datetime") {
                    $("#" + formID + "_" + key).val(eKendo.dateTime.formatDateTime(value))
                } else if ($("#" + formID + "_" + key).attr('cms-InputDatatype') == "date") {
                    $("#" + formID + "_" + key).val(eKendo.dateTime.formatDate(value))
                } else if ($("#" + formID + "_" + key).is('input[type=checkbox]')) {
                    $("#" + formID + "_" + key).prop("checked", (value == true ? true : false));
                    $("#" + formID + "_" + key).prop("checked", (value == true ? true : false));
                } else { $("#" + formID + "_" + key).val(value); }
            }
        });
    },
    ResetFormFieldsOnly: function ($form) {
        $form.find('label[id]').text('');
        $form.find('span.k-tooltip-validation').hide();
        $form.find('form,input,div,textarea').each(function (index, cmp) {
            if (!$(cmp).hasClass("pageSizeNumaric")) {
                var dataRole = $(this).attr('data-role');
                if (dataRole == null) {
                    if ($(this).attr('type') == "checkbox") $(this).prop("checked", false);
                    else $(this).val(null);
                }
            }
        });
    },
}
//eKendo----------------------------------
var eKendo = {
    popover: {
        ticketInfo: function (divID, containerID) {
            var popoverStyle = $('body').hasClass('k-rtl') ? "right:35%" : "left:35%";
            var popoverTemplate = '<div class="popover" style="right"><div class="arrow"></div><div class="popover-content" style="color:black;background-color:#fbe2b4;"></div></div>';
            $('#' + divID).popover({
                container: ('#' + containerID), title: "",
                html: true, trigger: 'manual', content: "<p>hola</p>", placement: "top",
                template: popoverTemplate
            }).click(function (e) {
                if (e.isDefaultPrevented()) return;
                $($(e)[0].target).popover('toggle'); e.preventDefault()
            });
        },
    },
    nestedGrid: {
        init: function (e) {//we need to call the init function when user click on detail buttin in parent grid
            var parentGrid = e.sender; var nestedGrid = e.detailRow.find("div.k-grid").data("kendoGrid");
            if (nestedGrid.initiated == true) return; nestedGrid.DirtyDataSource = [];
            var parentFieldValue = parseInt(nestedGrid.element.attr("id").split("Nested")[1]);
            if (parentGrid.DirtyChildsRecords.length == 0) nestedGrid.DirtyDataSource = [];
            else {
                var nestedDataInfo = $.grep(parentGrid.DirtyChildsRecords, function (obj) { return obj.id == parentFieldValue })[0];
                if (nestedDataInfo && nestedDataInfo.NestedData) nestedGrid.DirtyDataSource = nestedDataInfo.NestedData;
            }
            nestedGrid.dataSource._page = 1;
            nestedGrid.dataSource._skip = 0;
            nestedGrid.dataSource._filter = null;
            nestedGrid.startSequenceOfNewRecords = -1;
            nestedGrid.headerId = parentGrid.headerId;
            nestedGrid.Authentication = parentGrid.Authentication;
            nestedGrid.dataSource._take = nestedGrid.dataSource._pageSize;
            eKendo.grid.columns.autoResize({ sender: nestedGrid });
            if (nestedGrid.dataSource.originalSort) nestedGrid.dataSource._sort = nestedGrid.dataSource.originalSort;
            nestedGrid.dataSource.transport.options.read.data = function (e) {
                e["id"] = parentFieldValue;
                if (nestedGrid.DirtyDataSource && nestedGrid.DirtyDataSource.length > 0) {
                    var recordsAsString = "[";
                    $.map(nestedGrid.DirtyDataSource, function (a) { recordsAsString += JSON.stringify(a) + ','; });
                    e['dirtyRecords'] = recordsAsString.substring(',', recordsAsString.length - 1) + "]";
                } return e;
            };
            nestedGrid.initiated = true;
            nestedGrid.dataSource.read();
        },
        isNested: function (grid) {
            return grid.element.attr("parentid") !== undefined && grid.element.attr("parentmodelid") !== undefined;
        },
        isParent: function (grid) {
            return grid.element.attr("parent") == "1";
        },
        saveRecord: function (e) {
            if (e.model.isNew() == false) editableGrid.setSelectedRowAfterSave(e.sender);
            if (e.model.dirty == false && e.model.isNew() == false) { return; } var grid = e.sender;
            if (grid.customComboBoxValidator && grid.customComboBoxValidator.validate() == false) { e.preventDefault(); return; }
            e.model.dirty = false;
            if (e.model.isNew()) {//insert record
                e.model[e.model.idField] = editableGrid.getNextNewID(grid.DirtyDataSource, e.model.idField);
                e.model._defaultId = -1; grid.DirtyDataSource.push($.extend({}, e.model));
                var total = grid.dataSource._total;
                grid.dataSource.data(grid.dataSource._data.slice(0, grid.dataSource._pageSize));
                if (total > grid.dataSource._pageSize) eKendo.grid.buildPagerButtonsAfterInsert(grid, total);
            } else {
                var hasChanged = false; var fieldID = e.model.idField;
                var originalRecord = $.grep(grid.dataSource._pristineData, function (rec, i) { return rec[fieldID] == e.model[fieldID] && e.model.id > 0; })[0];
                if (originalRecord) {
                    $.each(originalRecord, function (prop) { if (originalRecord[prop] != e.model[prop]) hasChanged = true; });
                } else hasChanged = true;
                var originalDirtyRecord = $.grep(grid.DirtyDataSource, function (rec, i) { return rec[fieldID] == e.model[fieldID]; })[0];
                if (originalDirtyRecord == null) grid.DirtyDataSource.push($.extend({}, e.model));
                else if (hasChanged == false) {
                    $.grep(grid.DirtyDataSource, function (rec, i) {
                        if (rec) return rec[fieldID] == e.model[fieldID] ? grid.DirtyDataSource.splice(i, 1) == originalDirtyRecord : false;
                    });
                } else {
                    grid.DirtyDataSource = $.grep(grid.DirtyDataSource, function (m) { return m[fieldID] != e.model[fieldID]; });
                    grid.DirtyDataSource.push($.extend({}, e.model));
                }
            } grid.afterSaveRequest = true; eKendo.nestedGrid.updateDirtyChildsRecords(grid);
        },
        removeRecord: function (e) {
            var currentRecordIndex = e.sender.current().parent().index();
            var grid = e.sender; grid.dataSource.remove(e.model); grid.dataSource._destroyed = [];
            grid.DirtyDataSource = $.grep(grid.DirtyDataSource, function (m) { return m[e.model.idField] != e.model[e.model.idField] });
            if (e.model.id > 0) { e.model.IsDeleted = true; grid.DirtyDataSource.push(e.model); }
            eKendo.nestedGrid.updateDirtyChildsRecords(grid);
            //--------------------------------------------------------------------------
            if (grid.dataSource.view().length == 0) { grid.dataSource.page(grid.dataSource._page - 1); }
            else if (grid.dataSource._total == grid.dataSource._pageSize) { grid.dataSource.read(); }
            grid.pager.element.find(".k-pager-info").text(String.format(grid.pager.options.messages.display,
                grid.dataSource._page, grid.dataSource.view().length, grid.dataSource._total));
            var interval = setTimeout(function () {
                grid.current($($(grid.tbody.children()[currentRecordIndex]).children()[0]));
                $($($(grid.tbody.children()[currentRecordIndex]).children()[0]).children()[1]).focus();
                clearTimeout(interval);
            }, 10); e.preventDefault(); return;
        },
        detailExpand: function (e) {
            eKendo.nestedGrid.init(e);
        },
        detailCollapse: function (e) {
        },
        columnResize: function (e) {
            var totalWidth = e.sender.element.width() - e.oldWidth + e.newWidth;
            eKendo.nestedGrid.resizeGrid(e.sender, totalWidth);
        },
        columnHide: function (e) {
            var totalWidth = e.sender.element.width() - parseInt(e.column.width);
            eKendo.nestedGrid.resizeGrid(e.sender, totalWidth);
        },
        columnShow: function (e) {
            var totalWidth = e.sender.element.width() + parseInt(e.column.width);
            eKendo.nestedGrid.resizeGrid(e.sender, totalWidth);
        },
        resizeGrid: function (grid, totalWidth) {
            var gridDiv = grid.element;
            gridDiv.parent().css("padding", "0px");
            gridDiv.css("border", "1px solid").width(totalWidth);
            gridDiv.find(".k-grid-header").css("padding", "0px").width(totalWidth - 1);
            gridDiv.find(".k-grid-content").css("padding-bottom", "15px").width(totalWidth);
            gridDiv.find(".k-grid-content").css("height", "auto").css("overflow-x", "hidden");
            gridDiv.find(".k-grid-pager").css("padding-left", "0").css("padding-right", "0").width(totalWidth);
            gridDiv.find(".k-grid-toolbar").css("padding-left", "0").css("padding-right", "0").width(totalWidth);
        },
        updateDirtyChildsRecords: function (grid) {
            var fieldID = grid.dataSource.options.schema.model.id;
            var parentFieldID = grid.element.attr("parentmodelid");
            var parentFieldValue = parseInt(grid.element.attr("id").split("Nested")[1]);
            var parentGrid = $("#" + grid.element.attr("parentid")).data("kendoGrid");
            $.each(grid.DirtyDataSource, function (i, model) { model[parentFieldID] = parentFieldValue });
            parentGrid.DirtyChildsRecords = $.grep(parentGrid.DirtyChildsRecords, function (obj) { return obj.id != parentFieldValue });
            parentGrid.DirtyChildsRecords.push({ id: parentFieldValue, NestedData: grid.DirtyDataSource });
        },
        appendNestedData: function (parentGrid) {
            if (parentGrid.DirtyChildsRecords.length == 0) return;
            var fieldID = parentGrid.dataSource.options.schema.model.id;
            $.each(parentGrid.DirtyChildsRecords, function (i, nestedInfo) {
                var dirtyRecord = $.grep(parentGrid.DirtyDataSource, function (m) { return m[fieldID] == nestedInfo.id })[0];
                if (dirtyRecord) { if (!dirtyRecord.IsDeleted) dirtyRecord.NestedGrid = nestedInfo.NestedData }
                else {
                    dirtyRecord = $.grep(parentGrid.dataSource._pristineData, function (model) { return model[fieldID] == nestedInfo.id })[0];
                    dirtyRecord.NoChange = true; dirtyRecord.NestedGrid = nestedInfo.NestedData; parentGrid.DirtyDataSource.push(dirtyRecord);
                }
            });
        },
    },
    listGrid: {
        toggleLoadingMask: function (dataSource, enable) {
            var gridID = dataSource.options.transport.read.url.split('/')[2].replace('Read', '');
            if (gridID.indexOf('?') != -1) {
                var splittedId = gridID.split('?');
                gridID = splittedId[0] + splittedId[1].split('=')[1];
            }
            $('#' + gridID).find("div.k-grid-content:first").busyIndicator(enable);
        },
        editEvent: function (e) {
            //Rename Editable Grid Column IDs on Grid Edit mode-----------
            var grid = e.sender; var gridReference = grid.element.attr('id') + '_'; grid.currentIndex = e.container.index();
            $.each(e.container.find('input[class="k-textbox"]'), function (i, input) { input.id = gridReference + input.name });
            $.each(e.container.find('input[data-role="datepicker"]'), function (i, input) { input.id = gridReference + input.name });
            $.each(e.container.find('input[data-role="dropdownlist"]'), function (i, input) { input.id = gridReference + input.name });
            $.each(e.container.find('input[data-role="numerictextbox"]'), function (i, input) { input.id = gridReference + input.name });
            if (grid.editable) $(grid.editable.element.find("input")[0]).focus(); grid.select(e.container);
            eKendo.grid.comboBox.readComboBoxInsideGrid(e); eKendo.grid.readDatePickerInsideGrid(e);
            if (e.model.isNew()) {
                e.container.find('a.k-plus').remove();
                e.container.find('a.k-grid-update').html('<span class="k-icon k-i-plus"></span>' + JSDict.others.Add);
                if ($.isFunction((window[gridReference + 'OnAdd']))) window[gridReference + 'OnAdd'](e);
                var td = e.container.parent().parent().parent().parent().parent();
                var nestedGrid = e.container.parent().parent().parent().parent();
                if (nestedGrid && td.hasClass('k-detail-cell')) {
                    var splittedID = nestedGrid.attr('id').split('Grid');
                    var parentGrid = nestedGrid.parent().closest('div.k-grid').data('kendoGrid');
                    e.model[parentGrid.dataSource.options.schema.model.id] = parseInt(splittedID[1]);
                }
            }
            else {
                if ($.isFunction((window[gridReference + 'OnEdit']))) window[gridReference + 'OnEdit'](e);
            }
        },
        saveEvent: function (e) {
            if (e.model.dirty == false) { eKendo.listGrid.setSelectedRowAfterSave(e.sender.element.attr('id')); }
        },
        deleteEvent: function (e) {
            var grid = e.sender; var gridReference = grid.element.attr('id') + '_'; grid.currentIndex = e.row.index();
            if ($.isFunction((window[gridReference + 'beforeDelete']))) window[gridReference + 'beforeDelete'](e.model);
        },
        gridErrorHandler: function (e) {
            if (e.status == "customerror" && e.errors) {
                $.each(e.errors, function (name, value) {
                    sweetalert2.error(value.errors[0]);
                });
            } else {
                errorMsg = e.xhr.responseText.replace('body {font-family:"Verdana";font-weight:normal;font-size: .7em;color:black;}', '');
                cmsAlertify.alert(errorMsg, null, 'Error Code: ' + e.xhr.status);
            }
        },
        requestStartEvent: function (e) {
            eKendo.listGrid.toggleLoadingMask(e.sender, true);
        },
        requestEndEvent: function (e) {
            eKendo.listGrid.toggleLoadingMask(e.sender, false);
            if (e.type == "destroy") {
                if (e.response == 'success') cmsAlertify.success(String.format(JSDict.Messages.DeleteMessage, e.sender.modelName));
                else { e.sender.read(); sweetalert2.error(e.response); }
                return;
            }
            if (e.response && e.response.Errors) { e.sender.hasError = true; return; }
            if (e.type == "update") cmsAlertify.success(String.format(JSDict.Messages.SavedMessage, e.sender.modelName));
            else if (e.type == "create") cmsAlertify.success(String.format(JSDict.Messages.SavedMessage, e.sender.modelName));
            //if (e.type == "destroy") {
            //    if (e.response != "success") { alert(e.response.Msg); e.sender.read(); }
            //    else cmsAlertify.success(String.format(JSDict.Messages.DeleteMessage, e.sender.modelName));
            //} else if (e.type == "update") {
            //    if (e.response.Msg) { alert(e.response.Msg); e.sender.read(); }
            //    else cmsAlertify.success(String.format(JSDict.Messages.SavedMessage, e.sender.modelName));
            //} else if (e.type == "create") {
            //    if (e.response.Msg) { alert(e.response.Msg); e.sender.read(); }
            //    else { cmsAlertify.success(String.format(JSDict.Messages.SavedMessage, e.sender.modelName)); e.sender.read(); }
            //}
            //eKendo.listGrid.setSelectedRowAfterSave(e.sender.gridID);
        },
        DataBindingEvent: function (e) {
            if (e.sender.dataSource.hasError == true) { e.sender.dataSource.hasError = null; e.preventDefault(); }
        },
        DataBoundEvent: function (e) {
            var grid = e.sender;
            if (grid.dataSource.filter() == null) grid.element.find('.k-grid-clearfilter').attr('disabled', true).addClass('disabledButton');
            else grid.element.find('.k-grid-clearfilter').attr('disabled', false).removeClass('disabledButton');
            grid.dataSource.modelName = grid.element.attr("modelName"); grid.dataSource.gridID = grid.element.attr("id");
            //grid.element.find("a.k-grid-edit").attr('title', JSDict.toolBar.EditAction);
            //grid.element.find("a.k-grid-cancel").attr('title', JSDict.toolBar.CancelAction);
            //grid.element.find("a.k-grid-update").attr('title', JSDict.toolBar.UpdateAction);
            //grid.element.find("a.k-grid-delete").attr('title', JSDict.toolBar.DeleteAction);
            //grid.element.kendoTooltip({ filter: "button[title],a[title],label[title]" });
            if (grid.pager) setTimeout(function () { grid.pager.element.find("a.k-link").removeAttr("tabindex").removeAttr("title") }, 50);
            var gridRef = grid.element.attr('id') + '_'; if ($.isFunction((window[gridRef + 'DataBound']))) window[gridRef + 'DataBound'](e);
        },
        setSelectedRowAfterSave: function (gridID) {
            var grid = $("#" + gridID).data('kendoGrid');
            if (!grid || grid.currentIndex == null) return;
            var interval = setTimeout(function () {
                grid.select(grid.tbody.children()[grid.currentIndex]);
                grid.current($($(grid.tbody.children()[grid.currentIndex]).children()[0]));
                $($($(grid.tbody.children()[grid.currentIndex]).children()[0]).children()[0]).focus();
                clearTimeout(interval);
            }, 10);
        },
        clearFilter: function (e) {
            var grid = $(e).closest("div.k-grid").data('kendoGrid'); if (!grid) return;
            grid.dataSource._filter = null; grid.dataSource.read();
        },
        exportToExcel: function (e) {
            var grid = $(e).closest("div.k-grid").data('kendoGrid'); if (!grid) return;
            var data = grid.dataSource.data(); var columns = [];
            if ($.isFunction(data.toJSON)) data = data.toJSON();
            for (var i = 0; i < grid.columns.length; i++) {
                var column = grid.columns[i];
                if (cmsTools.isEmpty(column.command) && (cmsTools.isEmpty(column.hidden) || !column.hidden)) {
                    columns.push({ field: column.field, title: column.title, template: column.template, values: column.values });
                }
            }
            var headers = []; var columnsHeaders = [];
            for (var key in columns) {
                headers.push({ value: columns[key].title, color: "#ffffff", background: "#7A7A7A" });
                columnsHeaders.push({ autoWidth: true });
            }
            var rows = [{ cells: headers }];
            for (var i = 0; i < data.length; i++) {
                var cells = [];
                for (var key in columns) {
                    var column = columns[key];
                    if (column.values && data[i][column.field]) {
                        var fieldData = column.values.filter(function (el) {
                            if (data[i][column.field] && el.value) {
                                return el.value.toString() == data[i][column.field].toString();
                            }
                        })[0].text;
                    } else if (column.template && column.template.indexOf('glyphicon') < 0) {
                        var template = kendo.template($($.parseHTML(column.template)).text());
                        var fieldData = template(data[i]);
                    } else {
                        var fieldData = data[i][column.field];
                        if (column.field.indexOf(".") > -1 && data[i][column.field.split(".")[0]]) {
                            fieldData = data[i][column.field.split(".")[0]][column.field.split(".")[1]]
                        }
                    } cells.push({ value: fieldData });
                } rows.push({ cells: cells });
            }
            var workbook = new kendo.ooxml.Workbook({ sheets: [{ columns: columnsHeaders, rows: rows, filter: { from: 0, to: columnsHeaders.length - 1 } }] });
            kendo.saveAs({
                dataURI: workbook.toDataURL(),
                fileName: "cms_ERP_EXCEL_Export_" + eKendo.dateTime.formatDateTime(new Date()) + ".xlsx",
                //proxyURL: BaseUrl + "Common/ExportButtonSave"
            });
        },
        openCurrentRecord: function (e) {
            var grid = $(e.target).closest("div.k-grid").data('kendoGrid'); if (!grid) return;
            var idValue = grid.current().next().text();
            var ViewPath = cmsTabs.tabItems[$("#Main").data("kendoTabStrip").tabGroup.find(".k-state-active").index() - 1].replace("List", "Detail");
            cmsTabs.open(ViewPath + "?id=" + idValue, idValue);
        },
        innerListGridDataBoundEvent: function (e) {
            var grid = e.sender;
            eKendo.grid.buildGridPager(e); eKendo.grid.columns.autoResize(e);
            if (grid.dataSource.filter() == null) grid.element.find('.k-grid-clearfilter').attr('disabled', true).addClass('disabledButton');
            else grid.element.find('.k-grid-clearfilter').attr('disabled', false).removeClass('disabledButton');
            grid.element.kendoTooltip({ filter: "button[title],a[title],label[title]" });
            //export button----------------------------------------------------------------------
            if (grid.element.find('.k-grid-export').length > 0) {
                if (grid.dataSource.total() == 0) grid.element.find('.k-grid-export').attr('disabled', true).addClass('disabledButton').unbind("click");
                else grid.element.find('.k-grid-export').attr('disabled', false).removeClass('disabledButton').click(eKendo.grid.exportToExcelBtnClick);
            }
        },
    },
    grid: {
        mobileView: null,
        setMobileView: function (gridid) {
            var grid = $(gridid).data('kendoGrid');
            if (grid != null) {
                eKendo.grid.columns.findDefaultVisiable(grid);
                if (grid.options.editable.mode != 'inline') {
                    // extraKendo.grid.columns.findRequired(grid);
                    // extraKendo.grid.columns.hideOptinal(grid)
                    eKendo.grid.columns.showOnlyFirstThree(grid);
                    eKendo.grid.columns.resizeWidth(grid);
                    eKendo.grid.mobileView = true;
                }
                eKendo.grid.columns.resizeWidth(grid);
            }
        },
        getExpectedIDValues: function (gridID) {
            var grid = $('#' + gridID).data('kendoGrid'); if (!grid) return "";
            var fieldValues = [];
            if (grid.DirtyDataSource && grid.DirtyDataSource.length > 0) {
                $.each(grid.DirtyDataSource, function (i, model) {
                    if (model["id"] > 0) fieldValues.push(model["id"]);
                });
            }
            if (grid.editable && grid.editable.options.model["id"] > 0) {
                fieldValues.push(grid.editable.options.model["id"]);
            }
            return fieldValues.join('|');
        },
        getExpectedFieldValues: function (gridID, fieldName) {
            var grid = $('#' + gridID).data('kendoGrid'); if (!grid) return "";
            var fieldValues = [];
            if (grid.DirtyDataSource && grid.DirtyDataSource.length > 0) {
                $.each(grid.DirtyDataSource, function (i, model) {
                    if (model["IsDeleted"] == false) fieldValues.push(model[fieldName]);
                });
            }
            if (grid.editable) {
                fieldValues = jQuery.grep(fieldValues, function (value) { return value != grid.editable.options.model[fieldName]; });
            }
            return fieldValues.join('|');
        },
        onReadActionError: function (e) {
            alert("Error occurred while importing from excel: " + e.errorThrown);
        },
        exportToExcelBtnClick: function (e) {
            var grid = $(e.target).closest("div.k-grid").data('kendoGrid');
            var data = grid.dataSource.data();
            if ($.isFunction(data.toJSON)) data = data.toJSON();
            var columns = [];
            for (var i = 0; i < grid.columns.length; i++) {
                var column = grid.columns[i];
                if (cmsTools.isEmpty(column.command) && (cmsTools.isEmpty(column.hidden) || !column.hidden)) {
                    columns.push({ field: column.field, title: column.title, template: column.template, values: column.values });
                }
            }
            var headers = []; var columnsHeaders = [];
            for (var key in columns) {
                headers.push({ value: columns[key].title, color: "#ffffff", background: "#7A7A7A" });
                columnsHeaders.push({ autoWidth: true });
            }
            var rows = [{ cells: headers }];
            for (var i = 0; i < data.length; i++) {
                var cells = [];
                for (var key in columns) {
                    var column = columns[key];
                    if (column.values && data[i][column.field]) {
                        var fieldData = column.values.filter(function (el) {
                            if (data[i][column.field] && el.value) {
                                return el.value.toString() == data[i][column.field].toString();
                            }
                        })[0].text;
                    }
                    else if (column.template && column.template.indexOf('glyphicon') < 0) {
                        var template = kendo.template($($.parseHTML(column.template)).text());
                        var fieldData = template(data[i]);
                    }
                    else {
                        var fieldData = data[i][column.field];
                        if (column.field.indexOf(".") > -1 && data[i][column.field.split(".")[0]]) {
                            fieldData = data[i][column.field.split(".")[0]][column.field.split(".")[1]]
                        }
                    } cells.push({ value: fieldData });
                } rows.push({ cells: cells });
            }
            var workbook = new kendo.ooxml.Workbook({
                sheets: [{ columns: columnsHeaders, rows: rows, filter: { from: 0, to: columnsHeaders.length - 1 } }]
            });
            kendo.saveAs(
                {
                    dataURI: workbook.toDataURL(),
                    fileName: "cms_ERP_EXCEL_Export_" + eKendo.dateTime.formatDateTime(new Date()) + ".xlsx",
                    proxyURL: BaseUrl + "Common/ExportButtonSave"
                }
            );
        },
        importFromExcelBtnClick: function (e) {
            var fileInfo = e.target.files[0]; if (!fileInfo) { return; }
            $(this).val(""); var reader = new FileReader();
            reader.readAsBinaryString(fileInfo);
            reader.onload = function (evt) {
                try {
                    var binaryFile = null;
                    if (!evt) binaryFile = btoa(reader.content);
                    else binaryFile = btoa(evt.target.result);
                    var xlsxObj = xlsx(binaryFile);
                    if (!xlsxObj || xlsxObj.worksheets.length == 0) { alert("No sheets in the excel file!"); return; }
                    var workSheetData = xlsxObj.worksheets[0].data;
                    if (!workSheetData || workSheetData.length == 0) { alert("The excel sheet is empty!"); return; }
                    var headerRow = workSheetData[0]; var sheetColumns = []; var databaseFields = []; var headerIndex = 1;
                    while (headerRow == undefined) { headerRow = workSheetData[headerIndex]; headerIndex++ }
                    $.each(headerRow, function (i, obj) { if (obj && !cmsTools.isEmpty(obj.value)) sheetColumns.push(obj.value) });
                    var grid = $(e.target).closest("div.k-grid").data('kendoGrid');
                    var matchCount = 0; var gridHasComboOrDropDown = false;
                    $.each(sheetColumns, function (i, name) {
                        var matchCol = $.map(grid.columns, function (c, i) { if (c.title && c.title.trim().toLowerCase() == name.trim().toLowerCase()) { return c; } })[0];
                        if (matchCol) {
                            matchCount++;
                            if (matchCol.editor && matchCol.editor.indexOf("kendoComboBox") != -1) {
                                databaseFields.push(matchCol.field.replace("Name", "ID")); gridHasComboOrDropDown = true;
                            } else if (matchCol.editor && matchCol.editor.indexOf("kendoDropDownList") != -1) {
                                databaseFields.push(matchCol.field.replace("GUID", "Code")); gridHasComboOrDropDown = true;
                            }
                            else databaseFields.push(matchCol.field);
                        } else databaseFields.push(name.trim());
                    });
                    if (databaseFields.length != matchCount) { alert("Columns Mapping is not correct for this grid!"); return; }
                    var importedRecords = []; var gridModel = grid.dataSource.options.schema.model;
                    for (var i = headerIndex; i < workSheetData.length; i++) {
                        if (workSheetData[i]) {
                            var isEmptyRow = true;
                            $.each(workSheetData[i], function (index, obj) {
                                if (obj && obj.value.toString().toLowerCase() != "nan"
                                    && obj.value.toString().toLowerCase() != "null"
                                    && obj.value.toString().toLowerCase() != "invalid date") { isEmptyRow = false; return false; }
                            });
                            if (isEmptyRow == true) continue; var model = {};
                            $.each(workSheetData[i], function (index, obj) {
                                model[databaseFields[index]] = (!obj
                                    || obj.value.toString().toLowerCase() == "nan"
                                    || obj.value.toString().toLowerCase() == "null") ? null
                                    : obj.value;
                            });
                            for (var field in model) {
                                if (model[field] == undefined) model[field] = null;
                                if (gridModel.fields[field].type == "number" && isNaN(model[field])) {
                                    var number = parseInt(model[field], 10);
                                    model[field] = isNaN(number) ? null : number;
                                }
                                if (gridModel.fields[field].type == "date" && model[field]) model[field] = kendo.parseDate(model[field], "dd/mm/yyyy");
                            } importedRecords.push(model);
                        }
                    }
                    //if the grid contains combo or dropdown we need to request server to get the GUIDs of ids
                    if (gridHasComboOrDropDown) {
                        var splittedID = grid.element.attr("id").split("Detail");
                        var headerId = $("#" + grid.headerId).val();
                        var obj = { importedRecords: importedRecords, Id: headerId }
                        $.ajax({
                            url: BaseUrl + splittedID[0] + "/" + splittedID[1] + "_Import",
                            type: "Post", contentType: 'application/json',
                            data: JSON.stringify({ 'importedRecords': importedRecords, 'Id': headerId }),
                            success: function (result) { eKendo.grid.bindDataAfterImport(grid, result) },
                        });
                    } else eKendo.grid.bindDataAfterImport(grid, importedRecords);
                    if (window.navigator.userAgent.indexOf("MSIE") >= 0) $(e.target).replaceWith($(e.target).clone(true));
                } catch (err) { alert("Error occurred while importing from excel: " + err); }
            };
        },
        bindDataAfterImport: function (grid, importedRecords) {
            var gridModel = grid.dataSource.options.schema.model;
            if (!grid.DirtyDataSource) grid.DirtyDataSource = [];
            $.each(importedRecords, function (i, model) {
                model["dirty"] = true; model["IsDeleted"] = false;
                model.id = (grid.DirtyDataSource.length + 1) * -1;
                model[gridModel.id] = model.id; grid.DirtyDataSource.push(model);
            });
            if ($.isFunction(window[grid.element.attr("id") + "_beforeImportRead"])) {
                window[grid.element.attr("id") + "_beforeImportRead"](grid.DirtyDataSource);
            }
            var newDataSourceData = [];
            $.each(grid.DirtyDataSource, function (i, m) { newDataSourceData.push(m); });
            $.each(grid.dataSource._data, function (i, m) { newDataSourceData.push(m); });
            var sort = grid.dataSource._sort[0];
            if (sort.dir == "asc") newDataSourceData.sort(function (a, b) { return parseFloat(a[sort.field]) - parseFloat(b[sort.field]); });
            else { newDataSourceData.sort(function (a, b) { return parseFloat(b[sort.field]) - parseFloat(a[sort.field]); }); }
            grid.dataSource.data(newDataSourceData.slice(0, grid.dataSource._pageSize));
            if (newDataSourceData.length > grid.dataSource._pageSize) eKendo.grid.buildPagerButtonsAfterInsert(grid, newDataSourceData.length);
        },
        toggleGridSize: function (e) {
            var grid = $(e).closest('[data-role="grid"]').data("kendoGrid");
            if (grid.maximized == true) {
                grid.maximized = false; e.title = JSDict.KendoEditor.maximize;
                grid.element.css("height", "auto"); grid.content.height(303);
                $(e).find("i").removeClass("k-i-restore").addClass("k-i-maximize");
                $("div[id=" + grid.element.attr("id") + "_tt_active]").find("div.k-tooltip-content").text(JSDict.KendoEditor.maximize);
            }
            else {
                e.title = JSDict.KendoEditor.restore;
                grid.maximized = true; grid.element.height(700); grid.content.height(610);
                $(e).find("i").addClass("k-i-restore").removeClass("k-i-maximize");
                $("div[id=" + grid.element.attr("id") + "_tt_active]").find("div.k-tooltip-content").text(JSDict.KendoEditor.restore);
            }
        },
        clearFilterBtnClick: function (e) {
            var grid = $(e).closest("div.k-grid").data('kendoGrid');
            if (grid && grid.dataSource && grid.dataSource._filter) grid.dataSource.filter({});
        },
        customDeleteBtnClick: function (e) {
            var grid = $(e).closest("div.k-grid").data('kendoGrid'); if (!grid) return;
            grid.options.editable.confirmation = null;
            cmsAlertify.confirm($(e).attr('msg'), function () {
                grid.removeRow($(e).closest("tr"));
            });
        },
        toggleAddButton: function (gridID, enable) {
            var grid = $("#" + gridID).data("kendoGrid");
            if (!grid) return; var headerId = $("#" + grid.headerId).val();
            grid.element.find('.k-grid-importfileupload').unbind("change");
            grid.element.find('.k-grid-importfileupload').attr('disabled', true);
            grid.element.find('.k-grid-import').attr('disabled', true).addClass('disabledButton');
            grid.element.find('.k-grid-add').addClass('k-grid-add-disable').attr('disabled', 'disabled').addClass('disabledButton').removeClass('k-grid-add');
            if (enable == true) {
                grid.element.find('.k-grid-import').attr('disabled', false).removeClass('disabledButton');
                grid.element.find('.k-grid-importfileupload').attr('disabled', false).change(eKendo.grid.importFromExcelBtnClick);
                grid.element.find('.k-grid-add-disable').removeClass('k-grid-add-disable').removeClass("disabledButton").removeAttr('disabled').addClass('k-grid-add');
            }
        },
        toggleDeleteButton: function (gridID, enable) {
            var grid = $("#" + gridID).data("kendoGrid");
            if (!grid) return;
            if (enable == false) {
                grid.element.find('.k-grid-customDelete').attr('disabled', 'disabled').addClass('disabledButton').removeAttr("onclick");
            } else {
                grid.element.find('.k-grid-customDelete').removeClass('disabledButton').removeAttr('disabled').click(eKendo.grid.customDeleteBtnClick);
            }
        },
        toggleGridButtons: function (grid) {
            //filter button----------------------------------------------------------------------
            var currentFilter = grid.dataSource.filter();
            if (cmsTools.isEmpty(currentFilter))
                grid.content.parent().find('a.k-grid-clearfilter').attr('disabled', true).addClass('disabledButton');
            else grid.content.parent().find('a.k-grid-clearfilter').attr('disabled', false).removeClass('disabledButton');
            //export button----------------------------------------------------------------------
            grid.element.find('.k-grid-export').unbind("click");
            if (grid.dataSource.total() > 0) grid.element.find('.k-grid-export').attr('disabled', false).removeClass('disabledButton').click(eKendo.grid.exportToExcelBtnClick);
            else grid.element.find('.k-grid-export').attr('disabled', true).addClass('disabledButton');
            //other buttons----------------------------------------------------------------------
            grid.element.find('.k-grid-import').attr('disabled', false).removeClass('disabledButton');
            grid.element.find('.k-grid-importfileupload').attr('disabled', false).change(eKendo.grid.importFromExcelBtnClick);
            grid.element.find('.k-grid-add-disable').removeClass('k-grid-add-disable').removeClass("disabledButton").removeAttr('disabled').addClass('k-grid-add');
            grid.element.find('.k-grid-edit-disable').removeClass('k-grid-edit-disable').removeClass('disabledButton').removeAttr('disabled').addClass('k-grid-edit');
            grid.element.find('.k-grid-import-disable').removeClass('k-grid-import-disable').removeClass("disabledButton").removeAttr('disabled').addClass('k-grid-import');
            grid.element.find('.k-grid-customDelete').removeClass('disabledButton').removeAttr('disabled').click(eKendo.grid.customDeleteBtnClick);
            grid.AllowUpdate = true;
        },
        removeHorizontalScroll: function () {
            //var resizeInterval = setTimeout(function () {
            //    $.each($("div[role=tabpanel].k-state-active").find("div.k-grid"), function (index, div) {
            //        eKendo.grid.columns.autoResize({ sender: $(div).data("kendoGrid"), action: "rebind" });
            //    });
            //    clearTimeout(resizeInterval);
            //}, 20);
        },
        getVerticalScrollWidth: function () {
            //this code to calculate vertical scrollbar width and change div.k-grid-header padding-right value
            var temp_div = $('<div style="width:50px;height:50px;overflow:hidden;position:absolute;top:-200px;left:-200px;"><div style="height:100px;"></div></div>');
            $('body').append(temp_div);
            var w1 = $('div', temp_div).innerWidth(); temp_div.css('overflow-y', 'auto');
            var scrollWidth = w1 - $('div', temp_div).innerWidth(); $(temp_div).remove();
            return scrollWidth;
        },
        dataBoundEvent: function (e) {
            if (e.sender.afterSaveRequest == true) { eKendo.grid.setUIColer(e.sender); e.sender.afterSaveRequest = null; return; }
            if (e.sender.resetBeforLoad == true) { e.sender.resetBeforLoad = null; return; }
            var grid = e.sender;
            if (grid.customTotal) { grid.dataSource._total = grid.customTotal; grid.customTotal = null; }
            var gridID = grid.element.attr('id');
            if (!grid.dataSource.originalSort) grid.dataSource.originalSort = grid.dataSource._sort;
            if (!grid.customized) eKendo.grid.customizeGridEvents(grid);
            $("#" + gridID).attr("tabindex", 999);
            eKendo.grid.toggleGridButtons(grid);
            eKendo.grid.comboBox.buildCustomValidation(grid);
            eKendo.grid.setUIColer(e.sender);
            eKendo.grid.buildGridPager(e);
            if ($.isFunction(window[gridID + "_dataBound"])) { window[gridID + "_dataBound"](e); }
            if (grid.dataSource.total() > 0) {
                //cmsTools.GetDateTimeAsIsForArray(grid.dataSource.data());
            } else { //add hidden empty row if grid content is empty => to fix issue SERP-4996
                var contentTbody = $("#" + gridID + " .k-grid-content").find("table tbody");
                if (contentTbody.children().length == 0) contentTbody.append("<tr style='visibility:hidden;'><td></td></tr>");
            }
            //to fix issue# SERP-3151:Invalid behavior in Grids that has horizontal scroll in Arabic UI on IE
            if (navigator.userAgent.search("MSIE") >= 0 && $('body').hasClass('k-rtl')) {
                grid.element.find("div.k-grid-content").scrollLeft(0);
            }
        },
        customizeGridEvents: function (grid) {
            if (grid.customized == true) return; grid.customized = true;
            // to override any method of kendo grid use this variable (kendo.ui.Grid.fn)
            if (navigator.userAgent.search("MSIE") >= 0 && cmsTools.isArabic()) {
                var contentDiv = grid.element.find("div.k-grid-content");
                contentDiv.on('scroll', function (e) {
                    if (document.activeElement.className != "k-grid-content") {
                        if ($(document.activeElement).hasClass("k-grid-edit")) { $(document.activeElement).trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).hasClass("k-grid-cancel")) { $(document.activeElement).trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).hasClass("k-grid-update")) { $(document.activeElement).trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).hasClass("k-grid-customDelete")) { $(document.activeElement).trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).parent().hasClass("k-grid-edit")) { $(document.activeElement).parent().trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).parent().hasClass("k-grid-cancel")) { $(document.activeElement).parent().trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).parent().hasClass("k-grid-update")) { $(document.activeElement).parent().trigger("click"); contentDiv.scrollLeft(0); }
                        else if ($(document.activeElement).parent().hasClass("k-grid-customDelete")) { $(document.activeElement).parent().trigger("click"); contentDiv.scrollLeft(0); }
                    }
                });
            }
            grid.table.on("keydown", "td", function (e) {
                var grid = $(e.currentTarget).closest("div.k-grid").data('kendoGrid');
                if ((kendo.keys.LEFT == e.keyCode || (e.shiftKey === true && e.keyCode === kendo.keys.TAB))) {
                    eKendo.grid.navigateGridCell(e, grid, "prev");
                }
                else if ((kendo.keys.RIGHT == e.keyCode || e.keyCode === kendo.keys.TAB)) {
                    eKendo.grid.navigateGridCell(e, grid, "next");
                }
            });
            grid.table.on("keydown", function (e) {
                var targetTd = $(e.currentTarget).closest("div.k-grid").data('kendoGrid').current();
                if (targetTd) { targetTd.find("input").focus(); targetTd.find("span.k-dropdown").focus() }
                if (e.keyCode == kendo.keys.ESC) { editableGrid.cancelChanges({ sender: grid, target: "table" }) }
            });
            grid.element.off("keydown").on('keydown', function (e) {
                eKendo.grid.gridShortcuts(e, grid.element);
            });
        },//customizeGridEvents
        navigateGridCell: function (e, grid, operator) {
            if ($(e.currentTarget).find("a.k-button").length > 0) return;
            var inputTextBox = $(e.currentTarget).find("input.k-textbox")[0];
            if (!inputTextBox) inputTextBox = $(e.currentTarget).find("input[role='combobox']")[0];
            if (operator == "prev" && inputTextBox && inputTextBox.selectionStart != 0) return;
            if (operator == "next" && inputTextBox && inputTextBox.selectionEnd != inputTextBox.value.length) return;
            var targetTd = operator == "prev" ? $(e.currentTarget).prev('td') : $(e.currentTarget).next('td');
            if ($(e.currentTarget).find("span.k-invalid-msg:visible").length > 0) targetTd = $(e.currentTarget);
            if (!targetTd || targetTd.length == 0) return; grid.current(targetTd);
            e.preventDefault(); targetTd.find("span.k-dropdown").focus();
            targetTd.find("input").focus(); targetTd.addClass("k-state-focused");
        },
        setUIColer: function (grid) {
            grid.element.find("a.k-grid-edit").attr('title', JSDict.toolBar.EditAction);
            grid.element.find("a.k-grid-cancel").attr('title', JSDict.toolBar.CancelAction);
            grid.element.find("a.k-grid-update").attr('title', JSDict.toolBar.UpdateAction);
            grid.element.find("a.k-grid-customDelete").attr('title', JSDict.toolBar.DeleteAction);
            grid.element.kendoTooltip({ filter: "button[title],a[title],label[title]" });
            setTimeout(function () { grid.pager.element.find("a.k-link").removeAttr("tabindex").removeAttr("title") }, 50);
            //if edit button is hidden => remove its handler----------------------------------------
            if (grid.element.find("a.k-grid-edit").attr("style") == "display:none;") grid.element.find("a.k-grid-edit").remove();
            if (!grid.DirtyDataSource || grid.DirtyDataSource.length == 0) return;
            $.each(grid.DirtyDataSource, function (key, value) {
                var idField = grid.dataSource.options.schema.model.id;
                var dataItem = $.grep(grid.dataSource._data, function (rec, i) { return rec[idField] == value[idField] })[0];
                if (!cmsTools.isEmpty(dataItem)) {
                    var row = grid.tbody.find("tr[data-uid='" + dataItem.uid + "']");
                    if (!cmsTools.isEmpty(row)) {
                        var tdOfModelId = row.find("td[modelid]");
                        if (tdOfModelId.find("a").length == 0) tdOfModelId.text(value[idField]);
                        else tdOfModelId.find("a").text(value[idField]);
                        if (value[idField] < 0) row.addClass('grid-Added-Record');
                        else if (value['IsDeleted'] == false) row.addClass('grid-Edited-Record');
                        else row.addClass('grid-Deleted-Record');
                    }
                }
            });
        },
        resizeColumn: function (gridID, columnIndex) {
            var suitableWidth = "abcdefghiklmnopabcdefghiklmnop000".textWidth();
            $("#" + gridID + " .k-grid-header-wrap").find("colgroup col").eq(columnIndex).css({ width: suitableWidth });
            $("#" + gridID + " .k-grid-content").find("colgroup col").eq(columnIndex).css({ width: suitableWidth });
        },
        gridShortcuts: function (e, gridDiv) {
            //add/save grid
            if (eKendo.form.isShortcutActive(e, "GridAddSave")) {
                e.preventDefault();
                if ($(e.currentTarget).attr("nestedcall")) { $(e.currentTarget).removeAttr("nestedcall"); return }
                if ($(e.currentTarget).attr("parentid")) $("#" + $(e.currentTarget).attr("parentid")).attr("nestedcall", true);
                if (gridDiv.find('.k-grid-edit-row').length > 0) {
                    gridDiv.find(".k-grid-update").focus();
                    gridDiv.find(".k-grid-update").trigger("click");
                    return;
                } gridDiv.find(".k-grid-add").trigger("click");
                return false;
            }//edit/save grid
            else if (eKendo.form.isShortcutActive(e, "GridEditSave")) {
                e.preventDefault();
                if ($(e.currentTarget).attr("nestedcall")) { $(e.currentTarget).removeAttr("nestedcall"); return }
                if ($(e.currentTarget).attr("parentid")) $("#" + $(e.currentTarget).attr("parentid")).attr("nestedcall", true);
                if (gridDiv.find('.k-grid-edit-row').length > 0) {
                    gridDiv.attr("saveByShortcut", "1");
                    gridDiv.attr("NextEditedRowIndex", (gridDiv.find('.k-grid-edit-row').index() + 1));
                    gridDiv.find(".k-grid-update").focus();
                    gridDiv.find(".k-grid-update").trigger("click");
                    return;
                }
                var nextRowIndex = parseInt(gridDiv.attr("NextEditedRowIndex"));
                if (isNaN(nextRowIndex)) nextRowIndex = 0;
                //if user select row to edit it=>
                var selectedRow = gridDiv.find("div.k-grid-content").find("table").find("tr[role].k-state-selected");
                if (selectedRow.length > 0) nextRowIndex = $(selectedRow[0]).index();
                var tableRows = gridDiv.find("div.k-grid-content").find("table").find("tr[role]");
                if (tableRows.length > 0) {
                    if (nextRowIndex >= tableRows.length) nextRowIndex = 0;
                    $(tableRows[nextRowIndex]).find(".k-grid-edit").trigger("click");
                } gridDiv.removeAttr("lastEditedRowIndex");
                return false;
            }
        },
        buildGridPager: function (e) {
            var grid = e.sender;
            var totalRecordCount = grid.dataSource.total();
            if ($(grid.element).find('.pageSizeNumaric').length == 0) {
                $(grid.element).find('.k-pager-last').after('<input name="pageSizeNumaric" class="pageSizeNumaric" type="number" value="' + grid.dataSource.options.pageSize + '" />' + JSDict.grid.itemsPerPage);
                //Get grid max pageSize from  system parameter------------------------------------
                var pageSizeMax = 999, PageSizeDigits = 9, string_PageSizeMax = "";
                if (!cmsTools.isEmpty(JSDict.SystemParms.NumberOfGridPageSizeDigits)) {
                    PageSizeDigits = parseInt(JSDict.SystemParms.NumberOfGridPageSizeDigits);
                    if (PageSizeDigits > 9) PageSizeDigits = 9;
                    if (PageSizeDigits <= 0) PageSizeDigits = 1;
                    for (var i = 1; i <= PageSizeDigits; i++) { string_PageSizeMax += "9"; }
                }
                if (!cmsTools.isEmpty(string_PageSizeMax)) { pageSizeMax = parseInt(string_PageSizeMax); }
                //----------------------------------------------------------------------------------
                if (pageSizeMax < grid.dataSource.options.pageSize) {
                    grid.dataSource.options.pageSize = pageSizeMax;
                    grid.dataSource.pageSize(pageSizeMax);
                }
                $(grid.element).find(".pageSizeNumaric").kendoNumericTextBox({
                    format: '0.', min: 1, max: pageSizeMax, decimals: 0, value: grid.dataSource.options.pageSize,
                    change: function (e) {
                        var grid = e.sender.element.closest('.k-grid').data('kendoGrid');
                        var pageSize = e.sender.value();
                        if (cmsTools.isEmpty(pageSize)) {
                            pageSize = grid.dataSource.options.pageSize;
                            e.sender.value(grid.dataSource.options.pageSize);
                        } grid.dataSource.pageSize(pageSize);
                    }
                });
                $(grid.element).find(".pageSizeNumaric").on("keydown", function (e) {
                    if (e.keyCode === 13) {
                        e.preventDefault(); return false;
                    }
                });
            }
        },
        buildPagerButtonsAfterInsert: function (grid, total) {
            grid.dataSource._total = total;
            var pagerUL = grid.element.find("ul.k-pager-numbers"); var numberOfBtns = Math.ceil(total / grid.dataSource._pageSize);
            var navButtons = pagerUL.parent().find("a.k-pager-nav");
            $(navButtons[2]).removeClass("k-state-disabled").attr("data-page", 2);
            $(navButtons[3]).removeClass("k-state-disabled").attr("data-page", numberOfBtns);
            if (numberOfBtns <= 10) {
                for (var i = 2; i <= numberOfBtns; i++) pagerUL.append('<li><a href="#" class="k-link" data-page="' + i + '">' + i + '</a></li>');
            } else {
                for (var i = 2; i <= 10; i++) pagerUL.append('<li><a href="#" class="k-link" data-page="' + i + '">' + i + '</a></li>');
                pagerUL.append('<li><a href="#" class="k-link" data-page="11" title="More pages">...</a></li>');
            }
            grid.pager.element.find(".k-pager-info").text(String.format(grid.pager.options.messages.display, 1, grid.dataSource._pageSize, total))
        },
        readDatePickerInsideGrid: function (e) {
            $.each($(e.container).find('[data-role="datepicker"]'), function (i, input) {
                var picker = $(input).data('kendoDatePicker');
                if (e.model[e.sender.dataSource.options.schema.model.id] == 0) picker.value(null);
                else picker.value(eKendo.dateTime.formatDateTime(e.model[$(input).attr("name")]));
            });
        },
        columns: {
            getDynamicWidth: function (grid) {
                var dynamicWidth = "abcdefghiklmnopabcdefghiklmnop000".textWidth();
                if (eKendo.nestedGrid.isNested(grid)) dynamicWidth -= 70;
                return dynamicWidth;
            },
            getTotalColumnswidth: function (grid) {
                var Columns = grid.columns;
                var dynamicWidth = "abcdefghiklmnopabcdefghiklmnop000".textWidth();
                var headerTableWidth = 0;
                for (var i = 0; i < Columns.length; i++) {
                    if (cmsTools.isEmpty(Columns[i].hidden) || Columns[i].hidden == false) {
                        var width = Columns[i].width;
                        if (!cmsTools.isEmpty(width)) {
                            headerTableWidth += parseInt(width.toString().replace("px", ""));
                        } else { headerTableWidth += dynamicWidth; }
                    }
                }
                return headerTableWidth;
            },
            findDefaultVisiable: function (grid) {
                if (cmsTools.isEmpty(eKendo.grid.DefaultVisableColumns)) {
                    var DefaultVisibleColumns = [];
                    for (var j = 0; j < grid.columns.length; j++) {
                        if (cmsTools.isEmpty(grid.columns[j].hidden) || grid.columns[j].hidden == false) {
                            DefaultVisibleColumns.push(j);
                        }
                    }
                    eKendo.grid.DefaultVisableColumns = DefaultVisibleColumns;
                }
            },
            findRequired: function (grid) {
                var RequiredColumns = eKendo.grid.RequiredColumns;
                var idField = grid.dataSource.options.schema.model.id;
                if (!cmsTools.isEmpty(RequiredColumns)) {
                    return true;
                }
                else {
                    eKendo.grid.RequiredColumns = [];
                    eKendo.grid.OptionalColumns = [];
                }
                var columns = grid.columns;
                if (cmsTools.isEmpty(RequiredColumns)) {
                    for (var i = 0; i < columns.length; i++) {
                        if (columns[i].menu == false || !cmsTools.isEmpty(columns[i].command) || columns[i].field == idField) {
                            eKendo.grid.RequiredColumns.push(i);
                        }
                        else {
                            eKendo.grid.OptionalColumns.push(i);
                        }
                    }
                    eKendo.grid.RequiredColumns = columns;
                }
            },
            hideOptinal: function (grid) {
                $.each(eKendo.grid.OptionalColumns, function (index, value) {
                    grid.hideColumn(value);
                });
            },
            showDefault: function (grid) {
                $.each(eKendo.grid.DefaultVisableColumns, function (index, value) {
                    grid.showColumn(value);
                });
            },
            autoResize: function (e) {
                var Columns = e.sender.columns; gridDiv = e.sender.element;
                var dynamicWidth = eKendo.grid.columns.getDynamicWidth(e.sender);
                var totalWidth = eKendo.grid.columns.getTotalColumnswidth(e.sender);
                for (var i = 0; i < Columns.length; i++) {
                    if (!Columns[i].width) {
                        Columns[i].width = dynamicWidth + "px";
                        $(gridDiv.find(".k-grid-header").find("colgroup col")[i]).css({ width: dynamicWidth });
                        $(gridDiv.find(".k-grid-content").find("colgroup col")[i]).css({ width: dynamicWidth });
                    }
                } if (eKendo.nestedGrid.isNested(e.sender)) eKendo.nestedGrid.resizeGrid(e.sender, totalWidth);
            },
            onResizeEvent: function (e) {
                // e.sender.element.find(".k-grid-content").addClass('overflowYAutoImportant');
                // if (e.sender.element.attr("parentgridname") !== undefined)//if nested grid
                // { e.action = "rebind"; eKendo.grid.columns.autoResize(e); }
            },
            onHideEvent: function (e) {
                // e.action = "rebind";
                //eKendo.grid.columns.autoResize(e);
            },
            onShowEvent: function (e) {
                //e.action = "rebind"
                //eKendo.grid.columns.autoResize(e);
            },
            initColumnMenu: function (e) {
                e.container.find(".k-menu").data("kendoMenu").bind('activate', function (e) {
                    if (e.item.is(':last-child')) {
                        e.item.find('span.k-dropdown.k-header').first().focus();
                        e.item.find('input').first().focus();
                    }
                });
            },
            resizeWidth: function (grid) {
                var width = "abcdefghiklmnopabcdefghiklmnop000".textWidth();
                if (grid.columns[0].command || grid.columns[0].field == "") {
                    $("#" + grid.element.attr('id') + " .k-grid-header-wrap").find("colgroup col").eq(0).css({ width: "100px" });
                    $("#" + grid.element.attr('id') + " .k-grid-content").find("colgroup col").eq(0).css({ width: "100px" });
                }
                else {
                    $("#" + grid.element.attr('id') + " .k-grid-header-wrap").find("colgroup col").eq(0).css({ width: width });
                    $("#" + grid.element.attr('id') + " .k-grid-content").find("colgroup col").eq(0).css({ width: width });
                }
                for (var index = 1; index < grid.columns.length; index++) {
                    $("#" + grid.element.attr('id') + " .k-grid-header-wrap").find("colgroup col").eq(index).css({ width: width });
                    $("#" + grid.element.attr('id') + " .k-grid-content").find("colgroup col").eq(index).css({ width: width });
                }
            },
        },
        comboBox: {
            Reset: function (combo) {
                combo.dataSource.data([]);
                combo.dataSource._filter = undefined;
                combo.value(null);
                combo.dataSource.defaultPrevented = true;
            },
            resetData: function (formID) {
                $.each($("[id^=" + formID + "]"), function (key, value) {
                    $(value).val('');
                });
            },
            changeEvent: function (e) {
                var fieldName = e.sender.element.attr('name');
                var item = e.sender.dataItem(e.sender.selectedIndex);
                var targetGrid = e.sender.element.closest("div.k-grid").data('kendoGrid');
                if (!targetGrid.editable) return; var model = targetGrid.editable.options.model;
                model.set(fieldName, !cmsTools.isEmpty(item) ? item.Value : null);
                model[fieldName.replace("ID", "Text")] = !cmsTools.isEmpty(item) ? item.Text : "";
                var extraFunction = e.sender.element.attr('id') + "_comboChange";
                if ($.isFunction(window[extraFunction])) window[extraFunction](item, model);
            },
            readComboBoxInsideGrid: function (e) {
                $.each($(e.container).find('[data-role="combobox"]'), function (index, value) {
                    var combo = $(value).data('kendoComboBox');
                    eKendo.grid.comboBox.Reset(combo); var model = e.model;
                    var relatedField = combo.element.attr("name");
                    var relatedText = relatedField.replace("ID", "Text");
                    if (!cmsTools.isEmpty(model[relatedField]) && model[relatedField] > 0) {
                        var comboItem = {};
                        comboItem[combo.options.dataTextField] = model[relatedText];
                        comboItem[combo.options.dataValueField] = model[relatedField];
                        combo.dataSource.add(comboItem); combo.select(0);
                    }
                });
            },
            loadRelatedData: function (dataItem, cmp) {
                if (!cmsTools.isEmpty(dataItem)) {
                    var entity = cmp.closest("td[data-container-for!='']").attr('cms-gridComboEntityName');
                    if (!cmsTools.isEmpty(entity)) {
                        var editableModel = cmp.closest("td[data-container-for!='']").closest('.k-grid').data('kendoGrid').editable.options.model;
                        editableModel.set(entity, !cmsTools.isEmpty(dataItem) ? dataItem : null);
                        editableModel[cmp.attr('name') + "_input"] = "";
                    }
                    var ftg = cmp.closest("td[data-container-for!='']").attr('cms-gridCombofieldsToChange');
                    if (!cmsTools.isEmpty(ftg)) {
                        var fieldsToChange = ftg.split(',');
                        for (var i = 0; i < fieldsToChange.length; i++) {
                            editableModel[fieldsToChange[i]] = (!cmsTools.isEmpty(dataItem) ? dataItem[fieldsToChange[i]] : '');
                        }
                    }
                }
            },
            buildCustomValidation: function (grid) {
                if (!grid.customComboBoxValidator && grid.options.editable)
                    grid.customComboBoxValidator = $("#" + grid.element.attr('id')).kendoValidator({
                        rules: {
                            valueDoesntExist: function (input) {
                                if (input.is("[data-role=combobox]")) {
                                    if (cmsTools.isEmpty($(input).data('kendoComboBox').value())) {
                                        return true;
                                    }
                                    return !eKendo.comboBox.GetSelectedObject($(input).data('kendoComboBox')).length == 0;
                                }
                                return true;
                            },
                            valueIsEmpty: function (input) {
                                if (input.is('textarea') || input.attr('type') == 'text') {
                                    if (!cmsTools.isEmpty(input.attr('data-val-required')) || input.is('required'))
                                        if (!cmsTools.isEmpty(input.val()) && cmsTools.isEmpty(input.val().trim())) {
                                            return false;
                                        }
                                }
                                return true;
                            }
                        },
                        messages: {
                            valueDoesntExist: JSDict.Messages.DoesNotExist,
                            valueIsEmpty: JSDict.Messages.valueIsEmpty
                        }
                    }).data("kendoValidator");
            },
            loadData: function (e, formid, resetValues) {
                var dataItem = null;
                if (!cmsTools.isEmpty(e.sender)) {
                    formid = e.sender.element.attr('cms-comboPrefixId');
                    dataItem = e.sender.dataItem(e.sender.selectedIndex);
                    if (cmsTools.isEmpty(dataItem)) {
                        var senderValue = e.sender.value();
                        if (!cmsTools.isEmpty(senderValue)) {
                            e.sender.dataSource.one('requestEnd', function (m) {
                                var ComboDataItems = $.grep(m.response, function (rec, i) { return rec[e.sender.options.dataValueField] == senderValue });
                                if (ComboDataItems.length > 0)
                                    dataItem = ComboDataItems[0];
                                if (!cmsTools.isEmpty(dataItem)) {
                                    if (!cmsTools.isEmpty(dataItem.toJSON)) {
                                        dataItem = dataItem.toJSON();
                                    }
                                    $.each(dataItem, function (key, value) {
                                        var id = dataItem[key + "ID"];
                                        if (cmsTools.isEmpty(id))
                                            id = dataItem[key + "Id"];
                                        if (cmsTools.isEmpty(id))
                                            id = dataItem[key + "Code"];
                                        if (cmsTools.isEmpty(id))
                                            id = dataItem[key + "Number"];
                                        if (cmsTools.isEmpty(id))
                                            if (key.indexOf("Id") > 0 || key.indexOf("ID") > 0 || key.indexOf("Code") > 0 || key.indexOf("Number") > 0)
                                                id = dataItem[key];

                                        if ($("#" + formid + "_" + key).length > 0) {
                                            if ($("#" + formid + "_" + key).attr('cms-InputDatatype') == "datetime") {
                                                $("#" + formid + "_" + key).val(eKendo.dateTime.formatDateTime(resetValues != true ? value : ''))
                                            }
                                            else if ($("#" + formid + "_" + key).attr('cms-InputDatatype') == "date") {
                                                $("#" + formid + "_" + key).val(eKendo.dateTime.formatDate(resetValues != true ? value : ''))
                                            }
                                            else {
                                                $("#" + formid + "_" + key).val(resetValues != true ? value : '');
                                            }
                                        }
                                        if (!cmsTools.isEmpty(value) && $.isPlainObject(value) && !$.isEmptyObject(value)) {
                                            if (!cmsTools.isEmpty(value.toJSON)) {
                                                value = value.toJSON();
                                            }
                                            eKendo.grid.comboBox.loadDataRecursive(value, formid + "_" + key, (!cmsTools.isEmpty(id) && id != 0 ? false : true));
                                        }
                                    });
                                }
                                else {
                                    eKendo.grid.comboBox.resetData(formid);
                                }
                            });
                            //e.sender.dataSource.read({ text: senderValue });
                        }
                        else {
                            eKendo.grid.comboBox.resetData(formid);
                        }
                    }
                    else {
                        eKendo.grid.comboBox.loadDataRecursive(dataItem, formid, resetValues);
                    }
                }
                else {
                    eKendo.grid.comboBox.resetData(formid);
                }
            },
            loadDataRecursive: function (formObj, formid, resetValues) {
                if (!cmsTools.isEmpty(formObj)) {
                    if (!cmsTools.isEmpty(formObj.toJSON)) {
                        formObj = formObj.toJSON();
                    }
                    $.each(formObj, function (key, value) {
                        var id = formObj[key + "ID"];
                        if (cmsTools.isEmpty(id))
                            id = formObj[key + "Id"];
                        if (cmsTools.isEmpty(id))
                            id = formObj[key + "Code"];
                        if (cmsTools.isEmpty(id))
                            id = formObj[key + "Number"];
                        if (cmsTools.isEmpty(id))
                            if (key.indexOf("Id") > 0 || key.indexOf("ID") > 0 || key.indexOf("Code") > 0 || key.indexOf("Number") > 0)
                                id = formObj[key];
                        if ($("#" + formid + "_" + key).length > 0) {
                            if ($("#" + formid + "_" + key).attr('cms-InputDatatype') == "datetime") {
                                $("#" + formid + "_" + key).val(eKendo.dateTime.formatDateTime(resetValues != true ? value : ''))
                            }
                            else if ($("#" + formid + "_" + key).attr('cms-InputDatatype') == "date") {
                                $("#" + formid + "_" + key).val(eKendo.dateTime.formatDate(resetValues != true ? value : ''))
                            }
                            else {
                                $("#" + formid + "_" + key).val(resetValues != true ? value : '');
                            }
                        }
                        if (!cmsTools.isEmpty(value) && $.isPlainObject(value) && !$.isEmptyObject(value)) {
                            if (!cmsTools.isEmpty(value.toJSON)) {
                                value = value.toJSON();
                            }
                        }
                        if (value == null || $.isPlainObject(value)) {
                            eKendo.grid.comboBox.loadDataRecursive(value, formid + "_" + key, (!cmsTools.isEmpty(id) && id != 0 ? false : true));
                        }
                    });
                }
                else {
                    eKendo.grid.comboBox.resetData(formid);
                }
            },
        },
        dropdown: {
            changeEvent: function (e) {
                var fieldName = e.sender.element.attr('name');
                var item = e.sender.dataItem(e.sender.selectedIndex);
                var targetGrid = e.sender.element.closest("div.k-grid").data('kendoGrid');
                if (!targetGrid.editable) return; var model = targetGrid.editable.options.model;
                model[fieldName] = !cmsTools.isEmpty(item) ? item.Value : null;
                var extraFunction = e.sender.element.attr('id') + "_dropdownChange";
                if ($.isFunction(window[extraFunction])) window[extraFunction](e);
            },
            dataBoundEvent: function (e) {
                var ddl = e.sender;
                ddl.element.parent().off("keydown").on("keydown", function (e) {
                    if (e.keyCode !== 37 && e.keyCode !== 39) ddl._keydown(e)
                });
            }
        }
    },
    form: {
        hideUploadLoadingMask: function (inputFileID) {
            $("#" + inputFileID).closest("form").find(".toolbar_saveBtn").prop("disabled", false);
            $("#" + inputFileID).parent().ajaxloader('hide');
        },
        showUploadLoadingMask: function (inputFileID) {
            $("#" + inputFileID).closest("form").find(".toolbar_saveBtn").prop("disabled", true);
            $("#" + inputFileID).parent().ajaxloader('show', 'k-loading blue-loader');
        },
        uploadFiles: function (inputFileID, actionURL, successFunctionName) {
            // var fileSize = ee.files[0].size / 1024; //size in kb
            var $file = document.getElementById(inputFileID);
            if ($file.files.length == 0) { alert("Please Choose logo file"); return; }
            var $formData = new FormData();
            for (i = 0; i < $file.files.length; i++) { $formData.append($file.files[i].name, $file.files[i]) }
            var xhr = new XMLHttpRequest();
            xhr.open('POST', actionURL); xhr.send($formData);
            xhr.onreadystatechange = function () {
                if (xhr.readyState == 4 && xhr.status == 200) {
                    if (xhr.responseText != "true") alert(xhr.responseText);
                    else { if ($.isFunction((window[successFunctionName]))) window[successFunctionName](); }
                }
            }
        },
        logicalDeleteImage: function (e) {
            var img = $(e).parent().find("img");
            var input = $("#" + img.attr("id").replace("_Image", ""));
            var file = $("#" + img.attr("id").replace("_Image", "_Upload"));
            img.attr("src", "#"); img.hide();
            input.val(null); file.val(null);
            file.addClass("fieldChanged"); $(e).remove();
            cmsAlertify.success(JSDict.file.DeleteImageSuccess);
        },
        deleteImage: function (e) {
            $.ajax({
                url: BaseUrl + 'ImageUploader/DeleteSysImage?fileName=' + $(e).attr("file"),
                success: function (result) {
                    var img = $(e).parent().find("img");
                    var input = $("#" + img.attr("id").replace("_Image", ""));
                    var file = $("#" + img.attr("id").replace("_Image", "_Upload"));
                    if (result == "done") {
                        img.attr("src", "#"); img.hide(); input.val(null); file.val(null);
                        file.addClass("fieldChanged"); $(e).remove();
                        cmsAlertify.success(JSDict.file.DeleteImageSuccess);
                    } else cmsAlertify.alert(result);
                }, error: function (result) { cmsAlertify.alert(result) }
            });
        },
        uploadImages: function (inputFileID, actionURL, successFunctionName) {
            // var fileSize = ee.files[0].size / 1024; //size in kb
            var $file = document.getElementById(inputFileID);
            if ($file.files.length == 0) { alert("Please Choose logo file"); return; }
            eKendo.form.showUploadLoadingMask(inputFileID);
            var $formData = new FormData(); var dontUpload = false;
            for (i = 0; i < $file.files.length; i++) {
                var fileSize = $file.files[0].size / 1024; //size in kb
                if (fileSize > CMSMaxImageSize) {
                    var msg = JSDict.KendoEditor.invalidImageSizeMsg;
                    alert(msg.replace("fileSize", fileSize.toFixed(2)).replace("MaxSize", CMSMaxImageSize));
                    dontUpload = true; break; return;
                }
                $formData.append($file.files[i].name, $file.files[i])
            }
            if (!dontUpload) {
                var xhr = new XMLHttpRequest();
                xhr.open('POST', actionURL); xhr.send($formData);
                xhr.onreadystatechange = function () {
                    eKendo.form.hideUploadLoadingMask(inputFileID);
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        if (xhr.responseText != "true") alert(xhr.responseText);
                        else {
                            if ($.isFunction((window[successFunctionName]))) window[successFunctionName]();
                            if (inputFileID.indexOf("_Upload") != -1) {
                                $("#" + inputFileID).addClass("fieldChanged");
                                $("#" + inputFileID.replace("_Upload", "")).val(xhr.statusText);
                                $("#" + inputFileID.replace("_Upload", "_Image")).show()
                                $("#" + inputFileID.replace("_Upload", "_Image")).attr("src", TempImagesURL + xhr.statusText);
                                cmsAlertify.success(JSDict.file.UploadImageSuccess);
                            }
                        }
                    }
                }
            }
        },
        inputFileChangeEvent: function (e) {
            eKendo.form.uploadImages(e.id, BaseUrl + 'ImageUploader/SaveTempImage');
        },
        isShortcutActive: function (e, shortcut) {
            if (!JSDict.SystemParms) return;
            var keysArray = [];
            switch (shortcut) {
                case "ScreenSave": keysArray = JSDict.SystemParms.ScreenSave.split('+'); break;
                case "ScreenClose": keysArray = JSDict.SystemParms.ScreenClose.split('+'); break;
                case "ScreenFilter": keysArray = JSDict.SystemParms.ScreenFilter.split('+'); break;
                case "ScreenApplyFilter": keysArray = JSDict.SystemParms.ScreenApplyFilter.split('+'); break;
                case "ScreenRefresh": keysArray = JSDict.SystemParms.ScreenRefresh.split('+'); break;
                case "GridAddSave": keysArray = JSDict.SystemParms.GridAddSave.split('+'); break;
                case "GridEditSave": keysArray = JSDict.SystemParms.GridEditSave.split('+'); break;
            }
            var isShortcutActive = false;
            if (keysArray.length == 1) isShortcutActive = cmsTools.getKeyName(e.keyCode) === keysArray[0].toUpperCase();
            else if (keysArray.length > 1) {
                if (keysArray[0].toUpperCase() == "CTRL") {
                    isShortcutActive = e.ctrlKey === true && cmsTools.getKeyName(e.keyCode) === keysArray[1].toUpperCase();
                }
                else if (keysArray[0].toUpperCase() == "ALT")
                    isShortcutActive = e.altKey === true && cmsTools.getKeyName(e.keyCode) === keysArray[1].toUpperCase();
                else if (keysArray[0].toUpperCase() == "SHIFT")
                    isShortcutActive = e.shiftKey === true && cmsTools.getKeyName(e.keyCode) === keysArray[1].toUpperCase();
                else if (keysArray[0].toUpperCase() == "META")
                    isShortcutActive = e.metaKey === true && cmsTools.getKeyName(e.keyCode) === keysArray[1].toUpperCase();
                else
                    isShortcutActive = cmsTools.getKeyName(e.keyCode) === keysArray[0].toUpperCase() && cmsTools.getKeyName(e.keyCode) === keysArray[1].toUpperCase();
            }
            return isShortcutActive;
        },
        windowShortcuts: function (e) {
            if (e.ctrlKey === true && e.altKey === true) { e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_openBtn"); return }
            else if (eKendo.form.isShortcutActive(e, "ScreenSave")) { e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_saveBtn"); return }
            else if (eKendo.form.isShortcutActive(e, "ScreenClose")) { e.preventDefault(); eKendo.form.triggerButtonClick("close_tab"); return }
            else if (eKendo.form.isShortcutActive(e, "ScreenRefresh")) { e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_refreshBtn"); return }
            else if (eKendo.form.isShortcutActive(e, "ScreenFilter")) { e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_filterBtn"); return }
            else if (eKendo.form.isShortcutActive(e, "ScreenApplyFilter")) { e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_applyFilterBtn"); return }
            else if (e.ctrlKey === true && e.keyCode === 37) {
                if (document.activeElement.tagName == "INPUT" && document.activeElement.type == "text") return;
                e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_prevBtn"); return;
            } else if (e.ctrlKey === true && e.keyCode === 38) {
                if (document.activeElement.tagName == "INPUT" && document.activeElement.type == "text") return;
                e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_firstBtn"); return;
            } else if (e.ctrlKey === true && e.keyCode === 39) {
                if (document.activeElement.tagName == "INPUT" && document.activeElement.type == "text") return;
                e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_nextBtn"); return;
            } else if (e.ctrlKey === true && e.keyCode === 40) {
                if (document.activeElement.tagName == "INPUT" && document.activeElement.type == "text") return;
                e.preventDefault(); eKendo.form.triggerButtonClick("toolbar_lastBtn"); return;
            } else if (e.ctrlKey === true && e.keyCode === 32) {//open Quick Lunch menu => ctrl + space key (32)
                e.preventDefault();
                if ($("#QuickLaunchMenuItem").find("ul.k-group").css("display") != "none") {
                    $("#MainMenu").data("kendoMenu").close("#QuickLaunchMenuItem");
                    $("#QuickLaunchMenuItem").removeAttr("focusedbyshortcut");
                }
                else {
                    $("#MainMenu").data("kendoMenu").open("#QuickLaunchMenuItem");
                    setTimeout(function () { $("#QuickLaunchMenu").focus() }, 150);
                } return;
            }
        },
        bindKeydownEventForWindow: function () {
            $(window).keydown(function (e) {
                if (e.ctrlKey === true && (String.fromCharCode(e.which) === 'W'
                    || String.fromCharCode(e.which) === 'D' || String.fromCharCode(e.which) === 'S')) {
                    e.preventDefault(); return;
                } eKendo.form.windowShortcuts(e);
            });
        },
        triggerButtonClick: function (buttonClass) {
            var TabStrip = $("#Main").data('kendoTabStrip');
            var activeTab = TabStrip.contentElements.closest('.k-content.k-state-active');
            if (activeTab.find('div.fuelux').length > 0) activeTab = activeTab.children('div:visible:has(form)');
            if (!activeTab) return; var btn = activeTab.find('button.' + buttonClass + ':enabled')[0];
            if (buttonClass == "toolbar_filterBtn" && activeTab.find('button.toolbar_cancelFilterBtn:enabled:visible').length > 0) {
                btn = activeTab.find('button.toolbar_cancelFilterBtn:enabled:visible')[0];
            } else if (buttonClass == "toolbar_applyFilterBtn" && activeTab.find('button.toolbar_reApplyFilterBtn:enabled:visible').length > 0) {
                btn = activeTab.find('button.toolbar_reApplyFilterBtn:enabled:visible')[0];
            } else if (buttonClass == "close_tab") {
                btn = $("body").find("ul.k-tabstrip-items").find("li.k-state-active").find('button.close-tab-button:enabled')[0];
            } if (btn) { $(btn).focus(); $(btn).trigger("click") }
        },
        currentScreenHasChanges: function () {
            var activeScreen = $("#Main").data('kendoTabStrip').contentElements.closest('.k-content.k-state-active');
            if (activeScreen.find("div.formContent").find('.fieldChanged').length > 0) return true;
            var gridChanged = false;
            $.each(activeScreen.find("div.k-grid"), function (index, div) {
                var grid = $(div).data("kendoGrid");
                if (grid.DirtyDataSource != null && grid.DirtyDataSource.length > 0) {
                    gridChanged = true;
                }
            });
            return gridChanged;
        },
    },
    dropDown: {
        dataBoundEvent: function (e) {
            if (e.sender.dataSource.data().length == 0) {
                e.sender.span.text(e.sender._optionLabelText());
            }
        },
    },
    comboBox: {
        addClearComboBtn: function (combo) {
            var onclick = 'onclick="eKendo.comboBox.clearCombo(this)"';
            var style = ' style="position:absolute;display:none;cursor:pointer;top:6px;' + (cmsTools.isArabic() ? 'left:6px' : 'right:6px;') + '"';
            var clearbtn = '<span class="glyphicon glyphicon-remove" tabindex="-1" ' + onclick + style + '></span>';
            combo.wrapper.find('span.k-select').before(clearbtn);
            combo.wrapper.on("mouseleave", function (e) { combo.wrapper.find('span.glyphicon-remove').hide() })
                .on("focus", function (e) { if (combo.text() != '' && combo.element.attr("disabled") == undefined) combo.wrapper.find('span.glyphicon-remove').show(); })
                .on("mouseenter", function (e) { if (combo.text() != '' && combo.element.attr("disabled") == undefined) combo.wrapper.find('span.glyphicon-remove').show(); });
            return true;
        },
        clearCombo: function (e) {
            var combo = $(e).parent().parent().find('input[data-role="combobox"]').data('kendoComboBox');
            combo.input.trigger('focus');
            combo.value(null); combo.dataSource.data([]); combo.dataSource._filter = null;
            combo.trigger('change'); combo.input.trigger('change');
        },
        getDataItem: function (comboBox, fieldName, Value) {
            var result = $.grep(comboBox.dataSource.data(), function (rec, i) {
                return rec[fieldName] == Value;
            });
            return result;
        },
        GetSelectedObject: function (comboBox) {
            var result = $.grep(comboBox.dataSource.data(), function (rec, i) {
                return rec[comboBox.options.dataValueField] == comboBox.value();
            });
            return result;
        },
        requestStartEvent: function (e) {
            if (!e.sender.defaultPrevented) {
                e.sender.defaultPrevented = true;
                e.preventDefault();
                return;
            }
        },//this is for combos inside grids
        openEvent: function (e) {
            //if (e.sender.dataSource.total() <= 0) { e.sender.dataSource.read(); }
            eKendo.comboBox.addClearComboBtn(e.sender);
        }
    },
    multiSelect: {
        reset: function (comboID) {
            var combo = $("#" + comboID).data("kendoMultiSelect");
            combo.value(); combo.dataSource.data([]);
            combo.dataSource._filter = undefined;
            combo.input.val('').attr('placeholder', JSDict.toolBar.SelectPlaceholder);
        },
        init: function (formID) {
            $.each($("#" + formID).find('select[data-role="multiselect"]'), function (i, s) {
                var ms = $(s).data().handler;
                ms.input.val('').attr('placeholder', JSDict.toolBar.SelectPlaceholder);
            });
        }
    },
    dateTime: {
        formatDateTime: function (DateTime) {
            if (!cmsTools.isEmpty(DateTime)) {
                return kendo.toString(kendo.parseDate(DateTime), 'g');
            }
            else {
                return '';
            }
        },
        formatDateTimeMilliSec: function (DateTime) {
            if (!cmsTools.isEmpty(DateTime)) {
                return kendo.toString(kendo.parseDate(DateTime), 'dd/MM/yyyy HH:mm:ss fff');
            }
            else {
                return '';
            }
        },
        formatDateTimeSec: function (DateTime) {
            if (!cmsTools.isEmpty(DateTime)) {
                return kendo.toString(kendo.parseDate(DateTime), 'dd/MM/yyyy HH:mm:ss');
            }
            else {
                return '';
            }
        },
        formatTimeMin: function (DateTime) {
            if (!cmsTools.isEmpty(DateTime)) {
                return kendo.toString(kendo.parseDate(DateTime), 'HH:mm');
            }
            else {
                return '';
            }
        },
        formatDate: function (DateTime) {
            if (!cmsTools.isEmpty(DateTime)) {
                return kendo.toString(kendo.parseDate(DateTime), 'dd/MM/yyyy');
            }
            else {
                return '';
            }
        },
        getDateTimeFormat: function () {
            return kendo.culture().calendar.patterns.g;
        },
        getDateFormat: function () {
            return kendo.culture().calendar.patterns.d;
        },
        OpenDatePicker: function (e) {
            return;
            if (e.sender.value() == null) {
                e.sender.value(null);
                e.sender.value(new Date());
                e.sender.value('');
            }
        }
    },
    kendoEditor: {
        create: function (editorID) {
            $("#" + editorID).kendoEditor({
                resizable: true, messages: JSDict.KendoEditor, execute: eKendo.kendoEditor.onExecuteEvent,
                tools: ["bold", "italic", "underline", "strikethrough", "justifyLeft", "justifyCenter", "justifyRight", "justifyFull", "insertUnorderedList", "insertOrderedList", "indent", "outdent", "createLink", "unlink", "subscript", "superscript", "createTable", "addRowAbove", "addRowBelow", "addColumnLeft", "addColumnRight", "deleteRow", "deleteColumn", "viewHtml", "formatting", "cleanFormatting", "fontName", "fontSize", "foreColor", "backColor", "print", ["pdf"],
                    (JSDict.SystemParms.AllowImageUpload.toLowerCase() === "true" ? "insertImage" : ""), (JSDict.SystemParms.AllowFileUpload.toLowerCase() === "true" ? "insertFile" : "")],
                imageBrowser: {
                    fileTypes: "*.png,*.gif,*.jpg,*.jpeg", messages: JSDict.KendoEditor,
                    transport: {
                        read: BaseUrl + "KendoImageBrowser/Read",
                        destroy: { url: BaseUrl + "KendoImageBrowser/Destroy", type: "POST" },
                        create: { url: BaseUrl + "KendoImageBrowser/Create", type: "POST" },
                        thumbnailUrl: BaseUrl + "KendoImageBrowser/Thumbnail",
                        uploadUrl: BaseUrl + "KendoImageBrowser/Upload",
                        imageUrl: BaseUrl + "KendoImageBrowser/Image?path={0}"
                    }
                },
                fileBrowser: {
                    fileTypes: "*.txt,*.pdf,*.doc,*.docx,*.xls,*.xlsx,*.ppt,*.pptx,*.zip,*.rar,*.jpg,*.jpeg,*.gif,*.png", messages: JSDict.KendoEditor,
                    transport: {
                        read: BaseUrl + "KendoFileBrowser/Read",
                        destroy: { url: BaseUrl + "KendoFileBrowser/Destroy", type: "POST" },
                        create: { url: BaseUrl + "KendoFileBrowser/Create", type: "POST" },
                        uploadUrl: BaseUrl + "KendoFileBrowser/Upload",
                        fileUrl: BaseUrl + "KendoFileBrowser/File?path={0}"
                    }
                }
            });
        },
        onExecuteEvent: function (e) {
            if (e.name == "insertimage") {
                var MaxImageSize = parseInt(JSDict.SystemParms.MaxImageSize);
                var myinterval = setTimeout(function () {
                    var imagebrowserDiv = $("div[data-role=imagebrowser]");
                    imagebrowserDiv.find("div.k-upload-button").find("span.k-add").css("margin-bottom", "4px");
                    imagebrowserDiv.find('input[type="file"]').attr('title', JSDict.KendoEditor.NoImageChosen);
                    imagebrowserDiv.find("span[role='listbox']").width(105);
                    imagebrowserDiv.find("select[data-role=dropdownlist]").width(105);
                    eKendo.kendoEditor.resizeAttachFileBrowser(imagebrowserDiv);
                    $(window).resize(function () { eKendo.kendoEditor.resizeAttachFileBrowser(filebrowserDiv); });
                    //---------------------------------------------------------------------------------------------
                    var fileUploader = imagebrowserDiv.find("input[type=file]").data("kendoUpload");
                    if (fileUploader != null && fileUploader != undefined) {
                        fileUploader.bind("select", function (ee) {
                            var fileSize = ee.files[0].size / 1024; //size in kb
                            if (fileSize > MaxImageSize) {
                                var msg = JSDict.KendoEditor.invalidImageSizeMsg;
                                alert(msg.replace("fileSize", fileSize.toFixed(2)).replace("MaxSize", MaxImageSize));
                                ee.preventDefault(); return;
                            }
                        });
                    } clearTimeout(myinterval);
                }, 150);
            }
            if (e.name == "insertfile") {
                var MaxFileSize = parseInt(JSDict.SystemParms.MaxFileSize);
                var myinterval = setTimeout(function () {
                    var filebrowserDiv = $("div[data-role=filebrowser]");
                    filebrowserDiv.addClass("k-imagebrowser");
                    filebrowserDiv.find("div.k-upload-button").find("span.k-add").css("margin-bottom", "4px");
                    filebrowserDiv.find('input[type="file"]').attr('title', JSDict.KendoEditor.NoFileChosen);
                    filebrowserDiv.find("span[role='listbox']").width(105);
                    filebrowserDiv.find("select[data-role=dropdownlist]").width(105);
                    eKendo.kendoEditor.resizeAttachFileBrowser(filebrowserDiv);
                    $(window).resize(function () { eKendo.kendoEditor.resizeAttachFileBrowser(filebrowserDiv); });
                    //---------------------------------------------------------------------------------------------
                    var fileUploader = filebrowserDiv.find("input[type=file]").data("kendoUpload");
                    if (fileUploader != null && fileUploader != undefined)
                        fileUploader.bind("select", function (ee) {
                            var fileSize = ee.files[0].size / 1024; //size in kb
                            if (fileSize > MaxFileSize) {
                                var msg = JSDict.KendoEditor.invalidFileSizeMsg;
                                alert(msg.replace("fileSize", fileSize.toFixed(2)).replace("MaxSize", MaxFileSize));
                                ee.preventDefault(); return;
                            }
                        }); clearTimeout(myinterval);
                }, 150);
            }
        },
        resizeAttachFileBrowser: function (div) {
            div.parent().css({ "min-width": "0" });
            if ($(window).width() < 750) {
                div.find("input[data-role='searchbox']").attr("placeholder", "");
                div.parent().parent().css({ "width": "85%" });
                div.parent().parent().css({ "height": "80%" });
                div.parent().parent().css({ "left": "7%" });
                div.parent().parent().css({ "top": "7%" });
            }
            else {
                div.find("input[data-role='searchbox']").attr("placeholder", JSDict.KendoEditor.search);
                div.parent().parent().css({ "width": "60%" });
                div.parent().parent().css({ "height": "89%" });
                div.parent().parent().css({ "left": "20%" });
                div.parent().parent().css({ "top": "3%" });
            }
        }
    },
    setConnectionLedColor: function (color) {
        $('#TopMenuItemUserName').removeClass('led-green');
        $('#TopMenuItemUserName').removeClass('led-red');
        $('#TopMenuItemUserName').removeClass('led-blue');
        $('#TopMenuItemUserName').removeClass('led-yellow');
        $('#TopMenuItemUserName').addClass('led-' + color);
        if (color == 'green') $('#TopMenuItemUserName').css('background', '#80FF00');
    },
};
var editableGrid = {//editableGrid--------------------------------------------------------
    changeRecord: function (e) {
        var dataRows = this.items();
        var rowIndex = dataRows.index(this.select());
        if (rowIndex == 0) {
            this.isFirstRecordSelected = true;
            this.isLastRecordSelected = false;
        }
        else if (rowIndex == dataRows.length - 1) {
            this.isFirstRecordSelected = false;
            this.isLastRecordSelected = true;
        }
        else {
            this.isFirstRecordSelected = false;
            this.isLastRecordSelected = false;
        }
    },
    editRecord: function (e) {
        var revertChange = false; var grid = e.sender;
        if (grid.allowUpdate == false) { grid.cancelChanges(); revertChange = true; return false }
        if (e.model.isNew()) {
            var inputs = $("#" + grid.element.attr('id')).children('div.k-grid-content').find('.k-grid-edit-row').find('input.k-formatted-value');
            $.each(inputs, function (index, cmp) { $(cmp).next('input[data-role="numerictextbox"]').data('kendoNumericTextBox').value(null); });
        }
        //to catch the escape keydown event to handle canceling changes
        grid.editable.element.on("keydown", function (e) { if (e.keyCode == kendo.keys.ESC) { editableGrid.cancelChanges({ sender: grid, target: "tr" }) } });
        //Rename Editable Grid Column IDs on Grid Edit mode-----------
        var gridID = grid.element.attr('id') + '_';
        $.each(e.container.find('input[data-role="dropdownlist"]'), function (i, input) { input.id = gridID + input.name });
        $.each(e.container.find('input[class="k-textbox"]'), function (i, input) { input.id = gridID + input.name });
        $.each(e.container.find('input[data-role="datepicker"]'), function (i, input) { input.id = gridID + input.name });
        $.each(e.container.find('input[data-role="numerictextbox"]'), function (i, input) { input.id = gridID + input.name });
        grid.editable.element.find('input[type=text],select').each(function (i, p) {
            if ($(p).attr('data-val-length-max')) $(p).attr('maxlength', $(p).attr('data-val-length-max'));
        });//to set max length attribute for textboxes
        grid.element.find("a.k-grid-update").show(); grid.element.find("a.k-grid-cancel").show();
        grid.select(grid.editable.element);
        eKendo.grid.readDatePickerInsideGrid(e);
        eKendo.grid.comboBox.readComboBoxInsideGrid(e);
        //SERP-5518=> Cursor should move to the first editable record in the details grid
        var firstEditableField = $(grid.editable.element.find("input")[0]);
        if (firstEditableField.css("display") != "none") firstEditableField.focus();
        else firstEditableField.parent().focus();
        if (e.model.isNew()) { if ($.isFunction((window[gridID + 'OnAdd']))) window[gridID + 'OnAdd'](e); }
        else { if ($.isFunction((window[gridID + 'OnEdit']))) window[gridID + 'OnEdit'](e); }
    },
    removeRecord: function (e) {
        var currentRecordIndex = e.sender.current().parent().index();
        var grid = e.sender; grid.dataSource.remove(e.model); grid.dataSource._destroyed = [];
        grid.DirtyDataSource = $.grep(grid.DirtyDataSource, function (m) { return m[e.model.idField] != e.model[e.model.idField] });
        if (e.model.id > 0) { e.model.IsDeleted = true; grid.DirtyDataSource.push(e.model); }
        if (grid.dataSource.view().length == 0) { grid.dataSource.page(grid.dataSource._page - 1); }
        else if (grid.dataSource._total == grid.dataSource._pageSize) { grid.dataSource.read(); }
        grid.pager.element.find(".k-pager-info").text(String.format(grid.pager.options.messages.display,
            grid.dataSource._page, grid.dataSource.view().length, grid.dataSource._total));
        var interval = setTimeout(function () {
            grid.current($($(grid.tbody.children()[currentRecordIndex]).children()[0]));
            $($($(grid.tbody.children()[currentRecordIndex]).children()[0]).children()[1]).focus();
            clearTimeout(interval);
        }, 10); e.preventDefault(); return;
    },
    saveRecord: function (e) {
        if (e.model.isNew() == false) editableGrid.setSelectedRowAfterSave(e.sender);
        if (e.model.dirty == false && e.model.isNew() == false) { return; } var grid = e.sender;
        if (grid.customComboBoxValidator && grid.customComboBoxValidator.validate() == false) { e.preventDefault(); return; }
        e.model.dirty = false;
        if (e.model.isNew()) {//insert record
            e.model[e.model.idField] = editableGrid.getNextNewID(grid.DirtyDataSource, e.model.idField);
            e.model._defaultId = -1; grid.DirtyDataSource.push(e.model);
            var total = grid.dataSource._total;
            grid.dataSource.data(grid.dataSource._data.slice(0, grid.dataSource._pageSize));
            if (total > grid.dataSource._pageSize) eKendo.grid.buildPagerButtonsAfterInsert(grid, total);
        } else {
            var hasChanged = false; var fieldID = e.model.idField;
            var originalRecord = $.grep(grid.dataSource._pristineData, function (rec, i) { return rec[fieldID] == e.model[fieldID] && e.model.id > 0; })[0];
            if (originalRecord) {
                $.each(originalRecord, function (prop) { if (originalRecord[prop] != e.model[prop]) hasChanged = true; });
            } else hasChanged = true;
            var originalDirtyRecord = $.grep(grid.DirtyDataSource, function (rec, i) { return rec[fieldID] == e.model[fieldID]; })[0];
            if (originalDirtyRecord == null) grid.DirtyDataSource.push(e.model);
            else if (hasChanged == false) {
                $.grep(grid.DirtyDataSource, function (rec, i) {
                    if (rec) return rec[fieldID] == e.model[fieldID] ? grid.DirtyDataSource.splice(i, 1) == originalDirtyRecord : false;
                });
            } else {
                grid.DirtyDataSource = $.grep(grid.DirtyDataSource, function (m) { return m[fieldID] != e.model[fieldID]; });
                grid.DirtyDataSource.push(e.model);
                /*if the e.model changed, this change will automatically reflected to DirtyDataSource */
            }
        }
        grid.afterSaveRequest = true;
        if ($.isFunction((window[grid.element.attr('id') + '_beforeSaveRecord'])))
            e.model = window[grid.element.attr('id') + '_beforeSaveRecord'](e.model, e);
    },
    cancelChanges: function (e) {
        var grid = e.currentTarget != null ? $(e.currentTarget).data('kendoGrid') : e.sender;
        if (!grid) return; if (grid.alreadyCanceled == true) { grid.alreadyCanceled = null; return }
        if (e.target == "table" && grid.DirtyDataSource.length > 0) { grid.dataSource.read(); return }
        if (!grid.editable) return;
        var model = grid.editable.options.model;
        var fieldID = grid.editable.options.model.idField;
        if (model.id == 0 && model[fieldID] == 0) return;
        if (e.target != "tr") e.preventDefault(); else grid.alreadyCanceled = true;
        var dirtyRecord = $.extend(true, {}, $.grep(grid.DirtyDataSource, function (rec, i) { return rec[fieldID] == model[fieldID]; })[0]);
        if (dirtyRecord != null && dirtyRecord[fieldID]) {
            $.each(model, function (prop, value) { if (dirtyRecord.hasOwnProperty(prop)) { model[prop] = dirtyRecord[prop] } });
        } else {
            var originalRecord = $.grep(grid.dataSource._pristineData, function (rec, i) { return rec[fieldID] == model[fieldID] })[0];
            if (originalRecord != null && originalRecord[fieldID]) {
                $.each(model, function (prop, value) { if (originalRecord.hasOwnProperty(prop)) { model[prop] = originalRecord[prop] } });
                model.dirty = false;
            }
        } grid.saveRow();
    },
    saveRangeRecord: function (ListOfModel, e) {
        var idfiled = e.dataSource.options.schema.model.id;
        if (cmsTools.isEmpty(e.DirtyDataSource))
            e.DirtyDataSource = [];
        for (var i = 0; i < ListOfModel.Data.length; i++) {
            if (ListOfModel.Data[i][idfiled] <= 0)
                ListOfModel.Data[i][idfiled] = editableGrid.getNextNewID(e.DirtyDataSource, e.dataSource.options.schema.model.id);
            e.DirtyDataSource.push(ListOfModel.Data[i]);
        }
        //To Refresh Grid After Save or deleted any  Operation {
        var lastpage = Math.ceil(e.dataSource.total() / e.dataSource._pageSize);
        if (lastpage) {
            e.dataSource.page(lastpage);
            return;
        }
        e.dataSource.read();
        //Refresh }
    },
    getNextNewID: function (records, FilterID) {
        if (!records)
            return -1;

        var NewRecordsIDS = $.map(records, function (a) {
            if (a[FilterID] < 1)
                return a[FilterID];
        });
        for (var i = -1; i < 1; --i) {
            if (NewRecordsIDS.indexOf(i) == -1)
                return i;
        }
    },
    getGridModelFieldsDateFields: function (e) {
        var fields = e.sender.dataSource.options.schema.model.fields
        var Datefields = [];
        for (var i in fields) { if (fields[i].type == "date") { Datefields.push(i); } }
        return Datefields;
    },
    removeEmptyRecords: function (grid, FilterID) {
        var records = $.grep(grid.dataSource.data(), function (rec, i) {
            if (rec)
                return rec[FilterID] == 0;
        });
        for (var i = 0; i < records.length; i++) {
            grid.dataSource.remove(records[i])
        }
    },
    deleteRecordFromDirtyDataSource: function (FilterID, grid, CurrentRecord) {
        if (!grid.DirtyDataSource) {
            grid.DirtyDataSource = [];
        }
        if (grid && grid.DirtyDataSource) {
            $.grep(grid.DirtyDataSource, function (rec, i) {
                if (rec)
                    return rec[FilterID] == CurrentRecord[FilterID] ? grid.DirtyDataSource.splice(i, 1) == CurrentRecord : false;
            });
            if (CurrentRecord[FilterID] > 0) {
                CurrentRecord.IsDeleted = true;
                grid.DirtyDataSource.push(CurrentRecord);
            }
        }
    },
    setUIColeringAfterCancelChanges: function (grid) {
        var interval = setTimeout(function () {
            eKendo.grid.setUIColer(grid);
            clearTimeout(interval);
        }, 10);
    },
    setSelectedRowAfterSave: function (grid) {
        var currentRecordIndex = grid.current().parent().index();
        if (grid.element.attr("saveByShortcut")) {
            grid.element.removeAttr("saveByShortcut"); currentRecordIndex++;
            if (currentRecordIndex >= grid.tbody.children().length) currentRecordIndex = 0;
        }
        var interval = setTimeout(function () {
            grid.select(grid.tbody.children()[currentRecordIndex]);
            grid.current($($(grid.tbody.children()[currentRecordIndex]).children()[0]));
            $($($(grid.tbody.children()[currentRecordIndex]).children()[0]).children()[0]).focus();
            //if edit button is hidden => remove its handler----------------------------------------
            if (grid.element.find("a.k-grid-edit").attr("style") == "display:none;") {
                grid.element.find("a.k-grid-edit").remove();
            }
            clearTimeout(interval);
        }, 10);
    }
};
var cmsTabs = {//cmsTabs----------------------------------------------------------------------
    tabItems: null,
    setActivityLogs: function (abstractUrl, tabContent, isReport) {
        if (isReport == true) return tabContent;
        if (tabContent.HTML) return tabContent.HTML;
        var listView = $("#FormActivityLogListView").data("kendoListView");
        if (tabContent.indexOf("</FormLogs>") == -1) {
            if (listView) listView.dataSource.read();
        } else {
            var startIndex = tabContent.indexOf("<FormLogs>") + 10;
            var endIndex = tabContent.indexOf("</FormLogs>");
            var logsAsString = tabContent.substring(startIndex, endIndex);
            var logsAsArray = $.parseJSON(logsAsString);
            if (listView) {
                listView.dataSource.data([]);
                for (var i = 0; i < logsAsArray.length; i++) listView.dataSource.add(logsAsArray[i]);
            }
            if ((abstractUrl.indexOf("FeedbackView") > -1 || abstractUrl.indexOf("AboutView") > -1 || abstractUrl.indexOf("HelpView") > -1) && logsAsArray.length <= 0) {
                tabContent = tabContent.replace("<FormLogs>[]</FormLogs>", "");
            } else tabContent = tabContent.replace(logsAsString, "").replace("<FormLogs></FormLogs>", "");
        } return tabContent;
    },
    open: function (ViewPath, sender, idValue) {
        var tabTitle = sender.text;
        if (ViewPath == "/") return; if (!idValue) idValue = 0;
        if (cmsTabs.tabItems == null) cmsTabs.tabItems = new Array();
        var abstractUrl = ViewPath.replace('\n', '').replace('\r', '');
        var position = ViewPath.indexOf("?");
        if (position != -1) abstractUrl = ViewPath.slice(0, position);
        var matchIndex = $.inArray(abstractUrl, cmsTabs.tabItems);
        if (matchIndex == -1) {  //if screen note opened yet
            var routeLength = abstractUrl.split('/').length;
            var dbRoute = "/" + abstractUrl.split('/')[routeLength - 2] + "/" + abstractUrl.split('/')[routeLength - 1];
            $.post(ViewPath, function (data, textStatus) {
                cmsTabs.afterOpenTab(abstractUrl, tabTitle, data.HTML, false);
                var onTabReadyMethod = abstractUrl.split('/')[routeLength - 1] + "OnTabReady";
                if (typeof window[onTabReadyMethod] == 'function') { window[onTabReadyMethod](); }
            });
        } else {//if screen already opened
            var tabStrip1 = $("#Main").data("kendoTabStrip");
            tabStrip1.select(matchIndex + 1);
            var routelength = abstractUrl.split('/').length;
            var callmethod = abstractUrl.split('/')[routelength - 1] + "Open";
            if (typeof window[callmethod] === 'function') {
                cmsAlertify.confirm(JSDict.Messages.ScreenDataLost, function (e) { window[callmethod](idValue); });
            }
        }
    },
    afterOpenTab: function (UrlWithoutParameters, tabTitle, tabContent, isReport) {
        tabContent = cmsTabs.setActivityLogs(UrlWithoutParameters, tabContent, isReport);
        var tabStrip = $("#Main").data("kendoTabStrip");
        if (cmsTabs.tabItems == undefined) cmsTabs.tabItems = new Array();
        var formID = UrlWithoutParameters.substring(UrlWithoutParameters.lastIndexOf("/") + 1);
        if (isReport == true) formID = UrlWithoutParameters.split('=')[1].split('.')[0] + 'ReportForm';
        var style = cmsTools.isArabic() ? "left: 0px;" : "right: 0px;";
        var closeTabButton = "<button disabled class='k-button close-tab-button disabledButton' style='" + style + "' id='" + formID
            + "_CloseTab' name='" + formID + "' onclick='javascript:cmsTabs.close(\"" + UrlWithoutParameters + "\")'>";
        closeTabButton += "<span class='glyphicon glyphglyphicon glyphicon-remove'></span></button> ";
        tabStrip.append({
            text: tabTitle + "&nbsp;&nbsp;&nbsp;" + closeTabButton,
            encoded: false,
            content: tabContent
        });
        tabStrip.select(tabStrip.contentElements.length - 1);
        cmsTabs.tabItems.push(UrlWithoutParameters);
        $('[class*=glyphicon-]').removeClass('icon-white');
        $('[class*=k-icon]').removeClass('icon-white');
        window.onresize();
    },
    close: function (screenRoute, disableSelect) {
        if (eKendo.form.currentScreenHasChanges()) {
            cmsAlertify.confirm(JSDict.Messages.ScreenDataLost,
                function () { cmsTabs.closeScreen(screenRoute, disableSelect) },
                null, JSDict.layout.CloseScreen);
        } else cmsTabs.closeScreen(screenRoute, disableSelect);
    },
    closeScreen: function (screenRoute, disableSelect) {
        var tabStrip2 = $("#Main").data("kendoTabStrip");
        screenRoute = screenRoute.replace('\n', '').replace('\r', '');
        var found = $.inArray(screenRoute, cmsTabs.tabItems);
        var tab = tabStrip2.select();
        otherTab = tab.next();
        otherTab = otherTab.length ? otherTab : tab.prev();
        tabStrip2.remove(found + 1);
        cmsTabs.tabItems.splice(found, 1);
        if (cmsTools.isEmpty(disableSelect)) tabStrip2.select(otherTab);
    },
    closeCurrentActiveTab: function (formID) {
        //$("#Main").data('kendoTabStrip').select().find('.k-button:has(.k-si-close)').click();
        if (cmsTabs.tabItems == null) cmsTabs.tabItems = new Array();
        var mainTabStrip = $("#Main").data("kendoTabStrip");
        var uniqueKeyword = 'id="' + formID + '"';
        for (var i = 0; i < mainTabStrip.contentElements.length; ++i) {
            if ($(mainTabStrip.contentElements[i]).html().indexOf(uniqueKeyword) >= 0) {
                mainTabStrip.remove(i);
                cmsTabs.tabItems.splice(i - 1, 1);
                mainTabStrip.select(mainTabStrip.contentElements.length - 1);
                break;
            }
        }
    },
    showLoadingMask: function () {
        var tabStrip = $("#Main").data("kendoTabStrip"); if (!tabStrip) return;
        if (tabStrip.select().index() == -1) {//to add loading mask is case it need to be shown....
            $(tabStrip.contentElements[tabStrip.contentElements.length - 1]).ajaxloader('show', 'k-loading');
        }
        $("#Main>.k-content.k-state-active").ajaxloader('show', 'k-loading');
        $("#Main").data('kendoTabStrip').select().find('button').addClass('disabledButton').prop('disabled', true);
    },
    hideLoadingMask: function () {
        var tabStrip = $("#Main").data("kendoTabStrip"); if (!tabStrip) return;
        $("#Main>.k-content.k-state-active,#Main>.k-content").ajaxloader('hide');
        $.each(tabStrip.tabGroup.find('button'), function (index, element) {
            $(element).removeClass('disabledButton').prop('disabled', false);
        });
    }
};
var cmsLayout = {
    sessionTimeout: 20, isSessionExpired: false, sessionTimer: null, sessionLastActivity: null,
    sessionInitialization: function () {
        cmsLayout.sessionLastActivity = new Date();
        cmsLayout.sessionTimer = window.setInterval('cmsLayout.sessionTimerIntervalHandler()', 60000);
        $(document).bind('keypress.session', function (ed, e) { cmsLayout.sessionLastActivity = new Date(); });
        $(document).bind('click.session', function (ed, e) { cmsLayout.sessionLastActivity = new Date(); });
    },
    sessionTimerIntervalHandler: function () {
        var now = new Date();
        //get milliseconds of differneces
        var diff = now - cmsLayout.sessionLastActivity;
        //get minutes between differences
        var diffMins = (diff / 1000 / 60);
        if (diffMins >= cmsLayout.sessionTimeout) {
            window.clearInterval(cmsLayout.sessionTimer);
            cmsLayout.isSessionExpired = true;
            cmsAlertify.alert(JSDict.Messages.sessionTimeOut, function () {
                window.location.replace(BaseUrl + "Main/Logout");
            });
        }
    },
    setFontWeight: function (fontWeight) {
        $.get(BaseUrl + "Common/ChangeFontWeight?FontWeight=" + fontWeight, function (data) {
            $('#fontWeightStyleSheet').attr('href', BaseUrl + "Content/css/font-weight/" + fontWeight + ".css");
            $('#User_FontWeightMenu').find('.k-link').removeClass('k-state-hover');
            $('#User_FontWeightMenu_' + fontWeight).children('.k-link').addClass('k-state-hover');

            $('#mobileMenuNavBar_User_FontWeightMenu').find('.glyphicon.glyphicon-ok').removeClass('glyphicon glyphicon-ok').addClass('notSelected');
            $('#mobileMenuNavBar_User_FontWeightMenu_' + fontWeight).find('span.notSelected').addClass('glyphicon glyphicon-ok');
        });
    },
    setLineSpacing: function (lineSpacing) {
        $.get(BaseUrl + "Common/ChangeLineSpacing?LineSpacing=" + lineSpacing, function (data) {
            $('#lineSpacingStyleSheet').attr('href', BaseUrl + "Content/css/LineSpacing/" + lineSpacing + ".css");
            $('#User_LineSpacingMenu').find('.k-link').removeClass('k-state-hover');
            $('#User_LineSpacingMenu_' + lineSpacing).children('.k-link').addClass('k-state-hover');

            $('#mobileMenuNavBar_User_LineSpacingMenu').find('.glyphicon.glyphicon-ok').removeClass('glyphicon glyphicon-ok').addClass('notSelected');
            $('#mobileMenuNavBar_User_LineSpacingMenu_' + fontWeight).find('span.notSelected').addClass('glyphicon glyphicon-ok');
        });
    },
    logout: function () {
        if (window.XMLHttpRequest) {
            document.execCommand("ClearAuthenticationCache", "false");
            window.location.replace(BaseUrl + "/Logout");
        }
    },
    login: function (e, where) {
        var userName = $("#LoginDetail_LoginID").val();
        var password = $("#LoginDetail_Password").val();
        if (userName == "" || password == "") {
            alert("Please Enter User Name & Password!"); return;
        } if (!where) where = 'admin';
        $("#LoginDetail_LoginButton").prop("disabled", true);
        var customAlert = alertify.alert().setting({ message: "Please Wait....", closable: false, title: "" });
        customAlert.show(); $(customAlert.elements.footer).find("button").hide();
        $.ajax({
            url: BaseUrl + where + "/DoLogin",
            type: "Post", contentType: 'application/json',
            data: JSON.stringify({ userName: userName, password: password }),
            success: function (result) {
                $("#LoginDetail_LoginButton").prop("disabled", false);
                if (result == "success") { window.location.replace(BaseUrl + "/home"); return; }
                $(customAlert.elements.footer).find("button").show().focus(); customAlert.close();
                if (result == "NoUser") {
                    alert("You don't have permission to access the system");
                    cmsAlertify.error("You don't have permission to access the system");
                }
                else { cmsAlertify.error(result); alert(result); }
                $("#LoginDetail_LoginID").focus();
                $("#LoginDetail_LoginButton").hide();
                var resizeInterval = setTimeout(function () {
                    $("#LoginDetail_LoginButton").show();
                    clearTimeout(resizeInterval);
                }, 500);
                return false;
            },
        });
    },
    LoadCMSProfile: function () {
        multiLevelMenu.init();
        $.getJSON((BaseUrl + "Common/GetCMSProfile"), function (data) {
            multiLevelMenu.load(data.ScreensList);
        });
    },
    pinUIForm: function (e) {
        $.ajax({
            url: BaseUrl + "Common/PinUIForm?LogID=" + $(e).attr("logid") + "&isPinned=" + !$(e).hasClass("fa-star"),
            type: "GET", contentType: 'application/json',
            success: function (result) {
                if (result == "success") {
                    if ($(e).hasClass("fa-star")) { $(e).removeClass("fa-star"); $(e).addClass("fa-star-o"); }
                    else { $(e).removeClass("fa-star-o"); $(e).addClass("fa-star"); }
                }
                else console.log(result);
            },
            error: function (result) { console.log(result); }
        });
    },
    changeLanguage: function () {
        $.ajax({
            url: BaseUrl + 'Login/ChangeLanguage',
            success: function (result) {
                if (result == "Error") {
                    cmsAlertify.alert(JSDict.Messages.sessionTimeOut, function () { window.location.reload(); });
                } else window.location.reload();
            }, error: function (err) { alert(JSON.stringify(err)); }
        });
    },
    changeLanguageClickEvent: function () {
        if (!$("#Main").data('kendoTabStrip') || $("#Main").data('kendoTabStrip').contentElements.length <= 1) {
            cmsLayout.changeLanguage();
        }
        else {
            sweetalert2.confirm(JSDict.Messages.ScreenDataLost, function (e) {
                cmsLayout.changeLanguage();
            }, function (e) { document.activeElement.blur(); });
        }
    }
};
!function (r, e) { if ("object" == typeof exports) { var n = e(); "object" == typeof module && module && module.exports && (exports = module.exports = n), exports.randomColor = n } else "function" == typeof define && define.amd ? define([], e) : r.randomColor = e() }(this, function () { var o = null, s = {}; r("monochrome", null, [[0, 0], [100, 0]]), r("red", [-26, 18], [[20, 100], [30, 92], [40, 89], [50, 85], [60, 78], [70, 70], [80, 60], [90, 55], [100, 50]]), r("orange", [19, 46], [[20, 100], [30, 93], [40, 88], [50, 86], [60, 85], [70, 70], [100, 70]]), r("yellow", [47, 62], [[25, 100], [40, 94], [50, 89], [60, 86], [70, 84], [80, 82], [90, 80], [100, 75]]), r("green", [63, 178], [[30, 100], [40, 90], [50, 85], [60, 81], [70, 74], [80, 64], [90, 50], [100, 40]]), r("blue", [179, 257], [[20, 100], [30, 86], [40, 80], [50, 74], [60, 60], [70, 52], [80, 44], [90, 39], [100, 35]]), r("purple", [258, 282], [[20, 100], [30, 87], [40, 79], [50, 70], [60, 65], [70, 59], [80, 52], [90, 45], [100, 42]]), r("pink", [283, 334], [[20, 100], [30, 90], [40, 86], [60, 84], [80, 80], [90, 75], [100, 73]]); var i = [], f = function (r) { if (void 0 !== (r = r || {}).seed && null !== r.seed && r.seed === parseInt(r.seed, 10)) o = r.seed; else if ("string" == typeof r.seed) o = function (r) { for (var e = 0, n = 0; n !== r.length && !(e >= Number.MAX_SAFE_INTEGER); n++)e += r.charCodeAt(n); return e }(r.seed); else { if (void 0 !== r.seed && null !== r.seed) throw new TypeError("The seed value must be an integer or string"); o = null } var e, n; if (null === r.count || void 0 === r.count) return function (r, e) { switch (e.format) { case "hsvArray": return r; case "hslArray": return v(r); case "hsl": var n = v(r); return "hsl(" + n[0] + ", " + n[1] + "%, " + n[2] + "%)"; case "hsla": var t = v(r), a = e.alpha || Math.random(); return "hsla(" + t[0] + ", " + t[1] + "%, " + t[2] + "%, " + a + ")"; case "rgbArray": return h(r); case "rgb": var u = h(r); return "rgb(" + u.join(", ") + ")"; case "rgba": var o = h(r), a = e.alpha || Math.random(); return "rgba(" + o.join(", ") + ", " + a + ")"; default: return function (r) { var e = h(r); function n(r) { var e = r.toString(16); return 1 == e.length ? "0" + e : e } return "#" + n(e[0]) + n(e[1]) + n(e[2]) }(r) } }([e = function (r) { { if (0 < i.length) { var e = function (r) { if (isNaN(r)) { if ("string" == typeof r) if (s[r]) { var e = s[r]; if (e.hueRange) return e.hueRange } else if (r.match(/^#?([0-9A-F]{3}|[0-9A-F]{6})$/i)) { var n = g(r)[0]; return l(n).hueRange } } else { var t = parseInt(r); if (t < 360 && 0 < t) return l(r).hueRange } return [0, 360] }(r.hue), n = c(e), t = (e[1] - e[0]) / i.length, a = parseInt((n - e[0]) / t); !0 === i[a] ? a = (a + 2) % i.length : i[a] = !0; var u = (e[0] + a * t) % 359, o = (e[0] + (a + 1) * t) % 359; return (n = c(e = [u, o])) < 0 && (n = 360 + n), n } var e = function (r) { if ("number" == typeof parseInt(r)) { var e = parseInt(r); if (e < 360 && 0 < e) return [e, e] } if ("string" == typeof r) if (s[r]) { var n = s[r]; if (n.hueRange) return n.hueRange } else if (r.match(/^#?([0-9A-F]{3}|[0-9A-F]{6})$/i)) { var t = g(r)[0]; return [t, t] } return [0, 360] }(r.hue); return (n = c(e)) < 0 && (n = 360 + n), n } }(r), n = function (r, e) { if ("monochrome" === e.hue) return 0; if ("random" === e.luminosity) return c([0, 100]); var n = (u = r, l(u).saturationRange), t = n[0], a = n[1]; var u; switch (e.luminosity) { case "bright": t = 55; break; case "dark": t = a - 10; break; case "light": a = 55 }return c([t, a]) }(e, r), function (r, e, n) { var t = function (r, e) { for (var n = l(r).lowerBounds, t = 0; t < n.length - 1; t++) { var a = n[t][0], u = n[t][1], o = n[t + 1][0], s = n[t + 1][1]; if (a <= e && e <= o) { var i = (s - u) / (o - a), f = u - i * a; return i * e + f } } return 0 }(r, e), a = 100; switch (n.luminosity) { case "dark": a = t + 20; break; case "light": t = (a + t) / 2; break; case "random": t = 0, a = 100 }return c([t, a]) }(e, n, r)], r); for (var t = r.count, a = [], u = 0; u < r.count; u++)i.push(!1); for (r.count = null; t > a.length;)o && r.seed && (r.seed += 1), a.push(f(r)); return r.count = t, a }; function l(r) { for (var e in 334 <= r && r <= 360 && (r -= 360), s) { var n = s[e]; if (n.hueRange && r >= n.hueRange[0] && r <= n.hueRange[1]) return s[e] } return "Color not found" } function c(r) { if (null === o) { var e = Math.random(); return e += .618033988749895, e %= 1, Math.floor(r[0] + e * (r[1] + 1 - r[0])) } var n = r[1] || 1, t = r[0] || 0, a = (o = (9301 * o + 49297) % 233280) / 233280; return Math.floor(t + a * (n - t)) } function r(r, e, n) { var t = n[0][0], a = n[n.length - 1][0], u = n[n.length - 1][1], o = n[0][1]; s[r] = { hueRange: e, lowerBounds: n, saturationRange: [t, a], brightnessRange: [u, o] } } function h(r) { var e = r[0]; 0 === e && (e = 1), 360 === e && (e = 359), e /= 360; var n = r[1] / 100, t = r[2] / 100, a = Math.floor(6 * e), u = 6 * e - a, o = t * (1 - n), s = t * (1 - u * n), i = t * (1 - (1 - u) * n), f = 256, l = 256, c = 256; switch (a) { case 0: f = t, l = i, c = o; break; case 1: f = s, l = t, c = o; break; case 2: f = o, l = t, c = i; break; case 3: f = o, l = s, c = t; break; case 4: f = i, l = o, c = t; break; case 5: f = t, l = o, c = s }return [Math.floor(255 * f), Math.floor(255 * l), Math.floor(255 * c)] } function g(r) { r = 3 === (r = r.replace(/^#/, "")).length ? r.replace(/(.)/g, "$1$1") : r; var e = parseInt(r.substr(0, 2), 16) / 255, n = parseInt(r.substr(2, 2), 16) / 255, t = parseInt(r.substr(4, 2), 16) / 255, a = Math.max(e, n, t), u = a - Math.min(e, n, t), o = a ? u / a : 0; switch (a) { case e: return [(n - t) / u % 6 * 60 || 0, o, a]; case n: return [60 * ((t - e) / u + 2) || 0, o, a]; case t: return [60 * ((e - n) / u + 4) || 0, o, a] } } function v(r) { var e = r[0], n = r[1] / 100, t = r[2] / 100, a = (2 - n) * t; return [e, Math.round(n * t / (a < 1 ? a : 2 - a) * 1e4) / 100, a / 2 * 100] } return f });
var cmsTools = {//cmsTools-----------------------------------------------------
    generateRandomColor: function () {
        return randomColor({ luminosity: 'dark' });
        // take 3 random values, presumably this will be similar to MD5 bytes
        //var r = Math.floor(Math.random() * 255);
        //var g = Math.floor(Math.random() * 255);
        //var b = Math.floor(Math.random() * 255);
        //// floor again
        //r = Math.floor(r);
        //g = Math.floor(g);
        //b = Math.floor(b);
        //if (r < 50 && g < 50 && b < 50) r += 50;
        //if (r > 150 && g > 150 && b > 150) r -= 100;
        //if (Math.abs(r - g) < 50 && Math.abs(r - b) < 50 && Math.abs(g - b) < 50) {
        //    if (r > 50) r -= 50;
        //    if (g > 50) g -= 50;
        //    if (b < 200) b += 50;
        //}
        //var rstr = r.toString(16);
        //var gstr = g.toString(16);
        //var bstr = b.toString(16);
        //// pad 0's -- probably a better way, but this was easy enough.
        //if (rstr.length === 1) {
        //    rstr = "0" + rstr;
        //}
        //if (gstr.length === 1) {
        //    gstr = "0" + gstr;
        //}
        //if (bstr.length === 1) {
        //    bstr = "0" + bstr;
        //}
        //return '#' + rstr + gstr + bstr;

        //var lum = -0.4;
        //var hex = String('#' + Math.random().toString(16).slice(2, 8).toUpperCase()).replace(/[^0-9a-f]/gi, '');
        //if (hex.length < 6) {
        //    hex = hex[0] + hex[0] + hex[1] + hex[1] + hex[2] + hex[2];
        //}
        //var rgb = "#",
        //    c, i;
        //for (i = 0; i < 3; i++) {
        //    c = parseInt(hex.substr(i * 2, 2), 16);
        //    c = Math.round(Math.min(Math.max(0, c + (c * lum)), 255)).toString(16);
        //    rgb += ("00" + c).substr(c.length);
        //}
        //return rgb;
    },
    resetCombo: function (comboID) {
        var combo = $("#" + comboID).data("kendoComboBox");
        combo.value(null); combo.dataSource.data([]);
        combo.dataSource._filter = undefined;
    },
    readCookie: function (name) {
        var nameEQ = name + "=";
        var ca = document.cookie.split(';');
        for (var i = 0; i < ca.length; i++) {
            var c = ca[i];
            while (c.charAt(0) == ' ') c = c.substring(1, c.length);
            if (c.indexOf(nameEQ) == 0) return c.substring(nameEQ.length, c.length);
        }
        return null;
    },
    addRequiredValidationForDatePicker: function (pickerID) {
        $('#' + pickerID).attr('data-val-required', $('#' + pickerID).attr('cms-data-val-required-disabled')).removeAttr('cms-data-val-required-disabled');
        $('#' + pickerID).closest("div").find("span.Red").show();
    },
    removeRequiredValidationForDatePicker: function (pickerID) {
        $('#' + pickerID).attr('cms-data-val-required-disabled', $('#' + pickerID).attr('data-val-required')).removeAttr('data-val-required');
        $('#' + pickerID).closest("div").find("span.Red").hide();
        $('#' + pickerID).closest("div").find("span.k-invalid-msg").hide();
    },
    HighlightDatePicker: function (pickerID) {
        if (!cmsTools.isEmpty($("#" + pickerID).val())) {
            $("#" + pickerID).addClass("fieldChanged").attr("original-value", "");
        }
    },
    unHighlightDatePicker: function (pickerID) {
        $("#" + pickerID).removeClass("fieldChanged").attr("original-value", "");
    },
    HighlightCombo: function (comboID) {
        if (!cmsTools.isEmpty($("#" + comboID).val())) {
            $("#" + comboID).parent().find("input.k-input").addClass("fieldChanged").attr("original-value", "");
        }
    },
    unHighlightCombo: function (comboID) {
        $("#" + comboID).parent().find("input.k-input").removeClass("fieldChanged").attr("original-value", "");
    },
    HighlightDropDown: function (dropdownID) {
        if (!cmsTools.isEmpty($("#" + dropdownID).val()))
            $("#" + dropdownID).parent().find("span.k-input").addClass("fieldChanged").attr("original-value", "");
    },
    unHighlightDropDown: function (dropdownID) {
        $("#" + dropdownID).parent().find("span.k-input").removeClass("fieldChanged").attr("original-value", "");
    },
    HighlightTextBox: function (textboxID) {
        if (!cmsTools.isEmpty($("#" + textboxID).val()))
            $("#" + textboxID).addClass("fieldChanged").attr("original-value", "");
    },
    HighlightNumericTextBox: function (textboxID) {
        if (!cmsTools.isEmpty($("#" + textboxID).val())) {
            $("#" + textboxID).parent().find("input.k-input").addClass("fieldChanged").attr("original-value", "");
            $("#" + textboxID).attr("original-value", "");
        }
    },
    findBootstrapEnvironment: function () {
        var envs = ['xs', 'sm', 'md', 'lg'];

        $el = $('<div>');
        $el.appendTo($('body'));

        for (var i = envs.length - 1; i >= 0; i--) {
            var env = envs[i];

            $el.addClass('hidden-' + env);
            if ($el.is(':hidden')) {
                $el.remove();
                return env
            }
        };
    },
    isArabic: function () {
        return $("html").attr("dir") == "rtl";
    },
    isMobileView: function () {
        var Result = false;
        if (cmsTools.findBootstrapEnvironment() == 'xs') {
            Result = true;
        }
        return Result;
    },
    isTabletView: function () {
        var Result = false;
        if (cmsTools.findBootstrapEnvironment() == 'sm') {
            Result = true;
        }
        return Result;
    },
    isMobile: function () {
        return /[^-]mobi/i.test(navigator.userAgent);
    },
    isTablet: function () {
        return /tablet/i.test(navigator.userAgent);
    },
    isTabletMobile: function () {
        return /tablet/i.test(navigator.userAgent) || /[^-]mobi/i.test(navigator.userAgent);
    },
    isMobileBrowser: function () {
        return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
    },
    isTouchDevice: function () { return 'ontouchstart' in document.documentElement },
    isNumber: function (evt) {
        evt = (evt) ? evt : window.event;
        var charCode = (evt.which) ? evt.which : evt.keyCode;
        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        return true;
    },
    isEmpty: function (a) {
        return a === null || a === '' || a === undefined;
    },
    loadJSFile: function (src) {
        var scripts = $('script[addedAtRuntime="true"][src="' + src + '"]');
        if (scripts.length == 0) {
            var s = document.createElement("script");
            s.type = "text/javascript";
            s.src = src;
            s.setAttribute('addedAtRuntime', 'true');
            $("head").append(s);
        }
    },
    GetDateTimeAsIs: function (dateString) {
        return dateString;
        //chrome/IE/firefox => returned format => 2013-11-20T00:00:00
        if (dateString == null) return dateString;
        try {
            var dateArry = dateString.replace("T", "-").split("-");//["2013", "11", "20", "00:00:00"]
            var timeArry = dateArry[3].split(":"); //["00", "00", "00"]
            var dt = new Date();
            dt.setMonth(parseInt(dateArry[1]) - 1, parseInt(dateArry[2]));
            dt.setYear(parseInt(dateArry[0]));
            dt.setHours(parseInt(timeArry[0]));
            dt.setMinutes(parseInt(timeArry[1]));
            dt.setSeconds(parseInt(timeArry[2]));
            dt.setMilliseconds(0);
            return dt;
        }
        catch (e) { return dateString; }
    },
    GetDateTimeAsIsForArray: function (dataArray) {
        $.each(dataArray, function (index, $model) {
            for (field in $model) {
                try {
                    if ($model[field] != null && ($model[field].toString().indexOf("GMT") != -1
                        || $model[field].toString().indexOf("UTC") != -1)) {
                        var stringDate = $model[field].toLocaleString('en-US');
                        var currentDate = kendo.parseDate(stringDate, "MM/dd/yyyy, hh:mm:ss tt");
                        if (currentDate != null) $model[field] = currentDate;
                    }
                }
                catch (e) { }
            }
        });
    },
    getFunctionFromString: function (functionName, context) {
        var namespaces = functionName.split(".");
        var func = namespaces.pop();
        for (var i = 0; i < namespaces.length; i++) {
            context = !cmsTools.isEmpty(context) ? context[namespaces[i]] : context;
        }
        return !cmsTools.isEmpty(context) ? context[func] : context;
    },
    roundDecimal: function (value, exp) {
        if (typeof exp === 'undefined' || +exp === 0)
            return Math.round(value);
        value = +value;
        exp = +exp;
        if (isNaN(value) || !(typeof exp === 'number' && exp % 1 === 0))
            return NaN;
        // Shift
        value = value.toString().split('e');
        value = Math.round(+(value[0] + 'e' + (value[1] ? (+value[1] + exp) : exp)));
        // Shift back
        value = value.toString().split('e');
        return +(value[0] + 'e' + (value[1] ? (+value[1] - exp) : -exp));
    },
    getKeyName: function (keyCode) {
        switch (keyCode) {
            case 123: return "F12";
            case 122: return "F11";
            case 121: return "F10";
            case 120: return "F9";
            case 119: return "F8";
            case 118: return "F7";
            case 117: return "F6";
            case 116: return "F5";
            case 115: return "F4";
            case 114: return "F3";
            case 113: return "F2";
            case 112: return "F1";
        }
        return String.fromCharCode(keyCode);
    },
    preparehyperlink: function (RelatedField, UrlAction) {
        var recordID = "";
        var comboObj = $('#' + RelatedField).data('kendoComboBox');
        if (comboObj) recordID = comboObj.text().split("-")[0].trim();
        else recordID = $('#' + RelatedField).val();
        recordID = recordID.replace(/^\s+|\s+$/g, '');
        recordID = parseInt(recordID, 10);
        return cmsTabs.open(UrlAction + "?id=" + recordID, recordID);
        return false;
    },
    preparehyperlinkDrop: function (RelatedField, UrlAction) {
        var recordID = "";
        var comboObj = $('#' + RelatedField).data('kendoDropDownList');
        if (comboObj) recordID = comboObj.text().split("-")[0].trim();
        else recordID = $('#' + RelatedField).val();
        recordID = recordID.replace(/^\s+|\s+$/g, '');
        recordID = parseInt(recordID, 10);
        return cmsTabs.open(UrlAction + "?id=" + recordID, recordID);
        return false;
    },
    SetFocusOnError: function (formName) {
        first_error_Controlid = "";
        if ($("#" + formName).find('input.k-invalid').length > 0) {
            first_error_Controlid = $("#" + formName).find('input.k-invalid')[0].id;
            if ($('#' + first_error_Controlid).data().handler == undefined || cmsTools.isEmpty($('#' + first_error_Controlid).data().handler.focus))
                $('#' + first_error_Controlid).focus();
            else
                $('#' + first_error_Controlid).data().handler.focus();
        }
    },
    SetFocusOnTabError: function (tabName) {
        tabs = $("#" + tabName).find('div[id^=' + tabName + ']');
        tabstrip = $("#" + tabName).data().kendoTabStrip;
        first_error_id = "";
        first_error_Controlid = "";
        //Loop through the tab strips looking for an input containing the error class
        for (var i = 0; i < tabs.length; i += 1) {
            if ($(tabs[i]).find('input.k-invalid').length > 0) {
                first_error_id = i;
                first_error_Controlid = $(tabs[i]).find('input.k-invalid')[0].id;
                break;
            }
        }
        if (first_error_Controlid != "") {
            tabstrip.select(i);
            if ($('#' + first_error_Controlid).data().handler == undefined || cmsTools.isEmpty($('#' + first_error_Controlid).data().handler.focus))
                $('#' + first_error_Controlid).focus();
            else
                $('#' + first_error_Controlid).data().handler.focus();
        }
    },
    getCookie: function (name) {
        var search = name + "=";
        if (document.cookie.length > 0) {
            var offset = document.cookie.indexOf(search);
            if (offset != -1) {
                offset += search.length;
                var end = document.cookie.indexOf(";", offset);
                if (end == -1)
                    end = document.cookie.length;
                return document.cookie.substring(offset, end);
            }
        }
        return "";
    },
    setCookie: function (name, value) {
        var expire = "expires=Sun, 31 Jan 9999 22:00:00 GMT";
        var str = name + "=" + value + "; " + expire;
        document.cookie = str;
    },
    createValidator: function (formID) {
        return $("#" + formID).kendoValidator(
            {
                rules: {
                    valueIsEmpty: function (input) {
                        if (input.is('textarea') || input.attr('type') == 'text' || input.attr('type') == 'file') {
                            if (!cmsTools.isEmpty(input.attr('data-val-required')) || input.is('required'))
                                if (!cmsTools.isEmpty(input.val()) && cmsTools.isEmpty(input.val().trim())) {
                                    return false;
                                }
                        }
                        return true;
                    },
                    verifyPasswords: function (input) {
                        var ret = true;
                        if (input.is("[name=ConfirmPassword]")) {
                            ret = input.val() === $('[name="Password"]').val();
                        }
                        return ret;
                    }
                },
                messages: {
                    valueIsEmpty: "field is required!",
                    verifyPasswords: JSDict.validation.notMatchPassword
                }
            }).data("kendoValidator");
    },
    showLoadingMask: function (formID) {
        $("#" + formID).ajaxloader('show', 'k-loading blue-loader');
    },
    hideLoadingMask: function (formID) {
        $("#" + formID).ajaxloader('hide');
    },
    ajaxUpdate: function (controllerName, modelObj, onSuccessFunction) {
        cmsTools.showLoadingMask(controllerName + "Detail");
        var options = {
            data: JSON.stringify({ model: modelObj }),
            url: BaseUrl + controllerName + "/Update", type: "POST", contentType: 'application/json',
            success: function (result) {
                sweetalert2.alertResponse(result, controllerName + "Detail");
                if (onSuccessFunction) onSuccessFunction(result);
            },
            error: function (err) { $("#" + controllerName + "Detail").ajaxloader('hide'); alert(JSON.stringify(err)); }
        };
        return options;
    },
    ajaxInsert: function (controllerName, modelObj, onSuccessFunction, dontRedirect) {
        cmsTools.showLoadingMask(controllerName + "Detail");
        var options = {
            data: JSON.stringify({ model: modelObj }),
            url: BaseUrl + controllerName + "/Insert", type: "POST", contentType: 'application/json',
            success: function (result) {
                sweetalert2.alertResponse(result, controllerName + "Detail");
                if (onSuccessFunction) onSuccessFunction(result);
                if (!dontRedirect && result.Success == true) setTimeout(function () { window.location.replace(BaseUrl + controllerName + "/Index/"); }, 500);
            },
            error: function (err) { $("#" + controllerName + "Detail").ajaxloader('hide'); alert(JSON.stringify(err)); }
        };
        return options;
    },
    ajaxDelete: function (controllerName, id, onSuccessFunction) {
        Swal.showLoading();
        var options = {
            data: JSON.stringify({ id: id }),
            url: BaseUrl + controllerName + "/Delete", type: "POST", contentType: 'application/json',
            success: function (result) {
                sweetalert2.alertResponse(result, controllerName + "Detail");
                if (onSuccessFunction) onSuccessFunction(result);
                if (result.Success) setTimeout(function () { window.location.replace(BaseUrl + controllerName + "/Index/"); }, 1000);
            },
            error: function (err) { Swal.close(); alert(JSON.stringify(err)); }
        };
        return options;
    }
};
var cmsAlertify = {//cmsAlertify------------------------------------------
    removeAlerts: function (divID) {
        $('#' + divID).find(".alert.alert-danger").remove();
        $('#' + divID).find(".alert.alert-success").remove();
        $('#' + divID).find(".alert.alert-warning").remove();
        $('#' + divID).find(".field-validation-error").remove();
    },
    alert: function (message, onOkCallback, title) {
        if (typeof message === "string") {
            alertify.alert()
                .setting({
                    'labels': { ok: JSDict.alertify.okButton, cancel: JSDict.alertify.noButton },
                    'message': message, 'maximizable': false, 'resizable': true, 'closable': false,
                    'title': !cmsTools.isEmpty(title) ? title : '',
                    'onok': onOkCallback,
                }).show();
        }
    },
    confirm: function (message, onOkCallback, onCancelCallback, title) {
        if (typeof message === "string") {
            alertify.dialog('confirm')
                .setting({
                    'labels': { ok: JSDict.alertify.yesButton, cancel: JSDict.alertify.noButton },
                    'message': message,
                    'onok': onOkCallback,
                    'oncancel': onCancelCallback,
                    'maximizable': false,
                    'resizable': true,
                    'closable': false,
                    'title': !cmsTools.isEmpty(title) ? title : ''
                }).show();
        }
    },
    prompt: function (message, value, onOkCallback, onCancelCallback, title) {
        if (typeof message === "string") {
            alertify.dialog('prompt')
                .setting({
                    'labels': { ok: JSDict.alertify.okButton, cancel: JSDict.alertify.cancelButton },
                    'message': message,
                    'onok': onOkCallback,
                    'oncancel': onCancelCallback,
                    'maximizable': false,
                    'resizable': true,
                    'closable': false,
                    'title': !cmsTools.isEmpty(title) ? title : ''
                }).show();
        }
    },
    log: function (message, type, wait, callback) {
        if (typeof message === "string") {
            alertify.notify(message, type, wait, callback);
        }
    },
    signalRLog: function (message) {
        alertify.notify(message, "warning", 0);
    },
    success: function (message, wait, callback) {
        if (typeof message === "string") {
            alertify.notify(message, 'success', wait, callback);
        }
    },
    error: function (message, wait, callback) {
        if (typeof message === "string") {
            alertify.notify(message, 'error', wait, callback);
        }
    },
    info: function (message) {
        alertify.notify(message, "warning");
    },
    fillRequiredFields: function (formID) {
        cmsTools.SetFocusOnError(formID);
        cmsAlertify.error(JSDict.Messages.FillRequiredFields);
    }
};
var sweetalert2 = {
    alert: function (type, msg) {
        if (type == 'danger') type = "error";
        var title = type.substr(0, 1).toUpperCase() + type.substr(1) + '!';
        Swal.fire({ title: '', text: msg, type: type });
    },
    success: function (msg, title) {
        Swal.fire({ title: title ? title : 'Success!', text: msg, type: 'success' });
    },
    error: function (msg, title) {
        Swal.fire({ title: title ? title : 'Error!', text: msg, type: 'error' });
    },
    warning: function (msg) {
        Swal.fire({ title: '', text: msg, type: 'warning' });
    },
    confirm: function (msg, onYesClickFunction, onNoClickFunction) {
        Swal.fire({
            title: msg,
            type: 'info',
            showCloseButton: true,
            showCancelButton: true,
            focusConfirm: true,
            confirmButtonText: 'Yes',
            cancelButtonText: 'No'
        }).then(function (e) {
            if (e.value === true) {
                onYesClickFunction();
            } else {
                if (onNoClickFunction) onNoClickFunction();
            }
        });
    },
    alertResponse: function (result, formID) {
        $("#" + formID).ajaxloader('hide');
        if (result.Success) {
            Swal.fire({ title: result.Msg, text: '', type: 'success' });
        } else {
            Swal.fire({ title: result.Title, text: result.Msg, type: 'error' });
        }
    },
    showMinLoading: function (min, PleaseWait, DontCloseBrowser) {
        if (!PleaseWait) PleaseWait = ' '; if (!DontCloseBrowser) DontCloseBrowser = ' ';
        var milliseconds = min * 60 * 1000;
        Swal.fire({
            html: '<b style="color:white;">' + PleaseWait + '</b>&nbsp;&nbsp;<strong style="color:yellow;"></strong>&nbsp;&nbsp;<b  style="color:white;">' + DontCloseBrowser + '</b>',
            timer: milliseconds,
            onBeforeOpen: function () {
                Swal.showLoading();
                timerInterval = setInterval(function () {
                    if (Swal.getContent() && Swal.getContent().querySelector('strong'))
                        Swal.getContent().querySelector('strong').textContent = sweetalert2.msToTime(Swal.getTimerLeft());
                }, 100);
            }
        });
    },
    closeMinLoading: function () {
        clearInterval(timerInterval); Swal.close();
    },
    msToTime: function (s) {
        // Pad to 2 or 3 digits, default is 2
        function pad(n, z) {
            z = z || 2;
            return ('00' + n).slice(-z);
        }
        var ms = s % 1000;
        s = (s - ms) / 1000;
        var secs = s % 60;
        s = (s - secs) / 60;
        var mins = s % 60;
        //var hrs = (s - mins) / 60;
        return pad(mins) + ':' + pad(secs) + '.' + pad(ms, 3);
    }
};
//listeners-------------------------------------------------------------------
window.onresize = function (event) {
    //change kendo grid---------------------------
    eKendo.grid.removeHorizontalScroll(); var grids = $('.k-grid');
    if (cmsTools.isMobileView() || cmsTools.isTabletView()) {
        $.each(grids, function (index, value) { eKendo.grid.setMobileView(grids[index]) });
    }
    else {
        $.each(grids, function (index, value) {
            var grid = $(grids[index]).data('kendoGrid');
            if (eKendo.grid.mobileView == true) {
                eKendo.grid.columns.showDefault(grid);
                eKendo.grid.mobileView = false;
            }
        });
    }
};
//$(document).on("click", function (e) {
//    multiLevelMenu.close();
//});
$(document).on("keyup", ".k-combobox", function (e) {
    if (kendo.keys.ENTER == e.keyCode) {
        if ($(this).children('input').attr('disabled') != 'disabled') {
            var combo = $(this).children('input').data('kendoComboBox');
            if (combo != undefined) combo.open();
        }
    }
});
$(document).on("keydown", ".k-combobox", function (e) {
    if (kendo.keys.ENTER == e.keyCode) e.preventDefault();
});
$(document).on("keydown", "input", function (e) {
    if (kendo.keys.ESC == e.keyCode) e.preventDefault();
});
$(document).on("mouseover", "#CreateNewMenuItem", function (e) {
    $('#CreateNewMenu').focus();
});
$(document).on("mouseover", "#QuickLaunchMenuItem", function (e) {
    $('#QuickLaunchMenu').focus();
});
$(document).on("click", "#navbarQuickLaunchSearchButton", function (e) {
    if ($('#navbarQuickLaunchContainer').css('display') == 'none') {
        $('#navbarQuickLaunchContainer').css('display', 'block');
        $('#MobileQuickLaunchMenu').focus();
    }
    else {
        $('#navbarQuickLaunchContainer').css('display', 'none');
        $("#MobileQuickLaunchMenu").data("kendoAutoComplete").value("");
        $("#MobileQuickLaunchMenu").data("kendoAutoComplete").refresh();
    }
});
$(document).on("click", ".dropdown-submenu a", function (e) {
    var cmp = $(e.currentTarget).parent().children('.dropdown-menu');
    var menuDisplay = cmp.css('display');
    cmp.css('display', menuDisplay == "block" ? "none" : "block");
    e.stopPropagation();
});
$(document).on("click", "#mobileMenuNavBar li a[href!='javascript:;'],#mobileMenuNavBar li a[onclick]", function (event) {
    $("#mobileMenuModules").removeClass("in").addClass("collapse");
    $("#mobileMenuProfile").removeClass("in").addClass("collapse");
});
$(document).on("click", "[data-target='#mobileMenuModules']", function (event) {
    $("#mobileMenuProfile").removeClass("in").addClass("collapse");
});
$(document).on("click", "[data-target='#mobileMenuProfile']", function (event) {
    $("#mobileMenuModules").removeClass("in").addClass("collapse");
});
$(document).on("click", ".disabledButton", function (event) {
    event.preventDefault(); return false;
});
$(document).on("focus", ".CMSHeaderID", function (event) {
    var text = $(event.target).parents('.form-group').find('[for]').first().text();
    var ValidationMessage = $(event.target).attr('data-val-range');
    $(event.target).attr('data-val-range', ValidationMessage.replace('{0}', text))
    $(event.target).unbind("click");
});
$('.k-tabstrip').off("keydown").on("keydown", function (e) {
    var keyCode = e.keyCode;
    if (keyCode !== kendo.keys.UP && keyCode !== kendo.keys.DOWN && $(e.target) && $(e.target).data('kendoTabStrip')) {
        $(e.target).data('kendoTabStrip')._keydown(e);
    }
});
//kendo controls - custom listeners--------------------------------------------------------
$(document).on("input", 'input[data-val-required].form-control,input[data-val-required].k-textbox', function (e) {
    if ($(e.target).closest("td").find(".k-tooltip-validation").length > 0) {
        if ($(e.target).val() != "") $(e.target).closest("td").find(".k-tooltip-validation").hide();
    } else if ($(e.target).closest("div").find(".k-tooltip-validation").length > 0) {
        if ($(e.target).val() != "") $(e.target).closest("div").find(".k-tooltip-validation").hide();
    }
});
$(document).on("input", 'input[data-role="numerictextbox"][data-val-required]', function (e) {
    if ($(e.target).val() != "")
        $(e.target).closest("span.k-numerictextbox").parent().find(".k-tooltip-validation").hide();
});
$(document).on("change", 'input[data-role="datepicker"][data-val-required]', function (e) {
    if ($(e.target).val() != "")
        $(e.target).closest("span.k-datepicker").parent().find(".k-tooltip-validation").hide();
});
$(document).on("input", 'input[role="combobox"]', function (e) {
    if ($(e.target).val() != "") {
        $(e.target).closest("span.k-combobox").parent().find(".k-tooltip-validation").hide();
        $(e.target).closest("span.k-datepicker").parent().find(".k-tooltip-validation").hide();
    }
});
$(document).on("change", 'input[data-role="combobox"][data-val-required]', function (e) {
    if ($(e.target).val() != "")
        $(e.target).closest("span.k-combobox").parent().find(".k-tooltip-validation").hide();
});
$(document).on("click", 'span.k-i-arrow-n , span.k-i-arrow-s', function (e) {
    $(e.target).closest("span.k-numerictextbox").find('input[data-role="numerictextbox"]').trigger("input");
});
!function ($) {//for hide/show kendo grid loading mask
    $.extend($.fn, {
        busyIndicator: function (c) {
            b = $(this);
            var d = b.find(".k-loading-mask");
            c ? d.length || (d = $("<div class='k-loading-mask' style='width: 100%; height: 100%; top: 0px; left: 0px;'><span class='k-loading-text'>Loading...</span><div class='k-loading-image'/><div class='k-loading-color'/></div>").prependTo(b)) : d && d.remove()
        }
    });
}(jQuery);
//$(document).off("keydown.bs.dropdown.data-api").on("keydown.bs.dropdown.data-api", "[data-toggle='dropdown'], [role='menu']", $.fn.dropdown.Constructor.prototype.keydown);
//multiLevelMenu-----------------------------------------------------
//(function ($, window, undefined) {
//    'use strict';
//    var Modernizr = window.Modernizr, $body = $('body');
//    var localizedBack = "Back";
//    $.DLMenu = function (options, element, back) {
//        localizedBack = JSDict.layout.back;
//        this.$el = $(element);
//        this._init(options);
//    };
//    $.DLMenu.defaults = {
//        animationClasses: { classin: 'dl-animate-in-1', classout: 'dl-animate-out-1' },
//        onLevelClick: function (el, name) { return false; },
//        onLinkClick: function (el, ev) { return false; }
//    };
//    $.DLMenu.prototype = {
//        _init: function (options) {
//            this.options = $.extend(true, {}, $.DLMenu.defaults, options);
//            this._config();
//            var animEndEventNames = { 'WebkitAnimation': 'webkitAnimationEnd', 'OAnimation': 'oAnimationEnd', 'msAnimation': 'MSAnimationEnd', 'animation': 'animationend' };
//            var transEndEventNames = { 'WebkitTransition': 'webkitTransitionEnd', 'MozTransition': 'transitionend', 'OTransition': 'oTransitionEnd', 'msTransition': 'MSTransitionEnd', 'transition': 'transitionend' };
//            this.animEndEventName = animEndEventNames[Modernizr.prefixed('animation')] + '.dlmenu';
//            this.transEndEventName = transEndEventNames[Modernizr.prefixed('transition')] + '.dlmenu',
//                this.supportAnimations = Modernizr.cssanimations,
//                this.supportTransitions = Modernizr.csstransitions;
//            this._initEvents();
//        },
//        _config: function () {
//            this.open = false;
//            this.$trigger = this.$el.children('.dl-trigger');
//            this.$menu = this.$el.children('ul.dl-menu');
//            this.$menuitems = this.$menu.find('li:not(.dl-back)');
//            this.$el.find('ul.dl-submenu').prepend('<li class="dl-back"><a href="#">' + localizedBack + '</a></li>');
//            this.$back = this.$menu.find('li.dl-back');
//        },
//        _initEvents: function () {
//            var self = this;
//            this.$trigger.on('click.dlmenu', function () {
//                if (self.open) self._closeMenu();
//                else self._openMenu();
//                return false;
//            });
//            this.$menuitems.on('click.dlmenu', function (event) {
//                event.stopPropagation();
//                var $item = $(this),
//                    $submenu = $item.children('ul.dl-submenu');
//                if ($submenu.length > 0) {
//                    var $flyin = $submenu.clone().css('opacity', 0).insertAfter(self.$menu),
//                        onAnimationEndFn = function () {
//                            self.$menu.off(self.animEndEventName).removeClass(self.options.animationClasses.classout).addClass('dl-subview');
//                            $item.addClass('dl-subviewopen').parents('.dl-subviewopen:first').removeClass('dl-subviewopen').addClass('dl-subview');
//                            $flyin.remove();
//                            var liCount = $('li.dl-subviewopen').children(".dl-submenu").children().length;
//                            if (liCount == 2) liCount = 100;
//                            else liCount = liCount * 45;
//                            if (liCount > 700) liCount = 700;
//                            $("#multiLevelMenuUl").css("height", liCount + "px");
//                        };
//                    setTimeout(function () {
//                        $flyin.addClass(self.options.animationClasses.classin);
//                        self.$menu.addClass(self.options.animationClasses.classout);
//                        if (self.supportAnimations) self.$menu.on(self.animEndEventName, onAnimationEndFn);
//                        else onAnimationEndFn.call();
//                        self.options.onLevelClick($item, $item.children('a:first').text());
//                    });
//                    return false;
//                }
//                else self.options.onLinkClick($item, event);
//            });
//            this.$back.on('click.dlmenu', function (event) {
//                var $this = $(this),
//                    $submenu = $this.parents('ul.dl-submenu:first'),
//                    $item = $submenu.parent(),
//                    $flyin = $submenu.clone().insertAfter(self.$menu);
//                var onAnimationEndFn = function () {
//                    self.$menu.off(self.animEndEventName).removeClass(self.options.animationClasses.classin);
//                    $flyin.remove();
//                };
//                setTimeout(function () {
//                    $flyin.addClass(self.options.animationClasses.classout);
//                    self.$menu.addClass(self.options.animationClasses.classin);
//                    if (self.supportAnimations) { self.$menu.on(self.animEndEventName, onAnimationEndFn); }
//                    else { onAnimationEndFn.call(); }
//                    $item.removeClass('dl-subviewopen');
//                    var $subview = $this.parents('.dl-subview:first');
//                    if ($subview.is('li')) {
//                        $subview.addClass('dl-subviewopen');
//                        var liCount = $('li.dl-subviewopen').children(".dl-submenu").children().length;
//                        if (liCount == 2) liCount = 100;
//                        else liCount = liCount * 45;
//                        if (liCount > 700) liCount = 700;
//                        $("#multiLevelMenuUl").css("height", liCount + "px");
//                    }
//                    else {
//                        var liCount = $("#multiLevelMenuUl > li").length;
//                        if (liCount == 2) liCount = 100;
//                        else liCount = liCount * 45;
//                        if (liCount > 700) liCount = 700;
//                        $("#multiLevelMenuUl").css("height", liCount + "px");
//                    }
//                    $subview.removeClass('dl-subview');
//                });
//                return false;
//            });
//        },
//        closeMenu: function () { if (this.open) { this._closeMenu(); } },
//        _closeMenu: function () {
//            var self = this,
//                onTransitionEndFn = function () { self.$menu.off(self.transEndEventName); self._resetMenu(); };
//            this.$menu.removeClass('dl-menuopen');
//            this.$menu.addClass('dl-menu-toggle');
//            this.$trigger.removeClass('dl-active');
//            if (this.supportTransitions) this.$menu.on(this.transEndEventName, onTransitionEndFn);
//            else onTransitionEndFn.call(); this.open = false;
//        },
//        openMenu: function () { if (!this.open) { this._openMenu(); } },
//        _openMenu: function () {
//            var self = this;
//            $body.off('click').on('click.dlmenu', function () { self._closeMenu(); });
//            this.$menu.addClass('dl-menuopen dl-menu-toggle').on(this.transEndEventName, function () { $(this).removeClass('dl-menu-toggle'); });
//            this.$trigger.addClass('dl-active');
//            var currentLi = $(".dl-subviewopen");
//            if (currentLi.length > 0) {
//                var liCount = $('li.dl-subviewopen').children(".dl-submenu").children().length;
//                if (liCount == 2) liCount = 100;
//                else liCount = liCount * 45;
//                if (liCount > 700) liCount = 700;
//                $("#multiLevelMenuUl").css("height", liCount + "px");
//            }
//            else {
//                var liCount = $("#multiLevelMenuUl > li").length;
//                if (liCount == 2) liCount = 100;
//                else liCount = liCount * 45;
//                if (liCount > 700) liCount = 700;
//                $("#multiLevelMenuUl").css("height", liCount + "px");
//            }
//            this.open = true;
//        },
//        _resetMenu: function () { }
//    };
//    var logError = function (message) {
//        if (window.console) {
//            window.console.error(message);
//        }
//    };
//    $.fn.dlmenu = function (options) {
//        if (typeof options === 'string') {
//            var args = Array.prototype.slice.call(arguments, 1);
//            this.each(function () {
//                var instance = $.data(this, 'dlmenu');
//                if (!instance) {
//                    logError("cannot call methods on dlmenu prior to initialization; " +
//                        "attempted to call method '" + options + "'");
//                    return;
//                }
//                if (!$.isFunction(instance[options]) || options.charAt(0) === "_") {
//                    logError("no such method '" + options + "' for dlmenu instance");
//                    return;
//                }
//                instance[options].apply(instance, args);
//            });
//        }
//        else {
//            this.each(function () {
//                var instance = $.data(this, 'dlmenu');
//                if (instance) {
//                    instance._init();
//                }
//                else {
//                    instance = $.data(this, 'dlmenu', new $.DLMenu(options, this));
//                }
//            });
//        }
//        return this;
//    };
//})(jQuery, window);
//var multiLevelMenu = {
//    init: function () {
//        var multiLevelMenuLi = document.createElement("li");
//        multiLevelMenuLi.tabIndex = "2";
//        var multiLevelMenuDiv = document.createElement("div");
//        multiLevelMenuDiv.id = "cmsMultiLevelMenu";
//        multiLevelMenuDiv.className = "dl-menuwrapper";
//        multiLevelMenuDiv.innerHTML = '<a href="#" class="dl-trigger"><span class="k-link"><span class="k-sprite fa fa-laptop"></span>' +
//            JSDict.layout.Modules + '<span class="k-icon k-i-arrow-s"></span></span> </a> <ul class="dl-menu k-group" id="multiLevelMenuUl"></ul>';
//        multiLevelMenuLi.appendChild(multiLevelMenuDiv);
//        $('#MainMenu_Modules').replaceWith(multiLevelMenuLi);
//    },
//    load: function (data) {
//        multiLevelMenu.createRootMenu(data);
//        $(function () { $('#cmsMultiLevelMenu').dlmenu(); });
//    },
//    close: function () {
//        $('#cmsMultiLevelMenu').dlmenu('closeMenu');
//    },
//    createLi: function (url, text, subMenu, isRoot) {
//        if (isRoot) return "<li class='k-link'><a href='" + url + "'>" + text + "</a>" + subMenu + "</li>";
//        else return "<li class='k-link'><a href='" + url + "' onclick='multiLevelMenu.close();'>" + text + "</a>" + subMenu + "</li>";
//    },
//    createRootMenu: function (items) {
//        if (items == null || items.length <= 0) return;
//        var multiLevelMenuUl = $("#multiLevelMenuUl"); multiLevelMenuUl.empty();
//        for (var i = 0; i < items.length; i++) {
//            var subMenu = multiLevelMenu.createLevel1Menu(items[i].items);
//            if (items[i].items != null && items[i].items.length > 0) multiLevelMenuUl.append(multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, true));
//            else multiLevelMenuUl.append(multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, false));
//        }
//    },
//    createLevel1Menu: function (items) {
//        if (items == null || items.length <= 0) return "";
//        var result = "<ul class='dl-submenu'>";
//        for (var i = 0; i < items.length; i++) {
//            var subMenu = multiLevelMenu.createLevel2Menu(items[i].items);
//            if (items[i].items != null && items[i].items.length > 0) result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, true);
//            else result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, false)
//        } result += "</ul>"; return result;
//    },
//    createLevel2Menu: function (items) {
//        if (items == null || items.length <= 0) return "";
//        var result = "<ul class='dl-submenu'>";
//        for (var i = 0; i < items.length; i++) {
//            var subMenu = multiLevelMenu.createLevel3Menu(items[i].items);
//            if (items[i].items != null && items[i].items.length > 0) result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, true);
//            else result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, false)
//        } result += "</ul>"; return result;
//    },
//    createLevel3Menu: function (items) {
//        if (items == null || items.length <= 0) return "";
//        var result = "<ul class='dl-submenu'>";
//        for (var i = 0; i < items.length; i++) {
//            var subMenu = multiLevelMenu.createLevel4Menu(items[i].items);
//            if (items[i].items != null && items[i].items.length > 0) result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, true);
//            else result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, false)
//        } result += "</ul>"; return result;
//    },
//    createLevel4Menu: function (items) {
//        if (items == null || items.length <= 0) return "";
//        var result = "<ul class='dl-submenu'>";
//        for (var i = 0; i < items.length; i++) {
//            var subMenu = multiLevelMenu.createLevel5Menu(items[i].items);
//            if (items[i].items != null && items[i].items.length > 0) result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, true);
//            else result += multiLevelMenu.createLi(items[i].url, items[i].text, subMenu, false)
//        } result += "</ul>"; return result;
//    },
//    createLevel5Menu: function (items) {
//        if (items == null || items.length <= 0) return "";
//        var result = "<ul class='dl-submenu'>";
//        for (var i = 0; i < items.length; i++) {
//            if (items[i].items != null && items[i].items.length > 0) result += multiLevelMenu.createLi(items[i].url, items[i].text, "", true);
//            else result += multiLevelMenu.createLi(items[i].url, items[i].text, "", false)
//        } result += "</ul>"; return result;
//    }
//}