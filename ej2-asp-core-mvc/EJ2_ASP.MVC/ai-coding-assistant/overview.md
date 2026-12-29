---
layout: post
title: AI Coding Assistant Overview in ##Platform_Name## controls | Syncfusion
description: Learn how Syncfusion AI Coding Assistant boost ASP.NET MVC productivity by generating accurate code snippets, examples, and contextual guidance.
control: Syncfusion AI Coding Assistant Overview
platform: ej2-asp-core-mvc
publishingplatform: ##Platform_Name##
documentation: ug
---

# Syncfusion® AI Coding Assistant Overview

The **Syncfusion<sup style="font-size:70%">&reg;</sup> AI Coding Assistant** are designed to streamline your development workflow when building ASP.NET MVC applications with Syncfusion<sup style="font-size:70%">&reg;</sup> controls. It uses contextual knowledge of the Syncfusion<sup style="font-size:70%">&reg;</sup> UI library to generate accurate code snippets, configuration examples, and guided explanations—minimizing documentation searches and maximizing productivity.

AI Coding Assistant:

* **The Syncfusion ASP.NET MVC MCP Server**
  Provides access to Syncfusion ASP.NET MVC documentation, APIs, code samples, package upgrade guidance, and license management through [MCP-compatible clients](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-client).

The MCP Server supports two connection options:

* **Remote HTTPS:** Connects to the hosted Syncfusion MCP Server through a Streamable HTTP endpoint. Supported MCP clients provide browser-based OAuth sign-in through Google, Microsoft, or Syncfusion Identity.
* **STDIO:** Runs the platform MCP Server locally. This connection requires the .NET SDK and a Syncfusion API key.

The remote HTTPS connection provides `search_docs`, `get_upgrade_versions`, `get_upgrade_guide`, `get_license_key`, `start_trial`, and the `upgrade_syncfusion` guided prompt. The STDIO connection provides `search_docs`.

## Getting Started

To use the AI Coding Assistant, you need:

* A [Syncfusion<sup style="font-size:70%">&reg;</sup> user account](https://www.syncfusion.com/account)
* An active Syncfusion<sup style="font-size:70%">&reg;</sup> license (any of the following):
  - [Commercial License](https://www.syncfusion.com/sales/pricing)
  - [Free Community License](https://www.syncfusion.com/products/communitylicense)
  - [Free Trial](https://www.syncfusion.com/account/manage-trials/start-trials)
* An active [Syncfusion API key](https://syncfusion.com/account/api-key) for the STDIO connection
* An [ASP.NET MVC application that includes SyncfusionAspNetMvc](https://ej2.syncfusion.com/aspnetmvc/documentation/getting-started/aspnet-mvc-htmlhelper)

For remote HTTPS connections, supported MCP clients authenticate through OAuth. A Syncfusion API key is used only for CI or headless agent access.

## Unlimited Access

Syncfusion<sup style="font-size:70%">&reg;</sup> offers unlimited access to the AI Coding Assistant, with no limitations on:

* Number of requests
* Controls usage
* Query types
* Usage duration

This ensures users can fully leverage Syncfusion<sup style="font-size:70%">&reg;</sup> controls to enhance their development experience without limitations.

## Best Practices

* Initial Setup: Use the tools to quickly add and configure Syncfusion<sup style="font-size:70%">&reg;</sup> controls in your ASP.NET MVC application.
* Feature Tuning: Enable or disable control features through prompt-based configuration for tailored functionality.
* Data Binding: Generate sample data for testing and prototyping. Avoid using sensitive or production data to ensure security.
* Step-by-step explanations: Use annotated code to understand control behavior. Note that the level of detail may vary depending on the tool, mode, and AI model used. Refer to the [Syncfusion<sup style="font-size:70%">&reg;</sup> ASP.NET MVC Documentation](https://ej2.syncfusion.com/aspnetmvc/documentation/getting-started/aspnet-mvc-htmlhelper) for in-depth information.
* Troubleshooting: Resolve common issues with AI-generated suggestions. For complex problems, refer to [documentation](https://ej2.syncfusion.com/aspnetmvc/documentation/getting-started/aspnet-mvc-htmlhelper) or [support](https://support.syncfusion.com/support/tickets/create).

> Always check AI-generated content and code for accuracy before using it.

## Recommendations

* Session Management: Start new sessions when switching tasks to ensure prompt relevance and maintain content focus.
* Model Compatibility: For optimal performance, use the tools with advanced AI models such as GPT-5 or Claude Sonnet 4.

## Privacy & Data Handling

The Syncfusion<sup style="font-size:70%">&reg;</sup> AI Coding Assistant is designed with privacy in mind:

* The tools do not access your project files or workspace directly.
* User prompts are not stored by any of the tools or used for any other purpose.
* Prompts are not used to train Syncfusion<sup style="font-size:70%">&reg;</sup> models.
* The assistant generates context, while the final output is handled by your selected AI model.

## See also

* Add the [SyncfusionAspNetMvc MCP Server](https://ej2.syncfusion.com/aspnetmvc/documentation/mcp) to an MCP-enabled client
* [Syncfusion<sup style="font-size:70%">&reg;</sup> ASP.NET MVC Documentation](https://ej2.syncfusion.com/aspnetmvc/documentation/getting-started/aspnet-mvc-htmlhelper)
