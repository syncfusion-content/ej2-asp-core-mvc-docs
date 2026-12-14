---
layout: post
title: Models and context in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Model picker and context window in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Model picker and context window in ##Platform_Name## AI AssistView

The model picker lets users choose the model that answers their prompts, and the context window indicator shows how much of the model's context window the conversation uses. Both are shown in the prompt input.

## Configuring the models

[`models`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Models) sets the models offered in the model picker. Each model has an `id`, a `name`, an optional `description`, a `reasoning` flag and a `contextWindow` in tokens. Optional `pricing` (`input`, `output` and `cachedInput` price per million tokens) is used for cost display and cost limits, `apiId` is the id sent to the provider, and `providerId` sends requests for the model to one entry of the `providers` property. When `{models}` is empty, the models of the provider are used.

## Selecting the model

[`selectedModel`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_SelectedModel) holds the `id` of the selected model. It is updated when the user picks another model. Set it to choose the model that is selected when the control loads. The model selected when a prompt is sent answers that prompt.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/model-picker/models/tagHelper %}
{% endhighlight %}
{% endtabs %}


![Model Picker](images/ai-assistview-Model-Picker.webp)

## Tracking model changes

The [`modelChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ModelChange) event is raised when the model changes. The `payload` of the event arguments has `model` (the model name) and `modelId`.

## Context window indicator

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


![Message Queue](images/ai-assistview-context-window.webp)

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

- [Budgets and usage](budgets-and-usage)
- [Agent modes and permission modes](agent-modes)
- [Methods](methods)
