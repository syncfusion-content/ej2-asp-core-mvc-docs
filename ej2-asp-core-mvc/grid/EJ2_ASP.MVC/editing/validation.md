---
layout: post
title: ##Platform_Name## Grid Validation | Syncfusion
description: Learn how to configure validation in ##Platform_Name## Data Grid using built-in and custom rules, display error messages, and prevent invalid data entry.
platform: ej2-asp-core-mvc
control: Validation
publishingplatform: ##Platform_Name##
documentation: ug
---

# Validation in ASP.NET MVC Data Grid

Data validation ensures that information entered or modified in the grid follows specific validation rules, preventing errors and maintaining accuracy. The Data Grid component provides built-in validation support to make this process effective.

Validation rules support a wide range of validation scenarios, including mandatory fields, value validation, text validation, and custom validation logic.

> For basic grid editing setup and configuration, refer to the [Editing Feature Setup](../editing/edit.md#set-up-editing) section.

## Column validation

Column validation applies validation rules to individual columns during edit operations, ensuring data accuracy before saving. Invalid data displays error messages and prevents saving. The `Form Validator` component validates data using rules defined in the `Columns.ValidationRules` property for each column.

The following example demonstrates validation rules applied to a grid column:

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-columnvalid/razor %}
{% endhighlight %}
{% highlight c# tabtitle="columnvalid.cs" %}
{% include code-snippet/grid/edit/validation-columnvalid/columnvalid.cs %}
{% endhighlight %}
{% endtabs %}

![Column validation](../images/editing/validation.png)

## Custom validation

Custom validation rules apply specific rules to grid columns beyond standard built-in validation. The Form Validator custom rules applies and displays error messages for invalid fields. Custom validation supports dependent field validation and numeric range validation for various application scenarios.

The following example demonstrates custom validation for the "Customer ID" column.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-customvalidation/razor %}
{% endhighlight %}
{% highlight c# tabtitle="customvalidation.cs" %}
{% include code-snippet/grid/edit/validation-customvalidation/customvalidation.cs %}
{% endhighlight %}
{% endtabs %}

![Custom validation](../images/editing/validation-custom.png)

### Custom validation based on dropdown change

Dependent validation rules adjust based on selections in other columns, enabling linked column validation. The "Salary" column validation adjusts based on the "Role" column selection, ensuring both columns validate correctly together.

The following example demonstrates dependent validation between the "Role" and "Salary" columns:

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-dropdown-change/razor %}
{% endhighlight %}
{% highlight c# tabtitle="columnvalid.cs" %}
{% include code-snippet/grid/edit/validation-dropdown-change/columnvalid.cs %}
{% endhighlight %}
{% endtabs %}

![Custom validation based on dropdown change](../images/editing/validation-dropdown.gif)

### Validation for numeric columns

Numeric column validation applies rules for numeric data such as positive values, minimum/maximum ranges, or decimal limits. This example uses "customFn" and "customFn1" functions configured through the "freightRules" object to validate numeric values. The numeric columns are bound to the `change` event, which calls the `validate` method to check the value and display error messages whenever the data changes.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-numericcolumn/razor %}
{% endhighlight %}
{% highlight c# tabtitle="columnvalid.cs" %}
{% include code-snippet/grid/edit/validation-numericcolumn/columnvalid.cs %}
{% endhighlight %}
{% endtabs %}

![Custom validation for numeric column](../images/editing/validation-numeric.png)

## Dynamic validation rules

Validation rules can be added or removed from input elements based on application scenarios or data conditions. The `addRules` method adds validation rules dynamically to input elements using the name attribute.

The following example demonstrates dynamic addition or removal of validation rules for an input field based on a checkbox selection.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-add-remove/razor %}
{% endhighlight %}
{% highlight c# tabtitle="columnvalid.cs" %}
{% include code-snippet/grid/edit/validation-add-remove/columnvalid.cs %}
{% endhighlight %}
{% endtabs %}

![Dynamically add or remove validation rules from the form](../images/editing/validation-add-remove.png)

> To remove an existing validation rule from an input element, use the `removeRules` method. 

## Customize validation message position

Error message positioning customizes where validation messages appear in the grid. By default, messages display below the input field. The `customPlacement` event repositions messages to custom locations based on application needs.

The following example demonstrates moving validation messages to the top of the input field.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/validation-position/razor %}
{% endhighlight %}
{% highlight c# tabtitle="validation.cs" %}
{% include code-snippet/grid/edit/validation-position/validation.cs %}
{% endhighlight %}
{% endtabs %}

![Change the position of validation error message](../images/editing/validation-position.png)

## Handle server-side validation errors

Error handling for CRUD operations in the grid can display helpful error messages when operations fail. The [ActionFailure](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.Grids.Grid.html#Syncfusion_EJ2_Grids_Grid_ActionFailure) event triggers on operation failures, providing access to error messages from server responses for display.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
<div id="errorMessage" class="error-message" style="display:none; color: red; text-align: center"></div>
@*Replace xxxx with your actual port number*@
@Html.EJS().Grid("grid").DataSource(ds => ds.Url("https://localhost:xxxx/Grid/UrlDatasource")
	.InsertUrl("https://localhost:xxxx/Grid/Insert")
	.UpdateUrl("https://localhost:xxxx/Grid/Update")
	.RemoveUrl("https://localhost:xxxx/Grid/Remove")
	.Adaptor("UrlAdaptor")).Columns(col =>
{
	col.Field("OrderID").HeaderText("Order ID").IsPrimaryKey(true).Width("150")
		.TextAlign(Syncfusion.EJ2.Grids.TextAlign.Right).Add();
	col.Field("CustomerID").HeaderText("Customer Name").Width("150").Add();
	col.Field("Freight").HeaderText("Freight").Width("150").Format("C2")
		.TextAlign(Syncfusion.EJ2.Grids.TextAlign.Right).Add();
	col.Field("ShipCity").HeaderText("Ship City").Width("150").Add();
}).EditSettings(edit => edit.AllowAdding(true).AllowEditing(true).AllowDeleting(true)).Toolbar(new List<string>
{ "Add", "Edit", "Delete", "Update", "Cancel" }).Height(320).ActionFailure("actionFailure").AllowPaging(true).Render()

<script>
function actionFailure(args) {
	let errorDiv = document.getElementById("errorMessage");
	if (args.error && args.error[0] && args.error[0].error) {
		let response = args.error[0].error;
		response.text().then(errorMessage => {
			// Extract meaningful error message.
			let match = errorMessage.match(/<h3>HTTP Error 400.*? - (.*?)<\/h3>/);
			if (match && match[1]) {
				errorDiv.innerText = match[1]; // Display only the relevant error message.
			} else {
				errorDiv.innerText = "An unexpected error occurred.";
			}
		}).catch(() => {
			errorDiv.innerText = "An unexpected error occurred.";
		});
	} else {
		errorDiv.innerText = "An unexpected error occurred.";
	}
}
</script>

{% endhighlight %}

{% highlight c# tabtitle="GridController.cs" %}

using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Syncfusion.EJ2.Base;
using UrlAdaptor.Models;

namespace UrlAdaptor.Controllers
{
    public class GridController : Controller
    {
        private static List<OrdersDetails> order = OrdersDetails.GetAllRecords();
        /// <summary>
        /// Handles the HTTP POST request to retrieve data from the data source based on the DataManagerRequest.
        /// Supports filtering,searching, sorting, and paging operations (skip and take).
        /// </summary>
        /// <param name="dataManager">Contains the filtering, sorting, and paging options requested by the client.</param>
        /// <returns>Returns the filtered,searched, sorted, and paginated data along with the total record count.</returns>
        [HttpPost]
        public ActionResult UrlDatasource(DataManagerRequest dataManager)
        { 
            // Retrieve data source and convert to queryable.
            IEnumerable<OrdersDetails> DataSource = order;

            // Initialize DataOperations instance.
            DataOperations queryableOperation = new DataOperations();

            // Handling searching operation.
            if (dataManager.Search != null && dataManager.Search.Count > 0)
            {
                DataSource = queryableOperation.PerformSearching(DataSource, dataManager.Search);
            }

            // Handling filtering operation.
            if (dataManager.Where != null && dataManager.Where.Count > 0)
            {
                foreach (var condition in dataManager.Where)
                {
                    foreach (var predicate in condition.predicates)
                    {
                        DataSource = queryableOperation.PerformFiltering(DataSource, dataManager.Where, predicate.Operator);
                    }
                }
            }

            // Handling sorting operation.
            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0)
            {
                DataSource = queryableOperation.PerformSorting(DataSource, dataManager.Sorted);
            }

            // Get the total count of records.
            int totalRecordsCount = DataSource.Count();

            // Handling paging operation.
            if (dataManager.Skip != 0)
            {
                DataSource = queryableOperation.PerformSkip(DataSource, dataManager.Skip);
            }
            if (dataManager.Take != 0)
            {
                DataSource = queryableOperation.PerformTake(DataSource, dataManager.Take);
            }

            // Return result and total record count.
            return dataManager.RequiresCounts ? Json(new { result = DataSource, count = totalRecordsCount }) : Json(DataSource);
        }

        /// <summary>
        /// Inserts a new data item into the data collection.
        /// </summary>
        /// <param name="newRecord">It contains the new record detail which is need to be inserted.</param>
        /// <returns>Returns void.</returns>
        [HttpPost]
        [Route("Grid/Insert")]
        public ActionResult Insert(CRUDModel<OrdersDetails> newRecord)
        {
            if (newRecord != null)
            {
                var existingOrder = order.FirstOrDefault(or => or.OrderID == newRecord.value.OrderID);
                if (existingOrder == null)
                {
                    order.Insert(0, newRecord.value);
                    return Json(new { success = true, message = "Order added successfully.", data = newRecord });
                }
                else
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Duplicate values cannot be inserted.");
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Invalid data received.");
        }

        /// <summary>
        /// Update a existing data item from the data collection.
        /// </summary>
        /// <param name="updateRecord">It contains the updated record detail which is need to be updated.</param>
        /// <returns>Returns void.</returns>
        [HttpPost]
        [Route("Grid/Update")]
        public ActionResult Update(CRUDModel<OrdersDetails> updateRecord)
        {
            if (updateRecord.value == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Invalid data received.");
            }

            // Corrected condition to validate OrderID range.
            if (updateRecord.value.OrderID < 10010 || updateRecord.value.OrderID > 10030)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "OrderID must be between 10010 and 10030 to update.");
            }
            var data = OrdersDetails.GetAllRecords().FirstOrDefault(or => or.OrderID == updateRecord.value.OrderID);
            if (data == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NotFound, "Order not found.");
            }

            // Update the existing record.
            data.CustomerID = updateRecord.value.CustomerID;
            data.Freight = updateRecord.value.Freight;
            data.ShipCity = updateRecord.value.ShipCity;
            data.ShipCountry = updateRecord.value.ShipCountry;
            return Json(new { success = true, message = "Order updated successfully.", data = updateRecord });
        }
        /// <summary>
        /// Remove a specific data item from the data collection.
        /// </summary>
        /// <param name="value">It contains the specific record detail which is need to be removed.</param>
        /// <return>Returns void.</return>
        [HttpPost]
        [Route("Grid/Remove")]
        public ActionResult Remove(CRUDModel<OrdersDetails> value)
        {
            int orderId = int.Parse(value.key.ToString());
            if (orderId < 10031 || orderId > 10045)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "OrderID must be between 10031 and 10045 to delete.");
            }
            var data = OrdersDetails.GetAllRecords().FirstOrDefault(orderData => orderData.OrderID == orderId);
            OrdersDetails.GetAllRecords().Remove(data);
            return Json(new { success = true, message = "Order deleted successfully." });
        }
    }
    public class CRUDModel<T>
    {
        public string action { get; set; }
        public string keyColumn { get; set; }
        public object key { get; set; }
        public T value { get; set; }
        public List<T> Added { get; set; }
        public List<T> Changed { get; set; }
        public List<T> Deleted { get; set; }
        public IDictionary<string, object> @params { get; set; }
    }
}

