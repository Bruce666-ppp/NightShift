<img src="brand/nightshift-logo.svg" alt="NightShift" width="78">

# NightShift

**Schedule AI. Sleep better.** · Windows 10 / 11 · v0.3.0 · [简体中文](README.zh-CN.md)

[Product website](https://bruce666-ppp.github.io/NightShift/?lang=en) · [Download EXE](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift.exe) · [Portable ZIP](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift-Portable.zip) · [Setup](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift-Setup.exe) · [SHA-256](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/SHA256SUMS.txt)

NightShift schedules clipboard paste and optional Enter in dedicated ChatGPT, Codex or other compatible windows. It began with a simple frustration. Resuming AI-assisted development when a usage allowance renewed meant staying up late. Now you can prepare the next prompt in advance. The provider's limits and approvals still apply.

![Actual NightShift WPF interface with sample tasks](site/assets/nightshift-en.png)

## First run

1. Save and open NightShift.exe. The ZIP includes the same app and a guide. Setup offers a desktop shortcut. Builds are unsigned and require .NET Framework 4.6.2 or later.
2. Create a task with a future local time and a harmless prompt. Leave Enter off.
3. Click **Bind in 5s** and focus the empty input in your target window. Return and save. Use a separate window per enabled task.
4. Start scheduling. Keep Windows awake and unlocked. Check the target app after the attempt.

## What to expect

- Edit times to the second, use relative shortcuts or select tomorrow at a custom time. Duplicate, disable, reschedule or cancel tasks.
- The queue checks each window and dispatches serially at a configurable interval. Review local activity in English or Simplified Chinese.
- NightShift needs no API key. Tasks and logs are plain text under `%LOCALAPPDATA%\NightShift`. The clipboard is replaced. Avoid secrets. No telemetry.
- A dark display is fine if the desktop stays active. Input may wake it. Rebind after restart. Keep the same input focused. A changed tab or conversation can go undetected.
- **Attempts only.** Verify acceptance and results yourself. There is no automatic retry. A delay over five minutes skips the task.

[Install](docs/Installation.md) · [Guide](docs/Guide.md) · [Troubleshooting](docs/Troubleshooting.md) · [Verification](docs/Verification.md) · [Build](docs/Development.md) · [Brand](brand/README.md) · [Changes](CHANGELOG.md) · [MIT](LICENSE)
