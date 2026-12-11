---
layout: post
title: Split view in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Split view in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Split view in ##Platform_Name## AI AssistView

In the ##Platform_Name## AI AssistView, split view lets users open a second conversation beside the active one, so two chats can be read and continued side by side. It works with the conversation history panel, so it needs `showConversationHistory` and at least two conversations.

## Enable split view

Set [`showConversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowConversationHistory) (default `false`) to show the conversation history panel. In the panel, the options menu of a conversation lists **Open in split view** when another conversation exists, the conversation is not already open in a pane and the pane limit is not reached. A conversation can also be dragged from the panel onto the chat area to open it beside an existing pane. When the limit is reached, the control shows the message "Split view is full".

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/split-view/split-view/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Panes

With a single pane, the chat keeps its plain layout. Opening a second conversation builds the split layout. At most 6 panes can be open at once; this limit is fixed and is not a property.

## Conversations in split view

Use [`createConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CreateConversation), [`selectConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SelectConversation) and [`activeConversationId`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ActiveConversationId) to work with the conversations that are shown. The [`viewChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ViewChange) event is raised when another view is shown (the conversation, Skills & connectors or a custom view), with `activeView` and `previousView` in its arguments.

## See also

- [Conversation history](conversation-history)
- [Events](events)
- [Methods](methods)
