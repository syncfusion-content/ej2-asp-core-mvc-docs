---
layout: post
title: AI Assistant in ##Platform_Name## Form Builder control | Syncfusion
description: Learn how to enable and configure the AI Assistant in the ##Platform_Name## Form Builder control.
platform: ej2-asp-core-mvc
control: AI Assistant
publishingplatform: ##Platform_Name##
documentation: ug
---

# AI Assistant in ##Platform_Name## Form Builder component

The AI Assistant supports natural-language form creation and modification in the Form Builder. Users can describe the form they need, review the generated results, and iteratively refine the form using follow-up prompts, reducing manual configuration.

The AI Assistant is an optional, injectable feature that keeps the default Form Builder bundle focused and allows applications to enable AI capabilities only when needed. Users are responsible for integrating their AI service to process prompt requests and return generated results.

![AI Assistant in Form Builder](./images/form-builder-ai.png)

After enabling and injecting the AI Assistant module, users can open the AI Assistant from the design toolbar and enter a prompt. The AI service processes the request and automatically updates the Form Builder, enabling users to create and refine forms using natural language.

## Enable the AI Assistant

Inject the `AIAssistance` module and set `aiAssistantSettings.enable` to **true** to enable the AI Assistant. The AI Assistant button appears in the design toolbar when both conditions are met.

> The AI Assistant can be opened in either design or preview mode. The event argument's `source` property identifies the mode from which the request was initiated.

{% if page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/ai-assistant-cs1/razor %}
{% endhighlight %}

{% highlight c# tabtitle="HomeController.cs" %}
{% include code-snippet/form-builder/ai-assistant-cs1/controller.cs %}
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/ai-assistant-cs1/tagHelper %}
{% endhighlight %}
{% endtabs %}
{% endif %}

In the above code, **getAIResponse** is a user-defined method that sends requests to an AI service and receives the generated responses.

## Configure the assistant

Use `aiAssistantSettings` to customize the AI Assistant interface. These settings allow users to configure the prompt placeholder, suggested prompts, predefined prompt-response pairs, banner template, and toolbar behavior.

The following example demonstrates how to configure suggested prompts to help users get started with common form creation requests:

{% highlight c# %}
<ejs-form-builder id="form-builder-control" aiAssistantSettings="@(new AIAssistantSettings
{
    Enable = true,
    Placeholder = "Create a customer feedback form",
    PromptSuggestions = new []
    {
        "Create a registration form",
        "Add contact details and consent fields"
    },
    Prompts = new Dictionary<string, string>
    {
        { "Create a login form", "A login form with email, password, and submit fields" },
    }
})">
</ejs-form-builder>
{% endhighlight %}

### Configuration options

| Option | Purpose |
|---|---|
| `enable` | Enables or disables the AI Assistant feature. |
| `placeholder` | Sets the placeholder text shown in the input area. |
| `promptSuggestions` | Displays suggested natural-language prompts. |
| `prompts` | Provides predefined prompt and response pairs. |
| `bannerTemplate` | Customizes the banner content shown by the assistant. |
| `headerToolbarSettings` | Customizes the header toolbar. |
| `promptToolbarSettings` | Customizes the prompt editor toolbar. |
| `responseToolbarSettings` | Customizes the response toolbar. |
| `stopRespondingClick` | Handles cancellation of an active AI request. |

## Handle AI prompt requests

The `aiAssistantPromptRequest` event is raised when an author submits a prompt. The event arguments provide:

- `prompt`: the submitted natural-language prompt.
- `request`: the underlying prompt request.
- `source`: `build` or `preview`, identifying where the assistant was opened.

Use the event's `source` value to load a generated schema in build mode or fill preview form data in preview mode.

The complete sample includes a handler that calls an AI service. To inspect submitted prompts while developing, use a handler such as the following:

{% highlight js %}
async function onAIAssistantPromptRequest(args) {
    console.log(args.prompt);
    console.log(args.source);
};
{% endhighlight %}

### Connect the assistant to an AI service

Implement `getAIResponse` in the complete sample to call your chosen AI service. The service response must match the request source: return a Form Builder schema for `build`, or form values for `preview`. The central part of the handler is:

{% highlight js %}
async function onAIAssistantPromptRequest(args) {
    var response = await getAIResponse(args.prompt);

    if (args.source === 'build') {
        builder.schema = response;
        builder.addAIPromptResponse('The form is updated.', true, true);
    } else {
        builder.setPreviewFormData(response);
        builder.addAIPromptResponse('The form is filled.', true, true);
    }
};
{% endhighlight %}

## Response behavior

Use `addAIPromptResponse` to return a message or generated content to the assistant. The optional `isFinalUpdate` argument indicates whether the response is complete. Set `hideDialog` to `true` to close the assistant dialog after adding the response:

{% highlight js %}
builder.addAIPromptResponse('The form is updated.', true, true);
{% endhighlight %}
