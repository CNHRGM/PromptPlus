# CodexPromptBar · Codex 提示词助手

在 Codex 输入框里点一下 ✨，对照原文编辑优化稿。改好再填回，想反悔也能一键还原。

## [⬇ 下载最新版 · Windows x64](https://github.com/CNHRGM/CodexPromptBar/releases/latest/download/CodexPromptBar-Windows-x64.zip)

ZIP 便携包，解压即可使用，无需登录 GitHub 或自行编译。　[历史版本](https://github.com/CNHRGM/CodexPromptBar/releases)

![Codex 输入栏实拍，紫色星光位于模型名称左侧](docs/images/composer.png)

## 开始使用

1. **解压并运行。** 把压缩包解压到准备长期保留的文件夹，双击 `CodexPromptBar.exe`。以后从开始菜单打开 Codex，助手会一起启动。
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

请使用 Windows x64 版 Codex 桌面客户端，点击普通对话输入框。如果刚从系统托盘恢复窗口，试着从开始菜单再次打开 Codex。直接运行客户端内部的 EXE、只开命令行或从托盘恢复，有时不会触发 Windows 启动事件。

**哪些内容会交给模型？**

AI 模式将当前纯文字草稿和优化要求交给本机的 Codex CLI，使用临时只读会话，最长等待 75 秒。助手不会额外附带聊天记录、附件或剪贴板内容。模型服务和日志行为取决于你的 CLI 配置。请勿输入密钥等不希望发给模型的信息。

**可以带文件或 @ 引用吗？**

建议先优化文字，再添加附件、技能和引用。原稿最多 12000 个 UTF-16 代码单元，优化后的编辑框允许填回最多 24000 个。富文本格式可能丢失。

## 启动、升级与卸载

升级前，请先保存草稿，右键系统托盘里的星光图标，选择「退出提示词助手」。解压新包后双击运行一次即可。

助手运行在 Windows 上，依赖 .NET Framework 4.x、Windows UI Automation 和 Codex 桌面版的 ProseMirror 输入框。星光通过独立小窗口贴合输入栏，读取模型按钮旁空隙的一个像素来匹配背景色。助手不保存截图，也不会修改 Codex 的安装文件。AI 模式需要可用的内置 Codex CLI。

首次运行会注册一个当前用户的 Windows 计划任务，监听 `OpenAI.Codex_2p2nqsd0c76g0!App` 的应用启动事件（`Microsoft-Windows-AppModel-Runtime/Admin`，事件 201）。任务使用普通用户权限，不保存密码。移动程序后，请在新位置运行一次来更新路径。

每个登录会话只运行一个助手。最小化和切换应用不影响运行。关闭最后一个窗口约两秒后助手自动退出，没有额外的常驻监控进程。如果系统不允许注册任务，可以在打开 Codex 后手动启动助手。

如需卸载，先在程序所在目录的 CMD 中执行 `CodexPromptBar.exe --uninstall`，再从系统托盘退出助手，删除解压文件夹。若只想注册或更新任务，可以运行 `CodexPromptBar.exe --install`。

## 开发与反馈

[![Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml/badge.svg)](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)
[![License MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

源码编译请在 Windows 项目根目录打开 CMD，运行 `build.cmd`。离线测试、编辑器验证与打包流程见 [贡献指南](CONTRIBUTING.md)。

[反馈问题](https://github.com/CNHRGM/CodexPromptBar/issues) · [安全与隐私](SECURITY.md) · [MIT 许可证](LICENSE)

交互参考 [DSH Prompt Enhancer](https://github.com/LCQ-1024/dsh-prompt-enhancer) 与 [Dsh Prompt Enhancement](https://github.com/Ackerman0/Dsh-Prompt-Enhancement)。图标、界面和改写逻辑由本工具独立实现。
