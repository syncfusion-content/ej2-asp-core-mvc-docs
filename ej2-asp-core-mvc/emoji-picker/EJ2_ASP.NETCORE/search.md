---
layout: post
title: Search in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how the search box of the Syncfusion ##Platform_Name## Emoji Picker filters items by name, keywords, and code point, and how to disable it.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Search in ##Platform_Name## Emoji Picker

The Emoji Picker shows a search box at the top of the popup. As you type, the palette is replaced by the items that match the text. The search box is shown by default and is controlled by the `enableSearch` property.

## How items are matched

The search ignores the letter case and accents, and matches an item in the following order of priority:

1. The `name` of the item is the same as the text.
2. The `name` starts with the text.
3. A word in the `name` starts with the text.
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

To hide the search box, set the `enableSearch` property to `false`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/disable-search/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="DisableSearch.cs" %}
{% include code-snippet/emoji-picker/disable-search/disablesearch.cs %}
{% endhighlight %}
{% endtabs %}

## Search event

The `search` event is triggered when the search text changes. The event arguments contain the search text (`query`) and the matched items (`items`). For more information, see [Events](./events).
