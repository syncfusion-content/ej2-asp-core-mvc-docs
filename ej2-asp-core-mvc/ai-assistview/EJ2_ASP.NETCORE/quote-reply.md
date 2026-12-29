---
layout: post
title: Quote reply in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Quote reply in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Quote reply in ##Platform_Name## AI AssistView

Quote reply lets users reply to a specific part of a response.

## Quoting selected text

Select text in a response and use the quote option shown for the selection. The quote appears as a preview in the prompt input and can be removed before sending. Quotes longer than 800 characters are shortened and end with "…".

## Setting the quote from code

The [setQuotedText](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SetQuotedText) method sets the quote in reply. Pass the text and, optionally, `sourceMessageId`, the id of the response the quote comes from, so that the quote links back to it. Passing `null` clears the quote.

## Sending the quote

The quote is sent with the prompt. The `quote` field of the `promptRequest` event arguments holds the quoted text; it is not part of `prompt`. The `messageSend` event is raised when the prompt is sent.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/quote-reply/quote/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Quoted Text](images/ai-assistview-Qutoted-Text.webp)


## Using quote reply with plans

Quote reply works on the text of an assistant response, so a plan the assistant describes can be discussed by quoting the part of the response you want to change. The quote is sent with the next prompt, and the assistant can answer with a revised plan that you approve, edit or reject. Interface elements such as buttons, tool cards and reasoning are left out of the quote, and the Alt+Q shortcut quotes the selected text. The plan card itself is not response text, so its steps are not quoted. See [Agent and model settings](agent-and-model-settings) for approving, editing and rejecting plans.

## See also

- [Events](events)
- [Methods](methods)
- [Sources and citations](citations)
