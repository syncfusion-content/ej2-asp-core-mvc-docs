---
layout: post
title: Math equations in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Math equations in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Math equations in ##Platform_Name## AI AssistView

The AI AssistView control renders LaTeX in responses as math equations using KaTeX.

## Supported syntax

Inline math is written as `\(...\)` or `$...$`; the `$...$` form follows a currency-safe rule so that amounts such as prices are not treated as math. Block math is written between `$$` lines or between `\[` and `\]` lines. While a block is still streaming, a typesetting placeholder is shown until the block is complete.

## Loading KaTeX

The [libraryLoaders](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_LibraryLoaders) property specifies how KaTeX is loaded. Set `libraryLoaders.katex` to a function that returns a promise resolving to KaTeX. The default value is `null`, in which case KaTeX is loaded by AMD `require` or taken from the global. The sample loads KaTeX from a CDN in the loader. If the library fails to load, the `assistEvent` event reports a `renderError` with the library name.

If KaTeX cannot be loaded, the TeX stays readable as code and a note explains that it is not typeset.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/math-equations/katex/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Math Equation](images/ai-assistview-math-equation.webp)

## See also

- [Mermaid diagrams](mermaid-diagrams)
- [Events](events)
