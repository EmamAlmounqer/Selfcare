//using Kendo.Mvc.UI;
//using LP.CMS.UI.Resources;
//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using System.Web.Mvc;

//namespace LP.CMS.UI.Helpers.Html
//{
//    public static class Html
//    {
//        public static MvcHtmlString CMSGridDecimal<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression)
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(modelmetadata.PropertyName, modelmetadata);
//            var integerTextBox = helper.Kendo().NumericTextBox<decimal>().Name(modelmetadata.PropertyName)
//            .Placeholder(Resources.CommonWords.EnterNumericValue).Format("{0:n2}").Decimals(2).HtmlAttributes(Attributes);
//            return MvcHtmlString.Create(integerTextBox.ToString());
//        }

//        public static MvcHtmlString CMSGridInteger<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression)
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(modelmetadata.PropertyName, modelmetadata);
//            var integerTextBox = helper.Kendo().IntegerTextBox().Name(modelmetadata.PropertyName)
//            .Placeholder(Resources.CommonWords.EnterNumericValue).Format("#").HtmlAttributes(Attributes);
//            return MvcHtmlString.Create(integerTextBox.ToString());
//        }

//        //CMSInteger
//        public static MvcHtmlString CMSInteger<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, bool isEnabled = true, bool setMinMax = false, int min = 0, int max = 0)
//        {
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            Attributes.Add(new KeyValuePair<string, object>("data-includeinfilter", "1"));
//            var integerTextBox = helper.Kendo().IntegerTextBox()
//                .Name(CommonFunctions.GetFullPropertyName(expression))
//                .Placeholder(Resources.CommonWords.EnterNumericValue)
//                .Enable(isEnabled).Format("#")
//                .HtmlAttributes(Attributes);
//            if (setMinMax) { integerTextBox.Max(max); integerTextBox.Min(min); }
//            return MvcHtmlString.Create(integerTextBox.ToString() + (isRequired ? " <span class='Red'>*</span>" : "") + invalidMessageSpan);
//        }

//        //CMSIntegerReadOnly
//        public static MvcHtmlString CMSIntegerReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            var attr = " " + validationProprites + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, isReadOnly: true, InputDatatype: "integer", IncludeInFilter: IncludeInFilter);
//        }

//        //CMSBigInteger
//        public static MvcHtmlString CMSBigInteger<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, bool isEnabled = true)
//        {
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            Attributes.Add(new KeyValuePair<string, object>("data-includeinfilter", "1"));
//            Attributes.Add(new KeyValuePair<string, object>("class", "form-control"));
//            Attributes.Add(new KeyValuePair<string, object>("type", "text"));
//            Attributes.Add(new KeyValuePair<string, object>("onkeypress", "return event.charCode >= 48 && event.charCode <= 57"));
//            Attributes.Add(new KeyValuePair<string, object>("oninput", "return validateMaxSQLBigInt(this)"));//the (validateMaxSQLBigInt) function exists ib document.ready.js file
//            var longTextBox = helper.Kendo().TextBox().Name(CommonFunctions.GetFullPropertyName(expression)).Enable(isEnabled).HtmlAttributes(Attributes);
//            return MvcHtmlString.Create(longTextBox.ToString().Replace("k-textbox", "") + (isRequired ? " <span class='Red'>*</span>" : "") + invalidMessageSpan);
//        }

//        //CMSBigIntegerReadOnly
//        public static MvcHtmlString CMSBigIntegerReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            var attr = " " + validationProprites + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, isReadOnly: true, InputDatatype: "BigInteger", IncludeInFilter: IncludeInFilter);
//        }

//        //CMSDecimal
//        public static MvcHtmlString CMSDecimal<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string format = "{0:n3}", int Decimals = 3, bool isRequired = false, decimal minValue = 0, bool isEnabled = true, string changeEvent = "")
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            Attributes.Add(new KeyValuePair<string, object>("data-includeinfilter", "1"));
//            var numricTextBox = helper.Kendo().NumericTextBox<decimal>()
//                .Format(format).Decimals(Decimals).Min(minValue).Enable(isEnabled)
//                .Name(CommonFunctions.GetFullPropertyName(expression))
//                .Placeholder(Resources.CommonWords.EnterNumericValue).HtmlAttributes(Attributes);

