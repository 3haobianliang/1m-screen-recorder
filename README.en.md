# Light Recorder · 轻录屏

[简体中文](README.md) · English

**A 31 KB screen recorder for Windows.** Record your primary display or drag to select a region. Capture system audio, microphone narration, or both in a single MP4. No installation or separate FFmpeg download required.

**[Download for Windows x64 (LightRecorder.exe)](https://github.com/3haobianliang/1m-screen-recorder/releases/latest/download/LightRecorder.exe)** · [All releases](https://github.com/3haobianliang/1m-screen-recorder/releases)

<p align="center">
  <img src="assets/main.png" width="410" alt="Main window with capture area, frame rate, audio sources and output folder">
</p>

## Record your first video

The app interface is in Simplified Chinese. Use the labels below to find each control.

1. **Choose the area.** Run `LightRecorder.exe`. Click **主屏全屏** for the primary display or **拖选区域** to drag a rectangle. A yellow ring highlights the pointer during selection only. Press Esc to cancel selection. Choose 30 FPS (default) or 60 FPS. Actual frame rate depends on your hardware and capture size.
2. **Choose what to include.** System audio (**系统声音**) and the pointer (**鼠标指针**) are on by default. Enable **麦克风** for narration. Turn off both audio sources for silent video.
3. **Check the destination.** The default is your Windows Videos folder. Click **更改位置** to choose another folder. The app remembers your choice on this PC. If the folder is unavailable at startup, the app uses the default location. The screenshot uses `D:\Videos` as an example.
4. **Record.** Click **开始录制**. Use the floating controls to pause (**暂停**), resume (**继续**) or stop (**停止**). Wait for **已保存** (saved), then click **打开目录** to locate your video.

<p align="center">
  <img src="assets/controls.png" width="308" alt="Floating timer with Pause and Stop buttons">
</p>

| Action | Shortcut |
| --- | --- |
| Start or stop | `Ctrl + Alt + F9` |
| Pause or resume | `Ctrl + Alt + F8` |

If another app uses a shortcut, use the buttons instead. Close private windows and check that you have permission to record the screen and audio.

## FAQ

**How does it fit in 31 KB?**

The app uses Windows media components. The v1.0.2 executable is 31,744 bytes. Recording size varies with content, frame rate and duration. MP4 files contain H.264 video and optional AAC audio.

**Recording fails to start**

Use Windows 10 or 11 x64. Try turning off hardware encoding (**允许硬件编码**) or selecting a smaller area. Windows N editions may need the [Media Feature Pack](https://support.microsoft.com/en-us/windows/experience/platform-variants/media-feature-pack-for-windows-10-11-n-february-2023).

**Audio is missing**

Check your default playback and recording devices and Windows microphone permissions. For voice-only narration, turn off **系统声音** and enable **麦克风**.

## Build from source

On 64-bit Windows with the .NET Framework 4.x compiler, open PowerShell in a fresh checkout and run

```powershell
.\build.cmd
```

The script creates `LightRecorder.exe` in the project root. It exits if either `mini32.exe` or `LightRecorder.exe` already exists. The script includes the `/unsafe` compiler option required for audio sampling.

| File | Purpose |
| --- | --- |
| [UI.cs](UI.cs) | Controls, region selection and shortcuts |
| [Capture.cs](Capture.cs) | Screen capture and recording sessions |
| [Sound.cs](Sound.cs) | Audio capture |
| [Media.cs](Media.cs) | Encoding and MP4 output |
| [rec.ico](rec.ico) | Application icon |

## Support the project

If Light Recorder helped you, consider starring the repository or buying the author a cola. The app is free and tips are optional.

<p align="center">
  <img src="assets/wechat-tip.png" width="260" alt="Optional WeChat tip QR code">
</p>
