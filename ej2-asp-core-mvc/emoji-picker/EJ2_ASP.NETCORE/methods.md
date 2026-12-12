---
layout: post
title: Methods in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn about the methods of the Syncfusion ##Platform_Name## Emoji Picker to open, close, and focus it, and to add recently used emojis.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Methods in ##Platform_Name## Emoji Picker

The methods are called on the client-side instance of the Emoji Picker. Get the instance with `ej.base.getComponent(element, 'emoji-picker')`.

The following methods are available in the Emoji Picker.

| Method | Description |
|---|---|
| `show` | Opens the popup. |
| `hide` | Closes the popup. |
| `toggle` | Opens the popup when it is closed, and closes it when it is open. |
| `isOpen` | Returns `true` when the popup is open. |
| `focusIn` | Sets the focus to the Emoji Picker. |
| `recordRecent` | Adds an item to the recently used emojis. |
| `destroy` | Removes the Emoji Picker and its popup from the page. |

The following example opens and closes the popup with the `show`, `hide`, and `toggle` methods.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/methods/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="Methods.cs" %}
{% include code-snippet/emoji-picker/methods/methods.cs %}
{% endhighlight %}
{% endtabs %}
