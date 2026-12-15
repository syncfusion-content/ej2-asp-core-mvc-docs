---
layout: post
title: Agent & Model Settings in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about the model picker, agent modes, multi-agent activity, agent plans and context window in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Agent and Model Settings in ##Platform_Name## AI AssistView

The model picker, agent modes, agent plans and the context window indicator control which model answers a prompt, how the assistant works through a task, and how the prompt input shows the size of the conversation. This page describes how to configure each of them.

## Model picker

The model picker lets users choose the model that answers their prompts. It is shown in the prompt input. The model selected when a prompt is sent answers that prompt.

### Configuring the available models

[`models`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Models) sets the models offered in the model picker. Each model has an `id`, a `name`, an optional `description`, a `reasoning` flag and a `contextWindow` in tokens. Optional `pricing` (`input`, `output` and `cachedInput` price per million tokens) is used for cost display and cost limits, `apiId` is the id sent to the provider, and `providerId` sends requests for the model to one entry of the `providers` property. When `models` is empty, the models of the provider are used.

### Selecting the model

[`selectedModel`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SelectedModel) holds the `id` of the selected model. It is updated when the user picks another model. Set it to choose the model that is selected when the control loads. The model selected when a prompt is sent answers that prompt.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/model-picker/models/tagHelper %}
{% endhighlight %}
{% endtabs %}


![Model Picker](images/ai-assistview-Model-Picker.webp)

### Tracking model changes

The [`modelChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ModelChange) event is raised when the model changes. The `payload` of the event arguments has `model` (the model name) and `modelId`.

## Agent modes

Agent modes let the user choose how the assistant handles a prompt. The mode button in the prompt input shows the built-in modes and any custom agents.

### Enabling agent modes

Set [`agentModeSettings.enable`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_Enable) (default `false`) to show the mode button. When it is `false`, the button is hidden and the assistant keeps the default agent behavior; the plan function stays available in Agent and Plan. The mode button lists the built-in modes and any custom agents.

### Selecting a mode

[`agentModeSettings.selectedMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_SelectedMode) is an `InteractionMode` value (`Agent` is the default, `Ask` or `Plan`) or the name of a custom agent. A custom agent name matches without regard to case; ids are not accepted.

### Adding custom agents

[`agentModeSettings.customAgents`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AgentModeSettings.html#Syncfusion_EJ2_InteractiveChat_AgentModeSettings_CustomAgents) fills the mode menu. Each item has `id`, `name`, `description`, `iconCss`, `tools` and `instructions`. The Agent mode icon is used when `iconCss` is empty, and an empty `tools` list means the agent has no tools. An agent named `Agent`, `Ask` or `Plan` replaces that built-in item.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/custom-agents/tagHelper %}
{% endhighlight %}
{% endtabs %}

### Tracking mode changes

The [`agentModeChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AgentModeChange) event is raised when the user selects a built-in mode or a custom agent. The `payload` of the event arguments has `threadId`, `agentMode` and `agentId`; the built-in ids are `agent`, `ask` and `plan`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/agent-modes/mode-change/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Multi-agent activity

Multi-agent responses can be produced by several agents that take turns. The view shows the name and badge of the agent behind each run, and a transfer note when the conversation moves to another agent.

### Defining agents

The [`agents`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Agents) property lists the agents of multi-agent responses. Each item has `id`, `name`, optional `description`, optional `glyph` (a two-letter badge, by default the first letters of the name) and optional `color`.

### Handing off between agents

In the `promptRequest` handler, `args.responseWriter` exposes `setResponseAgent` to set the agent shown for the response. It can also pass the response to another agent with an optional reason, which appears in a transfer note.

### Tracking agent activity

The [`agentActivity`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AgentActivity) event fires when an agent run starts or completes, or when control passes to another agent. `args.eventName` identifies the event, and `args.payload` carries details such as `from`, `to` and `reason`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/multi-agent-activity/agents/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Agent plans

For multi-step work, the model keeps a plan. The plan lists the steps the assistant intends to take, and the AI AssistView shows its progress while the assistant works through it.

### Enabling plans

For multi-step work, the model keeps a plan. The `planning` property turns on the plan function, and the model then keeps a plan through the built-in `update_plan` function. Set `approval` to `true` to make the assistant wait until the user approves the first plan. When `planning` is `null`, the provider's `planning` option is used.

### Showing plan progress

[`showPlanProgress`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowPlanProgress) (default `true`) keeps the progress of the current plan visible above the prompt input. The [`planChanged`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PlanChanged) event is raised when a plan is created, updated, approved, edited or rejected (`eventName` is `planUpdated` or `planDecision`). The host has no public method to add a plan to a response; plans come from the assistant.

## Context window

[`contextWindowSettings`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ContextWindowSettings) configures the indicator. [`contextWindowSettings.enable`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.ContextWindowSettings.html#Syncfusion_EJ2_InteractiveChat_ContextWindowSettings_Enable) (default `true`) shows it in the prompt input; set it to `false` to hide it.

The size of the context window comes from the `contextWindow` field of the selected model. [`contextWindowSettings.defaultContextWindow`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.ContextWindowSettings.html#Syncfusion_EJ2_InteractiveChat_ContextWindowSettings_DefaultContextWindow) (default `128000`) sets the size in tokens for models without it.

| Option | Default | Description |
|---|---|---|
| [`contextWindowSettings.warningThreshold`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.ContextWindowSettings.html#Syncfusion_EJ2_InteractiveChat_ContextWindowSettings_WarningThreshold) | `0.7` | Share of the context window (0 to 1) from which the indicator warns that the chat is getting long. |
| [`contextWindowSettings.nearFullThreshold`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.ContextWindowSettings.html#Syncfusion_EJ2_InteractiveChat_ContextWindowSettings_NearFullThreshold) | `0.9` | Share of the context window (0 to 1) from which the chat counts as almost full. |

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/model-picker/context-window/tagHelper %}
{% endhighlight %}
{% endtabs %}


![Context Window](images/ai-assistview-context-window.webp)

## Model capabilities

These properties change what the model can do. Each one overrides the same-named option of the provider when it is set, and `null` uses the provider's option.

| Property | Default | Description |
|---|---|---|
| [`reasoningEffort`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ReasoningEffort) | `null` | Reasoning effort of reasoning models: `minimal`, `low`, `medium` or `high`. |
| [`showReasoning`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ShowReasoning) | `true` | Shows the reasoning summary of the model above the answer. |
| [`webSearch`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_WebSearch) | `null` | Lets the model search the web. Answers cite their sources. |
| [`imageGeneration`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ImageGeneration) | `null` | Lets the model create images. An object is sent as the tool's own settings. |
| [`maxTokens`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MaxTokens) | `null` | Maximum number of output tokens sent to the model. |
| [`maxToolRounds`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MaxToolRounds) | `null` | Maximum number of tool-call rounds per answer. The provider's value is used when it is `null` (default 6). |
| [`topK`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_TopK) | `null` | Top-K sampling value, used by the Chrome AI provider only. |

## See also

- [Permission modes](permission-modes)
- [Checkpoints](checkpoints)
- [Budgets and usage](budgets-and-usage)
- [Events](events)
- [Methods](methods)
