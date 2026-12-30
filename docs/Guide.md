# NightShift user guide · 使用指南

[Installation](Installation.md) · [Troubleshooting](Troubleshooting.md) · [中文步骤](#使用步骤)

## Schedule a first task

1. Open a dedicated window in your target app. Sign in normally and check the conversation. Use a harmless prompt in a blank draft first. Never bind a terminal, shell, payment screen or any window where input could have unintended effects.
2. Choose **New task**, name it and write the prompt. Keep **Press Enter after pasting** off for the first run.
3. Choose **Bind in 5s**. Within five seconds, click the blank input in the other window. Leave it focused until the countdown ends. Return to NightShift and check the process and window number.
4. Enter a local date and time as `yyyy-MM-dd HH:mm:ss`. Use the up and down keys with the caret inside a field to step that part. The seven shortcuts use the current local clock. **Tomorrow** preserves the displayed time of day and selects it for editing. Invalid, past and ambiguous daylight saving times are rejected.
5. Save. For more tasks, use a separate window per enabled task. **Duplicate** copies the saved name, prompt and Enter preference to an unbound draft. Review the new time and bind it before saving.
6. Choose **Start scheduler**. Keep NightShift open, the PC plugged in, awake and unlocked, and the target apps online. Avoid other keyboard, mouse or clipboard use during dispatch.
7. Check **Activity** and the target app. Select a task and use the activity filter for its own log. After a successful paste-only test, try Enter with a harmless prompt if Enter normally sends in that app.

### Changes and cancellation

Select a pending task and choose **Cancel** to remove it from the active queue. **Stop** pauses scheduling, cancels any outstanding keystroke step and leaves future pending tasks available. It cannot undo prior input. Stop before editing, rebinding or deleting. To keep a draft out of the queue, uncheck **Enabled** and save. Rescheduling an ended task needs confirmation. Deleting a task removes its prompt and individual history. Previous task names may remain in the global log.

### How dispatch works

Pending → Executing → Input attempted → optionally Submission attempted. A failure can occur at any step. Cancelled tasks stay visible. These are records of local attempts. Check the destination even after a failure. A target can receive the paste but miss Enter. No automatic retry follows an uncertain attempt.

The earliest enabled task runs first. Ties use list order. Settings accepts 5–120 seconds **after** each dispatch, including failures. A task delayed more than five minutes is skipped, so spread out long queues. Other apps may keep working concurrently. Windows can deny focus changes. NightShift checks process identity, native window, title, focus and input desktop before typing, but Windows input is not atomic. A tab, web control or conversation change inside an otherwise identical window may be invisible. Do not multitask on the same desktop.

### Power, limits and privacy

An off display can coexist with an awake, unlocked PC. Input can light it up. NightShift requests system wakefulness while scheduling, releases it on stop and does not turn off the monitor, lock or shut down Windows. Locking prevents normal input. Sleep and hibernation suspend the process. Shutdown ends it. On restart, enable only future tasks, rebind and start manually. Keep the computer in a physically secure place. Do not weaken lock policies.

NightShift has no telemetry, cloud account or API key. It does not manage AI usage allowances, approvals or login. The target service handles prompts under its own policies. Pasting replaces the clipboard. Other applications or clipboard tools may retain its contents. Avoid secrets. Local prompts, task names, settings and activity are plain text in `%LOCALAPPDATA%\NightShift\tasks.xml`. Window bindings stay in memory. Activity keeps up to 500 entries overall and 50 per task. Settings clears ended tasks and all logs while retaining pending tasks. Separately delete any pending tasks you no longer want.

## 使用步骤

1. 为每项任务单独打开一个已登录的窗口，核对会话，清空输入框。避免绑定终端、支付界面等输入后可能产生实际后果的窗口。
2. 新建任务，填写名称和提示词。第一次用无敏感信息的短句测试，关闭“粘贴后按回车提交”。
3. 点击“5 秒后绑定”，5 秒内点到目标空白输入框，保持焦点直至倒计时结束。回到 NightShift 核对应用与窗口编号。
4. 输入本机未来时间，格式为 `yyyy-MM-dd HH:mm:ss`。光标放在某一段后用上下键微调。七个相对时间按钮以当前时间为准。“明天”保留原时分秒，可继续修改。
5. 保存，再启动调度。保持通电、联网、唤醒、解锁。执行期间不要操作鼠标、键盘或剪贴板。同一时刻的任务按列表顺序执行，每项结束后间隔 5–120 秒，延迟超过五分钟会跳过。
6. 在执行日志和目标窗口里核对结果。只有确认目标应用的回车确实可以发送时，才开启自动回车。日志只记录本机尝试，无法证明 AI 已接收或完成，失败也可能已经粘贴。程序不会自动重试，额度和权限限制照常生效。
7. 可单独取消待执行任务。停止调度会阻止尚未执行的输入，保留其他待执行任务，无法撤回已发出的按键。停止后可修改、禁用、复制或删除任务。复制后需重新绑定。重启后必须重新绑定并手动启动。

屏幕关闭时电脑仍可运行，按键可能唤醒屏幕。调度时程序请求防止系统睡眠，无法覆盖锁屏策略。锁屏阻止输入，睡眠和休眠暂停运行，关机结束程序。请只在安全的环境中使用。窗口内切换标签页、会话、输入框可能无法识别，切勿同时操作桌面。

任务、设置与日志明文保存在 `%LOCALAPPDATA%\NightShift\tasks.xml`。粘贴会覆盖剪贴板，第三方剪贴板工具可能保留内容。请勿填写密钥。设置中可清除已结束任务及所有日志。仍在等待的任务需另行删除。
