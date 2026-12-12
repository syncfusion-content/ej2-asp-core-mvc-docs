---
layout: post
title: Popup in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to set the size and position of the Syncfusion ##Platform_Name## Emoji Picker popup, open it from a custom trigger, and control the focus when it closes.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Popup in ##Platform_Name## Emoji Picker

The Emoji Picker shows its palette in a popup that opens below the Emoji Picker button. This section explains how to customize the popup.

## Popup size

The `popupWidth` and `popupHeight` properties set the size of the popup. The value can be a number in pixels or a string with a valid CSS unit. The default value `auto` uses the size defined by the theme.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/popup-size/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="PopupSize.cs" %}
{% include code-snippet/emoji-picker/popup-size/popupsize.cs %}
{% endhighlight %}
{% endtabs %}

> When the popup is too narrow to show all the category buttons, the category toolbar becomes scrollable.

## Open the popup from a custom trigger

By default, the Emoji Picker renders a button that opens and closes the popup. To use your own element instead:

* Set the `showButton` property to `false` to not render the built-in button.
* Set the `relateTo` property to the element, or a CSS selector of the element, relative to which the popup is positioned.
* Call the `toggle`, `show`, or `hide` methods from your element.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/custom-trigger/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="CustomTrigger.cs" %}
{% include code-snippet/emoji-picker/custom-trigger/customtrigger.cs %}
{% endhighlight %}
{% endtabs %}

> Clicking the `relateTo` element does not close the popup as an outside click, so the custom trigger can toggle the popup.

## Focus when the popup closes

By default, the focus moves back to the Emoji Picker element when the popup closes. To keep the focus where it is, or to move it to another element in the `close` event, set the `focusOnClose` property to `false`.

## When the popup closes

The popup closes in the following cases:

* An item is selected, unless the `select` event is canceled.
* The <kbd>Esc</kbd> key is pressed.
* The user clicks outside the popup and the Emoji Picker.
* The Emoji Picker button is clicked again, or the `hide` or `toggle` method is called.

The `beforeOpen` and `beforeClose` events can be canceled to prevent the popup from opening or closing. For more information, see [Events](./events).
