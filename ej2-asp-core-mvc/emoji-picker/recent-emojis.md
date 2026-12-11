---
layout: post
title: Recently used emojis in ##Platform_Name## Emoji Picker | Syncfusion
description: Learn how the Syncfusion ##Platform_Name## Emoji Picker shows recently used emojis and how to keep them across page loads with persistence.
platform: ej2-asp-core-mvc
control: Recently Used Emojis
publishingplatform: ##Platform_Name##
documentation: ug
---

# Recently used emojis in ##Platform_Name## Emoji Picker

The Emoji Picker keeps track of the items that the user selects and shows them in the first category, **Recently Used**. The category gives quick access to the emojis that are used most often.

## Show recent emojis

The recent category is shown by default. Set `ShowRecent` (`showRecent` in the tag helper) to control it. The category appears after the first item is selected. It holds up to 16 items, with the most recently selected item first. Selecting an item that is already in the list moves it to the top.

To hide the recent category, set `ShowRecent` to `false`.

## Keep recent emojis across page loads

Each Emoji Picker instance keeps its own recent items. By default, they are lost when the page is reloaded. To keep them in the local storage of the browser, set `EnablePersistence` to `true`.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/emoji-picker/recent-emojis/tagHelper %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/emoji-picker/recent-emojis/razor %}
{% endhighlight %}
{% highlight c# tabtitle="RecentEmojis.cs" %}
{% include code-snippet/emoji-picker/recent-emojis/recent-emojis.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}

N> The recent items are stored with the `id` of the Emoji Picker element. Set a unique and fixed `id` for each Emoji Picker that uses persistence.

## Add an item to the recent emojis

To add an item to the recent category from code, call the client-side `recordRecent` method with the item. Pass an object with a `value` string. Use this method when the emoji is inserted by another action, such as an emoji shortcut typed in a text box. The sample above calls the method from a button.

## See also

* [Methods](./methods)
* [Category navigation](./category-navigation)
