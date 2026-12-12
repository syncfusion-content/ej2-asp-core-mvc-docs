---
layout: post
title: Accessibility in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Accessibility in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: Accessibility
publishingplatform: ##Platform_Name##
documentation: ug
---

# Accessibility in ##Platform_Name## AI AssistView

The AI AssistView control followed the accessibility guidelines and standards, including [ADA](https://www.ada.gov/), [Section 508](https://www.section508.gov/), [WCAG 2.2](https://www.w3.org/TR/WCAG22/) standards, and [WCAG roles](https://www.w3.org/TR/wai-aria/#roles) that are commonly used to evaluate accessibility.

The accessibility compliance for the AI AssistView control is outlined below.

| Accessibility Criteria | Compatibility |
| -- | -- |
| [WCAG 2.2 Support](../common/accessibility#accessibility-standards) | AA |
| [Section 508 Support](../common/accessibility#accessibility-standards) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Screen Reader Support](../common/accessibility#screen-reader-support) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Right-To-Left Support](../common/accessibility#right-to-left-support) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Color Contrast](../common/accessibility#color-contrast) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Mobile Device Support](../common/accessibility#mobile-device-support) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Keyboard Navigation Support](../common/accessibility#keyboard-navigation-support) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |
| [Accessibility Checker Validation](../common/accessibility#ensuring-accessibility) | <img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> |

<style>
    .post .post-content img {
        display: inline-block;
        margin: 0.5em 0;
    }
</style>

<div><img src="https://cdn.syncfusion.com/content/images/documentation/full.png" alt="Yes"> - All features of the component meet the requirement.</div>

<div><img src="https://cdn.syncfusion.com/content/images/documentation/partial.png" alt="Intermediate"> - Some features of the component do not meet the requirement.</div>

<div><img src="https://cdn.syncfusion.com/content/images/documentation/not-supported.png" alt="No"> - The component does not meet the requirement.</div>

## WAI-ARIA attributes

The following ARIA attributes are used in the AI AssistView control:

| Attributes | Purpose |
| ------------ | ----------------------- |
| `role=button` | Indicates that the element is clickable and triggers an action when activated by the user. |
| `role=toolbar` | Specifies that the element is a toolbar. |
| `aria-label` | Defines a string value that labels an interactive element for accessibility. |
| `aria-orientation` | Specifies the orientation of the toolbar. |
| `aria-disabled` | Indicates whether the toolbar or element is currently disabled and not interactive. |
| `aria-multiline` | Indicates that a textbox accepts multiple lines of input or only a single line. |

## Keyboard interaction

The following keyboard shortcuts are supported by the AI AssistView control.

| **Press** | **To do this** |
| --- | --- |
| <kbd>Enter</kbd> | Select the focused item. |
| <kbd>Tab</kbd> | Moves focus forward through the interactive elements. |
| <kbd>Shift + Tab</kbd> | Moves focus backward through the interactive elements. |
<b>AI AssistView Toolbars</b>||
| <kbd>Left Arrow</kbd> | Focuses the previous toolbar element.  |
| <kbd>Right Arrow</kbd> | Focuses the next toolbar element. |
| <kbd>Enter / Space</kbd> | Select the focused item or activate the selected option. |
| <kbd>Home</kbd> | Moves focus to the first toolbar element. |
| <kbd>End</kbd> | Moves focus to the last toolbar element. |
<b>AI AssistView Prompt input</b>||
| <kbd>Enter</kbd> | Sends the prompt. |
| <kbd>Shift + Enter</kbd> | Inserts a new line. |
| <kbd>Up Arrow</kbd> | Recalls the previous prompt when the input is empty, or when the caret is at the start of a recalled prompt. |
| <kbd>Down Arrow</kbd> | Moves to the next recalled prompt when the caret is at the end of a recalled prompt. Going past the newest prompt restores the draft. |
| <kbd>Escape</kbd> | Cancels the running response. |
<b>AI AssistView Suggestion popup and menus</b>||
| <kbd>Up Arrow</kbd> / <kbd>Down Arrow</kbd> | Moves the selection through the items. |
| <kbd>Enter</kbd> / <kbd>Tab</kbd> | Picks the highlighted item in the prompt input popup. |
| <kbd>Home</kbd> / <kbd>End</kbd> | Moves focus to the first or last menu item. |
| <kbd>Escape</kbd> | Closes the popup or menu and returns focus to its anchor. |

## Ensuring accessibility

The AI AssistView control's accessibility levels are ensured through an [accessibility-checker](https://www.npmjs.com/package/accessibility-checker) and [axe-core](https://www.npmjs.com/package/axe-core) software tools during automated testing.

## See also

* [Accessibility in Syncfusion<sup style="font-size:70%">&reg;</sup> controls](../common/accessibility)
