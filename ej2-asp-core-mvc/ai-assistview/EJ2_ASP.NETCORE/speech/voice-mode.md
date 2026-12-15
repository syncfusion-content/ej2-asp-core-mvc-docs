---
layout: post
title: Voice Mode in ##Platform_Name## AI AssistView | Syncfusion®
description: Checkout and learn about Voice Mode in Syncfusion ##Platform_Name## AI AssistView control of Syncfusion Essential JS 2 and more.
platform: ej2-asp-core-mvc
control: AI AssistView
publishingplatform: ##Platform_Name##
documentation: ug
---

# Voice Mode in ##Platform_Name## AI AssistView

Voice mode is a live voice conversation. The assistant listens, sends what the user said when they pause, answers aloud, and then listens again. It uses speech recognition and speech synthesis, and is started from a voice button in the prompt input. For speech recognition and speech synthesis on their own, see [Speech to Text](./speech-to-text) and [Text to Speech](./text-to-speech).

## Enabling voice mode

The [`voiceSettings`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_VoiceSettings) property configures voice mode. Its [`enable`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.VoiceSettings.html#Syncfusion_EJ2_InteractiveChat_VoiceSettings_Enable) option shows the voice mode button in the prompt input. It is `false` by default.

{% tabs %}
{% highlight razor tabtitle="CSHTML" %}
{% include code-snippet/ai-assistview/voice-mode/voice-mode/tagHelper %}
{% endhighlight %}
{% endtabs %}

## Speech settings

| Option | Default | Description |
|---|---|---|
| `language` | `''` | Language of recognition and speech, as a BCP 47 code. An empty value uses the browser language. |
| `speechRate` | `1` | Speech rate, from 0.1 to 10. |
| `speechPitch` | `1` | Speech pitch, from 0 to 2. |
| `voiceName` | `''` | Name of the `speechSynthesis` voice. An empty value uses the default voice of the language. |
| `silenceTimeout` | `1200` | Pause in milliseconds after which what the user said is sent. |
| `allowBargeIn` | `false` | Whether speaking while the assistant talks interrupts it. Use with headphones. |
| `adapter` | `null` | A custom speech adapter, for example for a realtime speech service. When it is `null`, the browser's Web Speech API is used. |

## Starting and stopping

The [`startVoiceMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StartVoiceMode) method starts a voice conversation, and the [`stopVoiceMode`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_StopVoiceMode) method ends it. Users can also start and stop it from the voice button.

## Tracking voice mode

The [`voiceModeChange`](https://help.syncfusion.com/cr/aspnetcore-js2/Syncfusion.EJ2.InteractiveChat.AIAssistView.html#Syncfusion_EJ2_InteractiveChat_AIAssistView_VoiceModeChange) event fires when voice mode starts or ends. Its `args.payload.active` flag tells whether voice mode is active.

## See Also

* [Speech-to-Text](./speech-to-text)
* [Text-to-Speech](./text-to-speech)
* [Methods](../methods)
