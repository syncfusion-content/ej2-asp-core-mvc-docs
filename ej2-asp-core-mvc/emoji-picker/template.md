---
layout: post
title: Item template in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to customize the rendering of the items in the Syncfusion ##Platform_Name## Emoji Picker palette with the ItemTemplate setting.
platform: ej2-asp-core-mvc
control: Templates
publishingplatform: ##Platform_Name##
documentation: ug
---

# Item template in ##Platform_Name## Emoji Picker

The `ItemTemplate` setting (`itemTemplate` in the tag helper) customizes how each item is rendered in the palette. By default, the `Value` of the item is shown.

The template can be a template string or the CSS selector of a template element. The template receives the item, so you can use its `value`, `name`, `keywords`, and `groupBy` fields. The sample uses a `script` element with the `text/x-template` type and refers to it with `#item-template`.

The following example shows each item in a custom element that grows when it is hovered.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/templates/item-template/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/templates/item-template/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ItemTemplate.cs" %}
{% include code-snippet/emoji-picker/templates/item-template/item-template.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> The template only changes the content of an item. Keyboard navigation, selection, and the accessible name of the item work in the same way as for the default items.
