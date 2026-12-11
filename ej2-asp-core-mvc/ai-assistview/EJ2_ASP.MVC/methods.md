---
layout: post
title: Methods in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Methods in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Methods in ##Platform_Name## AI AssistView

## Adding prompt response

You can use the `addPromptResponse` public method to add the prompts and responses to the AI AssistView. You can add the it either as a `string` or `object` collection.

### Adding responses as string.

You can add string response, by passing it as argument for the `addPromptResponse('Response')` method which adds as the response of last added prompt.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/response-string/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ResponseString.cs" %}
{% include code-snippet/ai-assistview/methods/response-string/response-string.cs %}
{% endhighlight %}
{% endtabs %}

![ResponseString](images/response-string.png)

### Adding responses as object.

You can add object response, by passing the prompt and response as a collection as argument for the `addPromptResponse({prompt: 'Prompt text', response: 'Response text'})` method which adds as a new prompt and response in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/response-object/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ResponseObject.cs" %}
{% include code-snippet/ai-assistview/methods/response-object/response-object.cs %}
{% endhighlight %}
{% endtabs %}

![ResponseObject](images/response-object.png)

## Executing prompt

You can use the `executePrompt` method to execute the prompts dynamically in the AI AssistView. It accepts prompts as string values, which triggers the `promptRequest` event and performs the callback actions.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/execute-prompt/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ExecutePrompt.cs" %}
{% include code-snippet/ai-assistview/methods/execute-prompt/execute-prompt.cs %}
{% endhighlight %}
{% endtabs %}

![ExecutePrompt](images/execute-prompt.png)

## stopResponse

