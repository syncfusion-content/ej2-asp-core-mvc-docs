---
layout: post
title: AI Integration with Syncfusion A2UI for ASP.NET Core | Syncfusion
description: Connect an ASP.NET Core app using Syncfusion A2UI to a remote A2UI v0.9 agent over A2A and render Syncfusion ASP.NET Core controls.
platform: ej2-asp-core-mvc
control: A2UI AI Integration
publishingplatform: ##Platform_Name##
documentation: ug
---

# AI Integration with Syncfusion ASP.NET Core A2UI

This page connects an ASP.NET Core Razor Pages application to a remote [A2UI v0.9](https://a2ui.org/specification/v0.9-a2ui/) agent. The agent speaks the [A2A](https://a2a-protocol.org/) protocol over [JSON-RPC 2.0](https://www.jsonrpc.org/specification). A2UI describes the UI messages; A2A carries them.

The [Getting Started](./getting-started) page renders a static message list. Here, a user prompt is sent to the agent, and the agent's reply is rendered as Syncfusion controls.

N> Syncfusion A2UI for ASP.NET Core is in **preview**. The package API may change before the first stable release.

## Prerequisites

* The application from [Getting Started](./getting-started), with `AddA2UIWithSyncfusionComponents()`, the tag helper, the stylesheet, the Syncfusion script, and `<a2ui-init>` in the layout.
* A running A2UI v0.9 agent that accepts the A2A `message/send` method over HTTP.

## How it works

![A2UI message processing workflow](./images/a2ui-flowchart.png)

*Figure: End-to-end A2UI message processing workflow.*

1. The user submits a prompt from the **Assistant** page.
2. The page handler sends a JSON-RPC `message/send` request. The prompt is in `params.message.parts`.
3. The agent replies with a JSON-RPC response. The A2UI messages are in `result.artifacts[0].parts[0].data.a2uiEnvelope`.
4. The handler parses the messages with `A2uiJson.ParseMessages`, and processes them with `MessageProcessor.ProcessMessages`. Malformed messages raise an `A2uiError`.
5. The handler finds the surface created by the agent and renders it with `<syncfusion-a2ui-provider>`.

## Register the HTTP client

Open **Program.cs** and register an `HttpClient` factory alongside the A2UI services.

{% tabs %}
{% highlight c# tabtitle="Program.cs" %}

using Syncfusion.AspNetCore.A2UI.Catalog;
using Syncfusion.AspNetCore.A2UI.SyncfusionComponents;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();
builder.Services.AddA2UIWithSyncfusionComponents();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();

{% endhighlight %}
{% endtabs %}

## Configure the agent address

Set the agent URL in **appsettings.json**, so it is not hard coded.

{% tabs %}
{% highlight json tabtitle="appsettings.json" %}

{
  "A2UIAgentUrl": "http://localhost:10004"
}

{% endhighlight %}
{% endtabs %}

## Create the Assistant page

Add a Razor Page named **Assistant**. The page model sends the prompt to the agent, parses the reply, and exposes the surface to render.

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

    // The surface the agent last created. Kept in a hidden field so an action
    // posted later can name the surface it came from.
    [BindProperty]
    public string? SurfaceId { get; set; }

    public async Task<IActionResult> OnPostSendAsync()
    {
        if (string.IsNullOrWhiteSpace(Query))
        {
            Error = "Enter a request first.";
            return Page();
        }

        await SendAsync(new { kind = "text", text = Query });
        return Page();
    }

    public async Task<IActionResult> OnPostActionAsync(string actionName, string componentId, string detail)
    {
        JsonElement? context = null;
        if (!string.IsNullOrWhiteSpace(detail))
        {
            using var doc = JsonDocument.Parse(detail);
            context = doc.RootElement.Clone();
        }

        var data = new
        {
            name = actionName,
            surfaceId = SurfaceId ?? "workspace",
            sourceComponentId = componentId,
            context = context
        };

        await SendAsync(new { data });
        return Page();
    }

    // Posts one message part to the agent, then processes the A2UI envelope it returns.
    private async Task SendAsync(object part)
    {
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
                    parts = new[] { part }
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
                return;
            }

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (!TryGetEnvelope(doc.RootElement, out var envelope))
            {
                // The agent sometimes replies with plain text instead of an A2UI envelope.
                Error = "The agent did not return a UI for that request. Try rephrasing it.";
                return;
            }

            var messages = A2uiJson.ParseMessages(envelope);
            _processor.ProcessMessages(messages);

            SurfaceId = messages
                .Where(m => m.CreateSurface is not null)
                .Select(m => m.CreateSurface!.SurfaceId)
                .FirstOrDefault() ?? SurfaceId;
            Surface = SurfaceId is null ? null : _processor.Model.GetSurface(SurfaceId);
            if (Surface is null)
            {
                Error = "The agent did not create a surface. Try a different request.";
            }
        }
        catch (A2uiError ex)
        {
            Error = $"A2UI rejected the agent response: {ex.Message}";
        }
        catch (HttpRequestException)
        {
            Error = "Could not connect to the agent. Make sure it is running.";
        }
    }

    // Walks result.artifacts[0].parts[0].data.a2uiEnvelope, returning false if any step is missing.
    private static bool TryGetEnvelope(JsonElement root, out JsonElement envelope)
    {
        envelope = default;
        if (!root.TryGetProperty("result", out var result) ||
            !result.TryGetProperty("artifacts", out var artifacts) || artifacts.GetArrayLength() == 0 ||
            !artifacts[0].TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0 ||
            !parts[0].TryGetProperty("data", out var data) ||
            !data.TryGetProperty("a2uiEnvelope", out envelope))
        {
            return false;
        }
        return true;
    }
}