//            if (!string.IsNullOrEmpty(changeEvent))
//            {
//                numricTextBox.Events(ev => ev.Change(changeEvent));
//            }
//            return MvcHtmlString.Create(numricTextBox.ToString() + (isRequired ? " <span class='Red'> *</span>" : "") + invalidMessageSpan);
//        }

//        //CMSDecimalReadOnly
//        public static MvcHtmlString CMSDecimalReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            var attr = " " + validationProprites + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, isReadOnly: true, InputDatatype: "Decimal", IncludeInFilter: IncludeInFilter);
//        }

//        //CMSComboBox
//        public static MvcHtmlString CMSComboBox<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string URL,
//        string ChangeEvent = "", bool isEnabled = true, bool isRequired = false,bool autoBind = true,
//        string Template = "", IDictionary<string, object> htmlAttributes = null, string AdditionalData = "", string requestStartEvent = "")
//        {
//            string name = CommonFunctions.GetFullPropertyName(expression);
//            if (string.IsNullOrEmpty(name)) name = ID.Split('_')[1];
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + name + "'></span>";
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            //ADDED BY OSAMA 05/APRIL/2015 , to insure that combo is required or not regardless the attribute [Required] set in viewModel..........
//            modelmetadata.IsRequired = isRequired;
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(name, modelmetadata);
//            //ADDED BY OSAMA 05/APRIL/2015 , to insure that the Required Validation Message is localized correctly...............
//            if (Attributes.ContainsKey("data-val-required"))
//            {
//                Attributes["data-val-required"] = string.Format(Resources.CommonWords.RequiredFieldMessage, modelmetadata.DisplayName);
//            }
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            if (!isEnabled) Attributes.Add(new KeyValuePair<string, object>("class", "spineDisabled"));
//            if (htmlAttributes != null)
//            {
//                foreach (var item in htmlAttributes)
//                {
//                    if (Attributes.Keys.Contains(item.Key)) Attributes[item.Key] = item.Value;
//                    else Attributes.Add(item);
//                }
//            }
//            string[] url = URL.Split('/');
//            var comboBox = helper.Kendo().ComboBox().Placeholder(Resources.CommonWords.SelectValue).Filter("contains")
//                .Name(name).HighlightFirst(true).Value(string.Empty).AutoBind(autoBind)
//                .HtmlAttributes(Attributes).DataTextField("Text").DataValueField("Value").Enable(isEnabled)
//                .DataSource(source =>
//                {
//                    source.Read(read => { read.Action(url[1], url[0]).Data(AdditionalData).Type(HttpVerbs.Get); }).ServerFiltering(true);
//                    if (!string.IsNullOrEmpty(requestStartEvent)) source.Events(x => x.RequestStart(requestStartEvent));
//                }).AutoBind(false).Template(Template).Events(e => e.Open("eKendo.comboBox.openEvent"));
//            if (!string.IsNullOrEmpty(ChangeEvent)) comboBox.Events(e => e.Change(ChangeEvent));
//            return MvcHtmlString.Create(comboBox.ToString() + (isRequired ? " <span class='Red'> *</span>" + invalidMessageSpan : ""));
//        }

//        //cmsMultiSelect
//        public static MvcHtmlString CMSMultiSelect<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string URL, string ChangeEvent = "", string onSelect = "", string onChange = "", string onClose = "", string onOpen = "", string onDataBound = "", string onFiltering = "", bool isEnabled = true, bool isRequired = false,
//        string Template = "", IDictionary<string, object> htmlAttributes = null, string AdditionalData = "", string requestStartEvent = "", string placeholder = "")
//        {
//            string name = CommonFunctions.GetFullPropertyName(expression);
//            if (string.IsNullOrEmpty(name)) name = ID.Contains("_") ? ID.Split('_')[1] : ID;
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            modelmetadata.IsRequired = isRequired;
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(name, modelmetadata);

