---
layout: post
title: Editing in ##Platform_Name## Form Builder control | Syncfusion
description: Learn about inline editing, field resizing, and tree view editing in the ##Platform_Name## Form Builder control.
platform: ej2-asp-core-mvc
control: Editing
publishingplatform: ##Platform_Name##
documentation: ug
---

# Editing the form in ##Platform_Name## Form Builder component

The Form Builder provides several ways to edit a form without leaving the design experience, including updating text directly on the canvas and adjusting field widths.

## Inline editing

Inline editing enables supported text values to be updated directly on the form canvas. It streamlines common content updates by eliminating the need to open the property panel for each change.

When the inline editing is enabled, users can edit content such as labels, descriptions, titles, and options for multiple-choice form fields directly on the form canvas.

{% if page.publishingplatform == "aspnet-mvc" %}
Inline editing is disabled by default. To enable it, set the `EnableInlineEditing` property to true.
{% elsif page.publishingplatform == "aspnet-core" %}
Inline editing is disabled by default. To enable it, set the `enableInlineEditing` property to true.
{% endif %}

{% if page.publishingplatform == "aspnet-core" %}
{% tabs %}
{% highlight cshtml tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/editing-cs1/tagHelper %}
{% endhighlight %}
{% endtabs %}
{% elsif page.publishingplatform == "aspnet-mvc" %}
{% tabs %}
{% highlight razor tabtitle="Index.cshtml" %}
{% include code-snippet/form-builder/editing-cs1/razor %}
{% endhighlight %}
{% endtabs %}
{% endif %}

![Inline editing in Form Builder](./images/form-builder-inline-editing.gif)

## JSON editor

The JSON view in the design toolbar displays the current form schema in a formatted, readable JSON editor. Users can directly edit the schema, and the changes are automatically reflected in the design canvas.

Click the **Build** button in the design toolbar to return to the visual designer after applying schema changes. Users can switch between the design and JSON views without recreating the form.

![JSON code editor in Form Builder](./images/form-builder-json-editor.gif)

## Resize

The design canvas provides resize handles for fields. Drag a handle horizontally to change a field's width. The builder converts the width into a table-based layout, so the field can be arranged beside other fields without manually setting any column values.

When a form field is resized, the Form Builder automatically encloses it within a table layout, which is also reflected in the form schema. If a field is resized alongside another field, the Form Builder preserves the shared row and adjusts the layout accordingly.

![Resizing a field in Form Builder](./images/form-builder-resize.gif)

## Tree Navigation

The **Tree** tab in the left pane displays the form hierarchy. It helps users understand how fields are nested inside pages, panels, tables, tabs, cards, and other layout containers.

The tree view reflects the current form schema. When a field is selected, duplicated, or deleted in the tree, the design canvas and form schema are updated together.

In the tree layout, clicking a tree view item selects the corresponding form field and opens the properties panel for further editing. Hovering over a tree view item displays the **Duplicate** and **Delete** buttons, allowing users to perform these actions directly from the tree view.

![Tree view in Form Builder](./images/form-builder-tree.png)
