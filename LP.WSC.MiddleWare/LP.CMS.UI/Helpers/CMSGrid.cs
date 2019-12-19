using Kendo.Mvc.UI;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LP.CMS.UI.Helpers.kendo
{
    public static class CMSGrid
    {
        //CMSDetailGrid
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSDetailGrid<T>(this HtmlHelper helper, string gridTitle, bool addBtn = true, bool updateBtn = true, bool deleteBtn = true, bool clearFilter = false, int Height = 300, int PageSize = 5, bool showRefresh = false) where T : class
        {
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, showRefresh, Height);
            grid.DataSource(d => d.Ajax().ServerOperation(true).PageSize(PageSize).Update(update => update.Action("FakeUpdateAction", "FakeController")).Destroy(destroy => destroy.Action("FakeDestroyAction", "FakeController")))
           .Editable(editable => editable.Mode(GridEditMode.InLine).DisplayDeleteConfirmation(false))
           .Events(ev => ev//grid Events
               .DataBound("eKendo.grid.dataBoundEvent")
               .Save("editableGrid.saveRecord")
               .Edit("editableGrid.editRecord")
               .Remove("editableGrid.removeRecord")
               .Cancel("editableGrid.cancelChanges")
               .Change("editableGrid.changeRecord")
               .ColumnMenuInit("eKendo.grid.columns.initColumnMenu")
            ).HtmlAttributes(new { gridtitle = gridTitle });
            //-------------------------------------------------------------------------------------------------
            grid.ToolBar(x => x.Template(CreateToolbar(addNew: addBtn, import: true, clearFilter: clearFilter)));
            BuildAddUpdateDeleteButtons<T>(grid, gridTitle, updateBtn, deleteBtn);
            return grid;
        }

        //CMSParentDetailGrid
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSParentDetailGrid<T>(this HtmlHelper helper, string gridTitle, string name, bool addBtn = true, bool updateBtn = true, bool deleteBtn = true, int Height = 400, int PageSize = 5, bool showRefresh = false) where T : class
        {
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, showRefresh, Height);
            grid.Name(name).DataSource(d => d.Ajax().ServerOperation(true).PageSize(PageSize).Update(update => update.Action("FakeUpdateAction", "FakeController")).Destroy(destroy => destroy.Action("FakeDestroyAction", "FakeController")))
           .Editable(editable => editable.Mode(GridEditMode.InLine).DisplayDeleteConfirmation(false))
           .Events(ev => ev//grid Events
               .DataBound("eKendo.grid.dataBoundEvent")
               .Save("editableGrid.saveRecord")
               .Edit("editableGrid.editRecord")
               .Remove("editableGrid.removeRecord")
               .Cancel("editableGrid.cancelChanges")
               .Change("editableGrid.changeRecord")
               .DetailExpand("eKendo.nestedGrid.detailExpand")
               .DetailCollapse("eKendo.nestedGrid.detailCollapse")
               .ColumnMenuInit("eKendo.grid.columns.initColumnMenu")
            ).HtmlAttributes(new { gridtitle = gridTitle, parent = 1 });
            //-------------------------------------------------------------------------------------------------
            grid.ToolBar(x => x.Template(CreateToolbar(addNew: addBtn, import: true)));
            BuildAddUpdateDeleteButtons<T>(grid, gridTitle, updateBtn, deleteBtn);
            grid.ClientDetailTemplateId(name + "ClientTemplate");
            return grid;
        }

        //CMSNestedDetailGrid
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSNestedDetailGrid<T>(this HtmlHelper helper, string gridTitle, string parentID, string parentModelID, bool addBtn = true, bool updateBtn = true, bool deleteBtn = true, int Height = 300, int PageSize = 5, bool showRefresh = false, bool isPagable = true) where T : class
        {
            if (isPagable == false) PageSize = 0;
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, showRefresh, Height);
            grid.Name(parentID + "Nested#=" + parentModelID + "#")
           .DataSource(d => d.Ajax().ServerOperation(true).PageSize(PageSize).Update(update => update.Action("FakeUpdateAction", "FakeController")).Destroy(destroy => destroy.Action("FakeDestroyAction", "FakeController")))
           .Editable(editable => editable.Mode(GridEditMode.InLine).DisplayDeleteConfirmation(false))
           .Events(ev => ev//grid Events
               .DataBound("eKendo.grid.dataBoundEvent")
               .Save("eKendo.nestedGrid.saveRecord")
               .Remove("eKendo.nestedGrid.removeRecord")
               .Edit("editableGrid.editRecord")
               .Cancel("editableGrid.cancelChanges")
               .Change("editableGrid.changeRecord")
               .ColumnResize("eKendo.nestedGrid.columnResize")
               .ColumnHide("eKendo.nestedGrid.columnHide")
               .ColumnShow("eKendo.nestedGrid.columnShow")
               .ColumnMenuInit("eKendo.grid.columns.initColumnMenu")
            ).HtmlAttributes(new { gridtitle = gridTitle, parentid = parentID, parentmodelid = parentModelID });
            //-------------------------------------------------------------------------------------------------
            grid.ToolBar(x => x.Template(CreateToolbar(addNew: addBtn, import: true)));
            BuildAddUpdateDeleteButtons<T>(grid, gridTitle, updateBtn, deleteBtn);
            if (isPagable == false) grid.Pageable(p => p.Enabled(false));
            return grid;
        }

        //CMSListGrid
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSListGrid<T>(this HtmlHelper helper, string modelName, bool addBtn = true, bool updateBtn = true, bool deleteBtn = true, bool clearFilter = false, int Height = 400, int PageSize = 10, bool exportToExcel = true) where T : class
        {
            string cssclass = LangService.IsArabic ? "k-rtl" : "";
            Dictionary<string, object> attributes = new Dictionary<string, object>();
            attributes.Add("class", cssclass);
            attributes.Add("modelName", modelName);
            attributes.Add("gridtitle", modelName);
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, true, Height);
            grid.DataSource(dataSource => dataSource.Ajax().ServerOperation(true).PageSize(PageSize)
            .Events(x => x.RequestEnd("eKendo.listGrid.requestEndEvent").RequestStart("eKendo.listGrid.requestStartEvent")))
            .HtmlAttributes(attributes);
            grid.AutoBind(true).Events(ev => ev
              .Save("eKendo.listGrid.saveEvent")
              .Edit("eKendo.listGrid.editEvent")
              .Remove("eKendo.listGrid.deleteEvent")
              .DataBound("eKendo.listGrid.DataBoundEvent")
              .ColumnMenuInit("eKendo.grid.columns.initColumnMenu")
           );
            //buid Command Buttons------------------------------------------------------------
            if (updateBtn && deleteBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Edit().Text(Resources.CommonWords.EditAction).UpdateText(Resources.CommonWords.UpdateText).CancelText(Resources.CommonWords.CancelAction);
                    c.Custom("CustomDelete").Text(DeleteBtnIcon).HtmlAttributes(DeleteButtonAttributes(modelName));
                }));
            }
            else if (deleteBtn && !updateBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Edit().Text(Resources.CommonWords.EditAction).HtmlAttributes(new { style = "display:none;" }).UpdateText(Resources.CommonWords.UpdateText).CancelText(Resources.CommonWords.CancelAction);
                    c.Custom("CustomDelete").Text(DeleteBtnIcon).HtmlAttributes(DeleteButtonAttributes(modelName));
                }));
            }
            else if (updateBtn && !deleteBtn)
            {
                grid.Columns(x => x.Command(c => { c.Edit().Text(Resources.CommonWords.EditAction).UpdateText(Resources.CommonWords.UpdateText).CancelText(Resources.CommonWords.CancelAction); }));
            }
            //buid toolbar--------------------------------------------------------------------------------
            string template = "";
            if (addBtn)
            {
                template += "<a role='button' class='k-button k-button-icontext k-grid-add' href='#'><span class='k-icon k-i-plus'></span>" + Resources.CommonWords.CreateAction + "</a>";
                //template += "<button title='" + Resources.CommonWords.CreateAction + "' class='k-button k-grid-add' type='button'><span  class='k-icon k-add'></span>" + Resources.CommonWords.CreateAction + "</button>";
            }
            if (clearFilter)
            {
                template += "<button type='button' title='" + Resources.CommonWords.ClearFilters + "' class='k-button k-grid-clearfilter' onclick='eKendo.listGrid.clearFilter(this)'><i class='k-icon k-i-funnel-clear'></i></button>";
            }
            if (exportToExcel)
            {
                template += "<button  class='k-button k-grid-export' title='" + Resources.CommonWords.ExportEXCEL + "' onclick='eKendo.listGrid.exportToExcel(this)'><span class='k-icon k-i-excel'></span></a>";
            }

            //end of buid toolbar---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
            grid.ToolBar(x => x.Template(template));
            return grid;
        }

        //CMSListGridReadOnly
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSListGridReadOnly<T>(this HtmlHelper helper, string modelName, bool auditBtn = false, int Height = 500, int PageSize = 10) where T : class
        {
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, true, Height);
            grid.DataSource(dataSource => dataSource.Ajax().ServerOperation(true).PageSize(PageSize).Events(x => x.RequestEnd("eKendo.listGrid.requestEndEvent")));
            grid.HtmlAttributes(new { modelName = modelName, gridtitle = modelName });
            grid.AutoBind(true).Events(ev => ev.DataBound("eKendo.listGrid.DataBoundEvent").ColumnMenuInit("eKendo.grid.columns.initColumnMenu"));
            string template = "";
            template += "<button type='button' title='" + Resources.CommonWords.ClearFilters + "' class='k-button k-grid-clearfilter' onclick='eKendo.listGrid.clearFilter(this)'><i class='k-icon k-i-funnel-clear'></i></button>";
            template += "<button  class='k-button k-grid-export' title='" + Resources.CommonWords.ExportEXCEL + "' onclick='eKendo.listGrid.exportToExcel(this)'><span class='k-icon k-i-excel'></span></a>";
            //end of buid toolbar---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
            grid.ToolBar(x => x.Template(template));
            return grid;
        }

        //CMSInnerListGrid
        public static Kendo.Mvc.UI.Fluent.GridBuilder<T> CMSInnerListGrid<T>(this HtmlHelper helper, int Height = 500, int PageSize = 10) where T : class
        {
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = CreateBasicKendoGrid<T>(helper, true, Height);
            grid.DataSource(dataSource => dataSource.Ajax().ServerOperation(true).PageSize(PageSize));
            grid.AutoBind(true).Events(ev => ev.DataBound("eKendo.listGrid.innerListGridDataBoundEvent").ColumnMenuInit("eKendo.grid.columns.initColumnMenu"));
            grid.Columns(x => x.Command(c =>
            {
                c.Custom("customOpen").Click("eKendo.listGrid.openCurrentRecord")
                .Text("<span class=\"glyphicon glyphglyphicon glyphicon-folder-open\"></span>")
                .HtmlAttributes(new { title = Resources.CommonWords.Open });
            }).Width(50));
            string template = "<button type='button' title='" + Resources.CommonWords.ClearFilters + "' class='k-button k-grid-clearfilter' onclick='eKendo.listGrid.clearFilter(this)'><i class='k-icon k-i-funnel-clear'></i></button>";
            template += "<button  class='k-button k-grid-export' title='" + Resources.CommonWords.ExportEXCEL + "' onclick='eKendo.listGrid.exportToExcel(this)'><span class='k-icon k-i-excel'></span></a>";
            grid.ToolBar(x => x.Template(template));
            return grid;
        }

        //------------------------------------------------------------------------------------------

        public static string CreateLink(string viewName, string controllerName, string idValue, string text = "")
        {
            if (text == "") text = idValue;
            text = idValue + " != 0 ? " + text + ":' '";
            var urlHelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);
            string url = urlHelper.Action(viewName, controllerName) + "?id=#=" + idValue + "#";
            return "<a onclick='return cmsTabs.open(\"" + url + "\",\"" + "Tab Title" + "\",#=" + idValue + "#)'>#=" + text + "#</a>";
        }

        public static string CreateLinkForNested(string viewName, string controllerName, string idValue, string text = "")
        {
            if (text == "") text = idValue;
            text = idValue + " != 0 ? " + text + ":' '";
            var urlHelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);
            string url = urlHelper.Action(viewName, controllerName) + "?id=\\#=" + idValue + "\\#";
            return "<a onclick='return cmsTabs.open(\"" + url + "\",\"" + "Tab Title" + "\",\\#=" + idValue + "\\#)'>\\#=" + text + "\\#</a>";
        }

        public static string FormatDate(string dateField)
        {
            return "#=eKendo.dateTime.formatDate(" + dateField + ")#";
        }

        public static string FormatDateNested(string dateField)
        {
            return "\\#=eKendo.dateTime.formatDate(" + dateField + ")\\#";
        }

        public static string FormatDateTimeNested(string dateField)
        {
            return "\\#=eKendo.dateTime.formatDateTime(" + dateField + ")\\#";
        }

        public static string FormatDateTimeSecNested(string dateField)
        {
            return "\\#=eKendo.dateTime.formatDateTimeSec(" + dateField + ")\\#";
        }

        public static string FormatDateTime(string dateField)
        {
            return "#=eKendo.dateTime.formatDateTime(" + dateField + ")#";
        }

        public static string FormatTimeMin(string dateField)
        {
            return "#=eKendo.dateTime.formatTimeMin(" + dateField + ")#";
        }

        public static string FormatDateTimeMilliSec(string dateField)
        {
            return "#=eKendo.dateTime.formatDateTimeMilliSec(" + dateField + ")#";
        }

        public static string FormatDateTimeSec(string dateField)
        {
            return "#=eKendo.dateTime.formatDateTimeSec(" + dateField + ")#";
        }

        public static string CreateCheckbox(string entityName)
        {
            return "#if(" + entityName + "){ # <i class='glyphicon glyphicon-ok'></i># }else {#<i class='glyphicon glyphicon-remove'></i>#}#";
        }

        public static string CreateFieldTemplate(string fieldName)
        {
            return "#=" + fieldName + "#";
        }

        public static string BuildNestedReadData()
        {
            return "function(e){eKendo.nestedGrid.buildReadData(e,'#=uid#')}";
        }

        //for combos inside grid
        public static IDictionary<string, object> GetHtmlAttributes(object isRequired, object LocalizedName)
        {
            var atributes = new Dictionary<string, object>();
            atributes.Add("class", "k-fixed-toolTip");
            if (isRequired != null && (bool)isRequired == true)
            {
                string PropertyName = "";
                if (LocalizedName != null) PropertyName = LocalizedName.ToString();
                atributes.Add("data-val-required", string.Format(Resources.CommonWords.RequiredFieldMessage, PropertyName));
            }
            return atributes;
        }

        public static object ComboInfo(string id, string url, bool isRequired = false, string LocalizedName = "", string additionalData = "")
        {
            if (isRequired == true) return new
            {
                ID = id,
                URL = url,
                Localized = LocalizedName,
                Required = true,
                AdditionalData = additionalData
            };
            else return new
            {
                ID = id,
                URL = url,
                AdditionalData = additionalData
            };
        }

        #region private methods

        private static Kendo.Mvc.UI.Fluent.GridBuilder<T> CreateBasicKendoGrid<T>(HtmlHelper helper, bool showRefresh, int Height) where T : class
        {
            Kendo.Mvc.UI.Fluent.GridBuilder<T> grid = helper.Kendo().Grid<T>();
            grid.Filterable(filterable => filterable.Extra(true)
           .Operators(operators => operators.ForDate(date => date.IsEqualTo(Resources.CommonWords.IsEqualTo).IsGreaterThan(Resources.CommonWords.IsGreaterThan).IsGreaterThanOrEqualTo(Resources.CommonWords.IsGreaterThanOrEqualto).IsLessThan(Resources.CommonWords.IsLessThan).IsLessThanOrEqualTo(Resources.CommonWords.IsLessThanOrEqualTo).IsNotEqualTo(Resources.CommonWords.IsNotEqualTo))
           .ForEnums(dates => dates.IsEqualTo(Resources.CommonWords.IsEqualTo).IsNotEqualTo(Resources.CommonWords.IsNotEqualTo))
           .ForString(str => str.Clear().StartsWith(Resources.CommonWords.StartsWith).IsEqualTo(Resources.CommonWords.IsEqualTo).IsNotEqualTo(Resources.CommonWords.IsNotEqualTo).Contains(Resources.CommonWords.Contains).DoesNotContain(Resources.CommonWords.DoesNotContain).EndsWith(Resources.CommonWords.EndsWith))
           .ForNumber(num => num.IsEqualTo(Resources.CommonWords.IsEqualTo).IsGreaterThan(Resources.CommonWords.IsGreaterThan).IsNotEqualTo(Resources.CommonWords.IsNotEqualTo).IsGreaterThanOrEqualTo(Resources.CommonWords.IsGreaterThanOrEqualto).IsLessThanOrEqualTo(Resources.CommonWords.IsLessThanOrEqualTo).IsLessThan(Resources.CommonWords.IsLessThan)))
           .Messages(messages => messages.SelectValue(Resources.CommonWords.SelectValue).Info(Resources.CommonWords.Info).Filter(Resources.CommonWords.Filter).Clear(Resources.CommonWords.Clear).And(Resources.CommonWords.And).Or(Resources.CommonWords.Or).IsTrue(Resources.CommonWords.Yes).IsFalse(Resources.CommonWords.No)))
           .Pageable(pager => pager.Messages(messages => messages.Display(Resources.CommonWords.Display).Empty(Resources.CommonWords.Empty).First(Resources.CommonWords.GoToTheFirstPage).Last(Resources.CommonWords.GoToTheLastPage).Next(Resources.CommonWords.GoToTheNextPage).Previous(Resources.CommonWords.GoToThePreviousPage).Of(Resources.CommonWords.of).Page(Resources.CommonWords.page).ItemsPerPage(Resources.CommonWords.ItemsPerPage).Refresh(Resources.CommonWords.Refresh)).Numeric(true).PreviousNext(true)
           .Refresh(showRefresh).PageSizes(false))
           .ColumnMenu(x => x.Messages(y => y.Columns(Resources.CommonWords.Columns).Filter(Resources.CommonWords.Filter).SortAscending(Resources.CommonWords.SortAscending).SortDescending(Resources.CommonWords.SortDescending)))
           .Selectable(selectable => selectable.Mode(GridSelectionMode.Single))
           .Navigatable().Sortable().Scrollable(scr => scr.Height(Height))
           .Resizable(resize => resize.Columns(true))
           .Reorderable(order => order.Columns(true))
           .AutoBind(false);
            if (Height == 0) grid.Scrollable(x => x.Height("auto"));
            return grid;
        }

        private static void BuildAddUpdateDeleteButtons<T>(Kendo.Mvc.UI.Fluent.GridBuilder<T> grid, string gridTitle, bool updateBtn, bool deleteBtn) where T : class
        {
            if (updateBtn && deleteBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Edit().Text(" ").UpdateText(" ").CancelText(" ");
                    c.Custom("customDelete").Text(DeleteBtnIcon).HtmlAttributes(DeleteButtonAttributes(gridTitle));
                }).Width(100));
            }
            else if (deleteBtn && !updateBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Edit().Text("").HtmlAttributes(new { style = "display:none;" }).UpdateText(" ").CancelText(" ");
                    c.Custom("customDelete").Text(DeleteBtnIcon).HtmlAttributes(DeleteButtonAttributes(gridTitle));
                }).Width(100));
            }
            else if (updateBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Edit().Text(" ").UpdateText(" ").CancelText(" ");
                }).Width(100));
            }
            else if (deleteBtn)
            {
                grid.Columns(x => x.Command(c =>
                {
                    c.Custom("customDelete").Text(DeleteBtnIcon).HtmlAttributes(DeleteButtonAttributes(gridTitle));
                }).Width(100));
            }
        }

        private static string CreateToolbar(bool clearFilter = false, bool addNew = true, bool import = false, bool export = true, bool maximize = true)
        {
            string result = "";
            //if (maximize) result += "<a class='floatRight k-button k-grid-toggle-size' title='" + Resources.CommonWords.maximize + "' onclick='eKendo.grid.toggleGridSize(this)'><i class='k-icon k-i-maximize'></i></a>";
            if (addNew) result += "<button title='" + Resources.CommonWords.CreateAction + "' class='k-button k-grid-add' href='javascript:;'><span  class='k-icon k-add' ></span></button>";
            if (clearFilter)
                result += "<a  class=\"k-button k-grid-clearfilter\" onclick=\"eKendo.grid.clearFilterBtnClick(this)\" title='" + Resources.CommonWords.ClearFilters + "'><i class=\"k-icon k-i-funnel-clear\"></i></a>";
            if (export)
                result += "<button type=\"button\" class=\"k-button k-button-icontext k-grid-export\" title='" + Resources.CommonWords.ExportEXCEL + "'><span class=\"k-icon k-i-excel\"></span></button>";
            if (import && addNew)
                result += "<label class='k-button k-grid-import' title='" + Resources.CommonWords.ImportFromExcel + "'><input type=\"file\" style='position:fixed;top:-1000px;' class='k-grid-importfileupload' />"
                    + "<span class=\"glyphicon glyphglyphicon glyphicon-upload\"></span></label>";
            return result;
        }

        public static string DeleteBtnIcon { get { return "<span class=\"glyphicon glyphicon-trash\"></span>"+ Resources.CommonWords.DeleteAction; } }
        public static string ViewBtnIcon { get { return "<span class=\"glyphicon glyphglyphicon glyphicon-eye-open\"></span>"; } }

        public static string EditBtnIcon { get { return "<span class=\"glyphicon glyphglyphicon glyphicon-edit\"></span>"; } }

        public static object DeleteButtonAttributes(string entityName)
        {
            return new
            {
                msg = string.Format(Resources.CommonWords.DeleteConfirmMessage, entityName),
                onclick = "eKendo.grid.customDeleteBtnClick(this)",
                title = Resources.CommonWords.Delete
            };
        }
        public static object DeleteButtonAttributes2(string entityName)
        {
            return new
            {
                msg = string.Format(Resources.CommonWords.DeleteConfirmMessage, entityName),
                onclick = "eKendo.grid.customDeleteBtnClick(this)",
                title = Resources.CommonWords.Delete,
                style = "font-size:16px;"
            };
        }

        #endregion private methods
    }
}