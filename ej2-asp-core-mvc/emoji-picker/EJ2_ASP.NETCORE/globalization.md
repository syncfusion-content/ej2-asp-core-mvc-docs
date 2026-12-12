---
layout: post
title: Globalization in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to localize the texts of the Syncfusion ##Platform_Name## Emoji Picker and render it in a right-to-left layout.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Globalization in ##Platform_Name## Emoji Picker

## Localization

The texts of the Emoji Picker can be translated to any culture. Load the translated texts for the `emojipicker` module with the `L10n.load` method, and set the `locale` property to the culture.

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

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/localization/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="Localization.cs" %}
{% include code-snippet/emoji-picker/localization/localization.cs %}
{% endhighlight %}
{% endtabs %}

> The names of the built-in categories and emojis are not localized. To show them in another language, provide your own items with translated `name`, `keywords`, and `groupBy` values.

## Right-to-left

To render the Emoji Picker from right to left, set the `enableRtl` property to `true`. The <kbd>Left Arrow</kbd> and <kbd>Right Arrow</kbd> keys are also reversed in the palette.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/rtl/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="Rtl.cs" %}
{% include code-snippet/emoji-picker/rtl/rtl.cs %}
{% endhighlight %}
{% endtabs %}
