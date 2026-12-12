---
layout: post
title: Editing in ##Platform_Name## Form Builder control | Syncfusion
description: Learn about inline editing, field resizing, and tree view editing in the ##Platform_Name## Form Builder control.
platform: ej2-asp-core-mvc
control: Editing
publishingplatform: ##Platform_Name##
documentation: ug
---

# Editing in ##Platform_Name## Form Builder component

The Form Builder provides several ways to edit a form without leaving the design experience, including updating text directly on the canvas and adjusting field widths.

## Inline editing

Inline editing lets you update supported text values directly on the form canvas, including labels, descriptions, titles, and options.

Inline editing is disabled by default. Inject the `InlineEditing` module before the Form Builder is initialized:

{% highlight js %}
ej.formbuilder.FormBuilder.Inject(ej.formbuilder.InlineEditing);
{% endhighlight %}

After the MVC helper or Core Tag Helper has initialized the Form Builder, enable inline editing on its client-side instance:

{% highlight js %}
document.addEventListener('DOMContentLoaded', function () {
    var builder = document.getElementById('formBuilder').ej2_instances[0];
    builder.enableInlineEditing = true;
    builder.dataBind();
});
{% endhighlight %}

![Inline editing in Form Builder](./images/form-builder-inline-editing.gif)

## JSON editor

The JSON view displays the current form schema in a formatted editor. You can edit the schema directly, and the changes are reflected in the design canvas.

![JSON code editor in Form Builder](./images/form-builder-json-editor.gif)

## Resize

Drag a field's resize handle horizontally to change its width. The builder updates the field width in the schema and adjusts the layout when fields share a row.

![Resizing a field in Form Builder](./images/form-builder-resize.gif)

## Tree view

The **Tree** tab in the left pane displays the form hierarchy. It shows how fields are nested inside pages, panels, tables, tabs, cards, and other layout containers. Selecting, duplicating, or deleting a field in the tree updates the design canvas and form schema.

![Tree view in Form Builder](./images/form-builder-tree.png)
