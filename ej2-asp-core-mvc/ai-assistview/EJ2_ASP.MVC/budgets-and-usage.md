---
layout: post
title: Budgets and usage in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Budgets and usage in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Budgets and usage in ##Platform_Name## AI AssistView

Budgets set limits on the tokens and cost the assistant can use. They protect your application from long or expensive responses, and users see a warning before a limit is reached. Usage shows how many tokens and how much cost a conversation has used so far.

## Setting limits

[`BudgetSettings`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_BudgetSettings) sets the limits. A limit of `0` is not enforced.

| Option | Default | Description |
|---|---|---|
| [`BudgetSettings.MaxResponseTokens`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_MaxResponseTokens) | `0` | Output plus reasoning tokens of one response. The response stops when it reaches this value. |
| [`BudgetSettings.MaxResponseCost`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_MaxResponseCost) | `0` | Cost of one response. The response stops when it reaches this value. |
| [`BudgetSettings.MaxConversationTokens`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_MaxConversationTokens) | `0` | Tokens of a conversation. Sending is blocked when it reaches this value. |
| [`BudgetSettings.MaxConversationCost`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_MaxConversationCost) | `0` | Cost of a conversation. Sending is blocked when it reaches this value. |
| [`BudgetSettings.WarnAt`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_WarnAt) | `0.8` | Share (0 to 1) of a limit at which a warning is shown. |
| [`BudgetSettings.Currency`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.BudgetSettings.html#Syncfusion_EJ2_InteractiveChat_BudgetSettings_Currency) | `$` | Currency symbol shown with costs. |

Costs need the `pricing` field on the models set in the [`Models`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Models) property.

## Tracking budget events

The [`BudgetExceeded`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_BudgetExceeded) event is raised when a token or cost limit is reached. The `payload` of the event arguments has `scope` (`response` or `conversation`), `kind`, `used` and `limit`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/budgets-and-usage/budget-settings/razor %}
{% endhighlight %}
{% endtabs %}




## Reading conversation usage

The `{getConversationUsage}` method returns the usage of the open conversation as `inputTokens`, `outputTokens`, `totalTokens`, `cost` and `responses`. `cost` is `null` when a model of the conversation has no pricing.

## Showing response metrics

[`ShowResponseMetrics`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowResponseMetrics) shows the duration and token usage under each response.

## Reporting usage and timing

When your own backend answers, pass `usage` and `timing` in the `details` argument of `{addPromptResponse}` so the control can show metrics and count them in the conversation usage. `usage` has `inputTokens`, `cachedInputTokens`, `outputTokens` and `reasoningTokens`, and optionally `toolCalls` and `estimated`. `timing` has `durationMs`, `ttftMs` and `streamMs`, and optionally `waitMs`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/budgets-and-usage/usage/razor %}
{% endhighlight %}
{% endtabs %}


## See also

- [Agent and model settings](agent-and-model-settings)
- [Methods](methods)
- [Events](events)
