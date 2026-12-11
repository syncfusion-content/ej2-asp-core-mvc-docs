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

The AI Assistant enables natural-language form creation and modification in the Form Builder. An author can describe a form, review the generated response, and refine it through follow-up prompts.

The assistant is an optional module. The application is responsible for connecting submitted prompts to an AI service and returning the generated result.

![AI Assistant in Form Builder](./images/form-builder-ai.png)

The assistant can be opened while designing a form or while previewing it. The event's `source` value identifies which mode initiated the request.

## Enable the AI Assistant

Inject the `AIAssistance` module before the Form Builder is initialized, then configure the assistant and handle its prompt requests. The following complete example shows the platform-specific component markup and the shared client-side setup.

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

The AI Assistant button appears in the design toolbar when the module is injected and `aiAssistantSettings.enable` is `true`. The sample's `getAIResponse` function is an application-specific placeholder; connect it to your AI service and return a schema for build requests or form data for preview requests.

## Configure the assistant

Use `aiAssistantSettings` to customize the prompt placeholder, suggested prompts, and predefined prompt-response pairs. The complete sample above configures these options during initialization. To update the suggestions later, assign the settings and call `dataBind`:

{% highlight js %}
builder.aiAssistantSettings.promptSuggestions = [
    'Create a registration form',
    'Add contact details and consent fields'
];
builder.dataBind();
{% endhighlight %}

### Configuration options

| Option | Purpose |
|---|---|
| `enable` | Enables or disables the AI Assistant feature. |
| `placeholder` | Sets the prompt text shown in the input area. |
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
builder.aiAssistantPromptRequest = function (args) {
    console.log(args.prompt);
    console.log(args.source);
};
builder.dataBind();
{% endhighlight %}

### Connect the assistant to an AI service

Implement `getAIResponse` in the complete sample to call your chosen AI service. The service response must match the request source: return a Form Builder schema for `build`, or form values for `preview`. The central part of the handler is:

{% highlight js %}
builder.aiAssistantPromptRequest = async function (args) {
    var response = await getAIResponse(args.prompt);

    if (args.source === 'build') {
        builder.schema = response;
        builder.addAIPromptResponse('The form is updated.', true, true);
    } else {
        builder.setPreviewFormData(response);
        builder.addAIPromptResponse('The form is filled.', true, true);
    }
};
builder.dataBind();
{% endhighlight %}

## Response behavior

Use `addAIPromptResponse` to return a message or generated content to the assistant. The optional `isFinalUpdate` argument indicates whether the response is complete. Set `hideDialog` to `true` to close the assistant dialog after adding the response:

{% highlight js %}
builder.addAIPromptResponse('The form is updated.', true, true);
{% endhighlight %}
