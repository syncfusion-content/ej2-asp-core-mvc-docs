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

This section explains how to add Syncfusion A2UI to an ASP.NET Core Razor Pages application and render a [A2UI v0.9](https://a2ui.org/specification/v0.9-a2ui/) message list as a Syncfusion **DataGrid**.

N> Syncfusion A2UI for ASP.NET Core is in **preview**. The package API may change before the first stable release.

## Prerequisites

| Tool | Version |
| --- | --- |
| .NET SDK | .NET 8, .NET 9, or .NET 10 |
| Visual Studio / VS Code | Latest stable |

## Create an ASP.NET Core application

Create a Razor Pages application with Visual Studio or the .NET CLI.

```bash
dotnet new razor -o AspNetCoreA2UIApp
cd AspNetCoreA2UIApp
```

## Install the package

Install the `Syncfusion.AspNetCore.A2UI` NuGet package.

```bash
dotnet add package Syncfusion.AspNetCore.A2UI
```

The package depends on `Syncfusion.A2UI.Core` and `Syncfusion.EJ2.AspNet.Core`, which are restored automatically.

## Register the services

Open **Program.cs** and register the A2UI services with the Syncfusion component catalog.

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

N> Use `builder.Services.AddA2UI()` instead to render only the 18 HTML fallback primitives.

## Add the tag helper

Open **Pages/_ViewImports.cshtml** and add the A2UI tag helper.

{% tabs %}
{% highlight cshtml tabtitle="Pages/_ViewImports.cshtml" %}

@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, Syncfusion.AspNetCore.A2UI

{% endhighlight %}
{% endtabs %}

## Add stylesheet and script resources

The A2UI components render Syncfusion ASP.NET Core controls, so the page needs the Essential JS 2 theme and script. Add them to **Pages/Shared/_Layout.cshtml**. Replace the version with the Syncfusion ASP.NET Core version used by your application.

{% tabs %}
{% highlight cshtml tabtitle="Pages/Shared/_Layout.cshtml" %}

<head>
    <link rel="stylesheet" href="https://cdn.syncfusion.com/ej2/35.1.43/material.css" />
</head>
<body>
    @RenderBody()

    <script src="https://cdn.syncfusion.com/ej2/35.1.43/dist/ej2.min.js"></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var pending = window.__a2uiEj2Queue || [];
            window.__a2uiEj2Queue = [];
            pending.forEach(function (fn) { try { fn(); } catch (e) { console.error('[A2UI EJ2]', e); } });
        });
    </script>
</body>

{% endhighlight %}
{% endtabs %}

The inline script runs the component initializers that the tag helper queues in `window.__a2uiEj2Queue`.

## Render your first A2UI surface

Add a Razor Page named **Grid**. The page model parses an A2UI message list, processes it with the `MessageProcessor`, and exposes the resulting `SurfaceModel`.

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
    <a2ui-surface surface="@Model.Surface"></a2ui-surface>
}

{% endhighlight %}
{% endtabs %}

What the sample does:

1. `createSurface` creates the `orders` surface with the combined catalog.
2. `updateDataModel` stores three rows at the `/orders` path.
3. `updateComponents` adds a `SyncfusionDataGrid` bound to `/orders` and a `Column` root that contains it.
4. `<a2ui-surface>` renders the surface as a Syncfusion DataGrid.

N> The ASP.NET Core renderer resolves components in a single pass. List child components before the components that reference them, and keep the root component last, as in the sample.

N> In production, replace the embedded JSON with messages from an A2UI v0.9-compatible agent. See [AI Integration](./ai-integration).

## Run the application

```bash
dotnet run
```

Browse to `/Grid`. A Syncfusion DataGrid with three order rows, paging, and sorting is displayed.

## Register the Syncfusion license key

Syncfusion ASP.NET Core components require a valid license key. Register it in **Program.cs** before the components render, otherwise a trial banner is shown. See [Licensing overview](https://ej2.syncfusion.com/aspnetcore/documentation/licensing/overview).

## See also

* [Overview](./overview)
* [AI Integration](./ai-integration)
* [Supported Components](./supported-components)
