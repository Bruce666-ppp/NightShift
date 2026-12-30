# v0.3.0 verification · 验收清单

## Recorded checks

| Area | Passed | Scope |
| --- | ---: | --- |
| Scheduler | 36 | Simulated targets, real XML files. Includes stale tasks, same-time dispatch, changes in focus, clipboard errors, cancellation, interrupted saves and no replay. |
| WPF | 32 | Actual window using isolated example tasks. Languages, time fields and presets, draft, save, edit, cancellation, settings, invalid targets, icons and layout. |
| Packaging | 17 | Version and icon frames, extracted ZIP and installer payloads, upgrade and shell shortcut in a temporary directory. |
| Edge | 8 combinations | English and Chinese at 320, 390, 768 and 1440 px. Navigation, image loading, FAQ expansion, target URLs and overflow. |

The standalone EXE, extracted portable EXE and test installation each opened a responsive NightShift window and closed normally on the build PC. The screenshots are WPF client-area renders of sample tasks. No live AI conversation or user's clipboard was used for the automated tests. The package checks call the installer extraction method. They do not click through the installer dialogs or modify the real desktop. No separate Windows 10 / 11 device matrix was run.

## Morning checklist · 早晨手动验收

- [ ] 在 Windows 10 和 11 上分别核对下载哈希，启动独立版、解压版。运行安装向导，选择桌面快捷方式，检查图标、任务栏和高 DPI 缩放。Verify the wizard, desktop shortcut, taskbar and high DPI.
- [ ] 打开两个独立的空白测试窗口，分别安排一分钟后同时执行的不同短句，关闭回车。检查先后顺序、粘贴内容、至少五秒间隔和日志。Test two separate targets with Enter off.
- [ ] 在 ChatGPT、Codex 各用无敏感信息的短句测试一次。先仅粘贴，确认快捷键后再单独测试回车，到应用核对是否只收到一次。Check actual app acceptance manually.
- [ ] 关闭已绑定的测试窗口，或在粘贴后立刻切换到另一个空白测试窗口。检查失败记录、无误投和无重试。Test target loss and focus changes.
- [ ] 测试停止、取消、删除确认、禁用、重启重绑和清理历史。只使用可丢弃的测试任务。Test lifecycle and clearing with disposable tasks.
- [ ] 在安全环境验证关屏但未锁定时的运行、屏幕是否被唤醒、锁屏阻止输入及睡眠恢复超时跳过。不要放宽设备安全策略。Check display, lock, sleep and resume.
