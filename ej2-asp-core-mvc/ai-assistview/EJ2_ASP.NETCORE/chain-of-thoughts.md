---
layout: post
title: Chain of Thoughts in ##Platform_Name## AI AssistView | Syncfusion®
description: Show the reasoning of the model above each answer in the Syncfusion ##Platform_Name## AI AssistView control with the ShowReasoning property and the reasoning details of each response.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Chain of Thoughts in ##Platform_Name## AI AssistView

Reasoning models think through a question before they answer. The AI AssistView can show a summary of that reasoning above the answer, so users can follow how the answer was reached.

## Showing reasoning

The [`showReasoning`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowReasoning) property specifies whether the reasoning summary of the model is shown above the answer. It is `true` by default.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/chain-of-thoughts/reasoning/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Providing reasoning

Pass the reasoning of a response in the `details` argument of the `addPromptResponse` method. The `reasoning` field holds the reasoning summary as Markdown. The `reasoningDurationMs` field holds how long the model reasoned, in milliseconds. When `reasoningDurationMs` is not set, the reasoning reads "Thought".

The [`reasoningEffort`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ReasoningEffort) property sets how much effort reasoning models spend: `minimal`, `low`, `medium` or `high`.

## Showing tool calls

Tool calls, such as web search or function calls, are shown as cards in the response when the [`showToolCalls`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowToolCalls) property is `true`, which is the default. Use it together with `showReasoning` to show both the reasoning and the actions that led to the answer.

## Tool UI and result templates

[`registerToolUI`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RegisterToolUI) registers a `ToolUIConfig` with `toolName`, `template` and an optional `handler` called after the tool is rendered, with the container and arguments. [`toolResultTemplates`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ToolResultTemplates) customizes the rendering of tool results, keyed by `connector.tool`; the template receives `part`, `message` and `result`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/result-templates/tagHelper %}
{% endhighlight %}
{% endtabs %}

## See also

- [Assist view](assist-view) describes the other response settings.
- [Agent and model settings](agent-and-model-settings) describes the model capability settings.
- [Telemetry](telemetry) describes the duration and token usage shown under each response.
