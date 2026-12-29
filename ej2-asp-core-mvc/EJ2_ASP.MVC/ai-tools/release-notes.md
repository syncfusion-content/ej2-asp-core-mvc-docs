---
layout: post
title: Release Notes - ASP.NET MVC AI Coding Assistants | Syncfusion
description: Explore the release notes for Syncfusion ASP.NET MVC AI Coding Assistants, covering MCP Server updates across all versions.
control: Syncfusion ASP.NET MVC AI Coding Assistants Release Notes
platform: ej2-asp-core-mvc
publishingplatform: ##Platform_Name##
documentation: ug
---

# Syncfusion ASP.NET MVC AI Coding Assistants Release Notes

This document provides information about the changes and new features included in each version of the Syncfusion ASP.NET MVC AI Coding Assistants, including the [Syncfusion.AspNetMvc.MCP](https://www.nuget.org/packages/Syncfusion.AspNetMvc.MCP) MCP Server.

## MCP Server

**December 29, 2026**

**Features**

- Introduced remote HTTPS support for the Syncfusion ASP.NET MVC MCP Server through a Streamable HTTP endpoint.
- Added browser-based OAuth sign-in for supported MCP clients through Google, Microsoft, and Syncfusion Identity.
- Added API-key access for CI and headless agents.
- Added upgrade tools and the guided upgrade prompt for package migration planning, including `get_upgrade_versions`, `get_upgrade_guide`, and `upgrade_syncfusion`.
- Added license management tools for signed-in users, including `get_license_key` and `start_trial`.

**(v2.0.0) - September 7, 2026**

**Breaking Changes**

- Updated the MCP server to support the latest 2026-07-28 Model Context Protocol (MCP) specification, ensuring compatibility with the newest protocol standards and capabilities.

**(v1.0.0) - August 3, 2026**

**Breaking Changes**

- The [@syncfusion/aspnetmvc-assistant](https://www.npmjs.com/package/@syncfusion/aspnetmvc-assistant) npm package has been migrated to the [Syncfusion.AspNetMvc.MCP](https://www.nuget.org/packages/Syncfusion.AspNetMvc.MCP) .NET package. As part of this transition, [@syncfusion/aspnetmvc-assistant](https://www.npmjs.com/package/@syncfusion/aspnetmvc-assistant) package has been deprecated and will no longer receive updates.

- The coding assistant tool identifier has been changed from **`#SyncfusionAspNetMvcAssistant`** to **`search_docs`** for a better naming convention.
