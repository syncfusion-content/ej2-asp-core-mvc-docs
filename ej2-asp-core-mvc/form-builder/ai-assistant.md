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

Inject the `AIAssistance` module before the Form Builder is initialized.

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Default.cshtml" %}
<script>
ej.formbuilder.FormBuilder.Inject(ej.formbuilder.AIAssistance);
</script>
<ejs-form-builder id="formBuilder"></ejs-form-builder>
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
<script>
ej.formbuilder.FormBuilder.Inject(ej.formbuilder.AIAssistance);
</script>
@Html.EJS().FormBuilder("formBuilder").Render()
{% endhighlight %}
{% endtabs %}
{% endif %}

The AI Assistant button appears in the design toolbar when the module is injected and `aiAssistantSettings.enable` is `true`.

## Configure the assistant

Use `aiAssistantSettings` to customize the prompt placeholder, suggested prompts, and predefined prompt-response pairs.

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Default.cshtml" %}
<ejs-form-builder id="formBuilder"></ejs-form-builder>
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
    builder.aiAssistantSettings = {
        enable: true,
        placeholder: 'Create a customer feedback form',
        promptSuggestions: [
            'Create a registration form',
            'Add contact details and consent fields'
        ],
        prompts: [
            {
                prompt: 'Create a login form',
                response: 'A login form with email, password, and submit fields'
            }
        ]
    };
    builder.dataBind();
});
</script>
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
@Html.EJS().FormBuilder("formBuilder").Render()
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
    builder.aiAssistantSettings = {
        enable: true,
        placeholder: 'Create a customer feedback form',
        promptSuggestions: [
            'Create a registration form',
            'Add contact details and consent fields'
        ],
        prompts: [
            {
                prompt: 'Create a login form',
                response: 'A login form with email, password, and submit fields'
            }
        ]
    };
    builder.dataBind();
});
</script>
{% endhighlight %}
{% endtabs %}
{% endif %}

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

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Default.cshtml" %}
<ejs-form-builder id="formBuilder"></ejs-form-builder>
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
    builder.aiAssistantPromptRequest = function (args) {
        console.log(args.prompt);
        console.log(args.source);
    };
    builder.dataBind();
});
</script>
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
@Html.EJS().FormBuilder("formBuilder").Render()
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
    builder.aiAssistantPromptRequest = function (args) {
        console.log(args.prompt);
        console.log(args.source);
    };
    builder.dataBind();
});
</script>
{% endhighlight %}
{% endtabs %}
{% endif %}

### Connect the assistant to an AI service

The following example shows the application flow. Implement `getAIResponse` to call the AI service used by your application.

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Default.cshtml" %}
<ejs-form-builder id="formBuilder"></ejs-form-builder>
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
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
});

async function getAIResponse(prompt) {
    throw new Error('Implement this function using your AI service.');
}
</script>
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
@Html.EJS().FormBuilder("formBuilder").Render()
<script>
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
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
});

async function getAIResponse(prompt) {
    throw new Error('Implement this function using your AI service.');
}
</script>
{% endhighlight %}
{% endtabs %}
{% endif %}

## Response behavior

Use `addAIPromptResponse` to return text or an object to the hosted assistant. The optional `isFinalUpdate` argument indicates whether the response is complete. Set `hideDialog` to `true` to close the assistant dialog after the response is added.

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Default.cshtml" %}
<script>
var builder = document.getElementById('formBuilder').ej2_instances[0];
builder.addAIPromptResponse('The form is updated.', true, true);
</script>
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
<script>
var builder = document.getElementById('formBuilder').ej2_instances[0];
builder.addAIPromptResponse('The form is updated.', true, true);
</script>
{% endhighlight %}
{% endtabs %}
{% endif %}
