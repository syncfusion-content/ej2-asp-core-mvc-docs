---
layout: post
title: Telemetry in ##Platform_Name## AI AssistView | Syncfusion®
description: Show response duration and token usage in the Syncfusion ##Platform_Name## AI AssistView control with the ShowResponseMetrics property and addPromptResponse details.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Telemetry in ##Platform_Name## AI AssistView

AI AssistView can show the response metrics under each response: the response duration and the token usage. The [`showResponseMetrics`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowResponseMetrics) property controls whether these details are shown, and it is `true` by default. Set it to `false` to hide them.

## Reporting usage and timing

The values come from your application. Pass them in the `details` argument of the `addPromptResponse` method, in the `usage` and `timing` fields.

The `usage` field holds the token counts of the response:

| Field | Description |
|---|---|
| `inputTokens` | Input (prompt) tokens, including the cached ones. |
| `cachedInputTokens` | Part of `inputTokens` read from the provider's prompt cache. It is not added to `inputTokens`. |
| `outputTokens` | Tokens generated in the response. |
| `reasoningTokens` | Tokens used for reasoning by the model. |
| `toolCalls` | Number of tool calls made while generating the response. |
| `estimated` | `true` when the counts are estimates rather than values reported by the provider. |

The `timing` field holds the time of the response, in milliseconds:

| Field | Description |
|---|---|
| `durationMs` | Total time taken to generate the response. |
| `ttftMs` | Time to the first token. |
| `streamMs` | Time spent streaming the response. |
| `waitMs` | Time the response waited for the user, such as approvals, questions, plans, forms or actions. It is not included in the other values. |

The following example passes usage and timing with a response and shows them under it.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/telemetry/response-metrics/tagHelper %}
{% endhighlight %}
{% endtabs %}

## See also

- [Budgets and usage](budgets-and-usage) describes the token limits and the usage shown for a conversation.
- [Chain of Thoughts](chain-of-thoughts) describes the reasoning details of a response.