//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            Attributes.Add(new KeyValuePair<string, object>("style", "width:100%;"));
//            if (!isEnabled) Attributes.Add(new KeyValuePair<string, object>("class", "cmsDisabled"));
//            if (htmlAttributes != null)
//            {
//                foreach (var item in htmlAttributes)
//                {
//                    if (Attributes.Keys.Contains(item.Key)) Attributes[item.Key] = item.Value;
//                    else Attributes.Add(item);
//                }
//            }
//            string[] url = URL.Split('/');
//            var comboBox = helper.Kendo().MultiSelect().Placeholder(Resources.CommonWords.SelectValue)
//                .Filter("contains").Name(name).HighlightFirst(true).Value("")
//                .HtmlAttributes(Attributes).DataTextField("Text").DataValueField("Value").Enable(isEnabled)
//                .DataSource(source =>
//                {
//                    source.Read(read => { read.Action(url[1], url[0]).Data(AdditionalData).Type(HttpVerbs.Get); }).ServerFiltering(true);
//                }).AutoBind(false).AutoClose(false);
//            if (onOpen == "")
//                comboBox.Events(ev => ev.Select(onSelect).Change(ChangeEvent).Close(onClose));
//            else comboBox.Events(ev => ev.Select(onSelect).Change(ChangeEvent).Open(onOpen).Close(onClose));
//            var comboBoxString = comboBox.ToString();
//            if (string.IsNullOrEmpty(onSelect)) { comboBoxString = comboBoxString.Replace("\"select\":,", ""); }
//            if (string.IsNullOrEmpty(ChangeEvent)) { comboBoxString = comboBoxString.Replace("\"change\":,", ""); }
//            if (string.IsNullOrEmpty(onOpen)) { comboBoxString = comboBoxString.Replace("\"open\":,", ""); }
//            if (string.IsNullOrEmpty(onClose)) { comboBoxString = comboBoxString.Replace("\"close\":,", ""); }

//            return MvcHtmlString.Create(comboBoxString);
//        }

//        //CMSComboBoxReadOnly
//        public static MvcHtmlString CMSComboBoxReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string URL)
//        {
//            string attr = "FullURL=" + URL + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, isReadOnly: true, IncludeInFilter: true, InputDatatype: "kendoComboBox");
//        }

//        //CMSDropDown
//        public static MvcHtmlString CMSDropDown<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, object[] Items, bool isRequired = false, bool isEnabled = true, string ChangeEvent = "", IDictionary<string, object> htmlAttributes = null, bool allOption = false)
//        {
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + ID.Split('_')[1] + "'></span>";
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            if (htmlAttributes != null)
//            {
//                foreach (var item in htmlAttributes)
//                {
//                    if (Attributes.Keys.Contains(item.Key)) Attributes[item.Key] = item.Value;
//                    else Attributes.Add(item);
//                }
//            }
//            if (!isEnabled) Attributes.Add(new KeyValuePair<string, object>("class", "spineDisabled"));
//            var dropDownList = helper.Kendo().DropDownList().OptionLabel(allOption ? Resources.CommonWords.All : Resources.CommonWords.SelectValue)
//            .Name(CommonFunctions.GetFullPropertyName(expression))
//            .HtmlAttributes(Attributes).DataTextField("Text").DataValueField("Value")
//            .Enable(isEnabled).AutoBind(false).BindTo(Items);
//            if (!String.IsNullOrEmpty(ChangeEvent)) dropDownList.Events(a => a.DataBound("eKendo.dropDown.dataBoundEvent").Change(ChangeEvent));
//            else dropDownList.Events(a => a.DataBound("eKendo.dropDown.dataBoundEvent"));
//            return MvcHtmlString.Create(dropDownList.ToString() + (isRequired ? " <span class='Red'> *</span>" : "") + invalidMessageSpan);
//        }

//        //CMSDropDownReadOnly
//        public static MvcHtmlString CMSDropDownReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string URL)
//        {
//            string attr = "FullURL=" + URL + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, isReadOnly: true, IncludeInFilter: true, InputDatatype: "DropDownList");
//        }

