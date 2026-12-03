---
layout: post
title: Getting Started with Syncfusion A2UI for ASP.NET Core | Syncfusion
description: Step-by-step guide to install the Syncfusion A2UI for ASP.NET Core package and render your first A2UI v0.9 surface as a Syncfusion ASP.NET Core component.
platform: ej2-asp-core-mvc
control: A2UI Getting Started
publishingplatform: ##Platform_Name##
documentation: ug
---

# Getting Started with Syncfusion ASP.NET Core A2UI

This section shows how to add Syncfusion A2UI to an ASP.NET Core Razor Pages application and render an [A2UI v0.9](https://a2ui.org/specification/v0.9-a2ui/) message list as a Syncfusion **DataGrid**. Follow the steps in order; the last step renders the grid.

N> Syncfusion A2UI for ASP.NET Core is in **preview**. The package API may change before the first stable release.

## Prerequisites

| Tool | Version |
| --- | --- |
| .NET SDK | .NET 8, .NET 10, or .NET 11 |
| Visual Studio / VS Code | Latest stable |

## Create an ASP.NET Core application

```bash
dotnet new razor -o AspNetCoreA2UIApp
cd AspNetCoreA2UIApp
```

## Install the package

```bash
dotnet add package Syncfusion.AspNetCore.A2UI
```

The package restores `Syncfusion.A2UI.Core` and `Syncfusion.EJ2.AspNet.Core` automatically.

## Register the services

Open **Program.cs** and register the Syncfusion component catalog.

{% tabs %}
{% highlight c# tabtitle="Program.cs" %}

using Syncfusion.AspNetCore.A2UI.Catalog;
using Syncfusion.AspNetCore.A2UI.SyncfusionComponents;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddA2UIWithSyncfusionComponents();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();

{% endhighlight %}
{% endtabs %}

## Add the tag helper

Open **Pages/_ViewImports.cshtml** and add the A2UI tag helper.

{% tabs %}
{% highlight cshtml tabtitle="Pages/_ViewImports.cshtml" %}

@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, Syncfusion.AspNetCore.A2UI

{% endhighlight %}
{% endtabs %}

## Add the stylesheet, script, and A2UI init tag

Open **Pages/Shared/_Layout.cshtml**. Add the Syncfusion theme to `<head>`, and add the Syncfusion script and the `<a2ui-init>` tag just before the closing `</body>` tag.

{% tabs %}
{% highlight cshtml tabtitle="Pages/Shared/_Layout.cshtml" %}

<head>
    <link rel="stylesheet" href="https://cdn.syncfusion.com/ej2/35.1.43/material.css" />
</head>
<body>
    @RenderBody()

    <script src="https://cdn.syncfusion.com/ej2/35.1.43/dist/ej2.min.js"></script>
    <a2ui-init></a2ui-init>
</body>

{% endhighlight %}
{% endtabs %}

The `<a2ui-init>` tag runs the component initializers that A2UI queues, so the Syncfusion controls appear after the page loads. Place it after the `ej2.min.js` script. Use the same Syncfusion version in both the stylesheet and the script.

## Create the Grid page

Add a Razor Page named **Grid**. The page model parses an A2UI message list, processes it, and exposes the resulting surface.

{% tabs %}
{% highlight c# tabtitle="Pages/Grid.cshtml.cs" %}

using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.A2UI.Core.Processing;
using Syncfusion.A2UI.Core.Serialization;
using Syncfusion.A2UI.Core.State;

public class GridModel : PageModel
{
    private readonly MessageProcessor _processor;
    public SurfaceModel? Surface { get; private set; }

    public GridModel(MessageProcessor processor) => _processor = processor;

    public void OnGet()
    {
        try { _processor.Model.DeleteSurface("orders"); } catch { }

        var messages = A2uiJson.ParseMessages(JsonDocument.Parse(Json).RootElement);
        _processor.ProcessMessages(messages);
        Surface = _processor.Model.GetSurface("orders");
    }

    private const string Json = """
    {
      "version": "v0.9",
      "messages": [
        { "version": "v0.9", "createSurface": { "surfaceId": "orders", "catalogId": "syncfusion-a2ui-catalog", "sendDataModel": true } },
        { "version": "v0.9", "updateDataModel": { "surfaceId": "orders", "path": "/orders", "value": [
          { "OrderID": 10248, "CustomerID": "VINET", "Freight": 32.38, "ShipCountry": "France" },
          { "OrderID": 10249, "CustomerID": "TOMSP", "Freight": 11.61, "ShipCountry": "Germany" },
          { "OrderID": 10250, "CustomerID": "HANAR", "Freight": 65.83, "ShipCountry": "Brazil" }
        ] } },
        { "version": "v0.9", "updateComponents": { "surfaceId": "orders", "components": [
          { "id": "grid", "component": "SyncfusionDataGrid", "dataSource": { "path": "/orders" },
            "allowPaging": true, "allowSorting": true,
            "columns": [
              { "field": "OrderID", "headerText": "Order ID", "isPrimaryKey": true, "width": "110" },
              { "field": "CustomerID", "headerText": "Customer", "width": "140" },
              { "field": "Freight", "headerText": "Freight", "width": "120" },
              { "field": "ShipCountry", "headerText": "Ship Country", "width": "150" }
            ] },
          { "id": "root", "component": "Column", "children": ["grid"] }
        ] } }
      ]
    }
    """;
}

{% endhighlight %}
{% highlight cshtml tabtitle="Pages/Grid.cshtml" %}

@page
@model GridModel
@if (Model.Surface is not null)
{
    <syncfusion-a2ui-provider surface="@Model.Surface"></syncfusion-a2ui-provider>
}

{% endhighlight %}
{% endtabs %}

What the message list does:

1. `createSurface` creates the `orders` surface with the Syncfusion catalog.
2. `updateDataModel` stores three order rows at `/orders`.
3. `updateComponents` adds a `SyncfusionDataGrid` bound to `/orders`, inside a `Column` root.
4. `<syncfusion-a2ui-provider>` renders the surface.

N> The renderer resolves components in one pass. List child components before the components that reference them, and keep the root component last, as in this example.

## Run the application

```bash
dotnet run
```

Browse to `/Grid`. The page shows a Syncfusion DataGrid with three order rows, paging, and sorting.

![A2UI grid rendered at /Grid](./images/getting-started.png)

If the grid does not appear, check that:

* `<a2ui-init></a2ui-init>` is in the layout after `ej2.min.js`.
* The `@addTagHelper *, Syncfusion.AspNetCore.A2UI` line is in `_ViewImports.cshtml`.
* The browser console shows no errors from `[A2UI EJ2]`.

## Register the Syncfusion license key

Syncfusion ASP.NET Core components require a valid license key. Register it before the components render, or a trial banner is shown. See [Licensing overview](https://ej2.syncfusion.com/aspnetcore/documentation/licensing/overview).

## Next steps

* [AI Integration](./ai-integration): replace the static message list with a live A2UI agent.
* [Overview](./overview)
* [Supported Components](./supported-components)