The [stopResponse](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StopResponse) method stops the running response.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/stopResponse/razor %}
{% endhighlight %}
{% highlight c# tabtitle="StopResponse.cs" %}
{% include code-snippet/ai-assistview/methods/stopResponse/stopResponse.cs %}
{% endhighlight %}
{% endtabs %}

## regenerateResponse

The [regenerateResponse](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RegenerateResponse) method regenerates a response; without a `messageId` argument the latest response is regenerated.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/regenerateResponse/razor %}
{% endhighlight %}
{% highlight c# tabtitle="RegenerateResponse.cs" %}
{% include code-snippet/ai-assistview/methods/regenerateResponse/regenerateResponse.cs %}
{% endhighlight %}
{% endtabs %}

## failResponse

The [failResponse](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_FailResponse) method fails the running response with the user-facing `message` passed as argument.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/failResponse/razor %}
{% endhighlight %}
{% highlight c# tabtitle="FailResponse.cs" %}
{% include code-snippet/ai-assistview/methods/failResponse/failResponse.cs %}
{% endhighlight %}
{% endtabs %}

## addResponseFile

The [addResponseFile](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AddResponseFile) method adds a generated file (`name`, `size` and `url`) to the running response.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/addResponseFile/razor %}
{% endhighlight %}
{% highlight c# tabtitle="AddResponseFile.cs" %}
{% include code-snippet/ai-assistview/methods/addResponseFile/addResponseFile.cs %}
{% endhighlight %}
{% endtabs %}

## setPromptText

The [setPromptText](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SetPromptText) method sets the text of the prompt input.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/setPromptText/razor %}
{% endhighlight %}
{% highlight c# tabtitle="SetPromptText.cs" %}
{% include code-snippet/ai-assistview/methods/setPromptText/setPromptText.cs %}
{% endhighlight %}
{% endtabs %}

## focusPromptInput

The [focusPromptInput](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_FocusPromptInput) method moves the focus to the prompt input.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/focusPromptInput/razor %}
{% endhighlight %}
{% highlight c# tabtitle="FocusPromptInput.cs" %}
{% include code-snippet/ai-assistview/methods/focusPromptInput/focusPromptInput.cs %}
{% endhighlight %}
{% endtabs %}

## addAttachments

The [addAttachments](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AddAttachments) method attaches files (`File[]` or `FileList`) to the next prompt; it is ignored when `enableAttachments` is false.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/addAttachments/razor %}
{% endhighlight %}
{% highlight c# tabtitle="AddAttachments.cs" %}
{% include code-snippet/ai-assistview/methods/addAttachments/addAttachments.cs %}
{% endhighlight %}
{% endtabs %}

## setOnline

The [setOnline](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SetOnline) method sets the connection state (`online: boolean`) when your application detects it itself. Prompts written while offline are sent in order when the view is back online.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/setOnline/razor %}
{% endhighlight %}
{% highlight c# tabtitle="SetOnline.cs" %}
{% include code-snippet/ai-assistview/methods/setOnline/setOnline.cs %}
{% endhighlight %}
{% endtabs %}

## getMessages

The [getMessages](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_GetMessages) method returns the messages on the active path as `{ id, role, content, status, model }` objects.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/getMessages/razor %}
{% endhighlight %}
{% highlight c# tabtitle="GetMessages.cs" %}
{% include code-snippet/ai-assistview/methods/getMessages/getMessages.cs %}
{% endhighlight %}
{% endtabs %}

## exportConversation

The [exportConversation](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ExportConversation) method exports the open conversation as Markdown (`md`) or JSON (`json`) based on the `format` argument. It returns an empty string while nothing was sent.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/exportConversation/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ExportConversation.cs" %}
{% include code-snippet/ai-assistview/methods/exportConversation/exportConversation.cs %}
{% endhighlight %}
{% endtabs %}

## registerClientAction

The [registerClientAction](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_RegisterClientAction) method registers a function (`name`, `handler`, optional `options`) that the server can ask the browser to run. It returns a function that unregisters the action.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/registerClientAction/razor %}
{% endhighlight %}
{% highlight c# tabtitle="RegisterClientAction.cs" %}
{% include code-snippet/ai-assistview/methods/registerClientAction/registerClientAction.cs %}
{% endhighlight %}
{% endtabs %}

## getRuntime

The [getRuntime](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_GetRuntime) method returns the headless runtime, for advanced composition and tests.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/getRuntime/razor %}
{% endhighlight %}
{% highlight c# tabtitle="GetRuntime.cs" %}
{% include code-snippet/ai-assistview/methods/getRuntime/getRuntime.cs %}
{% endhighlight %}
{% endtabs %}

## getConversationUsage

The [getConversationUsage](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_GetConversationUsage) method returns the tokens and cost of the open conversation as `{ inputTokens, outputTokens, totalTokens, cost, responses }`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/getConversationUsage/razor %}
{% endhighlight %}
{% highlight c# tabtitle="GetConversationUsage.cs" %}
{% include code-snippet/ai-assistview/methods/getConversationUsage/getConversationUsage.cs %}
{% endhighlight %}
{% endtabs %}

## clearQueue

The [clearQueue](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ClearQueue) method removes the queued messages of the open conversation.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/clearQueue/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ClearQueue.cs" %}
{% include code-snippet/ai-assistview/methods/clearQueue/clearQueue.cs %}
{% endhighlight %}
{% endtabs %}

## startVoiceMode

The [startVoiceMode](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StartVoiceMode) method starts voice mode; it needs `voiceSettings.enable`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/startVoiceMode/razor %}
{% endhighlight %}
{% highlight c# tabtitle="StartVoiceMode.cs" %}
{% include code-snippet/ai-assistview/methods/startVoiceMode/startVoiceMode.cs %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## stopVoiceMode

The [stopVoiceMode](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StopVoiceMode) method ends voice mode.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/stopVoiceMode/razor %}
{% endhighlight %}
{% highlight c# tabtitle="StopVoiceMode.cs" %}
{% include code-snippet/ai-assistview/methods/stopVoiceMode/stopVoiceMode.cs %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## openModal

The [openModal](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_OpenModal) method opens the assistant modal when `layout` is `Modal`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/openModal/razor %}
{% endhighlight %}
{% highlight c# tabtitle="OpenModal.cs" %}
{% include code-snippet/ai-assistview/methods/openModal/openModal.cs %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## closeModal

The [closeModal](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CloseModal) method closes the assistant modal.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/methods/closeModal/razor %}
{% endhighlight %}
{% highlight c# tabtitle="CloseModal.cs" %}
{% include code-snippet/ai-assistview/methods/closeModal/closeModal.cs %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Methods of the new features

The following methods belong to the new features and are described on their feature pages.

- `createConversation`, `selectConversation`, `deleteConversation`, `deleteAllConversations`, `forkConversation`, `getBranches`, `openBranchList`: [Conversation history](conversation-history)
- `restoreCheckpoint`, `executeTool`, `registerToolUI`: [Plans and checkpoints](plans-checkpoints)
- `setQuotedText`: [Quote reply](quote-reply)
- `scrollToBottom`: [AI AssistView](assist-view)
