---
layout: post
title: Events in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Events in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Events in ##Platform_Name## AI AssistView

This section describes the AI AssistView events that will be triggered when appropriate actions are performed. The following events are available in the AI AssistView control.

## created

The AI AssistView control triggers the [created](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Created) event when the control rendering is completed.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/created/tagHelper %}
{% endhighlight %}
{% endtabs %}

## promptRequest

The [promptRequest](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptRequest) event is triggered when the prompt request is made in the AI AssistView control.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/promptRequest/tagHelper %}
{% endhighlight %}
{% endtabs %}

## promptChanged

The [promptChanged](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptChanged) event is triggered when the prompt text is changed in the AI AssistView control.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/promptChanged/tagHelper %}
{% endhighlight %}
{% endtabs %}

## beforeAttachmentUpload

The [BeforeAttachmentUpload](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_BeforeAttachmentUpload) event is triggered before the attached files upload begins in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/before-attachment/tagHelper %}
{% endhighlight %}
{% endtabs %}

## attachmentUploadSuccess

The [AttachmentUploadSuccess](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AttachmentUploadSuccess) event is triggered when the attached file is successfully uploaded in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/attachment-success/tagHelper %}
{% endhighlight %}
{% endtabs %}

## attachmentUploadFailure

The [AttachmentUploadFailure](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AttachmentUploadFailure) event is triggered when the attached file upload fails in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/attachment-failure/tagHelper %}
{% endhighlight %}
{% endtabs %}

## attachmentRemoved

The [AttachmentRemoved](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AttachmentRemoved) event is triggered when an attached file is removed in the AI AssistView.  

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/attachment-remove/tagHelper %}
{% endhighlight %}
{% endtabs %}

## attachmentRemoving

The [attachmentRemoving](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AttachmentRemoving) event is triggered when an attached file is being removed in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/attachmentRemoving/tagHelper %}
{% endhighlight %}
{% endtabs %}

## attachmentClick
The `attachmentClick` event is triggered when an attached file is clicked in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/attachmentClick/tagHelper %}
{% endhighlight %}
{% endtabs %}

## stopRespondingClick

The [stopRespondingClick](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StopRespondingClick) event fires when the user stops a response that is being generated; `args.prompt` holds the prompt text and `args.event` the underlying event.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/stopRespondingClick/tagHelper %}
{% endhighlight %}
{% endtabs %}

## messageSend

The [messageSend](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MessageSend) event fires when the user sends a message; `args.text` holds the prompt text, and `args.mentions`, `args.tools`, `args.attachedFiles` and `args.mode` describe the mentions, tools, attachments and mode sent with it.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/messageSend/tagHelper %}
{% endhighlight %}
{% endtabs %}

## responseStart

The [responseStart](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseStart) event fires when a response starts; `args.messageId` is the id of the assistant message and `args.conversationId` the conversation it belongs to.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/responseStart/tagHelper %}
{% endhighlight %}
{% endtabs %}

## responseComplete

The [responseComplete](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseComplete) event fires when a response completes; `args.messageId` is the id of the assistant message and `args.conversationId` the conversation it belongs to.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/responseComplete/tagHelper %}
{% endhighlight %}
{% endtabs %}

## responseError

The [responseError](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseError) event fires when a response fails; `args.messageId` is the id of the failed assistant message and `args.conversationId` the conversation it belongs to.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/responseError/tagHelper %}
{% endhighlight %}
{% endtabs %}

## modelChange

The [modelChange](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ModelChange) event fires when the model changes; `args.eventName` is the runtime event name and `args.payload` carries its details.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/modelChange/tagHelper %}
{% endhighlight %}
{% endtabs %}

## messageQueued

The [messageQueued](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MessageQueued) event fires when a message is queued while a response is running; `args.payload` carries `queueId`, `text` and `position`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/messageQueued/tagHelper %}
{% endhighlight %}
{% endtabs %}

## steerRequest

The [steerRequest](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SteerRequest) event fires when the user sends a message to the running response (only when you handle it with your own backend, otherwise the message is queued); `args.text` is the message and `args.messageId` the running assistant message.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/steerRequest/tagHelper %}
{% endhighlight %}
{% endtabs %}

## budgetExceeded

The [budgetExceeded](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_BudgetExceeded) event fires when a token or cost limit is reached; `args.payload` carries `scope` (`response` or `conversation`), `kind`, `used` and `limit`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/budgetExceeded/tagHelper %}
{% endhighlight %}
{% endtabs %}

## voiceModeChange

The [voiceModeChange](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_VoiceModeChange) event fires when voice mode starts or ends; `args.payload.active` tells whether voice mode is active.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/voiceModeChange/tagHelper %}
{% endhighlight %}
{% endtabs %}

## customConnectorAdd

The [customConnectorAdd](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CustomConnectorAdd) event fires when the user adds a remote MCP server (`allowCustomConnectors`) and the provider has no `connect` method; `args.connectorName` and `args.url` hold what the user entered, `args.status` sets the listed status and `args.cancel` cancels the addition.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/customConnectorAdd/tagHelper %}
{% endhighlight %}
{% endtabs %}

## assistEvent

The [assistEvent](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AssistEvent) event fires for every runtime event; `args.eventName` is the runtime event name and `args.payload` carries its details.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/events/assistEvent/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Events of the new features

The following events belong to the new features and are described on their feature pages. The `mentionSelect` event is already covered above and is not repeated here.

- `viewChange`: [Split view](conversation-history/split-view)
- `conversationForked`: [Conversation history](conversation-history) and [Split view](conversation-history/split-view)
- `conversationChanged`: [Conversation history](conversation-history)
- `conversationSave`: [Conversation history](conversation-history)
- `conversationsCleared`: [Conversation history](conversation-history)
- `agentModeChange`: [Agent modes](agent-modes)
- `planChanged`: [Plans and checkpoints](plans-checkpoints)
- `checkpointRestore`: [Plans and checkpoints](plans-checkpoints)
- `toolApproval`: [Human in the loop](human-in-the-loop)
- `diffDecision`: [Human in the loop](human-in-the-loop)
- `uiAction`: [Human in the loop](human-in-the-loop)
- `questionAnswered`: [Human in the loop](human-in-the-loop)
- `agentActivity`: [Multi-agent activity](multi-agent-activity)
- `responseFeedback`: [Response feedback](response-feedback)
