# Troubleshooting · 故障排查

| Symptom | Action |
| --- | --- |
| Start is unavailable | Save the draft. Check Enabled, binding, distinct target windows and future dates. Cancel or reschedule expired tasks. |
| Bind fails | Click the empty input in a different application during the countdown. Release modifier keys. A target must expose an accessible native focus window. |
| Window changed | A title, process, focus or handle changed. Restore the window and bind again. Keep one conversation per window. Avoid elevated apps and approval dialogs. |
| Clipboard or focus error | Check the target before rescheduling. Clipboard tools and foreground restrictions can block paste or Enter. Test with Enter off. |
| Paste happened without a reply | Check send shortcuts, network, quota, sign-in and approvals. Review the app directly. Never assume a failed status means nothing was submitted. |
| Program cannot start | Check .NET Framework, file permissions and storage. Back up the data folder while closed. If XML is damaged, move it aside before relaunching. |
| Shortcut opens an old copy | An existing shortcut is preserved. Check its properties and point it at the intended EXE. |

不能启动调度时先核对保存状态、启用状态、未来时间和独立窗口。绑定失败时请在倒计时内点击另一个程序的空输入框，松开组合键。标题、进程、焦点变化后需重新绑定。不要尝试绕过管理员权限或审批弹窗。

粘贴或回车失败后先检查目标窗口，再决定是否重新安排。检查网络、额度、登录状态和快捷键。应用无法打开时，先检查运行环境和写入权限。若数据文件损坏，请关闭程序，备份后移开损坏的文件再重启。
