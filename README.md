# CodexPromptBar · Codex 提示词助手

在 Codex 里写下想法，点一下 **✨**，对照原文改到满意再填回。助手不会替你发送消息。

[下载 Windows x64 稳定版](https://github.com/CNHRGM/CodexPromptBar/releases/download/v2.2.0/CodexPromptBar-Windows-x64.zip) · [试用嵌入式预览版](#试用嵌入式预览版) · [查看所有版本](https://github.com/CNHRGM/CodexPromptBar/releases) · [退回旧版](#退回旧版)

## 星光就在模型名称左边

![嵌入式预览版实拍。输入框内写着“帮我美化登录页，别改登录逻辑。”，紫色星光位于底部模型选择器左边](docs/images/composer.png)

上图是 **v2.3.0 嵌入式预览版**的 Windows 实机截图。输入文字后星光亮起，点击即可优化。右键星光能切换离线整理、开启直接填入或清除原稿记录。

| 想用哪个版本 | 在哪里找到星光 | 怎么开始 |
| --- | --- | --- |
| **v2.2.0 稳定版** | 输入框旁的浮动工具条，点「…」打开设置 | [下载便携包](https://github.com/CNHRGM/CodexPromptBar/releases/download/v2.2.0/CodexPromptBar-Windows-x64.zip)，解压后双击 `CodexPromptBar.exe` |
| **v2.3.0 嵌入式预览版** | 模型名称左侧，右键星光打开设置 | [下载预览版源码](https://github.com/CNHRGM/CodexPromptBar/archive/69124879f46cf6d80cb0a6aabe4748efba072186.zip)，按下方步骤编译 |

### 试用嵌入式预览版

<details>
<summary>展开查看编译和首次运行步骤</summary>

1. 在 Windows x64 上解压预览版源码，打开含有 `build.cmd` 的文件夹。需要 .NET Framework 4.x。
2. 双击 `build.cmd`，等待同目录生成 `CodexPromptBar.exe`。如果旧版正在运行，先右键系统托盘的星光图标，选择「退出提示词助手」。
3. 将程序放在准备长期保留的文件夹，双击运行一次。打开 Codex，点进普通对话输入框。以后从开始菜单启动 Codex，助手会一起打开。

</details>

星光通过独立小窗口贴合输入栏，高度跟随模型按钮。输入栏太窄或暂时找不到模型按钮时，星光会移到输入框右侧或上方，给原有控件留出空间。拉宽窗口后，有了空位就会移回来。

## 从一句话到可发送的草稿

比如你只想调整登录页的样式，可以先对照原文，检查优化稿有没有保留「别改登录逻辑」这条限制。

![编辑预览。原文与优化稿上下对照，优化稿明确保留登录逻辑和交互流程，底部可选重新优化、保留原文或用这一版](preview.png)

1. **点星光。** 默认先预览，原文留在 Codex 里。预览版生成时，点转圈的停止按钮可以取消。
2. **直接改字。** 点「优化后」里的文字即可编辑。焦点在这里时，Enter 换行，Ctrl+Z 撤销编辑。回到 Codex 输入框后，Enter 仍可能发送消息。
3. **决定用哪一版。** 点「用这一版」只会填回文字。点「保留原文」或 × 直接关闭预览。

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

## 退回旧版

1. 先保存需要的草稿。右键系统托盘的星光图标，选择「退出提示词助手」。
2. 从 [v2.2.0 发布页](https://github.com/CNHRGM/CodexPromptBar/releases/tag/v2.2.0) 下载 `CodexPromptBar-Windows-x64.zip`，解压到单独的固定文件夹。
3. 双击旧版 `CodexPromptBar.exe`，让自动启动任务指向旧版。点进 Codex 输入框，看到带「…」的浮动工具条就已切回。

[查看旧版首页与配图](https://github.com/CNHRGM/CodexPromptBar/tree/v2.2.0#readme) · [查看嵌入式预览版源码](https://github.com/CNHRGM/CodexPromptBar/tree/feature/composer-dock)

## 启动、升级与卸载

助手运行在 Windows 上，依赖 .NET Framework 4.x、Windows UI Automation 和 Codex 桌面版的 ProseMirror 输入框。预览版会读取模型按钮旁空隙的一个像素来匹配背景色，不保存截图。两个版本都不会修改 Codex 的安装文件。AI 模式需要可用的内置 Codex CLI。

首次运行会注册一个当前用户的 Windows 计划任务，监听 `OpenAI.Codex_2p2nqsd0c76g0!App` 的应用启动事件（`Microsoft-Windows-AppModel-Runtime/Admin`，事件 201）。任务使用普通用户权限，不保存密码。移动程序后，请在新位置运行一次来更新路径。

每个登录会话只运行一个助手。最小化和切换应用不影响运行。关闭最后一个窗口约两秒后助手自动退出，没有额外的常驻监控进程。如果系统不允许注册任务，可以在打开 Codex 后手动启动助手。

如需卸载，先在程序所在目录的 CMD 中执行 `CodexPromptBar.exe --uninstall`，再从系统托盘退出助手，删除解压文件夹。若只想注册或更新任务，可以运行 `CodexPromptBar.exe --install`。

## 开发与反馈

[![Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml/badge.svg)](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)
[![License MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

源码编译请在 Windows 项目根目录打开 CMD，运行 `build.cmd`。离线测试、编辑器验证与打包流程见 [贡献指南](CONTRIBUTING.md)。

[反馈问题](https://github.com/CNHRGM/CodexPromptBar/issues) · [安全与隐私](SECURITY.md) · [MIT 许可证](LICENSE)

交互参考 [DSH Prompt Enhancer](https://github.com/LCQ-1024/dsh-prompt-enhancer) 与 [Dsh Prompt Enhancement](https://github.com/Ackerman0/Dsh-Prompt-Enhancement)。图标、界面和改写逻辑由本工具独立实现。
