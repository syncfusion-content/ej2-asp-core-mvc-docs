---
layout: post
title: Popup configuration in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to set the size of the Syncfusion ##Platform_Name## Emoji Picker popup, open it from a custom trigger, and control the focus when it closes.
platform: ej2-asp-core-mvc
control: Popup Configuration
publishingplatform: ##Platform_Name##
documentation: ug
---

# Popup configuration in ##Platform_Name## Emoji Picker

The Emoji Picker shows its palette in a popup that opens below the Emoji Picker button. This section explains how to configure the popup.

## Popup size

The `PopupWidth` and `PopupHeight` settings set the size of the popup. The value can be a number of pixels or a string with a valid CSS unit, such as `320px`. The default value `auto` uses the size defined by the theme.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/popup-configuration/popup-size/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/popup-configuration/popup-size/razor %}
{% endhighlight %}
{% highlight c# tabtitle="PopupSize.cs" %}
{% include code-snippet/emoji-picker/popup-configuration/popup-size/popup-size.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> When the popup is too narrow to show all the category buttons, the category toolbar becomes scrollable.

## Open the popup from a custom trigger

By default, the Emoji Picker renders a button that opens and closes the popup. To use your own element instead:

* Set `ShowButton` to `false` so that the built-in button is not rendered.
* Set `RelateTo` to the element, or to a CSS selector of the element. The popup is positioned relative to it.
* Call the client-side `toggle`, `show`, or `hide` method from your element.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/popup-configuration/custom-trigger/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/popup-configuration/custom-trigger/razor %}
{% endhighlight %}
{% highlight c# tabtitle="CustomTrigger.cs" %}
{% include code-snippet/emoji-picker/popup-configuration/custom-trigger/custom-trigger.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> A click on the `RelateTo` element does not count as an outside click. The custom trigger can therefore toggle the popup.

## Focus when the popup closes

By default, the focus moves back to the Emoji Picker element when the popup closes. To keep the focus where it is, or to move it to another element in the `Close` event, set `FocusOnClose` to `false`.

## When the popup closes

The popup closes in the following cases:

* An item is selected, unless the `Select` event is canceled.
* The <kbd>Esc</kbd> key is pressed.
* The user clicks outside the popup and the Emoji Picker.
* The Emoji Picker button is clicked again, or the client-side `hide` or `toggle` method is called.

The `BeforeOpen` and `BeforeClose` events can be canceled to prevent the popup from opening or closing. For more information, see [Events](./events).

## See also

* [Editor integration](./editor-integration)
* [Methods](./methods)
