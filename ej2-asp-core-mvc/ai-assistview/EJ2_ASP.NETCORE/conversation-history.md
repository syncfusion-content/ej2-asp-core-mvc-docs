---
layout: post
title: Conversation history in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Conversation history in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Conversation history in ##Platform_Name## AI AssistView

In the ##Platform_Name## AI AssistView, conversation history keeps earlier conversations in a panel, so users can start, search, reopen, rename, pin, archive and delete them. This page covers the panel, the methods and events, storage and branching.

## Show the history panel

Set [`showConversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowConversationHistory) (default `false`) to show the panel with new chat, search and the list of conversations. [`conversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationHistory) holds earlier conversations. Each item has `id`, `title`, `time`, `isPinned`, `isArchived` and `prompts`. [`activeConversationId`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ActiveConversationId) is the id of the open conversation and is updated when the user opens another.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/history/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## Conversation methods

[`createConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CreateConversation) starts a new conversation and returns its id. [`selectConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SelectConversation) opens a conversation by id. [`deleteConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_DeleteConversation) deletes a conversation without asking and returns `true` when it existed; deleting the open conversation opens a new one. [`deleteAllConversations`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_DeleteAllConversations) deletes every conversation and its draft and opens a new one.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/methods/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Conversation events

[`conversationChanged`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationChanged) is raised when a conversation is created, selected, deleted, renamed, pinned or archived (`args.action`: `created`, `selected`, `deleted`, `renamed`, `pinned`, `archived`). Pin and archive also set `args.isPinned` and `args.isArchived`. [`conversationSave`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationSave) is raised when a conversation is stored; `args.conversation` is in the `conversationHistory` shape, ready to save to your database. [`conversationsCleared`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationsCleared) is raised when the user deletes all conversations.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/events/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Storage

[`conversationStorage`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationStorage) sets where conversations are kept: `Memory` (cleared on reload), `LocalStorage` (kept in this browser) or `Auto` (same as `LocalStorage`, the default). [`persistenceAdapter`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PersistenceAdapter) sets your own storage for conversations, drafts and preferences with the methods `loadThreads`, `saveThread`, `deleteThread`, `deleteAll`, `loadPreferences`, `savePreferences`, `loadDraft` and `saveDraft`. When it is set, `conversationStorage` is ignored.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/storage/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Branching

[`allowConversationBranching`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowConversationBranching) (default `true`) lets users branch a conversation into a new one and list its branches. [`forkConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ForkConversation) copies the open conversation up to a message (default: the latest) into a new conversation, opens it and returns its id, or `null` when it could not be branched. [`getBranches`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_GetBranches) returns the branches of the open conversation and [`openBranchList`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_OpenBranchList) opens the list. The [`conversationForked`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationForked) event arguments contain `sourceConversationId`, `messageId` and `conversationId`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/branching/tagHelper %}
{% endhighlight %}
{% endtabs %}

[Image Placeholder]

## See also

- [Split view](split-view)
- [Events](events)
- [Methods](methods)