{% endhighlight %}
{% endtabs %}

![Show custom error message](../images/editing/custom-message.png)

## Prevent adding duplicate rows with custom validation

The Data Grid component supports enforcing constraints to prevent duplicate rows by customizing the validation logic within the grid configuration. This ensures data integrity by restricting duplicate entries in the "OrderID" column.

To prevent adding duplicate rows in the Grid, follow these steps:

1. Implement Custom Validation: Define the `orderIdCustomValidation` function to check whether the entered "OrderID" already exists in the [DataSource](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.Grids.Grid.html#Syncfusion_EJ2_Grids_Grid_DataSource). This allows editing an existing row without triggering a duplicate error.

2. Add Dynamic Validation Rules: Create the `orderIDRules` object to enforce unique "OrderID" values. Dynamically add this rule to the form during the `save` action.

3. Handle Validation in the [ActionBegin](https://help.syncfusion.com/cr/aspnetmvc-js2/syncfusion.ej2.grids.grid.html#Syncfusion_EJ2_Grids_Grid_ActionBegin) event: In the `ActionBegin` event, check if the `requestType` is `save`. Apply the validation rule before saving and cancel the action `args.cancel = true` if the validation fails.

For server-side validation to prevent adding duplicate rows, you can refer to the detailed guidance provided in our [knowledge base](https://support.syncfusion.com/kb/article/11608/how-to-do-server-side-validation-for-grid-in-aspnet-mvc-application). If you want to display the Grid's validation tooltip instead of the alert used in our knowledge base, you can call the `grid.editModule.formObj.validate()` method in the `Ajax/Fetch` success function to display the Grid's tooltip validation for the server side.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/grid/edit/prevent-add-duplicate/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Edit-temp.cs" %}
{% include code-snippet/grid/edit/prevent-add-duplicate/customvalidation.cs %}
{% endhighlight %}
{% endtabs %}

![Prevent Duplicate row](../images/editing/prevent-duplicate-row.png)
