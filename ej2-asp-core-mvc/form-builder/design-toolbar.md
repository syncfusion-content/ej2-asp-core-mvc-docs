---
layout: post
title: Design Toolbar in ##Platform_Name## Form Builder control | Syncfusion
description: Learn how to use the design toolbar, paging, and undo or redo in the ##Platform_Name## Form Builder control.
platform: ej2-asp-core-mvc
control: Design Toolbar
publishingplatform: ##Platform_Name##
documentation: ug
---

# Design Toolbar in ##Platform_Name## Form Builder component

The design toolbar is displayed at the bottom center of the design canvas and provides quick access to commonly used actions, including paging, undo, redo, and form-building commands.

![Form Builder design toolbar](./images/form-builder.png)

## Toolbar actions

The actions shown in the toolbar depend on the current view and form state.

| Command | Purpose |
|---|---|
| Undo | Reverts the most recent supported schema change. |
| Redo | Reapplies a reverted schema change. |
| Copy code | Copies the generated form schema. |
| Reset form | Restores the default form schema. |
| Add page | Converts the form to page layout or adds another page. |
| Go to page | Navigates directly to the selected page. |
| Collapse or expand all pages | Changes the visibility of all page contents. |
| Build | Opens the visual design canvas. |
| JSON | Opens the JSON view of the current form schema. |
| Preview | Opens the runtime preview. |

Undo and redo are disabled when no corresponding history action is available.

## Paging

Paging organizes a form into pages and supports wizard-style form design. It is useful when a form contains many fields or when the author wants to divide a process into logical steps.

Add a page from the design toolbar, then place fields and layout components on it. Drag fields between pages to reorganize the form.

Use a page to group fields that belong to one step, such as account details, contact information, billing details, or review and confirmation. Page labels and titles can be edited on the canvas or configured through the property panel.

![Form Builder paging](./images/form-builder-paging.png)

## Undo and redo

The design toolbar includes undo and redo commands:

- Undo: `Ctrl+Z`
- Redo: `Ctrl+Y`

## Toolbar positioning

The design toolbar can be horizontal or vertical and placed in one of six supported canvas positions. Configure the client-side Form Builder instance after the MVC helper or Core Tag Helper has initialized it:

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

The available `position` values are `TopCenter`, `BottomCenter`, `TopLeft`, `TopRight`, `BottomLeft`, and `BottomRight`. The available `orientation` values are `Horizontal` and `Vertical`.

![Form Builder design toolbar positioning](./images/form-builder-design-toolbar.png)
