#define AppName "PromptBoost"
#define AppVersion GetStringFileInfo("..\PromptBoost.exe", "ProductVersion")
[Setup]
; Keep the original installation identity for upgrades.
AppId=CNHRGM.CodexPromptBar
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=CNHRGM
AppPublisherURL=https://github.com/CNHRGM/PromptBoost
AppUpdatesURL=https://github.com/CNHRGM/PromptBoost/releases/latest
VersionInfoVersion={#AppVersion}.0.0
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\PromptBoost.exe
DefaultDirName={localappdata}\Programs\PromptBoost
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableWelcomePage=yes
DisableReadyPage=no
DisableFinishedPage=yes
UsePreviousTasks=no
WizardStyle=modern
CloseApplications=no
RestartApplications=no
OutputDir=..\dist
OutputBaseFilename=PromptBoost-Setup
Compression=lzma2
SolidCompression=yes

[Files]
Source: "..\PromptBoost.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\使用说明.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\PromptBoost"; Filename: "{app}\PromptBoost.exe"

[Messages]
SetupAppTitle=安装
SetupWindowTitle=安装 %1
WizardReady=安装或升级
ReadyLabel1=准备为当前用户安装 [name]。以后打开 Codex，PromptBoost 会自动启动。
ReadyLabel2a=请先保存尚未采用的优化稿。继续后将退出原有程序，Codex 会保持打开。
ReadyLabel2b=请先保存尚未采用的优化稿。继续后将退出原有程序，Codex 会保持打开。
ReadyMemoDir=安装位置
ButtonInstall=安装
ButtonCancel=取消
ButtonBack=返回
ButtonNext=下一步
ButtonFinish=完成
ButtonYes=是
ButtonNo=否
ButtonOK=确定
ExitSetupTitle=取消安装
ExitSetupMessage=要取消这次安装吗？
WizardPreparing=正在准备
PreparingDesc=正在检查 PromptBoost 是否运行。
WizardInstalling=正在安装
InstallingLabel=正在安装 [name]，请稍候。
StatusCreateDirs=正在创建文件夹…
StatusExtractFiles=正在复制文件…
StatusCreateIcons=正在创建快捷方式…
StatusSavingUninstall=正在保存卸载信息…
StatusRunProgram=正在设置自动启动…
UninstallAppTitle=卸载
UninstallAppFullTitle=卸载 %1
ConfirmUninstall=确定卸载 %1 吗？%n%n助手将退出并移除随 Codex 启动的任务。Codex 和对话内容不受影响。
UninstallStatusLabel=正在移除 %1，请稍候。
WizardUninstalling=正在卸载
StatusUninstalling=正在移除 %1…
UninstalledAll=已卸载 %1。
UninstalledMost=已卸载 %1，部分文件仍在使用，暂时无法删除。
ConfirmTitle=确认
ErrorTitle=提示
InformationTitle=提示

[Code]
function RunHelper(Path, Mode: String): Boolean;
var
  Code: Integer;
begin
  Result := Exec(Path, Mode, ExtractFileDir(Path), SW_HIDE, ewWaitUntilTerminated, Code);
  Log(Format('PromptBoost %s exit %d', [Mode, Code]));
  Result := Result and (Code = 0);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not FileExists(ExpandConstant('{tmp}\PromptBoost.exe')) then
    ExtractTemporaryFile('PromptBoost.exe');
  if not RunHelper(ExpandConstant('{tmp}\PromptBoost.exe'), '--prepare-update') then
    Result := '请先完成或取消优化，关闭预览后重试。如果仍无法升级，请从系统托盘退出 PromptBoost，并检查任务计划程序。';
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    if not RunHelper(ExpandConstant('{app}\PromptBoost.exe'), '--setup') then
      RaiseException('无法设置自动启动。请检查 Windows 任务计划程序是否可用。');
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  App: String;
begin
  if CurUninstallStep = usUninstall then begin
    App := ExpandConstant('{app}\PromptBoost.exe');
    if FileExists(App) then
      if not RunHelper(App, '--uninstall') then
        RaiseException('请保存优化稿、退出 PromptBoost，再重新卸载。');
  end;
end;
