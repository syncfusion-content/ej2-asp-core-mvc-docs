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

You can use the [Prompt](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Prompt) property to define the prompt text for the AI AssistView control.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptText/razor %}
{% endhighlight %}
{% highlight c# tabtitle="PromptText.cs" %}
{% include code-snippet/ai-assistview/assistview/promptText/promptText.cs %}
{% endhighlight %}
{% endtabs %}

![PromptText](images/promptText.png)

## Setting prompt placeholder

You can use the [PromptPlaceholder](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptPlaceholder) property to set the placeholder text for the prompt textarea. The default value is `Type prompt for assistance...`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptPlaceholder/razor %}
{% endhighlight %}
{% highlight c# tabtitle="PromptPlaceholder.cs" %}
{% include code-snippet/ai-assistview/assistview/promptPlaceholder/promptPlaceholder.cs %}
{% endhighlight %}
{% endtabs %}

![PromptPlaceholder](images/promptPlaceholder.png)

## Prompt-response collection

You can use the [Prompts](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Prompts) property to initialize the control with the configured data as a collection of prompts and responses or individual entries.

> The `Prompts` collection stores all the prompts and responses generated.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/prompts/razor %}
{% endhighlight %}
{% highlight c# tabtitle="Prompts.cs" %}
{% include code-snippet/ai-assistview/assistview/prompts/prompts.cs %}
{% endhighlight %}
{% endtabs %}

![Prompts](images/prompts.png)

## Update response as markdown

The AI AssistView supports rendering responses as **Markdown** content, which is automatically converted to HTML using the built-in [Markdown Converter](https://ej2.syncfusion.com/aspnetmvc/documentation/markdown-editor/markdown-preview). When you pass markdown-formatted text in the response, it will be displayed as formatted HTML in the AI AssistView. The streaming of markdown content happens seamlessly with built-in support for dynamic rendering.

You can use markdown syntax like **bold**, *italic*, headings, lists, code blocks, and links to format your responses.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/markdown-prompt/razor %}
{% endhighlight %}
{% highlight c# tabtitle="MarkdownPrompts.cs" %}
{% include code-snippet/ai-assistview/assistview/markdown-prompt/markdownPrompt.cs %}
{% endhighlight %}
{% endtabs %}

![Markdown Response](images/markdown-prompt.png)

## Adding prompt suggestions

You can use the [PromptSuggestions](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptSuggestions) property, to add the suggestions in both initial and on-demand which help users to refine their prompts. Additionally, custom header can be set for suggestions further enhancing the user experience.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptSuggestions/razor %}
{% endhighlight %}
{% highlight c# tabtitle="PromptSuggestions.cs" %}
{% include code-snippet/ai-assistview/assistview/promptSuggestions/promptSuggestions.cs %}
{% endhighlight %}
{% endtabs %}

![PromptSuggestions](images/promptSuggestions.png)

### Adding suggestion headers

You can use the [PromptSuggestionsHeader](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptSuggestionsHeader) property to set the header text for the prompt suggestions in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/suggestionsHeader/razor %}
{% endhighlight %}
{% highlight c# tabtitle="SuggestionsHeader.cs" %}
{% include code-snippet/ai-assistview/assistview/suggestionsHeader/suggestionsHeader.cs %}
{% endhighlight %}
{% endtabs %}

![SuggestionsHeader](images/suggestionsHeader.png)

## Adding prompt iconCss

You can customize the appearance of the prompter avatar by using the [PromptIconCss](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptIconCss) property.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/promptIconCss/razor %}
{% endhighlight %}
{% highlight c# tabtitle="PromptIconCss.cs" %}
{% include code-snippet/ai-assistview/assistview/promptIconCss/promptIconCss.cs %}
{% endhighlight %}
{% endtabs %}

![PromptIconCss](images/promptIconCss.png)

## Adding response iconCss

You can use the [ResponseIconCss](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseIconCss) property to customize the appearance of the responder avatar. By default, the `e-assistview-icon` class is added as the built-in AI AssistView response icon.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/responseIconCss/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ResponseIconCss.cs" %}
{% include code-snippet/ai-assistview/assistview/responseIconCss/responseIconCss.cs %}
{% endhighlight %}
{% endtabs %}

![ResponseIconCss](images/responseIconCss.png)

## Show or hide clear button

You can use the [ShowClearButton](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowClearButton) property to show or hide the clear button. By default, its value is `false`, when the clear button is clicked, the prompt text entered will be cleared.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/showClearButton/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ShowClearButton.cs" %}
{% include code-snippet/ai-assistview/assistview/showClearButton/showClearButton.cs %}
{% endhighlight %}
{% endtabs %}

![ShowClearButton](images/showClearButton.png)

## Enable scroll to bottom icon

You can use the [EnableScrollToBottom](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Enablescrolltobottom) property to show or hide the scroll-to-bottom indicator. By default, this property is `true`. When enabled, a floating icon/button appears when the user scrolls away from the bottom of the conversation. Clicking this icon smoothly scrolls the view to the bottom to display the latest response.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/scroll-to-bottom/razor %}
{% endhighlight %}
{% highlight c# tabtitle="ScrollToBottom.cs" %}
{% include code-snippet/ai-assistview/assistview/scroll-to-bottom/scrollToBottom.cs %}
{% endhighlight %}
{% endtabs %}

![EnableScrollToBottom](images/scroll-to-bottom.png)

## Recall previous prompts

Press Up or Down in the prompt input, without Shift, Alt, Ctrl or Meta, to recall earlier prompts of the conversation, newest first and without duplicates. Up recalls a prompt when the input is empty, or while recalling when the caret is at the start of the input. Down moves to the next prompt when the caret is at the end of a recalled prompt, and going past the newest one restores the draft you were typing. Typing ends recall.

## Auto-scroll and scroll to bottom

The view follows a streaming response and pauses following when the user scrolls up, for example with the mouse wheel, touch, or the Up, Page Up and Home keys. The scroll-to-bottom button is controlled by the [`EnableScrollToBottom`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnableScrollToBottom) property (default `true`), and the [`ScrollToBottom`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ScrollToBottom) method scrolls to the latest message.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/auto-scroll/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Message queue

The [`AllowMessageQueue`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowMessageQueue) property (default `true`) lets users send messages while a response is running. The messages wait in a queue and are sent when the response completes. When it is `false`, sending waits until the response finishes. The [`MessageQueued`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MessageQueued) event fires when a message is queued, and `args.payload` holds `queueId`, `text` and `position`. The [`ClearQueue`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ClearQueue) method removes the queued messages of the open conversation.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/message-queue/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Steering a running response

Messages sent while a response runs can join it at the next model turn. This behavior is controlled by the [`Steering`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Steering) property. It is a null-by-default override of the `steering` provider option, which is on by default. When you handle the [`SteerRequest`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SteerRequest) event with your own backend, a message sent to the running response raises the event instead of being queued, and `args.text` is the message and `args.messageId` is the running assistant message. Without a handler, such messages are queued as described in [Message queue](#message-queue).

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/steering/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Limiting prompt length

The [`PromptMaxLength`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptMaxLength) property sets the longest prompt, in characters, that can be sent. Longer text shows a message and the Send button stays disabled. The default `0` uses the server limit, or 32000 characters when none is set.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/prompt-max-length/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Customizing user avatar

The [`User`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_User) property describes the signed-in user. Its `UserName` is shown in the greeting and user menu, `Initials` are shown in the avatar, `Organization` is the subtitle under the name, and `IconCss` is an image URL or icon CSS classes that replace the initials.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/user-avatar/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Adding assistant icon

The [`AssistantIcon`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AssistantIcon) property sets the assistant icon shown in the sidebar, popup header and response avatars, as an image URL or icon CSS classes. The [`AssistantName`](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AssistantName) property (default `Assistant`) sets the assistant name. When the icon is empty, the default icon is shown.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/assistview/assistant-icon/razor %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]
