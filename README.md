# CodexPromptBar · Codex 提示词助手

[![Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml/badge.svg)](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)
[![License MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

在 Windows 版 Codex 输入框旁一键改写提示词，对比前后两版，再决定是否替换。连续增强后，也可以一键找回最初的草稿。

![登录页需求的增强前后对比，提供重新增强、保留原文和采用三个操作](preview.png)

## 快速开始

需要 Windows x64、.NET Framework 4.x 和带有兼容输入框的 Codex 桌面客户端。AI 模式还需要内置的 Codex CLI 已登录。这个独立工具不会修改客户端安装目录，也不会加入开机启动。

- **下载构建产物**。登录 GitHub，打开 [Windows build](https://github.com/CNHRGM/CodexPromptBar/actions/workflows/windows.yml)，选择 `main` 上最近一次成功的运行，在 Artifacts 下载 `CodexPromptBar-Windows-x64` 并解压。
- **从源码编译**。下载源码并解压，在根目录打开 CMD，运行 `build.cmd`。编译脚本使用 Windows 自带的 .NET Framework 编译器。

**首次设置**：把解压后的文件夹放在固定位置，运行一次 `CodexPromptBar.exe`。此后照常从开始菜单或固定的应用图标打开 Codex 即可。点击对话输入框并输入纯文本，工具条会显示在旁边。

| 普通状态 | 采用后可还原 |
| --- | --- |
| ![星光按钮和设置入口](button.png) | ![显示还原箭头的工具条](undo.png) |

## 随 Codex 启动与退出

- 首次运行会为当前用户注册一个 Windows 计划任务，仅在系统记录 Codex 应用启动事件时运行。任务使用普通用户权限，不保存密码。助手退出后没有额外的监听进程。
- 同一登录会话只保留一个助手。最小化或切换焦点不会退出。关闭最后一个桌面窗口后，助手会在约两秒内退出，同时清空内存中的还原记录。启动时最多等待 30 秒让首个窗口出现。
- 自动启动适用于通过 Windows 应用入口启动的 `OpenAI.Codex_2p2nqsd0c76g0!App`，依赖 `Microsoft-Windows-AppModel-Runtime/Admin` 的事件 201。直接运行内部 EXE、单独使用 CLI 或从托盘恢复已有窗口可能不产生该事件。如未出现工具条，请从开始菜单再次打开 Codex。
- 从助手托盘菜单退出只结束本次运行。移动或升级后运行一次新位置的程序可更新任务路径。若系统策略阻止注册，程序会提示，仍可在 Codex 已打开时手动启动。

| 操作（在程序目录的 CMD 中运行） | 效果 |
| --- | --- |
| `CodexPromptBar.exe --install` | 注册或更新当前用户的任务，不启动工具条 |
| `CodexPromptBar.exe --uninstall` | 移除任务，已运行的助手可从托盘退出 |

卸载时先移除任务、退出助手，再删除程序文件夹。

## 增强与还原

1. 输入草稿，点击蓝紫色星光图标。生成期间可点击转圈区域取消。空输入框显示灰色图标。
2. 对比窗显示增强前后的内容。长文可通过上下箭头或滚轮查看。点「采用」写回，点「保留原文」或右上角的关闭图标即放弃。点「重新增强」使用同一份原稿再生成，AI 模式会再次使用额度。
3. 采用后点击弯箭头恢复最初的草稿。连续增强时保留第一份原稿。手动修改、切换至其他编辑框或发送后，原来的还原记录会失效。最多保留 30 分钟，退出清除。无法撤销已发送的对话。

**工具不主动发送消息。** 对比窗不抢输入焦点，Enter 仍由 Codex 处理，可能发送当前草稿。请用鼠标选择采用或保留。预览时切走或继续编辑会丢弃预览，避免意外覆盖。

## 设置

点「…」或右键任务栏托盘的星形图标。默认先预览，可以开启「直接替换，跳过对比」。检测到部分数字、路径、标识或只分析限制可能丢失时，仍会提示核对并要求手动采用。此检查无法判断所有语义变化。设置只在本次运行有效。

默认的 Codex 增强使用当前用户配置和额度。离线整理模式以绿点标记，使用本地规则，主要面向中文。网络不可用时可手动切换。菜单还可清空原稿记录、退出助手。升级前请退出旧版，两个版本共用单实例限制。切回旧版时先退出新版。

## 工作方式

- 改写按任务意图区分只读排查、界面、排错、开发、写作、分析、总结、翻译、问答、规划和通用需求。以原稿为准，保留否定词、范围、数字、格式及字面值。界面类给出可观察的检查点，排错类区分证据和推测。
- AI 模式通过标准输入，将当前未发送草稿和改写要求交给本机 Codex CLI 的临时只读会话。模型服务和诊断行为沿用 CLI 配置。请避免输入不希望交给该服务的内容。工具不额外附带聊天历史、附件或剪贴板。超时为 75 秒。
- 面向纯文字，最多 12000 个 UTF-16 代码单元。请先增强后添加文件、技能、命令与 @ 引用，富文本格式无法保证保留。依赖 Windows UI Automation 以及当前 Codex 的 ProseMirror 控件和内置 CLI。客户端更新可能需要重新适配。

## 构建和验证

运行 `build.cmd test` 后执行 `Checks.exe --offline`，可在不使用模型额度的情况下检查回退、意图识别、结果解析和限制条件。CI 只运行离线检查。手动模型测试和编辑器验证见 [贡献指南](CONTRIBUTING.md)。

## 项目信息

[更新记录](CHANGELOG.md) · [安全反馈](SECURITY.md) · [MIT 许可证](LICENSE)

交互参考 [DSH Prompt Enhancer](https://github.com/LCQ-1024/dsh-prompt-enhancer) 与 [Dsh Prompt Enhancement](https://github.com/Ackerman0/Dsh-Prompt-Enhancement)。图标、界面和改写逻辑由本工具独立实现。