//        //CMSDatePicker
//        public static MvcHtmlString CMSDatePicker<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, bool isEnabled = true)
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            var eee = System.Threading.Thread.CurrentThread.CurrentUICulture;
//            var datePicker = helper.Kendo().DatePicker().Format("dd/MM/yyyy")
//                .Name(CommonFunctions.GetFullPropertyName(expression))
//                .HtmlAttributes(Attributes).Enable(isEnabled)
//                .Events(ev => ev.Open("eKendo.dateTime.OpenDatePicker"));
//            return MvcHtmlString.Create(datePicker.ToString() + (isRequired ? " <span class='Red'> *</span>" : "") + invalidMessageSpan);
//        }

//        //CMSDatePickerReadOnly
//        public static MvcHtmlString CMSDatePickerReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: " " + validationProprites + " ", isReadOnly: true, InputDatatype: "date", IncludeInFilter: IncludeInFilter);
//        }

//        //CMSDateTimePicker
//        public static MvcHtmlString CMSDateTimePicker<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, bool isEnabled = true)
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            if (!isEnabled) Attributes.Add(new KeyValuePair<string, object>("class", "spineDisabled"));

//            var dateTimePicker = helper.Kendo().DateTimePicker().Format("dd/MM/yyyy")
//                .Name(CommonFunctions.GetFullPropertyName(expression))
//                .HtmlAttributes(Attributes).Enable(isEnabled)
//                .Events(ev => ev.Open("eKendo.dateTime.OpenDatePicker"));
//            return MvcHtmlString.Create(dateTimePicker.ToString() + (isRequired ? " <span class='Red'> *</span>" : "") + invalidMessageSpan);
//        }

//        public static MvcHtmlString CMSTimePicker<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, bool isEnabled = true)
//        {
//            var modelmetadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//            string invalidMessageSpan = "<span class='k-invalid-msg' data-for='" + CommonFunctions.GetFullPropertyName(expression) + "'></span>";
//            IDictionary<string, object> Attributes = helper.GetUnobtrusiveValidationAttributes(CommonFunctions.GetFullPropertyName(expression), modelmetadata);
//            Attributes.Add(new KeyValuePair<string, object>("id", ID));
//            if (!isEnabled) Attributes.Add(new KeyValuePair<string, object>("class", "spineDisabled"));
//            var dateTimePicker = helper.Kendo().TimePicker()
//                .Name(CommonFunctions.GetFullPropertyName(expression))
//                .HtmlAttributes(Attributes).Enable(isEnabled).Format("HH:mm")
//                .Events(ev => ev.Open("eKendo.dateTime.OpenDatePicker"));
//            return MvcHtmlString.Create(dateTimePicker.ToString() + (isRequired ? " <span class='Red'> *</span>" : "") + invalidMessageSpan);
//        }

//        //CMSDateTimePickerReadOnly
//        public static MvcHtmlString CMSDateTimePickerReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: " " + validationProprites + " ", isReadOnly: true, InputDatatype: "datetime", IncludeInFilter: IncludeInFilter);
//        }

//        #region --------------------------------------Label--------------------------------------

//        private static MvcHtmlString CMSNColsLabel(this HtmlHelper helper, string LabelText = "", string ID = "", int Cols = 4)
//        {
//            return MvcHtmlString.Create("<label " +
//                                            "class=\"col-md-" + Cols + " control-label\" " +
//                                            (!string.IsNullOrEmpty(ID) ? "id=\"" + ID + "\"" : "") + ">" +
//                                            LabelText +
//                                        "</label>");
//        }

//        public static MvcHtmlString CMS1ColsLabel(this HtmlHelper helper, string LabelText = "", string ID = "")
//        {
//            return CMSNColsLabel(helper, LabelText, ID, 1);
//        }

//        public static MvcHtmlString CMS2ColsLabel(this HtmlHelper helper, string LabelText = "", string ID = "")
//        {
//            return CMSNColsLabel(helper, LabelText, ID, 2);
//        }

//        public static MvcHtmlString CMS3ColsLabel(this HtmlHelper helper, string LabelText = "", string ID = "")
//        {
//            return CMSNColsLabel(helper, LabelText, ID, 3);
//        }

//        public static MvcHtmlString CMS4ColsLabel(this HtmlHelper helper, string LabelText = "", string ID = "")
//        {
//            return CMSNColsLabel(helper, LabelText, ID, 4);
//        }

