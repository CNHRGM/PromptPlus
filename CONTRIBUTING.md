# 参与开发

请从 `main` 新建分支。提交前先用虚构文本复现问题，在 PR 中写清触发条件、改动和实际验证结果。界面调整请附带脱敏截图和 Windows 缩放比例。

## 在 Windows x64 上验证

在项目根目录用 CMD 执行以下命令。若程序正在运行，请先从托盘退出，避免可执行文件被占用。

```bat
build.cmd
build.cmd test
Checks.exe --offline
build.cmd editor
```

普通贡献只需离线测试。以下两项需在本机按需运行。

- `Checks.exe` 不带参数时会向当前 Codex 模型提交三条虚构样例并使用账号额度。不要将模型凭据放进 CI。
- `TestBar.exe` 会刷新演示图片，并在前台 Codex 空白输入框内临时写入和恢复测试草稿。请在空白对话中测试，运行时不要打字。跳过实机测试不代表测试通过。

## 启动与退出回归

1. 在专用的 Windows 测试环境中运行 `CodexPromptBar.exe --install`，确认当前用户只有一个对应任务。通过开始菜单冷启动 Codex，检查任务管理器里只有一个 `CodexPromptBar.exe`。
2. 记录助手 PID。再次激活应用、最小化和恢复窗口、在多个窗口间切换，确认启动的助手 PID 未变。单独运行 Codex CLI 不应保持助手存活。
3. 关掉最后一个窗口，等待 3 秒，确认助手进程数为 0。再次从开始菜单激活 Codex，确认新的 PID 和正常的工具条。彻底退出客户端，再检查进程数。
4. 用 `CodexPromptBar.exe --uninstall` 清理测试任务。离线断言只测试窗口状态转换，不验证系统任务是否被触发。

## 代码导航

| 文件 | 职责 |
| --- | --- |
| `AutoStart.cs`、`DesktopLifetime.cs` | 当前用户的启动任务、窗口识别和退出时机 |
| `Editor.cs` | 检查前台进程、输入焦点与草稿身份，读写纯文本 |
| `Enhance.cs` | 意图识别、离线整理、CLI 调用、结果检查与还原记录 |
| `PromptBar.cs`、`BarArt.cs` | 窗口定位、菜单、交互、绘制和对比预览 |
| `Checks.cs`、`Diagnostics.cs` | 离线断言、模型样例和界面验证 |

不要提交编译产物、真实聊天、登录文件或本机路径。提交前请检查 `git diff --cached`，确认新增用例覆盖了原问题。
