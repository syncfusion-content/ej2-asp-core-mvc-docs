---
layout: post
title: Item template in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to customize the rendering of the items in the Syncfusion ##Platform_Name## Emoji Picker palette with the itemTemplate property.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Item template in ##Platform_Name## Emoji Picker

The `itemTemplate` property customizes how each item is rendered in the palette. By default, the `value` of the item is shown.

The template can be a template string, the CSS selector of a template element, or a function. The item is passed to the template, so you can use its `value`, `name`, `keywords`, and `groupBy` fields.

The following example shows each item in a custom element that grows when it is hovered.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/item-template/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="ItemTemplate.cs" %}
{% include code-snippet/emoji-picker/item-template/itemtemplate.cs %}
{% endhighlight %}
{% endtabs %}

> The template only changes the content of the item. The keyboard navigation, the selection, and the accessible name of the item work in the same way as for the default items.
