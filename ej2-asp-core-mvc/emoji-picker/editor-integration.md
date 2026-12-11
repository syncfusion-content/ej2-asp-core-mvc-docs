---
layout: post
title: Insert an emoji into a text area in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how to insert the emoji selected in the Syncfusion ##Platform_Name## Emoji Picker at the caret position of a text area.
platform: ej2-asp-core-mvc
control: Editor Integration
publishingplatform: ##Platform_Name##
documentation: ug
---

# Insert an emoji into a text area in ##Platform_Name## Emoji Picker

The Emoji Picker does not insert the selected item by itself. Your application decides where the item goes, in the `Select` event. This section shows how to insert the selected emoji at the caret position of a text area.

1. Store the caret position when the text area loses the focus, because the focus moves to the popup when it opens.
2. In the `Select` event, insert `args.item.value` at the stored position with the `setRangeText` method of the text area.
3. Set `FocusOnClose` to `false`, and move the focus back to the text area in the `Close` event, so the user can continue typing.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/editor-integration/insert-emoji/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/editor-integration/insert-emoji/razor %}
{% endhighlight %}
{% highlight c# tabtitle="InsertEmoji.cs" %}
{% include code-snippet/emoji-picker/editor-integration/insert-emoji/insert-emoji.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> For a `contenteditable` element, store the selection `Range` instead of the caret position. Then insert a text node that contains the emoji into the range.
