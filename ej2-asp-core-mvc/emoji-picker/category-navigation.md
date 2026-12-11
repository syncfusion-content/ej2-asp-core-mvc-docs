---
layout: post
title: Category navigation in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to use the built-in emoji categories, provide custom items grouped into categories, and show a flat grid in the Syncfusion ##Platform_Name## Emoji Picker.
platform: ej2-asp-core-mvc
control: Category Navigation
publishingplatform: ##Platform_Name##
documentation: ug
---

# Category navigation in ##Platform_Name## Emoji Picker

The Emoji Picker shows a palette of items in a popup. The palette uses the built-in emoji set by default. You can provide your own items with the `Items` setting, which is the `items` property in the API.

## Built-in emoji set

When no items are set, the Emoji Picker uses its built-in emoji set. The built-in items are grouped into the following categories:

* Smileys & People
* Animals & Nature
* Food & Drink
* Activities
* Travel & Places
* Objects
* Symbols

The category toolbar at the top of the popup shows one button for each category. Selecting a button scrolls the palette to that category. The active button changes as you scroll through the palette.

## Custom items

To show your own items, set the `Items` property to a list of items. Each item has the following fields:

| Field | Type | Description |
|---|---|---|
| `Value` | `string` | The emoji or character that is shown in the palette and returned when the item is selected. |
| `Name` | `string` | The name of the item. It is used as the tooltip, as the accessible name, and to search for the item. |
| `Keywords` | `string[]` | Additional words used to search for the item. |
| `GroupBy` | `string` | The name of the category the item belongs to. |

Items that have the same `GroupBy` value are shown together in one category. The categories are shown in the order in which they first appear in the list.

The `Keywords` field is set with the item builder in the HTML helper. The tag helper samples set the `Value`, `Name`, and `GroupBy` fields.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/category-navigation/custom-items/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/category-navigation/custom-items/razor %}
{% endhighlight %}
{% highlight c# tabtitle="CustomItems.cs" %}
{% include code-snippet/emoji-picker/category-navigation/custom-items/custom-items.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> When the `GroupBy` value matches the name of a built-in category, such as `Food & Drink`, the category toolbar uses the built-in icon of that category. Otherwise, the default emoji icon is used.

## Flat grid without categories

When no item has a `GroupBy` value, the items are shown in one flat grid. The category toolbar is not shown. Use a flat grid for a short list of quick reactions.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/category-navigation/flat-items/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/category-navigation/flat-items/razor %}
{% endhighlight %}
{% highlight c# tabtitle="FlatItems.cs" %}
{% include code-snippet/emoji-picker/category-navigation/flat-items/flat-items.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> When only some items have a `GroupBy` value, the items without a category are shown in a localized **Other** category.

## Special characters

The items are not limited to emojis. Any character, such as a currency symbol or an arrow, can be the `Value` of an item. This lets you use the Emoji Picker as a special character picker.

## See also

* [Search](./search)
* [Recently used emojis](./recent-emojis)
* [Templates](./templates)