{% endhighlight %}
{% highlight cshtml tabtitle="Pages/Assistant.cshtml" %}

@page
@model AssistantModel

<div class="assistant">
    <h3>A2UI Assistant</h3>

    <form id="assistant-form" method="post" asp-page-handler="Send" class="mb-3 d-flex gap-2">
        @Html.AntiForgeryToken()
        <input type="hidden" asp-for="SurfaceId" />
        <input type="text" id="assistant-query" asp-for="Query" class="form-control" />
        <button type="submit" class="btn btn-primary">Send</button>
    </form>

    <div id="assistant-result">
        @if (!string.IsNullOrEmpty(Model.Error))
        {
            <div role="alert">@Model.Error</div>
        }

        @if (Model.Surface is not null)
        {
            <syncfusion-a2ui-provider surface="@Model.Surface"></syncfusion-a2ui-provider>
        }
    </div>
</div>

{% endhighlight %}
{% endtabs %}

## Send control events to the agent

Buttons and other controls can send their events back to the agent. A click on a button that declares an `onClick` action is posted to the agent as a `message/send` request, and the agent's reply renders the next surface.

The round trip has three parts:

1. **Browser.** The Syncfusion control raises the event, and the A2UI bridge calls `A2uiEj2.onAction(componentId, actionName, payload)`. The page posts the action to the server.
2. **Server.** An action handler reads the action's context from the surface and sends it to the agent.
3. **Agent.** The agent receives the event as a message, and replies with a new A2UI envelope.

The model in **Pages/Assistant.cshtml.cs** handles both the prompt and the action. `OnPostActionAsync` sends the action to the agent through the same `SendAsync` helper as the prompt, so there is one code path for both.

`SendAsync` is the helper that posts a message part to the agent and processes the envelope it returns. It is the same helper that handles the prompt, so a prompt and an event use one code path.

Add the client hook to **Pages/Assistant.cshtml**. The hook posts the action to the handler and reloads the result area. Add the `__RequestVerificationToken` field to the form (`@Html.AntiForgeryToken()` inside the form), and keep the form id in sync with the script:

{% tabs %}
{% highlight cshtml tabtitle="Pages/Assistant.cshtml (script)" %}

@section Scripts {
    <script>
        A2uiEj2.onAction = function (componentId, actionName, payload) {
            var body = new FormData();
            body.append('__RequestVerificationToken', document.querySelector('#assistant-form input[name="__RequestVerificationToken"]').value);
            body.append('actionName', actionName);
            body.append('componentId', componentId);
            body.append('detail', JSON.stringify(payload && payload.detail ? payload.detail : {}));
            fetch('/Assistant?handler=Action', { method: 'POST', body: body })
                .then(function (res) { return res.text(); })
                .then(function (html) {
                    // writeBack returns an empty body; keep the current form instead of replacing it.
                    if (!html.trim()) return;
                    A2uiEj2.render(document.getElementById('assistant-result'), html);
                    A2uiEj2.run();
                });
        };
    </script>
}