//        private static MvcHtmlString CMSNColsLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string LabelText = "", int Cols = 4)
//        {
//            if (string.IsNullOrEmpty(LabelText))
//            {
//                LabelText = ModelMetadata.FromLambdaExpression(expression, helper.ViewData).DisplayName;
//                if (string.IsNullOrEmpty(LabelText)) LabelText = CommonFunctions.GetFullPropertyName(expression);
//            }
//            return MvcHtmlString.Create("<label " + "for=" + CommonFunctions.GetFullPropertyName(expression) + " class= 'col-md-" + Cols + " control-label'>" + LabelText + "</label>");
//        }

//        public static MvcHtmlString CMS1ColsLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string LabelText = "")
//        {
//            return CMSNColsLabel(helper, expression, LabelText, 1);
//        }

//        public static MvcHtmlString CMS2ColsLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string LabelText = "")
//        {
//            return CMSNColsLabel(helper, expression, LabelText, 2);
//        }

//        public static MvcHtmlString CMS3ColsLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string LabelText = "")
//        {
//            return CMSNColsLabel(helper, expression, LabelText, 3);
//        }

//        public static MvcHtmlString CMS4ColsLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string LabelText = "")
//        {
//            return CMSNColsLabel(helper, expression, LabelText, 4);
//        }

//        private static MvcHtmlString CMSNColsLink<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string RelatedField = "", string UrlAction = "", string Text = "", int Cols = 4, bool IsDDL = false)
//        {
//            if (string.IsNullOrEmpty(Text))
//            {
//                Text = ModelMetadata.FromLambdaExpression(expression, helper.ViewData).DisplayName;
//                if (string.IsNullOrEmpty(Text)) Text = CommonFunctions.GetFullPropertyName(expression);
//            }
//            var onClickEvent = "";
//            var isValidUrl = !string.IsNullOrEmpty(RelatedField) && !string.IsNullOrEmpty(UrlAction);
//            if (isValidUrl) onClickEvent = "cmsTools.preparehyperlink('" + RelatedField + "','" + UrlAction + "');";
//            if (isValidUrl && IsDDL == true) onClickEvent = "cmsTools.preparehyperlinkDrop('" + RelatedField + "','" + UrlAction + "');";

//            return MvcHtmlString.Create("<a for=" + CommonFunctions.GetFullPropertyName(expression) + " class='col-md-" + Cols + "  control-label top7' onclick=\"" + onClickEvent + "\">" + Text + "</a>");
//        }

//        public static MvcHtmlString CMS1ColsLink<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string RelatedField = "", string UrlAction = "", string Text = "")
//        {
//            return CMSNColsLink(helper, expression, RelatedField, UrlAction, Text, 1);
//        }

//        public static MvcHtmlString CMS2ColsLink<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string RelatedField = "", string UrlAction = "", string Text = "")
//        {
//            return CMSNColsLink(helper, expression, RelatedField, UrlAction, Text, 2);
//        }

//        public static MvcHtmlString CMS3ColsLink<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string RelatedField = "", string UrlAction = "", string Text = "")
//        {
//            return CMSNColsLink(helper, expression, RelatedField, UrlAction, Text, 3);
//        }

//        public static MvcHtmlString CMS4ColsLink<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string RelatedField = "", string UrlAction = "", string Text = "", bool IsDDL = false)
//        {
//            return CMSNColsLink(helper, expression, RelatedField, UrlAction, Text, 4, IsDDL);
//        }

//        #endregion --------------------------------------Label--------------------------------------

//        #region --------------------------------------Textbox--------------------------------------

//        public static MvcHtmlString CMSHeaderID<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID = "")
//        {
//            var attr = "data-val-range-max='2147483647' " +
//                       "data-val-range-min='0' " +
//                       "data-val-range='{0} " + Resources.CommonWords.IntBetweenValidationMessage + "' " +
//                       "onkeypress='return cmsTools.isNumber(event)' ";

//            var additionalClass = "CMSHeaderID";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, additionalClass: additionalClass, isReadOnly: true);
//        }

