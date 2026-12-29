---
layout: post
title: Permission Modes in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about permission modes, tool approval and clarifying questions in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Permission Modes in ##Platform_Name## AI AssistView

Permission modes let the user stay in control while the assistant acts. The assistant can ask the user for input, and users decide when a tool may run, whether they can change the arguments of a tool call before it runs, and how much the assistant may do without asking.

## Permission mode

Set [`enablePermissionMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnablePermissionMode) (default `false`) to show the permission mode button at the right end of the disclaimer row. The menu offers `Manual` (runs read actions, asks before write and destructive actions), `Auto` (runs read and write actions, asks before destructive actions) and `Bypass` (runs read, write and destructive actions without asking). The initial mode is `Manual`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/permission-mode/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Tool approval

When a response requests approval for a tool call, an approval card shows the proposed action. The [`toolApproval`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ToolApproval) event fires after the user decides; `args.eventName` is `toolApproval` and `args.payload` carries `toolName`, `server`, `toolCallId`, `decision` (`allow once`, `always allow` or `denied`), `edited`, `args` and `reason`. The [permission mode](#permission-mode) decides when approval is requested.

### Editing tool arguments

The [`allowToolArgumentEditing`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowToolArgumentEditing) property (default `true`) lets the user edit the arguments of a tool call before approving it. The approved `args` are sent back to the running response.

## Clarifying questions

The [`askUser`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AskUser) property lets the model ask the user a clarifying question; when it is `null` (default) the provider option `askUser` is used. The [`questionAnswered`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_QuestionAnswered) event fires when the user answers or skips a question, with `questionId`, `selected`, `labels`, `text` and `skipped` in `args.payload`.

## See also

- [Agent and Model Settings](agent-and-model-settings)
- [Checkpoints](checkpoints)
- [Generative UI](generative-ui)
- [Events](events)
- [Methods](methods)
