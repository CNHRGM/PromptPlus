using System;
using System.IO;
using System.Security.Principal;
using System.Windows.Forms;

// The scheduler owns the subscription. There is no resident launcher.
internal static class AutoStart {
    internal const string AppId = "OpenAI.Codex_2p2nqsd0c76g0!App";
    internal const string Channel = "Microsoft-Windows-AppModel-Runtime/Admin";
    internal const string Query = "*[System[EventID=201] and EventData[Data[@Name='ApplicationName']='" + AppId + "']]";
    // Keep the same subscription across the rename so portable users never get two tasks.
    const string Marker = "CodexPromptBar.DesktopActivation";
    const int InteractiveToken = 3, CreateOrUpdate = 6, EventTrigger = 0, IgnoreNew = 2;

    internal static void Configure(string mode) {
        string sid;
        using(var identity=WindowsIdentity.GetCurrent()) sid=identity.User.Value;
        string name="CodexPromptBar-"+sid;
        dynamic service=Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service",true));
        service.Connect();
        dynamic root=service.GetFolder(@"\");
        dynamic existing=null;
        try { existing=root.GetTask(name); }
        catch(FileNotFoundException) {}
        if(existing!=null && existing.Definition.RegistrationInfo.Source!=Marker)
            throw new InvalidOperationException("同名任务不属于本程序。");
        string registered=null;
        if(existing!=null) {
            dynamic actionList=existing.Definition.Actions;
            if(actionList.Count!=1 || actionList[1].Arguments!="--follow")
                throw new InvalidOperationException("启动任务的操作已变更。");
            registered=actionList[1].Path;
        }
        if(mode=="--prepare-update") {
            if(registered!=null) SetupLifetime.Stop(registered);
            return;
        }
        if(mode=="--uninstall") {
            SetupLifetime.Stop(Application.ExecutablePath);
            // A portable copy may have taken ownership since installation.
            if(SetupLifetime.SameFile(registered,Application.ExecutablePath)) root.DeleteTask(name,0);
            return;
        }
        dynamic task=service.NewTask(0);
        task.RegistrationInfo.Source=Marker;
        task.RegistrationInfo.Description=SetupLifetime.Title+" · 仅在启动 Codex 桌面应用时运行";
        task.Principal.UserId=sid;
        task.Principal.LogonType=InteractiveToken;
        task.Principal.RunLevel=0;
        task.Settings.MultipleInstances=IgnoreNew;
        task.Settings.ExecutionTimeLimit="PT0S";
        task.Settings.DisallowStartIfOnBatteries=false;
        task.Settings.StopIfGoingOnBatteries=false;
        dynamic trigger=task.Triggers.Create(EventTrigger);
        trigger.Subscription="<QueryList><Query Id=\"0\" Path=\""+Channel+"\"><Select Path=\""+Channel+"\">"+Query+"</Select></Query></QueryList>";
        dynamic action=task.Actions.Create(0);
        action.Path=Application.ExecutablePath;
        action.Arguments="--follow";
        action.WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory;
        dynamic installed=root.RegisterTaskDefinition(name,task,CreateOrUpdate,sid,null,InteractiveToken);
        if(mode=="--setup" && new DesktopLifetime().HasWindow()) installed.Run(null);
    }
}
