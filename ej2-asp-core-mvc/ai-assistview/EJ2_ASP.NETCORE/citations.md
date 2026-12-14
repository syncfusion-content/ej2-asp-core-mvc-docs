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

The AI AssistView control can show the sources a response is based on and turn numbered references in the response text into citation markers.

## Adding sources

Pass `sources` in the details object of the `addPromptResponse` method, or set it on a prompt item. Each source has `title`, `url`, `domain`, and optionally `snippet` and `index`. The sources of a response hold the references that the response cites.

## Citation markers

When the response text contains `[n]`, the marker becomes a citation chip if a source matches it. The number `n` is the source `index`; when `index` is not set, it is the 1-based position of the source in `sources`. Hover over a chip or click it to open the source preview.

## Showing or hiding citations

The [showCitations](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowCitations) property specifies whether `[n]` references render as citation chips. The default value is `true`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/citations/sources/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Citation](images/ai-assistview-Citations.webp)

## Opening sources

Clicking a citation chip opens the sources panel, which lists every source of the response and highlights the one you clicked. Hovering over a chip shows a source card with the domain, title, snippet and a **Copy link** button. A title is a link only when the `url` of the source is a safe URL, and it opens in a new tab.

When a link in the sources panel is opened, the [confirmExternalLinks](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConfirmExternalLinks) property decides whether the user is asked to confirm before the site opens in a new tab. The default value is `true`. A link whose domain is listed in the [trustedLinkDomains](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_TrustedLinkDomains) property opens without the confirmation.

## See also

- [Events](events)
- [Methods](methods)
- [Human in the loop](human-in-the-loop)
