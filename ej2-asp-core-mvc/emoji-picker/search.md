---
layout: post
title: Search in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how the search box of the Syncfusion ##Platform_Name## Emoji Picker filters items by name, keywords, and code point, and how to disable it.
platform: ej2-asp-core-mvc
control: Search
publishingplatform: ##Platform_Name##
documentation: ug
---

# Search in ##Platform_Name## Emoji Picker

The Emoji Picker shows a search box at the top of the popup. As you type, the palette is replaced by the items that match the text. The search box is shown by default. Set the `EnableSearch` setting (`enableSearch` in the tag helper) to control it.

## How items are matched

The search ignores letter case and accents. It matches an item in the following order of priority:

1. The `Name` of the item is the same as the text.
2. The `Name` starts with the text.
3. A word in the `Name` starts with the text.
4. A keyword starts with the text.
5. A word in a keyword starts with the text.
6. The text is the Unicode code point of the item, such as `1F600` or `U+1F600`. At least four hexadecimal digits are required.

Items with a higher priority are shown first. When no item matches, the popup shows the localized **No results found** message. The number of results is also announced to screen readers.

## Keyboard interaction in the search box

| Key | Action |
|---|---|
| <kbd>Down Arrow</kbd> | Moves the focus to the first result. |
| <kbd>Enter</kbd> | Selects the first result. |
| <kbd>Esc</kbd> | Clears the search text. When the search box is empty, closes the popup. |

## Disable search

To hide the search box, set `EnableSearch` to `false`.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/search/disable-search/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/search/disable-search/razor %}
{% endhighlight %}
{% highlight c# tabtitle="DisableSearch.cs" %}
{% include code-snippet/emoji-picker/search/disable-search/disable-search.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

## Search event

The `Search` event is triggered when the search text changes. The event arguments contain the search text (`query`) and the matched items (`items`). For the full list of events, see [Events](./events).

## See also

* [Category navigation](./category-navigation)
* [Accessibility](./accessibility)