//        public static MvcHtmlString CMSTextBox<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, IDictionary<string, string> HtmlAttributes = null)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string Attributes = CommonFunctions.ConvertDictinaryToHtmlAttributes(HtmlAttributes);
//            var attr = validationProprites + Attributes;
//            return CMSTextBoxCommon(helper, expression, ID, attr, isRequired: isRequired);
//        }

//        public static MvcHtmlString CMSTextBoxEmail<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, IDictionary<string, string> HtmlAttributes = null)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData),
//                FieldsDictionary.ResourceManager.GetString(PropretyName));
//            string DisplayName = ModelMetadata.FromLambdaExpression(expression, helper.ViewData).DisplayName;
//            if (string.IsNullOrEmpty(DisplayName)) DisplayName = PropretyName;
//            string Attributes = CommonFunctions.ConvertDictinaryToHtmlAttributes(HtmlAttributes) +
//            " data-email-msg='" + String.Format(Resources.CommonWords.EmailValidation, DisplayName) + "' " +
//            validationProprites;
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: Attributes, isRequired: isRequired, InputDatatype: "email", inputType: "email");
//        }

//        public static MvcHtmlString CMSTextBoxPassword<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, IDictionary<string, string> HtmlAttributes = null)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData),
//                FieldsDictionary.ResourceManager.GetString(PropretyName));
//            string DisplayName = ModelMetadata.FromLambdaExpression(expression, helper.ViewData).DisplayName;
//            if (string.IsNullOrEmpty(DisplayName)) DisplayName = PropretyName;
//            string Attributes = CommonFunctions.ConvertDictinaryToHtmlAttributes(HtmlAttributes) +
//            " data-email-msg='" + String.Format(Resources.CommonWords.EmailValidation, DisplayName) + "' " +
//            validationProprites;
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: Attributes, isRequired: isRequired, InputDatatype: "password", inputType: "password");
//        }

//        public static MvcHtmlString CMSTextBox_Digit<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, IDictionary<string, string> HtmlAttributes = null)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string Attributes = CommonFunctions.ConvertDictinaryToHtmlAttributes(HtmlAttributes) +
//                                " onkeypress='return cmsTools.isNumber(event)' " +
//                                validationProprites;
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: Attributes, isRequired: isRequired);
//        }

//        public static MvcHtmlString CMSTextArea<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool isRequired = false, IDictionary<string, string> HtmlAttributes = null, bool IncludeInFilter = true)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string maxlength = CommonFunctions.GetMaxlength<TModel>(PropretyName, "");
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string Attributes = CommonFunctions.ConvertDictinaryToHtmlAttributes(HtmlAttributes);
//            Attributes += " data-IncludeInFilter='" + Convert.ToInt32(IncludeInFilter) + "' ";
//            var resultString = "<textarea " +
//                                    validationProprites +
//                                    " id=" + ID +
//                                    " class='form-control'" +
//                                    Attributes +
//                                    maxlength +
//                                    "'  name='" + PropretyName + "'>" +
//                                "</textarea>" +
//                                   (isRequired ? "<span class='Red'> *</span>" : "") +
//                        "<label><span " +
//                            " class='k-invalid-msg'" +
//                            "data-for='" + PropretyName + "'>" +
//                        "</span></label>";
//            return MvcHtmlString.Create(resultString);
//        }

//        public static MvcHtmlString CMSButton<TModel>(this HtmlHelper<TModel> helper, string ID, string Text, string Onclick, bool enabled = true, string aditionalParams = "")
//        {
//            string disabledAttr = "disabled='disabled'";
//            if (enabled) disabledAttr = "";
//            var resultString = "<button " +
//                                    "type='button'" +
//                                    "id='" + ID + "' " + disabledAttr +
//                                    " class='form-control k-button' " +
//                                    "onclick='" + Onclick + "(this" + (string.IsNullOrEmpty(aditionalParams) ? "" : ("," + aditionalParams)) + "); return false;'>" +
//                                    Text +
//                                "</button>";
//            return MvcHtmlString.Create(resultString);
//        }

