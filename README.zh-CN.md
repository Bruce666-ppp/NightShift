<img src="brand/nightshift-logo.svg" alt="NightShift" width="78">

# NightShift

**Schedule AI. Sleep better.** · Windows 10 / 11 · v0.3.0 · [English](README.md)

[产品官网](https://bruce666-ppp.github.io/NightShift/?lang=zh) · [独立版 EXE](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift.exe) · [便携版 ZIP](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift-Portable.zip) · [安装版](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/NightShift-Setup.exe) · [SHA-256](https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/SHA256SUMS.txt)

NightShift 可以在指定时间，向已绑定的 ChatGPT、Codex 等窗口尝试粘贴提示词，并按需按下回车。最初做它，是因为 AI 辅助开发碰到用量上限后，常常需要熬夜等额度恢复才能继续。现在可以提前安排下一条提示词。服务商的额度、权限和审批规则仍然生效。

![使用示例任务导出的真实 WPF 界面](site/assets/nightshift-zh.png)

## 第一次使用

1. 保存并双击 NightShift.exe。便携包需先解压。安装版可创建桌面快捷方式。程序未签名，需要 .NET Framework 4.6.2 或更高版本。
2. 新建任务，选择未来时间，先写一条无敏感信息的短句，关闭自动回车。
3. 点击“5 秒后绑定”，在倒计时内点击目标应用的空白输入框，返回保存。每个启用的任务使用独立窗口。
4. 启动调度，保持电脑唤醒、解锁、联网。执行后到目标应用核对实际结果。

## 使用边界

- 时间可以精确到秒，也可选相对时间或明天的自定义时刻。任务支持编辑、复制、禁用、取消和重新安排。
- 多窗口依次执行，间隔可调。界面和日志支持简体中文、英文。延迟超过五分钟的任务会跳过。
- 无需 API 密钥，无遥测。任务和日志明文存于 `%LOCALAPPDATA%\NightShift`。粘贴会覆盖剪贴板，请勿填写密钥。
- 屏幕可关闭，模拟按键可能点亮屏幕。请勿在调度期间切换目标会话或输入框。程序无法保证识别窗口内部的变化，重启后需重新绑定。
- **日志只记录操作尝试。** 请自行确认 AI 是否接收、完成。程序不会自动重试。

[安装](docs/Installation.md) · [使用指南](docs/Guide.md) · [故障排查](docs/Troubleshooting.md) · [验证记录与验收清单](docs/Verification.md) · [构建](docs/Development.md) · [品牌规范](brand/README.md) · [更新记录](CHANGELOG.md) · [MIT 许可](LICENSE)
