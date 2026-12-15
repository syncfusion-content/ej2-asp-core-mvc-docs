---
layout: post
title: Exporting, Importing in ##Platform_Name## Form Builder control | Syncfusion
description: Learn how to export and import in the ##Platform_Name## Form Builder control to reuse the generated schema in Form Renderer or continue editing an existing schema.
platform: ej2-asp-core-mvc
control: Exporting and Importing
publishingplatform: ##Platform_Name##
documentation: ug
---

# Exporting and Importing in ##Platform_Name## Form Builder component

The Form Builder supports exporting the generated form schema for reuse in the Form Renderer control and importing an existing schema back into the builder for further editing.

## Export form schema

You can export the generated form schema by clicking the **Export** button in the toolbar at the top of the Form Builder control. The exported schema includes the form structure, field configuration, and other properties required to recreate the form.

You can use the exported schema in the Form Renderer control to render the same form at runtime.

### Disabling the export

{% if page.publishingplatform == "aspnet-mvc" %}

Exporting can be disabled in the Form Builder component by setting the [AllowExport](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.FormBuilder.FormBuilder.html#Syncfusion_EJ2_FormBuilder_FormBuilder_AllowExport) property to `false`. The default value of the property is `true`.

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/disable-export/razor %}
{% endhighlight %}

{% highlight c# tabtitle="HomeController.cs" %}
{% include code-snippet/form-builder/disable-export/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% elsif page.publishingplatform == "aspnet-core" %}

Exporting can be disabled in the Form Builder component by setting the [allowExport](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.FormBuilder.FormBuilder.html#Syncfusion_EJ2_FormBuilder_FormBuilder_AllowExport) property to `false`. The default value of the property is `true`.

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/disable-export/tagHelper %}
{% endhighlight %}

{% highlight c# tabtitle="HomeController.cs" %}
{% include code-snippet/form-builder/disable-export/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% endif %}


The output will appear as follows:

![Disabling the export](./images/form-builder-export.png)

## Import form schema

A form schema can be imported into the Form Builder component using the **Import** button in the top toolbar. This feature allows users to load a complete form schema, reuse previously exported schemas, and modify them as needed.

![Import schema dialog](./images/form-builder-import-schema.png)

The import process validates the schema before applying it to the Form Builder. If the JSON is invalid or the schema is unsupported, the import is rejected, and the existing form remains unchanged.

{% if page.publishingplatform == "aspnet-mvc" %}
File upload is disabled by default. Set `EnableFileUploadImport` to `true` to enable the upload option.
{% elsif page.publishingplatform == "aspnet-core" %}
File upload is disabled by default. Set `enableFileUploadImport` to `true` to enable the upload option.
{% endif %}

{% if page.publishingplatform == "aspnet-mvc" %}

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/import-cs1/razor %}
{% endhighlight %}

{% highlight c# tabtitle="FormBuilderController.cs" %}
{% include code-snippet/form-builder/import-cs1/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% elsif page.publishingplatform == "aspnet-core" %}

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/import-cs1/tagHelper %}
{% endhighlight %}

{% highlight c# tabtitle="ExportImport.cs" %}
{% include code-snippet/form-builder/import-cs1/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% endif %}

### Setting form schema programmatically

{% if page.publishingplatform == "aspnet-mvc" %}

To import a form, assign the exported schema to the [Schema](https://help.syncfusion.com/cr/aspnetmvc-js2/Syncfusion.EJ2.FormBuilder.FormBuilder.html#Syncfusion_EJ2_FormBuilder_FormBuilder_Schema) property of the Form Builder. This loads the form definition into the builder so that you can continue editing it.

{% elsif page.publishingplatform == "aspnet-core" %}

To import a form, assign the exported schema to the [schema](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.FormBuilder.FormBuilder.html#Syncfusion_EJ2_FormBuilder_FormBuilder_Schema) property of the Form Builder. This loads the form definition into the builder so that you can continue editing it.

{% endif %}

The following example shows how to import a schema object to the Form Builder.

{% if page.publishingplatform == "aspnet-mvc" %}

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/import/razor %}
{% endhighlight %}

{% highlight c# tabtitle="FormBuilderController.cs" %}
{% include code-snippet/form-builder/import/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% elsif page.publishingplatform == "aspnet-core" %}

{% tabs %}

{% highlight cshtml tabtitle="CSHTML" %}
{% include code-snippet/form-builder/import/tagHelper %}
{% endhighlight %}

{% highlight c# tabtitle="ExportImport.cs" %}
{% include code-snippet/form-builder/import/controller.cs %}
{% endhighlight %}

{% endtabs %}

{% endif %}

![Import schema property](./images/form-builder-schema-import.png)