//        public static MvcHtmlString CMSCheckbox<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string LabelText = "", bool enabled = true)
//        {
//            var expressionPropertyName = CommonFunctions.GetFullPropertyName(expression);
//            if (string.IsNullOrEmpty(LabelText))
//            {
//                var metadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
//                LabelText = metadata.DisplayName;
//                if (string.IsNullOrEmpty(LabelText)) LabelText = expressionPropertyName;
//            }
//            var result = "<div class=\"checkbox cms-filter-excluded\"><label>" +
//                            "<input type=\"checkbox\" " +
//                                "id=\"" + ID + "\" " +
//                                (!enabled ? "disabled=\"disabled\"" : "") +
//                                " value=\"true\" " +
//                                "name=\"" + expressionPropertyName +
//                            "\" data-IncludeInFilter=\"false\"/>" +
//                            "<span>" + LabelText + "</span>" +
//                        "</label></div>";
//            return MvcHtmlString.Create(result);
//        }

//        public static MvcHtmlString CMSHidden(this HtmlHelper helper, string ID)
//        {
//            string result = "<input type='hidden' id='" + ID + "' name='" + ID.Split('_')[1] + "'/>";
//            return MvcHtmlString.Create(result);
//        }

//        //readonly
//        public static MvcHtmlString CMSTextBoxReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true, string filterFieldName = "")
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            var attr = " " + validationProprites + " ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, filterFieldName: filterFieldName, isReadOnly: true, IncludeInFilter: IncludeInFilter);
//        }

//        public static MvcHtmlString CMSTextBoxLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID)
//        {
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), expression.Body.ToString());
//            var attr = " " + validationProprites + " style='border:0px;background-color:aliceblue;' ";
//            return CMSTextBoxCommon(helper, expression, ID, Attributes: attr, filterFieldName: "", isReadOnly: true, IncludeInFilter: false);
//        }

//        public static MvcHtmlString CMSTextAreaReadOnly<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool IncludeInFilter = true, string filterFieldName = "")
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string maxlength = CommonFunctions.GetMaxlength<TModel>(PropretyName, "");
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string Attributes = " readonly='true' " + "tabindex='-1' ";
//            Attributes += " data-IncludeInFilter='" + Convert.ToInt32(IncludeInFilter) + "' ";
//            var resultString = "<textarea " +
//                                    validationProprites +
//                                    " id=" + ID +
//                                    " class='form-control'" +
//                                    Attributes +
//                                    maxlength +
//                                    "'  name='" + PropretyName + "'>" +
//                                "</textarea>";
//            return MvcHtmlString.Create(resultString);
//        }

//        public static MvcHtmlString CMSTextAreaLabel<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID)
//        {
//            string PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            string maxlength = CommonFunctions.GetMaxlength<TModel>(PropretyName, "");
//            string validationProprites = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string Attributes = " readonly='true' " + " tabindex='-1'  style='border:0px;background-color:aliceblue;' ";
//            var resultString = "<textarea " +
//                                    validationProprites +
//                                    " id=" + ID +
//                                    " class='form-control'" +
//                                    Attributes +
//                                    maxlength +
//                                    "'  name='" + PropretyName + "'>" +
//                                "</textarea>";
//            return MvcHtmlString.Create(resultString);
//        }

//        private static MvcHtmlString CMSTextBoxCommon<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, string Attributes, bool isReadOnly = false, bool isRequired = false, string additionalClass = "", bool IncludeInFilter = true, string InputDatatype = "", string inputType = "text", string filterFieldName = "")
//        {
//            string PropretyName = "";
//            if (expression != null)
//            {
//                PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            }
//            else
//            {
//                PropretyName = ID.Split('_')[1];
//            }
//            Attributes += " data-IncludeInFilter='" + Convert.ToInt32(IncludeInFilter) + "' ";
//            if (!string.IsNullOrEmpty(filterFieldName)) Attributes += " cmsNamefield='" + filterFieldName + "'";
//            if (!PropretyName.Contains(".")) Attributes += CommonFunctions.GetMaxlength<TModel>(PropretyName, filterFieldName);
//            if (isReadOnly) Attributes += " readonly='true' " + "tabindex='-1' ";

