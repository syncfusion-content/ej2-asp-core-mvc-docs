---
layout: post
title: File Attachments in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about File Attachments in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# File Attachments in ##Platform_Name## AI AssistView

The `Attachment` support in AI AssistView specifies user to include file attachments along with their prompts in the AI AssistView. This enhances the interaction by allowing users to provide additional context through files. You can enable this feature using the `enableAttachments` property, and customize its behavior using the `e-aiassistview-attachmentsettings` tag helper.

## Enable attachment

You can enable the attachment by using the `enableAttachments` property. By default, it is set to `true`.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-attachments/enable-attachments/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="BannerTemplate.cs" %}
{% include code-snippet/ai-assistview/file-attachments/enable-attachments/enable-attachments.cs %}
{% endhighlight %}
{% endtabs %}

![EnableAttachments](images/enable-attachments.png)

## Configuring attachments

You can use the `e-aiassistview-attachmentsettings` tag to configure the attachments in the AI AssistView.

### Setting saveUrl and removeUrl

You can use the `saveUrl` and `removeUrl` property to add the save and remove the URL for the file uploaded in the AI AssistView.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-attachments/save-remove-url/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="BannerTemplate.cs" %}
{% include code-snippet/ai-assistview/file-attachments/save-remove-url/save-remove-url.cs %}
{% endhighlight %}
{% endtabs %}

![SaveRemoveUrl](images/save-remove-url.png)

### Setting file type

You can use the `allowedFileTypes` property to upload the specific file types in the attachment.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-attachments/file-type/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="BannerTemplate.cs" %}
{% include code-snippet/ai-assistview/file-attachments/file-type/file-type.cs %}
{% endhighlight %}
{% endtabs %}

![FileType](images/file-type.png)

### Setting file size

You can use the  `maxFileSize` property to allowed a maximum file size of the upload file in the AI AssistView. By default, it is set to `20971520` bytes.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-attachments/file-size/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="BannerTemplate.cs" %}
{% include code-snippet/ai-assistview/file-attachments/file-size/file-size.cs %}
{% endhighlight %}
{% endtabs %}

![FileSize](images/file-size.png)

### Setting maximum count
Restrict how many files can be attached at once using `maximumCount` property. The default value is `5`. If users select more than the allowed count, the maximum count reached error will be displayed.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-attachments/maximumCount/tagHelper %}
{% endhighlight %}
{% highlight c# tabtitle="MaximumCount.cs" %}
{% include code-snippet/ai-assistview/file-attachments/maximumCount/maximumCount.cs %}
{% endhighlight %}
{% endtabs %}

![MaximumCount](images/maximumCount.png)
