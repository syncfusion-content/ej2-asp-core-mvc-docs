---
layout: post
title: Checkpoints in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about checkpoints and proposed change review in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Checkpoints in ##Platform_Name## AI AssistView

Checkpoints let users go back to an earlier state of a conversation, and the diff card lets them review the changes the assistant proposes.

## Showing checkpoints

Set [`showCheckpoints`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowCheckpoints) (default `false`) to show checkpoints in responses with a **Restore** action and to enable the `/rewind` command in the prompt input. A checkpoint is recorded by a tool from `context.checkpoint(label, checkpointId)` while it runs. There is no public method to add a checkpoint from the host outside a tool.

[`restoreCheckpoint`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RestoreCheckpoint) restores a checkpoint of the open conversation by id and returns a `Promise<boolean>` that is `true` when restored. The [`checkpointRestore`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CheckpointRestore) event is raised before the restore; its arguments contain `messageId`, `checkpointId`, `label` and `cancel`. Set `cancel` to keep the changes.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/checkpoints/tagHelper %}
{% endhighlight %}
{% endtabs %}

![CheckPoints](images/ai-assistview-Checkpoints.webp)

## Reviewing proposed changes

When the assistant proposes a change to a file, the response shows a diff card with the file path, the number of added and removed lines and the status of the change. The card can be switched between **Unified** and **Split** views, long runs of unchanged lines are collapsed and can be expanded, and a button copies the new version. A change that needs a decision shows **Accept** and **Reject** buttons; afterwards the card shows the status **Accepted** or **Rejected**.

The [`diffDecision`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_DiffDecision) event is raised when the user accepts or rejects a change. The `args.payload` object contains `messageId`, `diffId`, `accepted` and `path`. Apply or discard the change in your application in this event. For tool approvals, see [Permission modes](permission-modes).

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/plans-checkpoints/diff-review/tagHelper %}
{% endhighlight %}
{% endtabs %}

## See also

- [Agent and Model Settings](agent-and-model-settings)
- [Permission modes](permission-modes)
- [Events](events)
- [Methods](methods)
