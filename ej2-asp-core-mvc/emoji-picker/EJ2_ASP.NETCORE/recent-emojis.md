---
layout: post
title: Recently used emojis in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how the Syncfusion ##Platform_Name## Emoji Picker shows recently used emojis and how to keep them across page loads with persistence.
platform: ej2-asp-core-mvc
control: Emoji Picker
publishingplatform: ##Platform_Name##
documentation: ug
---

# Recently used emojis in ##Platform_Name## Emoji Picker

The Emoji Picker keeps track of the items that you select and shows them as the first category, **Recently Used**. This gives quick access to the emojis that are used most often.

## Show recent emojis

The recent category is shown by default and is controlled by the `showRecent` property. The category appears after the first item is selected. It contains up to 16 items, with the most recently selected item first. Selecting an item that is already in the list moves it to the top.

To hide the recent category, set the `showRecent` property to `false`.

## Keep recent emojis across page loads

The recent items are kept for each instance of the Emoji Picker. By default, they are lost when the page is reloaded. To keep them in the local storage of the browser, set the `enablePersistence` property to `true`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/recent-emojis/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="RecentEmojis.cs" %}
{% include code-snippet/emoji-picker/recent-emojis/recentemojis.cs %}
{% endhighlight %}
{% endtabs %}

> The recent items are stored with the `id` of the Emoji Picker element. Set a unique and fixed `id` for each Emoji Picker that uses persistence.

## Add an item to the recent emojis

To add an item to the recent category from code, call the `recordRecent` method with the item. This is useful when the item is inserted by another action, such as an emoji shortcut typed in a text box.
