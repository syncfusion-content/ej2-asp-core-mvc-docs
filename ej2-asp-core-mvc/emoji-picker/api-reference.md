---
layout: post
title: API reference in ##Platform_Name## Emoji Picker | Syncfusion
description: Reference of the properties, client-side methods, and events of the Syncfusion ##Platform_Name## Emoji Picker, with their default values.
platform: ej2-asp-core-mvc
control: API Reference
publishingplatform: ##Platform_Name##
documentation: ug
---

# API reference in ##Platform_Name## Emoji Picker

This page lists the settings, methods, and events of the Emoji Picker. The tag helper attribute and the HTML helper builder method have the same name, with the first letter in lower case for the attribute.

For the complete class reference, see the [Emoji Picker API reference](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.EmojiPicker.EmojiPicker.html).

## Settings

| Setting | Tag helper attribute | HTML helper method | Type | Default | Description |
|---|---|---|---|---|---|
| `CssClass` | `cssClass` | `CssClass(string)` | `string` | `""` | CSS classes added to the button and the popup. |
| `Disabled` | `disabled` | `Disabled(bool)` | `bool` | `false` | Disables the Emoji Picker. |
| `EnablePersistence` | `enablePersistence` | `EnablePersistence(bool)` | `bool` | `false` | Keeps the recent items in local storage. |
| `EnableRtl` | `enableRtl` | `EnableRtl(bool)` | `bool` | `false` | Renders the Emoji Picker from right to left. |
| `EnableSearch` | `enableSearch` | `EnableSearch(bool)` | `bool` | `true` | Shows the search box in the popup. |
| `FocusOnClose` | `focusOnClose` | `FocusOnClose(bool)` | `bool` | `true` | Returns the focus to the Emoji Picker when the popup closes. |
| `IconCss` | `iconCss` | `IconCss(string)` | `string` | `"e-icons e-emoji"` | CSS classes of the button icon. |
| `ItemTemplate` | `itemTemplate` | `ItemTemplate(string)` | `string` | `null` | Template string or selector of the item template. |
| `Items` | `<e-emojipicker-items>` | `Items(...)` | `List<EmojiPickerItem>` | `null` | Items of the palette. The built-in set is used when it is empty. |
| `Locale` | `locale` | `Locale(string)` | `string` | `""` | Culture used for the texts. |
| `PopupHeight` | `popupHeight` | `PopupHeight(string)` | `string` | `"auto"` | Height of the popup. |
| `PopupWidth` | `popupWidth` | `PopupWidth(string)` | `string` | `"auto"` | Width of the popup. |
| `RelateTo` | `relateTo` | `RelateTo(string)` | `string` | `null` | Element or selector that the popup is positioned relative to. |
| `ShowButton` | `showButton` | `ShowButton(bool)` | `bool` | `true` | Renders the built-in button. |
| `ShowRecent` | `showRecent` | `ShowRecent(bool)` | `bool` | `true` | Shows the Recently Used category. |

### Item settings

Each item in `Items` has the following settings.

| Setting | Tag helper attribute | Item builder method | Type | Description |
|---|---|---|---|---|
| `Value` | `value` | `Value(string)` | `string` | The character shown and returned when selected. |
| `Name` | `name` | `Name(string)` | `string` | The name used as the tooltip, accessible name, and search text. |
| `Keywords` | `keywords` | `Keywords(string[])` | `string[]` | Additional search terms. |
| `GroupBy` | `groupBy` | `GroupBy(string)` | `string` | The category of the item. |

## Client-side methods

| Method | Returns | Description |
|---|---|---|
| `show()` | `void` | Opens the popup. |
| `hide()` | `void` | Closes the popup. |
| `toggle()` | `void` | Opens or closes the popup. |
| `isOpen()` | `boolean` | Returns `true` when the popup is open. |
| `focusIn()` | `void` | Sets the focus to the Emoji Picker. |
| `recordRecent(item)` | `void` | Adds an item with a `value` string to the recent items. |
| `destroy()` | `void` | Removes the Emoji Picker from the page. |

## Events

| Event | Tag helper attribute | HTML helper method | Arguments |
|---|---|---|---|
| Created | `created` | `Created(string)` | `Event` |
| BeforeOpen | `beforeOpen` | `BeforeOpen(string)` | `EmojiPickerBeforeOpenCloseEventArgs` |
| Open | `open` | `Open(string)` | `EmojiPickerOpenCloseEventArgs` |
| BeforeClose | `beforeClose` | `BeforeClose(string)` | `EmojiPickerBeforeOpenCloseEventArgs` |
| Close | `close` | `Close(string)` | `EmojiPickerOpenCloseEventArgs` |
| Select | `select` | `Select(string)` | `EmojiSelectEventArgs` |
| Search | `search` | `Search(string)` | `EmojiSearchEventArgs` |
| Destroyed | `destroyed` | `Destroyed(string)` | `Event` |

For the event arguments, see [Events](./events).
