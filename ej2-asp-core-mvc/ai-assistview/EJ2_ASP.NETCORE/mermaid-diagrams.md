---
layout: post
title: Mermaid diagrams in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Mermaid diagrams in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Mermaid diagrams in ##Platform_Name## AI AssistView

The ##Platform_Name## AI AssistView control renders Mermaid code in responses as diagrams.

## Rendering diagrams

A fenced code block with the `mermaid` language in a response is rendered as a diagram. Diagram source that fails to render is retried once after a repair of common label syntax errors; when rendering still fails, the raw code stays visible.

## Loading Mermaid

The [libraryLoaders](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_LibraryLoaders) property specifies how Mermaid is loaded. Set `libraryLoaders.mermaid` to a function that returns a promise resolving to Mermaid. The default value is `null`, in which case Mermaid is loaded by AMD `require` or taken from the global. The sample loads Mermaid from a CDN in the loader.

If Mermaid cannot be loaded, the diagram source is shown with a notice.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/mermaid-diagrams/mermaid/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## See also

- [Math equations](math-equations)
- [Events](events)
