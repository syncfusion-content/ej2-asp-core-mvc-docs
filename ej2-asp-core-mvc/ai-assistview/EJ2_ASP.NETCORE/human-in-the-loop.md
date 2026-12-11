---
layout: post
title: Human-in-the-loop approval in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Human-in-the-loop approval in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Human-in-the-loop approval in ##Platform_Name## AI AssistView

In the ##Platform_Name## AI AssistView, human-in-the-loop approval lets the user stay in control of what the assistant does. The assistant can propose an action, ask a clarifying question or show a card, and the view raises events with the user's decision.

## Approve a proposed action

When a response requests approval for a tool call, an approval card shows the proposed action. The [`toolApproval`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ToolApproval) event fires after the user decides; `args.eventName` is `toolApproval` and `args.payload` carries `toolName`, `server`, `toolCallId`, `decision` (`allow once`, `always allow` or `denied`), `edited`, `args` and `reason`. The permission modes that decide when approval is requested are described in [Agent modes](./agent-modes).

## Edit arguments before approval

The [`allowToolArgumentEditing`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowToolArgumentEditing) property (default `true`) lets the user edit the arguments of a tool call before approving it. The approved `args` are sent back to the running response.

## Clarifying questions

The [`askUser`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AskUser) property lets the model ask the user a clarifying question; when it is `null` (default) the provider option `askUser` is used. The [`questionAnswered`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_QuestionAnswered) event fires when the user answers or skips a question, with `questionId`, `selected`, `labels`, `text` and `skipped` in `args.payload`.

## Proposed changes and generated interfaces

The [`diffDecision`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_DiffDecision) event fires when the user accepts or rejects a proposed change (`messageId`, `diffId`, `accepted`, `path`). The [`uiAction`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_UiAction) event fires when the user chooses an action of a generated card or form; `args.messageId`, `args.uiId`, `args.type`, `args.actionId` and `args.values` describe the choice, and setting `args.cancel` to `true` keeps the action from being sent to the assistant.

## Custom generated interface renderers

The [`uiTemplates`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_UiTemplates) property renders generated interfaces of your own types, keyed by the interface type. Buttons in the template with `data-assist-action="ui-action"` and `data-action="<id>"` answer the interface.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/human-in-the-loop/approval/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## See also

- [Agent modes](./agent-modes)
- [Plans, checkpoints and tool calls](./plans-checkpoints)
- [Generative UI](./generative-ui)
- [Templates](./templates)
- [Events](./events)
- [Methods](./methods)
- [Assist view](./assist-view)
