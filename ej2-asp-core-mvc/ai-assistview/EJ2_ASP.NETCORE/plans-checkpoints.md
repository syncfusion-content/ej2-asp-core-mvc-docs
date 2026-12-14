---
layout: post
title: Plans & checkpoints in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Plans, checkpoints and tool calls in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Plans, checkpoints and tool calls in ##Platform_Name## AI AssistView

The AI AssistView control shows the plan an assistant follows, checkpoints that can be restored, and the tool calls it runs. This page describes the properties, methods and events that control them.

## Enabling plans

For multi-step work, the model keeps a plan. The `planning` property turns on the plan function, and the model then keeps a plan through the built-in `update_plan` function. Set `approval` to `true` to make the assistant wait until the user approves the first plan. When `planning` is `null`, the provider's `planning` option is used.

## Plan progress

[`showPlanProgress`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowPlanProgress) (default `true`) keeps the progress of the current plan visible above the prompt input. The [`planChanged`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PlanChanged) event is raised when a plan is created, updated, approved, edited or rejected (`eventName` is `planUpdated` or `planDecision`). The host has no public method to add a plan to a response; plans come from the assistant.

## Checkpoints

Set [`showCheckpoints`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowCheckpoints) (default `false`) to show checkpoints in responses with a **Restore** action and to enable the `/rewind` command in the prompt input. A checkpoint is recorded by a tool from `context.checkpoint(label, checkpointId)` while it runs. There is no public method to add a checkpoint from the host outside a tool.

[`restoreCheckpoint`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RestoreCheckpoint) restores a checkpoint of the open conversation by id and returns a `Promise<boolean>` that is `true` when restored. The [`checkpointRestore`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CheckpointRestore) event is raised before the restore; its arguments contain `messageId`, `checkpointId`, `label` and `cancel`. Set `cancel` to keep the changes.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/checkpoints/tagHelper %}
{% endhighlight %}
{% endtabs %}

![CheckPoints](images/ai-assistview-Checkpoints.webp)

## Tool calls

[`showToolCalls`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowToolCalls) (default `true`) shows tool calls as cards in the response. [`executeTool`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ExecuteTool) runs a function of the [`tools`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Tools) property inside the running response, from `promptRequest`. A tool with `permission: 'ask'` shows an approval card; the user can approve or deny the call. The [`toolApproval`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ToolApproval) event is raised for approval decisions.

[`allowToolArgumentEditing`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowToolArgumentEditing) (default `true`) lets users edit the arguments of a tool call before approving it.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/tool-calls/tagHelper %}
{% endhighlight %}
{% endtabs %}


## Tool UI and result templates

[`registerToolUI`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RegisterToolUI) registers a `ToolUIConfig` with `toolName`, `template` and an optional `handler` called after the tool is rendered, with the container and arguments. [`toolResultTemplates`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ToolResultTemplates) customizes the rendering of tool results, keyed by `connector.tool`; the template receives `part`, `message` and `result`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/result-templates/tagHelper %}
{% endhighlight %}
{% endtabs %}


## Reviewing proposed changes

When the assistant proposes a change to a file, the response shows a diff card with the file path, the number of added and removed lines and the status of the change. The card can be switched between **Unified** and **Split** views, long runs of unchanged lines are collapsed and can be expanded, and a button copies the new version. A change that needs a decision shows **Accept** and **Reject** buttons; afterwards the card shows the status **Accepted** or **Rejected**.

The [`diffDecision`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_DiffDecision) event is raised when the user accepts or rejects a change. The `args.payload` object contains `messageId`, `diffId`, `accepted` and `path`. Apply or discard the change in your application in this event. For other approvals, see [Human in the loop](human-in-the-loop).

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/diff-review/tagHelper %}
{% endhighlight %}
{% endtabs %}

## See also

- [Agent modes and permission modes](agent-modes)
- [Human in the loop](human-in-the-loop)
- [Events](events)
- [Methods](methods)
