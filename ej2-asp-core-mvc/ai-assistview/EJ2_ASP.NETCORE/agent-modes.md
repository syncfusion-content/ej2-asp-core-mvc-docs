---
layout: post
title: Agent permissions in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Agent modes and permission modes in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Agent modes and permission modes in ##Platform_Name## AI AssistView

The AI AssistView control offers interaction modes (Agent, Ask and Plan), custom agents and permission modes. Use them to decide how the assistant works and when it asks before running tools.

## Agent mode button

Set [`agentModeSettings.enable`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_Enable) (default `false`) to show the mode button. When it is `false`, the button is hidden and the assistant keeps the default agent behavior; the plan function stays available in Agent and Plan. The mode button lists the built-in modes and any custom agents.

## Custom agents

[`agentModeSettings.customAgents`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_CustomAgents) fills the mode menu. Each item has `id`, `name`, `description`, `iconCss`, `tools` and `instructions`. The Agent mode icon is used when `iconCss` is empty, and an empty `tools` list means the agent has no tools. An agent named `Agent`, `Ask` or `Plan` replaces that built-in item.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/custom-agents/tagHelper %}
{% endhighlight %}
{% endtabs %}


## Selecting a mode

[`agentModeSettings.selectedMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_SelectedMode) is an `InteractionMode` value (`Agent` is the default, `Ask` or `Plan`) or the name of a custom agent. A custom agent name matches without regard to case; ids are not accepted.

## Mode change event

The [`agentModeChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AgentModeChange) event is raised when the user selects a built-in mode or a custom agent. The `payload` of the event arguments has `threadId`, `agentMode` and `agentId`; the built-in ids are `agent`, `ask` and `plan`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/mode-change/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Permission modes

Set [`enablePermissionMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_EnablePermissionMode) (default `false`) to show the permission mode button at the right end of the disclaimer row. The menu offers `Manual` (runs read actions, asks before write and destructive actions), `Auto` (runs read and write actions, asks before destructive actions) and `Bypass` (runs read, write and destructive actions without asking). The initial mode is `Manual`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/permission-mode/tagHelper %}
{% endhighlight %}
{% endtabs %}


## See also

- [Plans, checkpoints and tool calls](plans-checkpoints)
- [Human in the loop](human-in-the-loop)
- [Events](events)
