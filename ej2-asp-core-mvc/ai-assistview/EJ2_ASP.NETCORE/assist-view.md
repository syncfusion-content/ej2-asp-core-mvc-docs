---
layout: post
title: Assist View in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Assist View in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Assist View in ##Platform_Name## AI AssistView

## Setting prompt text

You can use the [prompt](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Prompt) property to define the prompt text for the AI AssistView control.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptText/tagHelper %}
{% endhighlight %}
{% endtabs %}

![PromptText](images/promptText.png)

## Setting prompt placeholder

You can use the [promptPlaceholder](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptPlaceholder) property to set the placeholder text for the prompt textarea. The default value is `Type prompt for assistance...`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptPlaceholder/tagHelper %}
{% endhighlight %}
{% endtabs %}

![PromptPlaceholder](images/promptPlaceholder.png)

## Prompt-response collection

You can use the [prompts](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Prompts) property to initialize the control with the configured data as a collection of prompts and responses or individual entries.

> The `prompts` collection stores all the prompts and responses generated.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/prompts/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Prompts](images/prompts.png)

## Update response as markdown

The AI AssistView supports rendering responses as **Markdown** content, which is automatically converted to HTML using the built-in [Markdown Converter](https://ej2.syncfusion.com/aspnetcore/documentation/markdown-editor/markdown-preview). When you pass markdown-formatted text in the response, it will be displayed as formatted HTML in the AI AssistView. The streaming of markdown content happens seamlessly with built-in support for dynamic rendering.

You can use markdown syntax like **bold**, *italic*, headings, lists, code blocks, and links to format your responses.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/markdown-prompt/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Markdown Response](images/markdown-prompt.png)

## Adding prompt suggestions

You can use the [promptSuggestions](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptSuggestions) property, to add the suggestions in both initial and on-demand which help users to refine their prompts. Additionally, custom header can be set for suggestions further enhancing the user experience.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptSuggestions/tagHelper %}
{% endhighlight %}
{% endtabs %}

![PromptSuggestions](images/promptSuggestions.png)

### Adding suggestion headers

You can use the [promptSuggestionsHeader](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptSuggestionsHeader) property to set the header text for the prompt suggestions in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/suggestionsHeader/tagHelper %}
{% endhighlight %}
{% endtabs %}

![SuggestionsHeader](images/suggestionsHeader.png)

## Adding prompt iconCss

You can customize the appearance of the prompter avatar by using the [promptIconCss](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptIconCss) property.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptIconCss/tagHelper %}
{% endhighlight %}
{% endtabs %}

![PromptIconCss](images/promptIconCss.png)

## Adding response iconCss

You can use the [responseIconCss](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseIconCss) property to customize the appearance of the responder avatar. By default, the `e-assistview-icon` class is added as the built-in AI AssistView response icon.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/responseIconCss/tagHelper %}
{% endhighlight %}
{% endtabs %}

![ResponseIconCss](images/responseIconCss.png)

## Show or hide clear button

You can use the [showClearButton](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowClearButton) property to show or hide the clear button. By default, its value is `false`, when the clear button is clicked, the prompt text entered will be cleared.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/showClearButton/tagHelper %}
{% endhighlight %}
{% endtabs %}

![ShowClearButton](images/showClearButton.png)

## Enable scroll to bottom icon

You can use the [enableScrollToBottom](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnableScrollToBottom) property to show or hide the scroll-to-bottom indicator. By default, this property is `true`. When enabled, a floating icon/button appears when the user scrolls away from the bottom of the conversation. Clicking this icon smoothly scrolls the view to the bottom to display the latest response.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/scroll-to-bottom/tagHelper %}
{% endhighlight %}
{% endtabs %}

![EnableScrollToBottom](images/scroll-to-bottom.png)

## Recall previous prompts

Press Up or Down in the prompt input, without Shift, Alt, Ctrl or Meta, to recall earlier prompts of the conversation, newest first and without duplicates. Up recalls a prompt when the input is empty, or while recalling when the caret is at the start of the input. Down moves to the next prompt when the caret is at the end of a recalled prompt, and going past the newest one restores the draft you were typing. Typing ends recall.

## Auto-scroll and scroll to bottom

The view follows a streaming response and pauses following when the user scrolls up, for example with the mouse wheel, touch, or the Up, Page Up and Home keys. The scroll-to-bottom button is controlled by the [`enableScrollToBottom`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnableScrollToBottom) property (default `true`), and the [`scrollToBottom`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ScrollToBottom) method scrolls to the latest message.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/auto-scroll/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Message queue

The [`allowMessageQueue`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowMessageQueue) property (default `true`) lets users send messages while a response is running. The messages wait in a queue and are sent when the response completes. When it is `false`, sending waits until the response finishes. The [`messageQueued`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MessageQueued) event fires when a message is queued, and `args.payload` holds `queueId`, `text` and `position`. The [`clearQueue`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ClearQueue) method removes the queued messages of the open conversation.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/message-queue/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Steering a running response

Messages sent while a response runs can join it at the next model turn. This behavior is controlled by the [`steering`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Steering) property. It is a null-by-default override of the `steering` provider option, which is on by default. When you handle the [`steerRequest`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SteerRequest) event with your own backend, a message sent to the running response raises the event instead of being queued, and `args.text` is the message and `args.messageId` is the running assistant message. Without a handler, such messages are queued as described in [Message queue](#message-queue).

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/steering/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Limiting prompt length

The [`promptMaxLength`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptMaxLength) property sets the longest prompt, in characters, that can be sent. Longer text shows a message and the Send button stays disabled. The default `0` uses the server limit, or 32000 characters when none is set.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/prompt-max-length/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Customizing user avatar

The [`user`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_User) property describes the signed-in user. Its `userName` is shown in the greeting and user menu, `initials` are shown in the avatar, `organization` is the subtitle under the name, and `iconCss` is an image URL or icon CSS classes that replace the initials.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/user-avatar/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Adding assistant icon

The [`assistantIcon`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AssistantIcon) property sets the assistant icon shown in the sidebar, popup header and response avatars, as an image URL or icon CSS classes. The [`assistantName`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AssistantName) property (default `Assistant`) sets the assistant name. When the icon is empty, the default icon is shown.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/assistant-icon/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]
