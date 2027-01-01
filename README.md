# CodexPromptBar · Codex 提示词助手

在 Codex 输入框里点一下 ✨，对照原文编辑优化稿。改好再填回，想反悔也能一键还原。

## [⬇ 下载最新版 · Windows x64](https://github.com/CNHRGM/CodexPromptBar/releases/latest/download/CodexPromptBar-Setup.exe)

双击安装，之后随 Codex 自动启动。　[历史版本](https://github.com/CNHRGM/CodexPromptBar/releases)

![Codex 输入栏实拍，紫色星光位于模型名称左侧](docs/images/composer.png)

## 开始使用

1. **安装。** 双击 `CodexPromptBar-Setup.exe`，点「安装」。如果 Codex 已经打开，直接点进对话输入框即可。
2. **输入想法，点一下星光。** 输入文字后，模型名称左侧的星光会亮起。优化期间点转圈的停止按钮即可取消。
3. **改好再填回。** 点击「优化后」里的文字直接编辑，满意后点「用这一版」。助手只填回文字，由你决定何时发送。

右键星光可以切换离线整理、跳过预览或清除原稿记录。输入栏放不下时，星光会暂时移到输入框右侧或上方。

## 对照原文，改到满意

比如你只想调整登录页的样式，可以先看看优化稿有没有保留「别改登录逻辑」这条限制。

![编辑预览，原文和优化稿上下对照，底部可选重新优化、保留原文或用这一版](preview.png)

在「优化后」里，Enter 换行，Ctrl+Z 撤销编辑。点「保留原文」或 × 可以直接关闭预览。**回到 Codex 输入框后，Enter 仍可能发送消息。**

**想换回原稿？** 填回后，星光旁会多出一支弯箭头。浅色界面 ![浅色下的星光和还原箭头](docs/images/undo-light.png)　深色界面 ![深色下的星光和还原箭头](docs/images/undo-dark.png)

点弯箭头即可找回这一轮最初的草稿，连续优化也能回到第一版。原稿只在内存里保留，最长 30 分钟。手动改动 Codex 里的文字、发送、切换输入框或退出助手后，记录会失效。已发送的消息无法撤回。

## 常见问题

**改乱了，想回到刚生成的版本怎么办？**

点「恢复优化稿」可以撤掉预览里的手动编辑。想让助手换个说法，再点「重新优化」。填回前，助手会核对原窗口、输入框和草稿，避免覆盖新内容。

**使用时会消耗额度吗？**

默认用当前登录的 Codex 账号优化，会消耗模型额度。手动编辑、恢复和填回不调用模型。想只用本地中文规则，在设置里选择「离线整理」，星光旁会出现绿点。

**为什么没有出现编辑框？**

在设置里取消勾选「跳过预览，直接填入」。如果检测到数字、路径、标识或“只分析”要求可能遗漏，即使开启了直接填入，助手也会先请你核对。这项检查无法识别所有含义变化。

**看不到星光图标怎么办？**

请使用 Windows x64 版 Codex 桌面客户端，点击普通对话输入框。如果是从系统托盘恢复的窗口，可以在开始菜单打开 CodexPromptBar。

**哪些内容会交给模型？**

AI 模式将当前纯文字草稿和优化要求交给本机的 Codex CLI，使用临时只读会话，最长等待 75 秒。助手不会额外附带聊天记录、附件或剪贴板内容。模型服务和日志行为取决于你的 CLI 配置。请勿输入密钥等不希望发给模型的信息。

**可以带文件或 @ 引用吗？**

建议先优化文字，再添加附件、技能和引用。原稿最多 12000 个 UTF-16 代码单元，优化后的编辑框允许填回最多 24000 个。富文本格式可能丢失。

## 启动、升级与卸载

| 操作 | 怎么做 |
| --- | --- |
| 启动 | 从开始菜单打开 Codex，助手自动跟随。关闭最后一个 Codex 窗口后，助手也会退出。 |
| 升级 | 先保存优化稿并关闭预览，再双击最新版安装包，点「安装」。不用先卸载，也不用关闭 Codex。 |
| 卸载 | 打开 Windows「设置」→「应用」→「已安装的应用」，找到 **CodexPromptBar**，选择「卸载」。 |

从便携版升级时，安装程序会接管自动启动，保留原文件。确认新版能用后，可以自行清理旧文件。再次运行旧程序会把启动路径切回旧版。

<details>
<summary>安装位置与运行方式</summary>

助手安装在当前用户的 `%LOCALAPPDATA%\Programs\CodexPromptBar`，通过 Windows 计划任务响应 Codex 启动事件。卸载会移除助手自己的启动任务、快捷方式和安装文件，不影响 Codex 和对话内容。

助手依赖 .NET Framework 4.x 和 Windows UI Automation。星光通过独立小窗口贴合输入栏，读取模型按钮旁空隙的一个像素来匹配背景色。助手不保存截图，也不会修改 Codex 的安装文件。AI 模式需要可用的内置 Codex CLI。

</details>

## 开发与反馈

[![Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml/badge.svg)](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)
[![License MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

源码编译请在 Windows 项目根目录打开 CMD，运行 `build.cmd`。离线测试、编辑器验证与打包流程见 [贡献指南](CONTRIBUTING.md)。

[反馈问题](https://github.com/CNHRGM/CodexPromptBar/issues) · [安全与隐私](SECURITY.md) · [MIT 许可证](LICENSE)

交互参考 [DSH Prompt Enhancer](https://github.com/LCQ-1024/dsh-prompt-enhancer) 与 [Dsh Prompt Enhancement](https://github.com/Ackerman0/Dsh-Prompt-Enhancement)。图标、界面和改写逻辑由本工具独立实现。
