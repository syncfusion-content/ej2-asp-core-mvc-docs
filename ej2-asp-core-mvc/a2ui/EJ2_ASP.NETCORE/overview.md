---
layout: post
title: Overview of Syncfusion A2UI for ASP.NET Core | Syncfusion
description: Learn how Syncfusion A2UI for ASP.NET Core connects the A2UI v0.9 protocol with Syncfusion ASP.NET Core components to build agent-driven user interfaces.
platform: ej2-asp-core-mvc
control: A2UI Overview
publishingplatform: ##Platform_Name##
documentation: ug
---

# Syncfusion ASP.NET Core A2UI Overview

The Syncfusion A2UI for ASP.NET Core package connects the [A2UI v0.9](https://a2ui.org/specification/v0.9-a2ui/) agent-to-UI protocol with Syncfusion ASP.NET Core (EJ2) components. An AI agent streams structured UI messages instead of raw HTML or plain text, and the host application renders them as interactive, data-bound Syncfusion components such as **DataGrid**, **Chart**, **Scheduler**, **Kanban**, and **RichTextEditor**.

The runtime is made of two NuGet packages:

* **`Syncfusion.A2UI.Core`**: the framework-agnostic protocol engine (message processing, surface state, data binding, and validation). It is shared with the other Syncfusion A2UI adapters.
* **`Syncfusion.AspNetCore.A2UI`**: the ASP.NET Core renderer. It provides the `<syncfusion-a2ui-provider>` tag helper, the 18 A2UI primitives as HTML fallbacks, and 103 Syncfusion ASP.NET Core component adapters.

N> Syncfusion A2UI for ASP.NET Core is in **preview**. The package API, catalog ID, and validation schemas may change before the first stable release. The A2UI v0.9 wire format is stable.

## Prerequisites

* An ASP.NET Core application (Razor Pages or MVC) on **.NET 8, .NET 10, or .NET 11**.
* An [A2UI v0.9-compatible agent](https://a2ui.org/specification/v0.9-a2ui/) that emits the `createSurface`, `updateComponents`, `updateDataModel`, and `deleteSurface` messages.
* A registered [Syncfusion license key](https://ej2.syncfusion.com/aspnetcore/documentation/licensing/overview).

## How it works

1. The user sends a prompt to an A2UI v0.9-compatible agent.
2. The agent returns a list of A2UI messages.
3. The page passes the messages to the `MessageProcessor` resolved from dependency injection. The processor validates each message and builds a `SurfaceModel`.
4. The page hands the `SurfaceModel` to the `<syncfusion-a2ui-provider>` tag helper, which renders every component with its Syncfusion ASP.NET Core adapter. The layout includes the `<a2ui-init>` tag after the Syncfusion script to start the components.
5. The agent can send more messages to update the surface or replace it.

Invalid agent output is rejected with a clear `A2uiError` instead of failing silently.

## Core concepts

| Term | Description |
| --- | --- |
| Agent | Any AI application that produces A2UI v0.9 messages. |
| `MessageProcessor` | Validates messages and assembles surfaces. Registered by `AddA2UI()` or `AddA2UIWithSyncfusionComponents()`. |
| `SurfaceModel` | The in-memory tree of components for one `surfaceId`. |
| Catalog | Maps component names such as `SyncfusionDataGrid` to renderers. The combined catalog ID is `syncfusion-a2ui-catalog`. |
| `DataModel` | Key-value store addressed by JSON Pointer paths such as `/orders`, used for data binding. |
| `<syncfusion-a2ui-provider>` | Tag helper that renders a `SurfaceModel`. |

## What you get in the package

* **18 A2UI primitives** as HTML fallbacks: `Text`, `Image`, `Icon`, `Video`, `AudioPlayer`, `Card`, `Tabs`, `Modal`, `Row`, `Column`, `List`, `Divider`, `Button`, `TextField`, `CheckBox`, `ChoicePicker`, `Slider`, and `DateTimeInput`.
* **103 Syncfusion ASP.NET Core components**, including data, charts, scheduling, navigation, inputs, editors, and document components. See [Supported Components](./supported-components).
* **`AddA2UI()`** to register the HTML fallback catalog only, and **`AddA2UIWithSyncfusionComponents()`** to register the combined catalog.
* **Live input values.** Text boxes, dropdowns, checkboxes, and other bound inputs send the value the user entered with each action, so a Submit or Sign In click carries the typed data.
* **Syncfusion events as A2UI actions.** Each component declares its events as `onX` actions, for example `onChange`, `onBeforeOpen`, or `onClicked`.

## When to use it

Use Syncfusion A2UI for ASP.NET Core when you want an agent to produce interactive Syncfusion components in an ASP.NET Core app and you want every agent message validated against a bundled schema.

Do not use it when the agent does not emit A2UI v0.9 messages, or when you need full control over the exact markup the agent produces. The catalog decides what can be rendered.

## Need help?

* [Syncfusion support ticket](https://www.syncfusion.com/support/directtrac/incidents/newincident)
* [Syncfusion community forum](https://www.syncfusion.com/forums/aspnetcore-js2)

## See also

* [Getting Started](./getting-started)
* [AI Integration](./ai-integration)
* [Supported Components](./supported-components)
* [A2UI v0.9 protocol](https://a2ui.org/specification/v0.9-a2ui/)
