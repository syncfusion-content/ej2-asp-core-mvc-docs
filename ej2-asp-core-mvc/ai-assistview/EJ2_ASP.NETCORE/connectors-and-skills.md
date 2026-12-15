---
layout: post
title: Connectors and skills in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Connectors and skills in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Connectors and skills in ##Platform_Name## AI AssistView

Connectors are groups of tools that the assistant can use, and skills are reusable instructions that users add to a prompt. In the prompt input, users type `@` to pick connectors and `/` to pick skills, and they manage them in the Skills & connectors view.

## Configuring connectors

[`connectors`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Connectors) sets the connectors the assistant can use. They appear in the `@` menu and in the Skills & connectors view, where users enable them and set tool permissions. Each connector has an `id`, a `name`, a `description`, a `status` (`connected`, `needs_auth` or `error`), its `tools` and an `enabled` flag. A connector that is a remote MCP server also has a `serverUrl`. When `{connectors}` is empty, the connectors of the provider are used.

Each tool has an `id`, a `description`, an `effect`, a `permission` (`allow`, `ask` or `block`) and a `destructive` flag. A connector can set `defaultPermission` for tools that have no permission of their own.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/connectors-and-skills/connectors/tagHelper %}
{% endhighlight %}
{% endtabs %}



## Configuring skills

[`skills`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Skills) sets the skills offered with `/` in the prompt input. Each skill has an `id`, a `name`, a `description` and the `instructions` that are added for the model when the skill is used.

## Mentioning connectors and skills

Typing `@` opens the list of connectors and typing `/` opens the list of skills. The [`mentionSelect`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_MentionSelect) event is raised when a mention is selected; set `cancel` to `true` to stop the selection. The `{promptRequest}` event passes the ids of the mentioned items in the `mentions` field of its arguments. [`promptPlaceholder`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_PromptPlaceholder) sets the text shown in an empty prompt input. Use the mention ids from `promptRequest` to add context for the mentioned connectors or skills when you send the prompt to your AI service.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/connectors-and-skills/skills-and-mentions/tagHelper %}
{% endhighlight %}
{% endtabs %}


![Connectors Skills](images/ai-assistview-Connectors-Skills.webp)

## Composer tools

[`composerTools`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_ComposerTools) adds toggles to the + menu of the prompt input. Each tool has an `id`, a `name`, an `icon`, a `description`, `exclusiveWith` (ids of tools that cannot be on together) and `instructions`. The ids of the selected tools are sent with the prompt.

## Remote MCP servers

[`mcpServers`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_McpServers) lists remote MCP servers the model can use. Each server has an `id`, a `name`, a `url`, a `description`, an `authorization` value and `headers`. When it is set, it replaces the `mcpServers` option of the provider. Providers that support MCP servers, such as the OpenAI provider, use it.

## Custom connectors

When [`allowCustomConnectors`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AllowCustomConnectors) (default `false`) is `true`, users can add their own remote MCP servers in the Skills & connectors view. The provider must support MCP. The [`customConnectorAdd`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_CustomConnectorAdd) event is raised when a user adds a server and the provider has no `connect` method. Its arguments have `connectorName`, `url` and `headers`, and the connector is listed unless the event is canceled.

## See also

- [Agent and model settings](agent-and-model-settings)
- [Mention](mention)
- [Permission modes](permission-modes)
