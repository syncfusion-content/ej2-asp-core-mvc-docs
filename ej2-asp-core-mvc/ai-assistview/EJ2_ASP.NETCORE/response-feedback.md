---
layout: post
title: Response feedback in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Response feedback in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Response feedback in ##Platform_Name## AI AssistView

Response feedback lets users rate each response. The rating is kept on the prompt item and reported through an event.

## Enable feedback

The [`enableFeedback`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnableFeedback) property (default `true`) shows like and dislike buttons on responses. A dislike lets the user pick reasons and add a comment.

## Stored feedback

The rating is stored on the prompt item as `isResponseHelpful` (`true` for like, `false` for dislike), `feedbackReasons` (dislike only) and `feedbackComment`.

## Respond to feedback

The [`responseFeedback`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ResponseFeedback) event fires when the user rates a response. `args.eventName` is `feedback`, and `args.payload` carries `messageId`, `threadId`, `value` (`positive`, `negative` or `null` when cleared), `reasons`, `reasonLabels` and `comment`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/response-feedback/feedback/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Answer Feedback](images/ai-assistview-answer-feedback.webp)


## See also

- [Agent modes](./agent-modes)
- [Plans, checkpoints and tool calls](./plans-checkpoints)
- [Generative UI](./generative-ui)
- [Templates](./templates)
- [Events](./events)
- [Methods](./methods)
- [Assist view](./assist-view)
