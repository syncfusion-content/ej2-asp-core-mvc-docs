---
layout: post
title: Methods in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn about the client-side methods of the Syncfusion ##Platform_Name## Emoji Picker to open, close, and focus it, and to add recently used emojis.
platform: ej2-asp-core-mvc
control: Methods
publishingplatform: ##Platform_Name##
documentation: ug
---

# Methods in ##Platform_Name## Emoji Picker

The Emoji Picker methods run in the browser. Get the component instance from the element with `ej2_instances[0]`, and then call the method on it.

```javascript
var picker = document.getElementById('element').ej2_instances[0];
picker.show();
```

| Method | Description |
|---|---|
| `show()` | Opens the popup. |
| `hide()` | Closes the popup. |
| `toggle()` | Opens the popup when it is closed, and closes it when it is open. |
| `isOpen()` | Returns `true` when the popup is open. |
| `focusIn()` | Sets the focus to the Emoji Picker. |
| `recordRecent(item)` | Adds an item to the recently used emojis. The `item` object must have a `value` string. |
| `destroy()` | Removes the Emoji Picker and its popup from the page. |

The following example opens and closes the popup with the `show`, `hide`, and `toggle` methods.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/methods/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/methods/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Methods.cs" %}
{% include code-snippet/emoji-picker/methods/methods.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> The `recordRecent` method is shown with the recent emojis sample. See [Recently used emojis](./recent-emojis).
