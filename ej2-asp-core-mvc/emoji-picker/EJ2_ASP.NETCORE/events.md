---
layout: post
title: Events in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn about the events of the Syncfusion ##Platform_Name## Emoji Picker, such as select, search, beforeOpen, and beforeClose, and how to handle them.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Events in ##Platform_Name## Emoji Picker

This section describes the events that are triggered by the Emoji Picker.

| Name | Arguments | Description |
|---|---|---|
| `created` | `Event` | Triggers when the Emoji Picker is rendered. |
| `beforeOpen` | `EmojiPickerBeforeOpenCloseEventArgs` | Triggers before the popup opens. Set `cancel` to `true` to prevent it from opening. |
| `open` | `EmojiPickerOpenCloseEventArgs` | Triggers after the popup opens. |
| `beforeClose` | `EmojiPickerBeforeOpenCloseEventArgs` | Triggers before the popup closes. Set `cancel` to `true` to prevent it from closing. |
| `close` | `EmojiPickerOpenCloseEventArgs` | Triggers after the popup closes. |
| `select` | `EmojiSelectEventArgs` | Triggers when an item is selected. Set `cancel` to `true` to keep the popup open and not add the item to the recent emojis. |
| `search` | `EmojiSearchEventArgs` | Triggers when the search text changes. |
| `destroyed` | `Event` | Triggers when the Emoji Picker is destroyed. |

## Event arguments

**EmojiSelectEventArgs**

| Name | Type | Description |
|---|---|---|
| `item` | `EmojiPickerItemModel` | The selected item. |
| `element` | `HTMLElement` | The element of the selected item. |
| `source` | `'Category'` \| `'Recent'` \| `'Search'` | Where the item was selected: a category, the recent emojis, or the search results. |
| `event` | `Event` | The event that selected the item. |
| `cancel` | `boolean` | Set to `true` to cancel the selection. |

**EmojiPickerBeforeOpenCloseEventArgs**

| Name | Type | Description |
|---|---|---|
| `element` | `HTMLElement` | The popup element. |
| `event` | `Event` | The event that opens or closes the popup. |
| `cancel` | `boolean` | Set to `true` to cancel the action. |

**EmojiPickerOpenCloseEventArgs**

| Name | Type | Description |
|---|---|---|
| `element` | `HTMLElement` | The popup element. |

**EmojiSearchEventArgs**

| Name | Type | Description |
|---|---|---|
| `query` | `string` | The search text. |
| `items` | `EmojiPickerItemModel[]` | The items that match the search text. |

The event handlers are JavaScript functions. Set the name of the function to the event property of the Emoji Picker.

The following example shows how to handle the events of the Emoji Picker.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/events/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="Events.cs" %}
{% include code-snippet/emoji-picker/events/events.cs %}
{% endhighlight %}
{% endtabs %}
