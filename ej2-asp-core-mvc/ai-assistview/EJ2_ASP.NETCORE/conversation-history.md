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

Conversation history keeps earlier conversations in a panel, so users can start, search, reopen, rename, pin, archive and delete them. This page covers the panel, the methods and events, storage and branching.

## Show the history panel

Set [`showConversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowConversationHistory) (default `false`) to show the panel with new chat, search and the list of conversations. [`conversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationHistory) holds earlier conversations. Each item has `id`, `title`, `time`, `isPinned`, `isArchived` and `prompts`. [`activeConversationId`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ActiveConversationId) is the id of the open conversation and is updated when the user opens another.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/history/tagHelper %}
{% endhighlight %}
{% endtabs %}

![Conversation History](images/ai-assistview-conversation-history.webp)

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

[`conversationStorage`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationStorage) sets where conversations are kept: `Memory` (cleared on reload), `LocalStorage` (kept in this browser) or `Auto` (same as `LocalStorage`, the default). [`persistenceAdapter`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PersistenceAdapter) sets your own storage for conversations, drafts and preferences with the methods `loadThreads`, `saveThread`, `deleteThread`, `deleteAll`, `loadPreferences`, `savePreferences`, `loadDraft` and `saveDraft`. When it is set, `conversationStorage` is ignored. Temporary chats are never passed to the adapter.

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


## Providing conversations

Set [`conversationHistory`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationHistory) to the earlier conversations. Each item has the following fields:

| Field | Description |
|---|---|
| `id` | Identifies the conversation. |
| `title` | The title shown in the list. |
| `time` | The time label of the conversation. |
| `isPinned` | Shows the conversation in the pinned group when `true`. |
| `isArchived` | Moves the conversation to the archived group when `true`. |
| `prompts` | The prompts and responses of the conversation. |

Set [`activeConversationId`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ActiveConversationId) to the `id` of the conversation to open. The sample seeds three conversations, one pinned and one archived, through the `conversationHistory` property.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/conversation-history/providing/tagHelper %}
{% endhighlight %}
{% endtabs %}



## Managing conversations

Users manage conversations from the history panel and the conversation menu:

- Search chats finds conversations in the list.
- Rename edits the title of a conversation.
- Pin keeps a conversation in the pinned group; Unpin reverses it.
- Archive moves a conversation to the archived group, which can be expanded; Unarchive reverses it. A toast offers **Undo** after archiving.
- Delete removes a conversation. A toast offers **Undo** after deleting.
- Delete all chats removes every conversation after confirmation.

These actions raise the [`conversationChanged`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationChanged) event with `args.action` set to `renamed`, `pinned`, `archived` or `deleted`. Deleting all conversations raises [`conversationsCleared`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ConversationsCleared).

Set [`allowConversationExport`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowConversationExport) to `true` to show an export menu that copies the open conversation as Markdown or JSON. The [`exportConversation`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ExportConversation) method returns the same content as text for `md` or `json`. Set [`allowTemporaryChat`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowTemporaryChat) to `true` to let users start a temporary chat that is not saved to the history. The sample enables both options.

## See also

- [Split view](split-view)
- [Events](events)
- [Methods](methods)
