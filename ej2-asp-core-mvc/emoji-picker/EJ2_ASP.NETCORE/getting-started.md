---
layout: post
title: Getting Started with ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to get started with the Syncfusion ##Platform_Name## Emoji Picker control. Install the packages, add the tag helpers and scripts, and render the Emoji Picker in a Razor page.
platform: ej2-asp-core-mvc
control: Getting Started
publishingplatform: ##Platform_Name##
documentation: ug
---

# Getting Started with ##Platform_Name## Emoji Picker

This section explains how to add the Emoji Picker control to an ASP.NET Core application and how to run it in Visual Studio.

## Create an ASP.NET Core Web App with Razor pages

Create an **ASP.NET Core Web App** using Visual Studio via [Microsoft templates](https://learn.microsoft.com/en-us/aspnet/core/tutorials/razor-pages/razor-pages-start?view=aspnetcore-10.0&tabs=visual-studio#create-a-razor-pages-web-app) or the [Syncfusion® ASP.NET Core extension](https://ej2.syncfusion.com/aspnetcore/documentation/visual-studio-integration/create-project). For detailed instructions, refer to the [ASP.NET Core Web App getting started](https://ej2.syncfusion.com/aspnetcore/documentation/getting-started/razor-pages) documentation.

## Install the required ASP.NET Core packages

Open the NuGet package manager in Visual Studio (*Tools → NuGet Package Manager → Manage NuGet Packages for Solution*), search for and install the [Syncfusion.AspNetCore.EmojiPicker](https://www.nuget.org/packages/Syncfusion.AspNetCore.EmojiPicker) and [Syncfusion.AspNetCore.Themes](https://www.nuget.org/packages/Syncfusion.AspNetCore.Themes/) packages.

Alternatively, install the same packages with the Package Manager Console.

{% tabs %}
{% highlight C# tabtitle="Package Manager Console" %}

Install-Package Syncfusion.AspNetCore.EmojiPicker
Install-Package Syncfusion.AspNetCore.Themes

{% endhighlight %}
{% endtabs %}

N> All Syncfusion ASP.NET Core packages are available on [nuget.org](https://www.nuget.org/packages?q=syncfusion.EJ2). See the [NuGet packages topic](https://ej2.syncfusion.com/aspnetcore/documentation/nuget-packages) for details.

## Add ASP.NET Core tag helpers

Open the **~/Pages/_ViewImports.cshtml** file and import the `Syncfusion.AspNetCore.Base` and `Syncfusion.AspNetCore.EmojiPicker` tag helpers.

{% tabs %}
{% highlight cshtml tabtitle="_ViewImports.cshtml" %}

@addTagHelper *, Syncfusion.AspNetCore.Base
@addTagHelper *, Syncfusion.AspNetCore.EmojiPicker

{% endhighlight %}
{% endtabs %}

## Add stylesheet and script resources

Open the **~/Pages/Shared/_Layout.cshtml** file and add the theme stylesheet and the Emoji Picker script inside the `<head>` element. The stylesheet can also be referenced from a [CDN](https://ej2.syncfusion.com/aspnetcore/documentation/appearance/theme#cdn-reference).

{% tabs %}
{% highlight cshtml tabtitle="_Layout.cshtml" %}

<head>
    ...
    @* ASP.NET Core controls styles *@
    <link rel="stylesheet" href="_content/Syncfusion.AspNetCore.Themes/styles/fluent2.css" />
    @* ASP.NET Core controls scripts *@
    <script src="_content/Syncfusion.AspNetCore.EmojiPicker/scripts/sf-aspnetcore-emoji-picker.js"></script>
</head>

{% endhighlight %}
{% endtabs %}

N> Replace `fluent2.css` with the theme that your application uses. The [themes topic](https://ej2.syncfusion.com/aspnetcore/documentation/appearance/theme) lists the available themes.

## Register the script manager

Open the **~/Pages/Shared/_Layout.cshtml** file and register the script manager `<ejs-scripts>` at the end of the `<body>` element.

{% tabs %}
{% highlight cshtml tabtitle="_Layout.cshtml" %}

<body>
    ...
    @* ASP.NET Core Script Manager *@
    <ejs-scripts></ejs-scripts>
</body>

{% endhighlight %}
{% endtabs %}

## Add the Emoji Picker control

Add the Emoji Picker control to the **~/Pages/Index.cshtml** file. The control renders a button. Selecting the button opens the popup with the emoji palette.

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/getting-started/default/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Run the application

Press <kbd>Ctrl</kbd>+<kbd>F5</kbd> (Windows) or <kbd>⌘</kbd>+<kbd>F5</kbd> (macOS) to run the application. The Emoji Picker renders in the default web browser.

## See also

1. [Getting started with ASP.NET Core using Razor pages](https://ej2.syncfusion.com/aspnetcore/documentation/getting-started/razor-pages)
2. [Getting started with ASP.NET Core MVC using tag helpers](https://ej2.syncfusion.com/aspnetcore/documentation/getting-started/aspnet-core-mvc-taghelper)
3. [Items and categories](../category-navigation)
4. [Events](../events)
