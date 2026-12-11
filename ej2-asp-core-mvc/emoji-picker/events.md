---
layout: post
title: Events in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn about the events of the Syncfusion ##Platform_Name## Emoji Picker, such as Select, Search, BeforeOpen, and BeforeClose, and how to handle them.
platform: ej2-asp-core-mvc
control: Events
publishingplatform: ##Platform_Name##
documentation: ug
---

# Events in ##Platform_Name## Emoji Picker

This section describes the events that the Emoji Picker triggers. Assign the name of a JavaScript function to an event setting. In the tag helper, use the attribute, such as `select="onSelect"`. In the HTML helper, call the builder method, such as `.Select("onSelect")`.

| Name | Arguments | Description |
|---|---|---|
| `Created` | `Event` | Triggers when the Emoji Picker is rendered. |
| `BeforeOpen` | `EmojiPickerBeforeOpenCloseEventArgs` | Triggers before the popup opens. Set `cancel` to `true` to prevent it from opening. |
| `Open` | `EmojiPickerOpenCloseEventArgs` | Triggers after the popup opens. |
| `BeforeClose` | `EmojiPickerBeforeOpenCloseEventArgs` | Triggers before the popup closes. Set `cancel` to `true` to prevent it from closing. |
| `Close` | `EmojiPickerOpenCloseEventArgs` | Triggers after the popup closes. |
| `Select` | `EmojiSelectEventArgs` | Triggers when an item is selected. Set `cancel` to `true` to keep the popup open and not add the item to the recent emojis. |
| `Search` | `EmojiSearchEventArgs` | Triggers when the search text changes. |
| `Destroyed` | `Event` | Triggers when the Emoji Picker is destroyed. |

## Event arguments

**EmojiSelectEventArgs**

| Name | Type | Description |
|---|---|---|
| `item` | `EmojiPickerItemModel` | The selected item. Use `item.value` and `item.name`. |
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

The following example logs the events of the Emoji Picker. The Destroy button removes the control, which triggers the `Destroyed` event.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/events/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/events/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Events.cs" %}
{% include code-snippet/emoji-picker/events/events.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}
