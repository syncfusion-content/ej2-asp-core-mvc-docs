---
layout: post
title: Globalization in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to localize the texts of the Syncfusion ##Platform_Name## Emoji Picker and render it in a right-to-left layout.
platform: ej2-asp-core-mvc
control: Globalization
publishingplatform: ##Platform_Name##
documentation: ug
---

# Globalization in ##Platform_Name## Emoji Picker

## Localization

The texts of the Emoji Picker can be translated to any culture. Load the translated texts for the `emojipicker` module with the `ej.base.L10n.load` function. Set the `Locale` setting (`locale` in the tag helper) to the culture. The sample uses the `de-DE` culture.

The following table lists the texts of the Emoji Picker and their default values in English.

| Locale key | Default text |
|---|---|
| `emojiPicker` | Emoji Picker |
| `searchEmoji` | Search emoji |
| `noResultsFound` | No results found |
| `recentlyUsed` | Recently Used |
| `searchResults` | Search results |
| `resultsFound` | {0} results found |
| `emojiCategories` | Emoji categories |
| `escToClose` | Esc to close |
| `other` | Other |

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/globalization/localization/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/globalization/localization/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Localization.cs" %}
{% include code-snippet/emoji-picker/globalization/localization/localization.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> The names of the built-in categories and emojis are not localized. To show them in another language, provide your own items with translated `Name`, `Keywords`, and `GroupBy` values. See [Category navigation](./category-navigation).

## Right-to-left

To render the Emoji Picker from right to left, set `EnableRtl` to `true`. The <kbd>Left Arrow</kbd> and <kbd>Right Arrow</kbd> keys are also reversed in the palette.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/globalization/rtl/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/globalization/rtl/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Rtl.cs" %}
{% include code-snippet/emoji-picker/globalization/rtl/rtl.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

## See also

* [Accessibility](./accessibility)
* [Style and appearance](./style-and-appearance)
