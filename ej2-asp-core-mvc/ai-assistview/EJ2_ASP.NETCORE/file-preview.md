---
layout: post
title: File preview in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about File preview in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# File preview in ##Platform_Name## AI AssistView

When the assistant generates a file, the response shows a file card. Clicking the card opens the file in a preview pane beside the conversation when the file type can be previewed. The preview depends on the extension and MIME type of the file, not on a property.

## Opening a file preview

The file card shows the file name and its kind, for example `Markdown · MD`. Your own backend adds a generated file to the running response with the `{addResponseFile}` method, which takes the `name`, `size`, `mimeType` and `url` of the file. Click the card to open the preview pane; its close button removes the pane.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-preview/file-card/tagHelper %}
{% endhighlight %}
{% endtabs %}


## Supported file types

A type is matched by its MIME type and extension.

| Handling | File types | Behavior |
|---|---|---|
| Preview: PDF | `.pdf`, `application/pdf` | Shown in the pane. |
| Preview: image | `.png`, `.jpg`, `.jpeg`, `.gif`, `.webp`, `.svg`, any `image/*` type | Shown in the pane. |
| Preview: Markdown | `.md`, `.markdown`, `text/markdown` | Shown as rendered Markdown, with a **Code** tab for the source and a **Preview** tab that returns to the rendered view. |
| Preview: HTML | `.html`, `.htm`, `text/html` | Shown as a rendered page, with a **Code** tab for the source and a **Preview** tab that returns to the rendered view. |
| Preview: text | `.txt`, `.csv`, `.json`, `.log`, `.xml`, any `text/*`, JSON or XML type | Shown as text. |
| New browser tab | `.docx`, `.xlsx`, `.pptx`, `.zip`, `.bin` | Opened in a new tab instead of the pane. |
| Download only | Any other type | The pane says the file type cannot be previewed; use the download action. |

If a file's link has expired or cannot be loaded, the preview shows a message and the file can still be downloaded.

## File types the assistant can create

The built-in `create_file` tool creates files in these formats: `md`, `txt`, `csv`, `json`, `xml`, `html` and `svg`. The tool writes text content only, up to 512 KB; PDF, DOCX, XLSX and image files are not generated. Each created file is added to the response as a file card with the MIME type of its format, so it is previewed as described in [Supported file types](#supported-file-types).

To show a file you created yourself, call [addResponseFile](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_AddResponseFile) with the `name`, `size`, `mimeType` and `url` of the file. The sample adds HTML, JSON and SVG files from a button click.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/file-preview/create-files/tagHelper %}
{% endhighlight %}
{% endtabs %}


## See also

- [File attachments](file-attachments)
- [Methods](methods)
