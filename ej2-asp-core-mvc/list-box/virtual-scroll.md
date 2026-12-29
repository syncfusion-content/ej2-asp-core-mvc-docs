---
layout: post
title: Virtualization in ##Platform_Name## ListBox | Syncfusion
description: Render large Syncfusion ##Platform_Name## ListBox datasets efficiently with enableVirtualization, loading items while scrolling.
platform: ej2-asp-core-mvc
control: Virtualization
publishingplatform: ##Platform_Name##
documentation: ug
---

# Virtualization in ##Platform_Name## ListBox

Virtualization improves the performance of the ListBox when working with large datasets. Instead of rendering all items at once, the ListBox renders only the items that are visible within the specified height and dynamically loads additional items as scrolling occurs. This approach reduces the number of DOM elements and helps maintain smooth scrolling and better responsiveness.

During initial rendering, the ListBox loads only the items required to fill the visible area. As the user scrolls, additional items are loaded on demand, while the existing list elements are reused to display new content. By recycling DOM elements internally, virtualization minimizes memory usage and improves rendering efficiency, even when the data source contains thousands of records.

Virtualization requires three settings:

1. Module injection: the `VirtualScroll` module must be available to the ListBox. The JavaScript equivalent is `ListBox.Inject(VirtualScroll)`.
2. The [`enableVirtualization`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.DropDowns.ListBox.html) property, set to `true`.
3. The [`height`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.DropDowns.ListBox.html) property. The height determines how many items are visible, and therefore how many items the ListBox renders at one time.

The following example demonstrates the ListBox with enable virtualization. The sample binds 150 employee records, and the ListBox loads them as the user scrolls.

{% if page.publishingplatform == "aspnet-core" %}

{% tabs %}
{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/listbox/virtual-scroll/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="virtualscroll.cs" %}
{% include code-snippet/listbox/virtual-scroll/virtualscroll.cs %}
{% endhighlight %}
{% endtabs %}

{% elsif page.publishingplatform == "aspnet-mvc" %}

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/listbox/virtual-scroll/razor %}
{% endhighlight %}
{% highlight c# tabtitle="virtualscroll.cs" %}
{% include code-snippet/listbox/virtual-scroll/virtualscroll.cs %}
{% endhighlight %}
{% endtabs %}

{% endif %}
