# CodexPromptBar · Codex 提示词助手

把想法随手写进 Codex，点一下 ✨，看看怎么说更清楚。**优化后的文字可以直接改，改好再填回去。** 什么时候发送，由你决定。

## [⬇ 下载最新版 · Windows x64 便携版](https://github.com/CNHRGM/CodexPromptBar/releases/latest/download/CodexPromptBar-Windows-x64.zip)

无需登录 GitHub，也不用自己编译。[查看所有版本](https://github.com/CNHRGM/CodexPromptBar/releases) · [更新记录](CHANGELOG.md)

1. **解压**到准备长期保留的文件夹，双击 `CodexPromptBar.exe`。
2. **打开 Codex**，点进对话输入框，写下你的想法。模型名称左边的星光图标会亮起来。
3. **点一下星光**，在「优化后」里改到满意，再点「用这一版」。助手只会填回文字，不会替你发送。

> 已经装过旧版？先右键系统托盘的星形图标退出助手，再解压新版并运行一次。首次运行后，助手会跟随 Codex 启动和退出。

![对比原稿与优化稿，可以直接编辑下方的文字，再决定用哪一版](preview.png)

## 改到满意再用

| 你想做什么 | 怎么操作 |
| --- | --- |
| 给优化稿添一句、删一段 | 点击蓝色区域里的文字直接改。光标在这里时，Enter 换行，Ctrl+Z 撤销编辑。 |
| 改乱了，找回刚生成的版本 | 点「恢复优化稿」，撤掉这次手动修改。 |
| 想换个说法 | 点「重新优化」，助手会用原文再生成一次。已编辑时先点「恢复优化稿」。 |
| 还是用最初那句话 | 点「保留原文」或右上角的 ×，Codex 里的草稿保持不变。 |
| 已经填回去，想反悔 | 点星光旁的弯箭头，恢复这一轮优化前的原稿。 |

输入时 ![优化](button.png)　填回后 ![优化和还原](undo.png)　深色模式 ![深色模式下的优化和还原](undo-dark.png)

**右键点击星光**可以切换离线整理、跳过预览或清除原稿记录。优化时，星光会变成转圈的停止按钮，点一下即可取消。

**注意光标位置。** 如果光标还在 Codex 输入框，Enter 仍可能发送消息。只有点击优化稿进入编辑后，Enter 才是在稿子里换行。填回前，助手会核对原来的窗口、输入框和草稿。如果原文有变化，不会用旧结果覆盖新内容。

还原记录只在内存里保留，最长 30 分钟。连续优化时保留第一版原文。在 Codex 里手动改字、发送、换到其他输入框或退出助手后，原记录会失效。已发送的消息不能用这个按钮撤回。

## 常见问题

**使用时会消耗额度吗？**

默认用你当前登录的 Codex 账号优化，每次请求都会使用模型额度。预览里的手动编辑、恢复和填回不调用模型。右键星光，选择「离线整理」即可只用本地中文规则，图标旁会出现绿点。

**为什么没有出现编辑框？**

右键星光，取消勾选「跳过预览，直接填入」。如果发现数字、路径、标识或“只分析”要求可能遗漏，即使开启了直接填入，助手也会提示你先核对。这项检查无法识别所有含义变化。

**为什么星光有时在输入框外面？**

助手会在模型按钮左侧找一块空位，大小跟随输入栏按钮。窗口太窄或认不出模型按钮时，星光会移到输入框右侧或上方，给原有控件留出空间。点回输入框并拉宽窗口，空位足够时会自动移回去。

**看不到星光图标怎么办？**

请使用 Windows x64 版 Codex 桌面客户端，点击普通对话输入框。如果刚从系统托盘恢复窗口，试着从开始菜单再次打开 Codex。直接运行客户端内部的 EXE、只开命令行或从托盘恢复，有时不会触发 Windows 启动事件。

**哪些内容会交给模型？**

AI 模式将当前纯文字草稿和优化要求交给本机的 Codex CLI，使用临时只读会话，最长等待 75 秒。助手不会额外附带聊天记录、附件或剪贴板内容。模型服务和日志行为取决于你的 CLI 配置。请勿输入密钥等不希望发给模型的信息。

**可以带文件或 @ 引用吗？**

建议先优化文字，再添加附件、技能和引用。原稿最多 12000 个 UTF-16 代码单元，优化后的编辑框允许填回最多 24000 个。富文本格式可能丢失。

## 启动、升级与卸载

助手运行在 Windows 上，依赖 .NET Framework 4.x、Windows UI Automation 和 Codex 桌面版的 ProseMirror 输入框。星光是贴在输入栏上的独立小窗口。助手通过系统辅助功能定位按钮，读取按钮间空隙的一个像素来匹配背景色，不保存截图，也不会修改 Codex 的安装文件。AI 模式需要可用的内置 Codex CLI。

首次运行会注册一个当前用户的 Windows 计划任务，监听 `OpenAI.Codex_2p2nqsd0c76g0!App` 的应用启动事件（`Microsoft-Windows-AppModel-Runtime/Admin`，事件 201）。任务使用普通用户权限，不保存密码。移动程序后，请在新位置运行一次来更新路径。

每个登录会话只运行一个助手。最小化和切换应用不影响运行。关闭最后一个窗口约两秒后助手自动退出，没有额外的常驻监控进程。如果系统不允许注册任务，可以在打开 Codex 后手动启动助手。

如需卸载，先在程序所在目录的 CMD 中执行 `CodexPromptBar.exe --uninstall`，再从系统托盘退出助手，删除解压文件夹。若只想注册或更新任务，可以运行 `CodexPromptBar.exe --install`。

## 开发与反馈

[![Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml/badge.svg)](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)
[![License MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

源码编译请在 Windows 项目根目录打开 CMD，运行 `build.cmd`。离线测试、编辑器验证与打包流程见 [贡献指南](CONTRIBUTING.md)。

[反馈问题](https://github.com/CNHRGM/CodexPromptBar/issues) · [安全与隐私](SECURITY.md) · [MIT 许可证](LICENSE)

交互参考 [DSH Prompt Enhancer](https://github.com/LCQ-1024/dsh-prompt-enhancer) 与 [Dsh Prompt Enhancement](https://github.com/Ackerman0/Dsh-Prompt-Enhancement)。图标、界面和改写逻辑由本工具独立实现。