//            if (!string.IsNullOrEmpty(InputDatatype)) Attributes += " cms-InputDatatype='" + InputDatatype + "' ";
//            string result;
//            result = "<input type='" + inputType + "' " + Attributes + " id='" + ID + "'" + " class= 'form-control " + additionalClass + "'" + " name='" + PropretyName + "'/>" +
//                        (isRequired ? "<span class='Red'> *</span>" : "") + "<label><span class='k-invalid-msg' data-for='" + PropretyName + "'>" + "</span></label>";
//            return MvcHtmlString.Create(result);
//        }

//        #endregion --------------------------------------Textbox--------------------------------------

//        public static MvcHtmlString CMSComboBoxReadOnly(this HtmlHelper helper, string ID, string URL)
//        {
//            string PropretyName = ID.Split('_')[1];
//            string attr = "FullURL=" + URL + " ";
//            attr += " data-IncludeInFilter='1' ";
//            attr += " readonly='true' " + "tabindex='-1' ";
//            attr += " cms-InputDatatype='kendoComboBox' ";
//            string result = "<input type='text' " + attr + " id='" + ID + "'" + " class= 'form-control'" + " name='" + PropretyName + "'/>" + "<label><span class='k-invalid-msg' data-for='" + PropretyName + "'></span></label>";
//            return MvcHtmlString.Create(result);
//        }

//        public static MvcHtmlString CMSTextBoxReadOnly(this HtmlHelper helper, string ID)
//        {
//            string PropretyName = ID.Split('_')[1];
//            string attr = " data-IncludeInFilter='1' ";
//            attr += " readonly='true' " + "tabindex='-1' ";
//            attr += " cms-InputDatatype='text' ";
//            string result = "<input type='text' " + attr + " id='" + ID + "'" + " class= 'form-control'" + " name='" + PropretyName + "'/>" + "<label><span class='k-invalid-msg' data-for='" + PropretyName + "'></span></label>";
//            return MvcHtmlString.Create(result);
//        }

//        public static MvcHtmlString CMSDateTimePickerReadOnly(this HtmlHelper helper, string ID)
//        {
//            string PropretyName = ID.Split('_')[1];
//            string attr = " data-IncludeInFilter='1' ";
//            attr += " readonly='true' " + "tabindex='-1' ";
//            attr += " cms-InputDatatype='datetime' ";
//            string result = "<input type='text' " + attr + " id='" + ID + "'" + " class= 'form-control'" + " name='" + PropretyName + "'/>" + "<label><span class='k-invalid-msg' data-for='" + PropretyName + "'></span></label>";
//            return MvcHtmlString.Create(result);
//        }

//        public static MvcHtmlString CMSUploadImage<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID, bool allowMulti = false, bool isRequired = false)
//        {
//            string PropretyName = PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            if (expression == null) PropretyName = ID.Split('_')[1];
//            string Attributes = CommonFunctions.GetClientSideValidationAttributrs(helper, ModelMetadata.FromLambdaExpression(expression, helper.ViewData), PropretyName);
//            string result = "<input type='file' accept='image/*' onchange='eKendo.form.inputFileChangeEvent(this)' id='" + ID + "_Upload' class= 'form-control' style='display:inline;' name='" + PropretyName + "'/>"
//                + (isRequired ? "<span class='Red'> *</span>" : "")
//                + "<label><span class='k-invalid-msg' data-for='" + PropretyName + "'></span></label>"
//                + "<input type='text' id='" + ID + "' " + Attributes + " name='" + PropretyName + "'>"
//                + "</br><img src='#' title='" + PropretyName + "' style='width:150px;height:70px;' id='" + ID + "_Image'/>";
//            return MvcHtmlString.Create(result);
//        }

//        public static MvcHtmlString CMSViewImage<TModel, TValue>(this HtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression, string ID)
//        {
//            string PropretyName = PropretyName = CommonFunctions.GetFullPropertyName(expression);
//            if (expression == null) PropretyName = ID.Split('_')[1];
//            string result = "<img src='#' title='" + PropretyName + "' style='width:110px;' id='" + ID + "_Image'/>";
//            return MvcHtmlString.Create(result);
//        }
//    }
//}