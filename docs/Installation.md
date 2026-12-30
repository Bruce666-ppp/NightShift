# Install or remove NightShift · 安装与卸载

[Download v0.3.0](https://github.com/Bruce666-ppp/NightShift/releases/tag/v0.3.0) · [First task](Guide.md)

Windows 10 or 11 with .NET Framework 4.6.2 or later. No Python, Node.js, administrator access or startup registration is required. The Windows builds are unsigned. Obtain them from this repository and compare `Get-FileHash .\NightShift.exe -Algorithm SHA256` with the matching entry in SHA256SUMS.txt. Substitute the filename you downloaded. Follow your organization's security policies.

| File | How to start |
| --- | --- |
| NightShift.exe | Save it to a permanent folder and double-click. |
| NightShift-Portable.zip | Extract first. Open NightShift.exe. Includes a bilingual quick start and license. |
| NightShift-Setup.exe | Close any running copy. Confirm installation to `%LOCALAPPDATA%\Programs\NightShift`. Choose whether to create a desktop shortcut. Existing shortcuts are kept. |

Settings can create a shortcut to the current executable. Moving the executable breaks its shortcut. All editions store data under the same Windows account in `%LOCALAPPDATA%\NightShift`. Portable describes the launcher, not a private data directory. The 0.2 script folder and tasks.json remain untouched. Re-create needed 0.2 tasks manually and bind them again.

To update, close the app, back up the data directory and replace the EXE or run Setup. To uninstall, exit, remove the application folder or standalone executable and shortcut. Remove the separate data folder only if you intend to discard the records. There is no background service.

Windows 10 / 11，需 .NET Framework 4.6.2 或更高版本。下载安装文件后核对 SHA-256。程序未签名，请遵守本机安全策略。独立版放到固定目录双击运行，便携版先解压，安装版按提示安装到当前用户目录，可选桌面快捷方式。也可在设置中创建快捷方式。已有快捷方式不会被覆盖。

各版本共享本机数据目录，不自动导入 v0.2 的 tasks.json。请手动重建所需旧任务。更新前先退出并备份数据。卸载时移除程序和快捷方式即可，本机数据可另行保留或移除。
