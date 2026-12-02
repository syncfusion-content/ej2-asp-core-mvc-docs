---
layout: post
title: AI Integration with Syncfusion A2UI for ASP.NET Core | Syncfusion
description: Connect an ASP.NET Core app using Syncfusion A2UI to a remote A2UI v0.9 agent over A2A and render Syncfusion ASP.NET Core components.
platform: ej2-asp-core-mvc
control: A2UI AI Integration
publishingplatform: ##Platform_Name##
documentation: ug
---

# AI Integration with Syncfusion ASP.NET Core A2UI

This page shows how to connect an ASP.NET Core Razor Pages application to a remote [A2UI v0.9](https://a2ui.org/specification/v0.9-a2ui/) agent. The agent speaks the [A2A](https://a2a-protocol.org/) protocol over [JSON-RPC 2.0](https://www.jsonrpc.org/specification). A2UI describes the UI messages only; A2A is the transport that carries them.

The [Getting Started](./getting-started) page rendered a static message list. Here, a user prompt is sent to the agent, and the agent's reply is rendered as a Syncfusion surface.

N> Syncfusion A2UI for ASP.NET Core is in **preview**. The package API may change before the first stable release.

## Prerequisites

* The application from [Getting Started](./getting-started), with `AddA2UIWithSyncfusionComponents()` registered, the tag helper added, and the Syncfusion stylesheet and script in the layout.
* A running A2UI v0.9 agent that exposes the A2A `message/send` method over HTTP.

## How it works

1. The user submits a prompt from a Razor Page.
2. The page handler sends a JSON-RPC `message/send` request whose `params.message.parts[0]` is `{ "text": "<prompt>" }` to the agent.
3. The agent replies with a JSON-RPC response. The A2UI messages are in `result.artifacts[0].parts[0].data.a2uiEnvelope`.
4. The handler parses them with `A2uiJson.ParseMessages(...)` and calls `MessageProcessor.ProcessMessages(...)`. The processor rejects malformed messages with an `A2uiError`.
5. The handler gets the new `SurfaceModel` with `Processor.Model.GetSurface(surfaceId)`, and the page renders it with `<a2ui-surface>`.

## Connect to a remote A2UI agent

Register an `HttpClient` in **Program.cs**.

{% tabs %}
{% highlight c# tabtitle="Program.cs" %}

builder.Services.AddRazorPages();
builder.Services.AddHttpClient();
builder.Services.AddA2UIWithSyncfusionComponents();

{% endhighlight %}
{% endtabs %}

Add a page named **Assistant**. The agent URL is read from configuration, so it is not hard coded.

{% tabs %}
{% highlight c# tabtitle="Pages/Assistant.cshtml.cs" %}

using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Syncfusion.A2UI.Core.Errors;
using Syncfusion.A2UI.Core.Processing;
using Syncfusion.A2UI.Core.Serialization;
using Syncfusion.A2UI.Core.State;

public class AssistantModel : PageModel
{
    private readonly MessageProcessor _processor;
    private readonly IHttpClientFactory _httpFactory;
    private readonly string _agentUrl;

    public AssistantModel(MessageProcessor processor, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _processor = processor;
        _httpFactory = httpFactory;
        _agentUrl = config["A2UIAgentUrl"] ?? "http://localhost:10004";
    }

    [BindProperty]
    public string Query { get; set; } = string.Empty;

    public SurfaceModel? Surface { get; private set; }
    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Query))
        {
            Error = "Enter a request first.";
            return Page();
        }

        var request = new
        {
            jsonrpc = "2.0",
            id = Guid.NewGuid().ToString("N"),
            method = "message/send",
            @params = new
            {
                message = new
                {
                    kind = "message",
                    messageId = Guid.NewGuid().ToString("N"),
                    role = "user",
                    parts = new[] { new { text = Query } }
                }
            }
        };

        try
        {
            var http = _httpFactory.CreateClient();
            var response = await http.PostAsJsonAsync(_agentUrl, request);
            if (!response.IsSuccessStatusCode)
            {
                Error = $"The agent returned HTTP {(int)response.StatusCode}.";
                return Page();
            }

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var envelope = doc.RootElement
                .GetProperty("result").GetProperty("artifacts")[0]
                .GetProperty("parts")[0].GetProperty("data").GetProperty("a2uiEnvelope");

            var messages = A2uiJson.ParseMessages(envelope);
            _processor.ProcessMessages(messages);

            var surfaceId = messages
                .Where(m => m.CreateSurface is not null)
                .Select(m => m.CreateSurface!.SurfaceId)
                .FirstOrDefault();
            Surface = surfaceId is null ? null : _processor.Model.GetSurface(surfaceId);
            if (Surface is null)
            {
                Error = "The agent did not create a surface. Try a different request.";
            }
        }
        catch (A2uiError ex)
        {
            Error = $"A2UI rejected the agent response: {ex.Code} - {ex.Message}";
        }
        catch (HttpRequestException)
        {
            Error = "Could not connect to the agent. Make sure it is running.";
        }

        return Page();
    }
}

{% endhighlight %}
{% highlight cshtml tabtitle="Pages/Assistant.cshtml" %}

@page
@model AssistantModel

<h3>A2UI Assistant</h3>
<form method="post">
    <textarea asp-for="Query" rows="3" placeholder="Try: show me a data grid of orders"></textarea>
    <button type="submit">Send</button>
</form>

@if (!string.IsNullOrEmpty(Model.Error))
{
    <div role="alert">@Model.Error</div>
}

@if (Model.Surface is not null)
{
    <a2ui-surface surface="@Model.Surface"></a2ui-surface>
}

{% endhighlight %}
{% endtabs %}

Set the agent address in **appsettings.json**:

{% tabs %}
{% highlight json tabtitle="appsettings.json" %}

{
  "A2UIAgentUrl": "http://localhost:10004"
}

{% endhighlight %}
{% endtabs %}

## Things to customize

* **Agent URL.** Read it from configuration or an environment variable, as shown.
* **Authentication.** Most production agents need a bearer token or API key. Add it with a `DelegatingHandler` on a named `HttpClient`.
* **Error handling.** Catch `A2uiError` separately from HTTP errors so malformed agent output is reported distinctly.
* **Processor lifetime.** `AddA2UI()` registers a scoped `MessageProcessor`, so each request gets its own surfaces. Keep this in mind when you use a shared instance in other hosting setups.
* **Security.** Treat every agent response as untrusted. Register only the catalogs you intend to expose and do not render agent-supplied HTML directly.
* **Styling.** Make sure the theme stylesheet covers every component family the agent might generate. A missing stylesheet makes a component look unstyled.

## Run the application

Start the agent, then start the application:

```bash
dotnet run
```

Browse to `/Assistant`, enter a request such as "Show me a data grid of orders", and select **Send**. The agent's reply is rendered as a Syncfusion component.

## Verify the integration

1. The agent is running and reachable at the configured URL.
2. After you select **Send**, the agent returns `200 OK` and `result.artifacts[0].parts[0].data.a2uiEnvelope` is an array.
3. The Syncfusion component is displayed with no `A2uiError` message.
4. Stop the agent and send again. The page shows the connection error message.

If a step fails, check the agent URL, that the agent is running, that `AddA2UIWithSyncfusionComponents()` is called, and that the theme stylesheet and script are in the layout.

## See also

* [Overview](./overview)
* [Getting Started](./getting-started)
* [Supported Components](./supported-components)