{% endhighlight %}
{% endtabs %}

Once the hook is in place, a button whose agent-side definition includes `onClick` sends its action to the agent when clicked. Input values travel with the action: each bound input registers its current value, and the button resolves its context from those values before posting, so the agent gets the typed data.

Typing in an input posts a `writeBack` action so the server keeps the value. The handler returns an empty response for `writeBack`, and the hook above skips the swap, so the form stays on screen. A value is committed when the input loses focus, so a user who types and then clicks the button sends the typed value.

N> This page reloads the result area with `fetch` and `A2uiEj2.render`. A plain form post also works, but the control events then have nowhere to post to, so use the script above.

## Run the agent

The example agent is the Contoso Dynamics demo that ships in the `syncfusion-a2ui-agent` repository. To run it locally:

```bash
# 1. Clone the agent repo
git clone https://github.com/syncfusion/syncfusion-a2ui-agent.git
cd syncfusion-a2ui-agent

# 2. Install the ADK and the example package
#    Use `python -m pip` instead of `pip` so the command works on every
#    platform (Windows, macOS, Linux), even if `pip` is not on PATH.
#    On Windows, use `py -m pip …` if `python` is not on PATH.
python -m pip install -e ".[dev]"
python -m pip install -e examples

# 3. Configure your AI provider credentials
cp examples/.env.example examples/.env
# Open examples/.env and fill in AZURE_API_KEY, AZURE_API_BASE, MODEL_NAME, etc.

# 4. Start the agent as an A2A server on http://localhost:10004
python examples/generic_demo_agent.py --serve
```

**Which example should I run?** Two ship with the repository:

| Example | Port | Use it for |
| --- | --- | --- |
| `python examples/generic_demo_agent.py --serve` | `10004` | Contoso Dynamics enterprise dashboards, grounded on `demo_examples.json` (employees, sales, inventory, calendar events). The default choice for this page. |
| `python examples/flight_booking_agent.py --serve` | `10006` | SkyWave Airlines three-stage flight booking workflow (search → results → booking & confirmation). |

This page targets port `10004` (Contoso). If you switch to the SkyWave example, set `A2UIAgentUrl` in **appsettings.json** to `http://localhost:10006`.

The agent boots an HTTP server that speaks A2A `message/send` over JSON-RPC 2.0 at `/`. Leave the terminal running and start the ASP.NET Core app in a second terminal.

## Run the application

Start the agent, then start the application:

```bash
dotnet run
```

Browse to `/Assistant`, enter a request such as "Generate a data grid of orders", and select **Send**. The agent's reply renders as Syncfusion controls. Agent replies vary, so if a request returns the "did not return a UI" message, rephrase it and try again.

![A2UI assistant rendering a chart and a grid from the agent](./images/ai-integration.png)

## Verify the integration

1. The agent is running and reachable at `A2UIAgentUrl`.
2. After you select **Send**, the agent returns `200 OK`, and `result.artifacts[0].parts[0].data.a2uiEnvelope` is an array.
3. The Syncfusion control appears, and the page shows no error message.
4. Stop the agent and send again. The page shows the connection error.

If a step fails, check the agent URL, that the agent is running, that `AddA2UIWithSyncfusionComponents()` is called, and that the layout includes the stylesheet, the Syncfusion script, and `<a2ui-init>`.

## Things to customize

* **Agent URL.** Read it from configuration or an environment variable, as shown.
* **Authentication.** Most production agents need a bearer token or API key. Add it with a `DelegatingHandler` on a named `HttpClient`.
* **Error handling.** Catch `A2uiError` separately from HTTP errors, so malformed agent output is reported distinctly.
* **Processor lifetime.** `AddA2UIWithSyncfusionComponents()` registers the `MessageProcessor` per request, so each request gets its own surfaces.
* **Security.** Treat every agent response as untrusted. Register only the catalogs you intend to expose, and do not render agent-supplied HTML directly.

## See also

* [Overview](./overview)
* [Getting Started](./getting-started)
* [Supported Controls](./supported-controls)