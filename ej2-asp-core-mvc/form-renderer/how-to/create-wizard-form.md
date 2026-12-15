---
layout: post
title: Create a form in wizard mode in ##Platform_Name## Form Renderer | Syncfusion
description: Learn how to create a multi-page wizard form with page navigation, progress, a thank-you page, and restart behavior in ##Platform_Name## Form Renderer.
platform: ej2-asp-core-mvc
control: Form Renderer
publishingplatform: ##Platform_Name##
documentation: ug
---

# Create a form in wizard mode in ##Platform_Name## Form Renderer

A wizard form divides a form into multiple pages. It is useful when a form contains many fields or when the process should guide users through a sequence of steps.

In wizard mode, the Form Renderer supports the following features:

* Displays one page at a time.
* Provides **Previous** and **Next** buttons for page navigation.
* Validates the current page before proceeding to the next page.
* Displays a **Submit** button on the final page.
* Supports an optional progress bar and thank-you page.
* Provides an optional **Restart** button after successful form submission.

## Before creating the wizard schema

Before creating the schema, identify the configuration that the wizard needs:

| Configuration | Purpose |
|---|---|
| Pages | Divide the form into logical steps and organize fields within each step. |
| Page titles and subtitles | Explain the purpose of each wizard step. |
| Navigation labels and styles | Customize the Previous and Next actions. |
| Field validation | Validate fields before the wizard moves to the next page. |
| Progress bar | Show the user's position in a multi-page wizard. |
| Thank-you page | Display a completion message after successful submission. |
| Restart button | Allow users to complete the wizard again. |

## Create the wizard schema

The form schema uses `properties` to define form fields, `layout` to define page nodes and field references, and `settings` to configure form-wide wizard behavior. The `layout` array must begin with page nodes, each containing a `children` array that references the fields defined in `properties`.

### Configure the wizard pages

Each page node defines one step in the wizard.

| Property | Purpose |
|---|---|
| `id` | Unique page identifier. |
| `name` | Programmatic page name. |
| `label` | Page label used for identification. |
| `pageTitle` | Heading displayed at the top of the page. |
| `pageSubtitle` | Supporting text displayed below the page title. |
| `hidePageHeader` | Hides the page title and subtitle when set to `true`. |
| `previousButtonText` | Sets the Previous button label. |
| `nextButtonText` | Sets the Next button label. |
| `previousButtonStyle` | Sets the Previous button style. |
| `nextButtonStyle` | Sets the Next button style. |
| `position` | Aligns the navigation buttons. |
| `children` | Contains fields and layout nodes shown on the page. |

Use `children` to place fields and layout containers on the page. A field is referenced by setting `type` to `field` and using the matching `propertyId`.

### Configure wizard settings

The `settings` object controls the wizard behavior.

| Setting | Purpose |
|---|---|
| `formType` | Set to `wizard` to enable page-based form rendering. |
| `showProgressbar` | Displays a progress indicator when the wizard has multiple pages. |
| `progressbarPosition` | Places the progress indicator at `Top` or `Bottom`. |
| `showThankYouPage` | Displays a completion page after successful submission. |
| `thankYouPageContent` | Defines the HTML content shown on the thank-you page. |
| `showRestartButton` | Adds a restart button to the thank-you page. |
| `restartButton` | Configures the restart button label and style. |

The first page is displayed when the wizard is rendered. The Form Renderer adds the Previous and Next buttons automatically.

### Validation behavior for multi-page wizard forms

Fields on each page support standard validation properties. The Form Renderer validates the current page before allowing users to proceed to the next page. This validation behavior applies to navigation through both the **Next** button and the progress bar.

### Schema example

The form schema for multi-page wizard forms must be configured as follows:

```json
{
    "version": "0.1.0",
    "properties": {
        "email": {
            "id": "email",
            "name": "email",
            "label": "Email address",
            "type": "string",
            "widget": "textbox",
            "required": true
        },
        "password": {
            "id": "password",
            "name": "password",
            "label": "Password",
            "type": "string",
            "widget": "textbox",
            "textboxType": "password",
            "required": true
        },
        "firstName": {
            "id": "firstName",
            "name": "firstName",
            "label": "First name",
            "type": "string",
            "widget": "textbox",
            "required": true
        },
        "phone": {
            "id": "phone",
            "name": "phone",
            "label": "Phone number",
            "type": "string",
            "widget": "inputMask",
            "mask": "(000) 000-0000"
        }
    },
    "layout": [
        {
            "type": "page",
            "id": "account-page",
            "name": "account",
            "label": "Account",
            "pageTitle": "Create your account",
            "pageSubtitle": "Enter your login details",
            "nextButtonText": "Continue",
            "nextButtonStyle": "primary",
            "children": [
                { "type": "field", "propertyId": "email" },
                { "type": "field", "propertyId": "password" }
            ]
        },
        {
            "type": "page",
            "id": "contact-page",
            "name": "contact",
            "label": "Contact",
            "pageTitle": "Contact information",
            "pageSubtitle": "Tell us how we can reach you",
            "previousButtonText": "Back",
            "previousButtonStyle": "flat",
            "children": [
                { "type": "field", "propertyId": "firstName" },
                { "type": "field", "propertyId": "phone" }
            ]
        }
    ],
    "settings": {
        "name": "Registration Form",
        "formType": "wizard",
        "showProgressbar": true,
        "progressbarPosition": "Top",
        "showThankYouPage": true,
        "thankYouPageContent": "<h2 style=\"text-align: center;\">Thank you for registering</h2>",
        "showRestartButton": true,
        "restartButton": [
            {
                "label": "Start again",
                "style": "primary"
            }
        ]
    }
}
```

Bind the resulting schema to the Form Renderer `schema` property:

{% if page.publishingplatform == "aspnet-core" %}
{% highlight cshtml %}
<ejs-formrenderer id="wizardForm" schema="Model.WizardSchema"></ejs-formrenderer>
{% endhighlight %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% highlight cshtml %}
@Html.EJS().FormRenderer("wizardForm").Schema(ViewData["wizardSchema"]).Render()
{% endhighlight %}
{% endif %}

![Wizard form in Form Renderer](../images/paging.gif)