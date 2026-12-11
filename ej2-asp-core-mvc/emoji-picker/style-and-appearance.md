---
layout: post
title: Style and appearance in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to change the icon, add custom CSS classes, disable, and style the Syncfusion ##Platform_Name## Emoji Picker with themes and CSS.
platform: ej2-asp-core-mvc
control: Styles and Appearances
publishingplatform: ##Platform_Name##
documentation: ug
---

# Style and appearance in ##Platform_Name## Emoji Picker

You can change the appearance of the Emoji Picker with the settings and CSS classes described in this section.

## Custom icon

The Emoji Picker button shows only an icon. The `IconCss` setting (`iconCss` in the tag helper) sets the CSS classes of the icon. The default value is `e-icons e-emoji`. The accessible name of the button is the localized **Emoji Picker** text.

The sample replaces the icon with a smiling face. It sets the glyph in a CSS `::before` rule.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/style-and-appearance/custom-icon/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/style-and-appearance/custom-icon/razor %}
{% endhighlight %}
{% highlight c# tabtitle="CustomIcon.cs" %}
{% include code-snippet/emoji-picker/style-and-appearance/custom-icon/custom-icon.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

## CSS class

The `CssClass` setting (`cssClass` in the tag helper) adds one or more CSS classes, separated by a space, to both the Emoji Picker button and the popup. Use it to style one Emoji Picker without changing the others.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/style-and-appearance/css-class/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/style-and-appearance/css-class/razor %}
{% endhighlight %}
{% highlight c# tabtitle="CssClass.cs" %}
{% include code-snippet/emoji-picker/style-and-appearance/css-class/css-class.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

## Disabled state

To disable the Emoji Picker, set `Disabled` to `true`. A disabled Emoji Picker cannot be opened. An open popup is closed when the setting changes to `true`.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/style-and-appearance/disabled/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/style-and-appearance/disabled/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Disabled.cs" %}
{% include code-snippet/emoji-picker/style-and-appearance/disabled/disabled.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

## Themes

The Emoji Picker supports the Syncfusion built-in themes, such as Tailwind 3, Bootstrap 5.3, Fluent 2, Material 3, and High Contrast, in light and dark modes. You can also customize a theme with the [Theme Studio](https://ej2.syncfusion.com/themestudio/).

## CSS classes for customization

The following CSS classes can be used to customize the Emoji Picker.

| CSS class | Element |
|---|---|
| `e-emoji-picker` | The Emoji Picker button. |
| `e-emoji-picker-popup` | The popup. |
| `e-emoji-picker-header` | The header that contains the search box. |
| `e-emoji-picker-search` | The search box. |
| `e-emoji-picker-toolbar` | The category toolbar. |
| `e-emoji-picker-category` | A category button in the toolbar. |
| `e-emoji-picker-content` | The scrollable area of the palette. |
| `e-emoji-picker-grid` | The grid of items. |
| `e-emoji-picker-item` | An item in the grid. |
| `e-emoji-picker-selected` | The last selected item. |
| `e-emoji-picker-no-result` | The message shown when the search finds no items. |
| `e-emoji-picker-footer` | The footer that shows the focused item and the **Esc to close** hint. |
