---
layout: post
title: Multi-agent activity in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Multi-agent activity in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Multi-agent activity in ##Platform_Name## AI AssistView

Multi-agent responses can be produced by several agents that take turns. The view shows the name and badge of the agent behind each run, and a transfer note when the conversation moves to another agent.

## Define agents

The [`agents`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_Agents) property lists the agents of multi-agent responses. Each item has `id`, `name`, optional `description`, optional `glyph` (a two-letter badge, by default the first letters of the name) and optional `color`.

## Hand off between agents

In the `promptRequest` handler, `args.responseWriter` exposes `setResponseAgent` to set the agent shown for the response. It can also pass the response to another agent with an optional reason, which appears in a transfer note.

## Track agent activity

The [`agentActivity`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AgentActivity) event fires when an agent run starts or completes, or when control passes to another agent. `args.eventName` identifies the event, and `args.payload` carries details such as `from`, `to` and `reason`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/multi-agent-activity/agents/tagHelper %}
{% endhighlight %}
{% endtabs %}


## See also

- [Agent modes](./agent-modes)
- [Plans, checkpoints and tool calls](./plans-checkpoints)
- [Generative UI](./generative-ui)
- [Templates](./templates)
- [Events](./events)
- [Methods](./methods)
- [Assist view](./assist-view)
