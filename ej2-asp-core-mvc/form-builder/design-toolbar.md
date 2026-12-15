---
layout: post
title: Design Toolbar in ##Platform_Name## Form Builder control | Syncfusion
description: Learn how to configure the design toolbar, add pages, and perform undo and redo in the ##Platform_Name## Form Builder component.
platform: ej2-asp-core-mvc
control: Design Toolbar
publishingplatform: ##Platform_Name##
documentation: ug
---

# Design Toolbar in ##Platform_Name## Form Builder component

The design toolbar is displayed at the bottom center of the design canvas and provides quick access to commonly used design actions, such as add page, undo, redo, and other form-building actions.

![Form Builder design toolbar](./images/form-builder.png)

## Toolbar actions

The actions shown in the toolbar depend on the current view and form state.

| Command | Purpose |
|---|---|
| Undo `Ctrl+Z` | Reverts the most recent supported schema change. |
| Redo `Ctrl+Y` | Reapplies a reverted schema change. |
| Copy code | Copies the generated form schema. |
| Reset form | Restores the default form schema. |
| Add page | Converts the form to page layout or adds another page. |
| Go to page  | Navigates directly to the selected page. |
| Collapse or expand all pages | Changes the visibility of all page contents. |
| Build | Opens the visual design canvas. |
| JSON | Opens the JSON view of the current form schema. |
| Preview | Opens the runtime preview. |

Undo and redo are disabled when no corresponding history action is available.

## Form page

Form page organizes a form into pages and supports wizard-style form design. It is useful when a form contains many fields or when the author wants to divide a process into logical steps.

Add a page from the design toolbar, then place fields and layout components on it. Drag fields between pages to reorganize the form.

Use a page to group fields that belong to one step, such as account details, contact information, billing details, or review and confirmation. Page labels and titles can be edited on the canvas or configured through the property panel.

When the **Add Page** button is clicked for the first time, the **Go to Page** and **Collapse or Expand All Pages** buttons become visible, making it easier to design multi-page wizard forms.

![Form Builder paging](./images/form-builder-paging.png)

> See the topic [Page Tab](./form-settings#page-tab) topic for more information about form page-related options.

## Toolbar positioning

Use `DesignToolbarSettings` to configure the design toolbar's orientation and position. The toolbar supports `horizontal` and `vertical` orientations and can be positioned at any of the six supported locations on the design canvas.

**Position**: `TopCenter`, `BottomCenter`, `TopLeft`, `TopRight`, `BottomLeft`, and `BottomRight`.
**Orientation**: `Horizontal` and `Vertical`.

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/design-toolbar/tagHelper %}
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/design-toolbar/razor %}
{% endhighlight %}
{% endtabs %}
{% endif %}

![Form Builder design toolbar positioning](./images/form-builder-design-toolbar.png)
