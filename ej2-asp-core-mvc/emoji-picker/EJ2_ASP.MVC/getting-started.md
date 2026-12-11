---
layout: post
title: Getting Started with ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to get started with the Syncfusion ##Platform_Name## Emoji Picker control. Install the package, add the theme and scripts, and render the Emoji Picker with the HTML helper.
platform: ej2-asp-core-mvc
control: Getting Started
publishingplatform: ##Platform_Name##
documentation: ug
---

# Getting Started with ##Platform_Name## Emoji Picker

This section explains how to add the Emoji Picker control to an ASP.NET MVC application with the HTML helper, and how to run it in Visual Studio.

## Prerequisites

Check the [system requirements for ASP.NET MVC controls](https://ej2.syncfusion.com/aspnetmvc/documentation/system-requirements) before you start.

## Create an ASP.NET MVC application

Create an ASP.NET MVC application in one of the following ways:

* [Create a project using Microsoft templates](https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/introduction/getting-started#create-your-first-app).
* [Create a project using the Syncfusion® ASP.NET MVC extension](https://ej2.syncfusion.com/aspnetmvc/documentation/visual-studio-integration/create-project).

## Install the Emoji Picker package

Open the NuGet package manager in Visual Studio (*Tools → NuGet Package Manager → Manage NuGet Packages for Solution*), search for [Syncfusion.AspNetMvc.EmojiPicker](https://www.nuget.org/packages/Syncfusion.AspNetMvc.EmojiPicker), and install it. The package depends on the Syncfusion base package, which NuGet installs with it.

Alternatively, run the following command in the Package Manager Console.

{% tabs %}
{% highlight C# tabtitle="Package Manager Console" %}

Install-Package Syncfusion.AspNetMvc.EmojiPicker

{% endhighlight %}
{% endtabs %}

N> Syncfusion® ASP.NET MVC controls are available on [nuget.org](https://www.nuget.org/packages?q=syncfusion.EJ2). Refer to the [NuGet packages topic](https://ej2.syncfusion.com/aspnetmvc/documentation/nuget-packages) to learn more about installing NuGet packages.

## Add the namespace

Add the **Syncfusion.EJ2** namespace to the `Web.config` file under the `Views` folder.

```xml
<namespaces>
    <add namespace="Syncfusion.EJ2"/>
</namespaces>
```

## Add stylesheet and script resources

The theme and the scripts are referenced from a CDN inside the `<head>` of the `~/Views/Shared/_Layout.cshtml` file.

{% tabs %}
{% highlight cshtml tabtitle="_Layout.cshtml" %}

<head>
    ...
    <!-- Syncfusion ASP.NET MVC controls styles -->
    <link rel="stylesheet" href="https://cdn.syncfusion.com/ej2/{{ site.ej2version }}/fluent.css" />
    <!-- Syncfusion ASP.NET MVC controls scripts -->
    <script src="https://cdn.syncfusion.com/ej2/{{ site.ej2version }}/dist/ej2.min.js"></script>
</head>

{% endhighlight %}
{% endtabs %}

N> The [Themes topic](https://ej2.syncfusion.com/aspnetmvc/documentation/appearance/theme) describes the other ways to reference the styles, such as the NPM package and the custom resource generator. The [Adding script references topic](https://ej2.syncfusion.com/aspnetmvc/documentation/common/adding-script-references) describes the other ways to reference the scripts.

## Register the script manager

Register the script manager at the end of the `<body>` element in the `~/Views/Shared/_Layout.cshtml` file.

{% tabs %}
{% highlight cshtml tabtitle="_Layout.cshtml" %}

<body>
    ...
    <!-- Syncfusion ASP.NET MVC Script Manager -->
    @Html.EJS().ScriptManager()
</body>

{% endhighlight %}
{% endtabs %}

## Add the Emoji Picker control

Add the Emoji Picker control to the `~/Views/Home/Index.cshtml` page. The control renders a button. Selecting the button opens the popup with the emoji palette.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/getting-started/default/razor %}
{% endhighlight %}
{% endtabs %}

## Run the application

Press <kbd>Ctrl</kbd>+<kbd>F5</kbd> (Windows) or <kbd>⌘</kbd>+<kbd>F5</kbd> (macOS) to run the application. The Emoji Picker renders in the default web browser.

## See also

* [Items and categories](../category-navigation)
* [Events](../events)
* [Style and appearance](../style-and-appearance)
