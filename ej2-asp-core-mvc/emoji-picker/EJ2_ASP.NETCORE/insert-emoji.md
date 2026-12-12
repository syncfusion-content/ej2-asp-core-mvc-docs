---
layout: post
title: Insert an emoji into a text area in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to insert the emoji selected in the Syncfusion ##Platform_Name## Emoji Picker at the caret position of a text area.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Insert an emoji into a text area in ##Platform_Name## Emoji Picker

The Emoji Picker does not insert the selected item by itself. Your application decides where the item goes, using the `select` event. This section shows how to insert the selected emoji at the caret position of a text area.

1. Store the caret position when the text area loses the focus, because the focus moves to the popup when it opens.
2. In the `select` event, insert `args.item.value` at the stored position with the `setRangeText` method of the text area.
3. Set the `focusOnClose` property to `false`, and move the focus back to the text area in the `close` event, so the user can continue typing.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/insert-emoji/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="InsertEmoji.cs" %}
{% include code-snippet/emoji-picker/insert-emoji/insertemoji.cs %}
{% endhighlight %}
{% endtabs %}

> For a `contenteditable` element, store the selection `Range` instead of the caret position, and insert a text node with the emoji into the range.
