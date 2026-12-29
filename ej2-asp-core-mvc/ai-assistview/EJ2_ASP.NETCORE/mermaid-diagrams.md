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

The AI AssistView control renders Mermaid code in responses as diagrams.

## Rendering diagrams

A fenced code block with the `mermaid` language in a response is rendered as a diagram. Diagram source that fails to render is retried once after a repair of common label syntax errors; when rendering still fails, the raw code stays visible.

## Loading Mermaid

The [libraryLoaders](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_LibraryLoaders) property specifies how Mermaid is loaded. Set `libraryLoaders.mermaid` to a function that returns a promise resolving to Mermaid. The default value is `null`, in which case Mermaid is loaded by AMD `require` or taken from the global. The sample loads Mermaid from a CDN in the loader.

Mermaid is loaded when the first diagram is shown and runs in Mermaid's strict security level. If Mermaid cannot be loaded, the diagram source is shown with a notice and the `renderError` runtime event is reported through the [assistEvent](events#assistevent) event with the library name.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/mermaid-diagrams/mermaid/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Mermaid Diagram](images/ai-assistview-mermaid.webp)

## Supported diagram types

A diagram is written as a fenced code block in the response, with `mermaid` as the language. A `%%` comment line may appear before the diagram keyword. The AI AssistView control does not restrict the diagram type. The source is passed to the loaded Mermaid library, so the diagram types supported by that Mermaid version are rendered.

The following table lists common diagram types and the source keyword that starts each one.

| Diagram type | Source keyword |
|---|---|
| Flowchart | `flowchart` or `graph` |
| Sequence diagram | `sequenceDiagram` |
| Class diagram | `classDiagram` |
| State diagram | `stateDiagram-v2` |
| Entity-relationship diagram | `erDiagram` |
| XY chart | `xychart-beta` |
| Gantt chart | `gantt` |
| Pie chart | `pie` |
| User journey | `journey` |
| Mind map | `mindmap` |
| Timeline | `timeline` |
| Git graph | `gitGraph` |
| Quadrant chart | `quadrantChart` |
| Sankey diagram | `sankey-beta` |
| Block diagram | `block-beta` |

A diagram type that is not supported by the loaded Mermaid version fails to render and is handled as described in [Rendering diagrams](#rendering-diagrams).

## Diagram cards

A Mermaid block in a response is shown as a diagram card. The card header has the following actions:

| Action | Description |
|---|---|
| Diagram | Shows the rendered diagram. |
| Code | Shows the Mermaid source. |
| Copy diagram source | Copies the Mermaid source. |
| Open diagram in canvas | Opens the diagram in the canvas. |

While the response is being written, the card shows a progress message instead of the actions. When Mermaid cannot render the diagram or cannot be loaded, the card shows the source with a notice.

## See also

- [Math equations](math-equations)
- [Events](events)
