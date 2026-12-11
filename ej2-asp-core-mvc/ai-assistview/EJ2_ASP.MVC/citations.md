---
layout: post
title: Sources and citations in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Sources and citations in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Sources and citations in ##Platform_Name## AI AssistView

The ##Platform_Name## AI AssistView control can show the sources a response is based on and turn numbered references in the response text into citation markers.

## Adding sources

Pass `Sources` in the details object of the `AddPromptResponse` method, or set it on a prompt item. Each source has `Title`, `Url`, `Domain`, and optionally `Snippet` and `Index`.

## Citation markers

When the response text contains `[n]`, the marker becomes a citation chip if a source matches it. The number `n` is the source `Index`; when `Index` is not set, it is the 1-based position of the source in `Sources`. Hover over a chip or click it to open the source preview.

## Showing or hiding citations

The [ShowCitations](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowCitations) property specifies whether `[n]` references render as citation chips. The default value is `true`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/citations/sources/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## See also

- [Events](events)
- [Methods](methods)
- [Human in the loop](human-in-the-loop)
