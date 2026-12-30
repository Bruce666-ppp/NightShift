using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Threading;
[assembly:AssemblyVersion("0.3.0.0")]
[assembly:AssemblyProduct("NightShift")]
[assembly:AssemblyDescription("Schedule AI. Sleep better.")]
namespace NightShift {
 public class App {
    [STAThread] public static void Main(){
        bool first;
        using(var mutex=new Mutex(true,@"Local\NightShift-Desktop",out first)){
            if(!first){MessageBox.Show("NightShift is already open. / NightShift 已在运行。");return;}
            try{
                var path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NightShift","tasks.xml");
                var app=new Application();
                var ui=new Editor(Data.Load(path),path,new WindowsDesktop());
                app.Run(ui.Win);
            }catch{MessageBox.Show("Cannot open NightShift. Check local data and file permissions. / 无法打开，请检查本地数据和文件权限。","NightShift");}
        }
    }
 }
 public class Editor {
    public readonly Window Win;
    public readonly Scheduler Engine;
    readonly Data data;
    readonly string path;
    readonly WindowsDesktop desktop;
    readonly DispatcherTimer timer=new DispatcherTimer();
    readonly ListBox list;
    readonly TextBox name,when,prompt;
    readonly CheckBox send,enabled;
    Target target;
    Job edit;
    bool refreshing,filtered,dirty,locked;
    DateTime? bindAt;
    string page="Home",last="Hint";
    const string Format="yyyy-MM-dd HH:mm:ss";
    public T Find<T>(string id) where T:FrameworkElement{return (T)Win.FindName(id);}
    Button B(string id){return Find<Button>(id);}
    TextBlock L(string id){return Find<TextBlock>(id);}
    TextBox TBox(string id){return Find<TextBox>(id);}
    string Tr(string en,string zh){return data.Chinese?zh:en;}
    static string Stamp(DateTime t){return t.ToString(Format,CultureInfo.InvariantCulture);}
    static SolidColorBrush Color(string value){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));}
    void Click(string id,Action a){B(id).Click+=(s,e)=>Safe(a);}
    void Safe(Action a){
        if(locked)return;
        try{a();}catch{
            Engine.Release();timer.Stop();locked=true;
            Find<Grid>("Editor").IsEnabled=false;
            MessageBox.Show(Win,Tr("Scheduling stopped. Check local files and restart before continuing.","调度已停止。请检查本地文件并重新启动。"),"NightShift");
        }
    }
    bool Confirm(string en,string zh){
        return MessageBox.Show(Win,Tr(en,zh),"NightShift",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
    }
    bool Discard(){return !dirty||Confirm("Discard unsaved changes?","放弃未保存的修改吗？");}
    public Editor(Data d,string file,WindowsDesktop io){
        data=d;path=file;desktop=io;
        var asm=typeof(Editor).Assembly;
        using(var f=asm.GetManifestResourceStream("Main.xaml"))Win=(Window)XamlReader.Load(f);
        using(var f=asm.GetManifestResourceStream("logo.png")){
            var img=BitmapFrame.Create(f,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
            Find<Image>("Logo").Source=Find<Image>("BigLogo").Source=img;
        }
        using(var f=asm.GetManifestResourceStream("icon.ico"))
            Win.Icon=BitmapFrame.Create(f,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
        Win.SourceInitialized+=(s,e)=>desktop.Owner=new WindowInteropHelper(Win).Handle;
        Win.Height=Math.Min(Win.Height,SystemParameters.WorkArea.Height);
        Win.Width=Math.Min(Win.Width,SystemParameters.WorkArea.Width);
        list=Find<ListBox>("List");name=TBox("TaskName");when=TBox("When");prompt=TBox("Prompt");
        send=Find<CheckBox>("Send");enabled=Find<CheckBox>("Enabled");
        Engine=new Scheduler(data,desktop,Persist);
        foreach(var n in new[]{1,5,10,30,60,180,1440}){
            int minutes=n;
            var btn=new Button{Height=31,Margin=new Thickness(0,0,6,0),Padding=new Thickness(0),FontSize=13,
                Tag=n==1440?"+1 d|+1 天":n>=60?"+"+n/60+" h|+"+n/60+" 小时":"+"+n+" m|+"+n+" 分"};
            btn.Click+=(s,e)=>SetTime(minutes);Find<System.Windows.Controls.Primitives.UniformGrid>("Quick").Children.Add(btn);
        }
        when.PreviewKeyDown+=(s,e)=>{
            if(e.Key!=System.Windows.Input.Key.Up && e.Key!=System.Windows.Input.Key.Down)return;
            DateTime at;if(!Parse(out at))return;
            int k=when.CaretIndex,v=e.Key==System.Windows.Input.Key.Up?1:-1;
            try{
                at=k<5?at.AddYears(v):k<8?at.AddMonths(v):k<11?at.AddDays(v):k<14?at.AddHours(v):k<17?at.AddMinutes(v):at.AddSeconds(v);
                when.Text=Stamp(at);when.CaretIndex=k;e.Handled=true;
            }catch(ArgumentOutOfRangeException){}
        };
        foreach(var box in new[]{name,prompt,when})box.TextChanged+=(s,e)=>{dirty=true;Counter();};
        send.Click+= (s,e)=>dirty=true;enabled.Click+=(s,e)=>dirty=true;
        list.SelectionChanged+=(s,e)=>{
            if(refreshing)return;
            if(!Discard()){Select();return;}
            Load(list.SelectedIndex<0?null:data.Jobs[list.SelectedIndex]);
        };
        foreach(var key in new[]{"Home","Logs","Prefs","About"}){var tab=key;Click(key,()=>Page(tab));}
        Click("Back",()=>Page("Home"));
        Click("Lang",()=>{data.Chinese=!data.Chinese;Translate(Win);Persist();Page(page);});
        Click("Filter",()=>{filtered=!filtered;ShowLog();});
        Click("Tomorrow",()=>SetTime(0));
        Click("New",()=>{if(Discard())Load(null);});
        Click("Bind",()=>{
            target=null;bindAt=DateTime.Now.AddSeconds(5);dirty=true;Status("Binding");Refresh();
        });
        Click("Save",Save);
        Click("Copy",()=>{
            if(edit==null||!Discard())return;
            var copy=edit.Copy(Scheduler.Later(DateTime.Now,5,DateTime.Now));Load(null);
            name.Text=copy.Name+Tr(" copy"," 副本");prompt.Text=copy.Text;send.IsChecked=copy.Send;when.Text=Stamp(copy.At);dirty=true;
            Status("Copy");
        });
        Click("Delete",()=>{
            if(edit==null||!Confirm("Delete this task and its task log?","要删除此任务和任务日志吗？"))return;
            data.Jobs.Remove(edit);Load(null);last="Deleted";Persist();
        });
        Click("Cancel",()=>{
            if(edit!=null && edit.State==Stage.Pending){Engine.Cancel(edit,DateTime.Now);Status("Cancelled");}
        });
        Click("Start",()=>{
            if(dirty){Status("Unsaved");return;}
            string error=Engine.Check(DateTime.Now);
            if(error!=null){Status(error);return;}
            if(Confirm("Check every conversation and leave its input empty. Pasting replaces the clipboard. Keep Windows awake and unlocked. Start?",
            "请核对每个会话并清空输入框。粘贴将覆盖剪贴板，电脑需保持唤醒和解锁。启动调度吗？")){
                error=Engine.Start(DateTime.Now);Status(error??"Started");Refresh();
            }
        });
        Click("Stop",()=>{bindAt=null;Engine.Stop(DateTime.Now);Status("Stopped");Refresh();});
        Click("Apply",()=>{
            int n;if(!int.TryParse(TBox("Gap").Text,out n)||n<5||n>120){Status("Range");return;}
            data.Gap=n;last="Applied";Persist();
        });
        Click("Clear",()=>{
            if(!Confirm("Remove all finished, failed and cancelled tasks and all logs? Pending tasks stay.","清除所有已结束、失败和取消的任务及全部日志？保留待执行任务。"))return;
            data.ClearHistory();if(!data.Jobs.Contains(edit))Load(null);last="Cleared";Persist();
        });
        Click("Shortcut",()=>{
            try{
                Shortcut.Create(Assembly.GetExecutingAssembly().Location,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"NightShift.lnk"));
                Status("Shortcut");
            }catch{Status("ShortcutError");}
        });
        Win.Closing+=(s,e)=>{
            timer.Stop();
            if(!locked && ((Engine.Running && !Confirm("Stop scheduling and close?","停止调度并关闭吗？"))||!Discard())){
                e.Cancel=true;
                if(Engine.Current!=null)Safe(()=>Engine.Stop(DateTime.Now));
                bindAt=null;Controls();timer.Start();return;
            }
            Engine.Release();
        };
        Translate(Win);Load(data.Jobs.FirstOrDefault());Refresh();Page("Home");
        timer.Interval=TimeSpan.FromMilliseconds(180);timer.Tick+=(s,e)=>Safe(Tick);timer.Start();
    }
    void Translate(DependencyObject parent){
        var el=parent as FrameworkElement;
        if(el!=null && el.Tag is string){
            var pair=((string)el.Tag).Split('|');string text=pair[data.Chinese?1:0];
            if(el is TextBlock)((TextBlock)el).Text=text;else ((ContentControl)el).Content=text;
        }
        foreach(object o in LogicalTreeHelper.GetChildren(parent))if(o is DependencyObject)Translate((DependencyObject)o);
    }
    public void Page(string tab){
        page=tab;
        foreach(string key in new[]{"Home","Logs","Prefs","About"})B(key).Background=Color(key==tab?"#2B335F":"#00000000");
        Find<Border>("Panel").Visibility=tab=="Home"?Visibility.Collapsed:Visibility.Visible;
        Find<Grid>("TasksPanel").Visibility=tab=="Home"?Visibility.Visible:Visibility.Collapsed;
        Find<DockPanel>("LogPanel").Visibility=tab=="Logs"?Visibility.Visible:Visibility.Collapsed;
        Find<ScrollViewer>("SettingsPanel").Visibility=tab=="Prefs"?Visibility.Visible:Visibility.Collapsed;
        Find<StackPanel>("AboutPanel").Visibility=tab=="About"?Visibility.Visible:Visibility.Collapsed;
        L("PageTitle").Text=(string)B(tab).Content;TBox("Gap").Text=data.Gap.ToString();
        if(tab=="Logs")ShowLog();
        Refresh();
    }
    void ShowLog(){
        bool one=filtered && edit!=null;
        var lines=one?edit.Events:data.Log;
        L("PageTitle").Text=one?edit.Name:(string)B("Logs").Content;
        B("Filter").IsEnabled=edit!=null;
        TBox("Events").Text=lines.Count==0?Tr("No activity yet.","暂无记录。"):string.Join("\r\n\r\n",lines.Select(line=>{
            var p=line.Split(new[]{'|'},3);return p[0]+"    "+(p.Length==3?p[2]+"   ":"")+Message(p[1]);}));
    }
    void Persist(){
        data.Save(path);
        if(data.Log.Count>0 && Engine.Running)last=data.Log[0].Split('|')[1];
        Refresh();
        if(page=="Logs")ShowLog();
    }
    public bool Parse(out DateTime at){return DateTime.TryParseExact(when.Text,Format,CultureInfo.InvariantCulture,DateTimeStyles.None,out at);}
    void SetTime(int n){
        DateTime chosen;
        if(!Parse(out chosen) && n==0){Status("Past");return;}
        when.Text=Stamp(Scheduler.Later(DateTime.Now,n,chosen));
        if(n==0){when.Focus();when.Select(11,8);}
    }
    void Counter(){L("Count").Text=prompt.Text.Length+Tr(" characters"," 字符");}
    void Select(){
        refreshing=true;list.SelectedIndex=edit==null?-1:data.Jobs.IndexOf(edit);refreshing=false;
    }
    public void Load(Job j){
        edit=j;Select();
        name.Text=j==null?"":j.Name;prompt.Text=j==null?"":j.Text;
        send.IsChecked=j!=null&&j.Send;enabled.IsChecked=j==null||j.Enabled;
        target=j==null?null:j.Window;
        when.Text=Stamp(j==null?DateTime.Now.AddMinutes(5):j.At);
        dirty=false;Controls();
    }
    void Save(){
        DateTime at;
        if(string.IsNullOrWhiteSpace(name.Text)||string.IsNullOrWhiteSpace(prompt.Text)){Status("Missing");return;}
        if(!Parse(out at)||!Scheduler.Future(at,DateTime.Now)){Status("Past");return;}
        if(enabled.IsChecked==true && !desktop.Valid(target)){Status("Invalid");return;}
        if(edit!=null && edit.State!=Stage.Pending && !Confirm("Schedule this task again? This could repeat an earlier attempt.","再次安排此任务吗？可能重复之前的操作。"))return;
        if(edit==null){edit=new Job();data.Jobs.Add(edit);}
        edit.At=at;edit.Text=prompt.Text;edit.Name=name.Text.Trim();edit.Enabled=enabled.IsChecked==true;
        edit.State=Stage.Pending;edit.Window=target;edit.Send=send.IsChecked==true;dirty=false;
        data.Record(DateTime.Now,"Saved",edit);last="Saved";Persist();list.ScrollIntoView(list.SelectedItem);
    }
    void Refresh(){
        refreshing=true;list.Items.Clear();
        foreach(var j in data.Jobs){
            bool wait=j.State==Stage.Pending;
            string state=wait&&!j.Enabled?Tr("Disabled","已禁用"):wait&&j.Window==null?Tr("Rebind","需绑定"):Message(j.State.ToString());
            string hue=wait?(j.Enabled?"#FACC69":"#9EABC8"):j.State==Stage.Failed?"#FFA8B7":j.State==Stage.Cancelled?"#A1AEC4":"#8AE0CF";
            var row=new StackPanel();
            row.Children.Add(new TextBlock{Text=j.Name,Foreground=Brushes.White,FontWeight=FontWeights.SemiBold,FontSize=15});
            row.Children.Add(new TextBlock{Text=Stamp(j.At),FontFamily=new FontFamily("Consolas"),FontSize=14,Foreground=Color("#B6C3DD"),Margin=new Thickness(0,6,0,6)});
            var line=new DockPanel();
            var status=new TextBlock{Text="●  "+state,FontSize=12,Foreground=Color(hue)};
            DockPanel.SetDock(status,Dock.Right);line.Children.Add(status);
            line.Children.Add(new TextBlock{Text=j.Window==null?"—":j.Window.App,Foreground=Color("#BEC9E7"),FontSize=12});
            row.Children.Add(line);list.Items.Add(row);
        }
        Select();L("Empty").Visibility=data.Jobs.Count==0?Visibility.Visible:Visibility.Collapsed;
        L("Queue").Text=Tr("Tasks","任务列表")+"   "+data.Jobs.Count;
        Counter();Controls();Status(last);Clock(DateTime.Now);
    }
    void Controls(){
        bool free=!Engine.Running&&!bindAt.HasValue;
        Find<Grid>("Editor").IsEnabled=free;
        B("Copy").IsEnabled=B("Delete").IsEnabled=free&&edit!=null;
        B("New").IsEnabled=B("Apply").IsEnabled=B("Clear").IsEnabled=free;
        B("Cancel").IsEnabled=!bindAt.HasValue&&edit!=null&&edit.State==Stage.Pending;
        B("Start").IsEnabled=free&&Engine.Next!=null;B("Stop").IsEnabled=!free;
        list.IsEnabled=!bindAt.HasValue;
        if((bindAt.HasValue || Engine.Running) && page=="Prefs")Page("Home");
        B("Prefs").IsEnabled=free;B("Logs").IsEnabled=B("About").IsEnabled=!bindAt.HasValue;
        L("Heading").Text=edit==null?Tr("New task","新建任务"):Tr("Task details","任务详情");
        L("TargetLabel").Text=target==null?Tr("Pick a window with an empty input","请绑定输入框为空的目标窗口"):target.ToString();
    }
    void Clock(DateTime now){
        var next=Engine.Current??Engine.Next;
        L("RunState").Text=Engine.Running?Tr("●  Running","●  调度中"):Tr("●  Stopped","●  已停止");
        L("RunState").Foreground=Color(Engine.Running?"#80DFCE":"#FACC69");
        L("Next").Text=next==null?Tr("No pending tasks","没有待执行任务"):Tr("Next   ","下一项   ")+next.Name;
        var at=next==null?now:next.At;
        if(Engine.NextAllowed>at)at=Engine.NextAllowed;
        var t=at-now;
        L("Countdown").Text=next==null?"--:--:--":Engine.Current!=null?Tr("Active","执行中"):t.TotalSeconds<0?Tr("Due","已到期"):
            ((int)t.TotalHours).ToString("00")+":"+t.Minutes.ToString("00")+":"+t.Seconds.ToString("00");
    }
    void Tick(){
        var now=DateTime.Now;
        if(bindAt.HasValue){
            if(now<bindAt.Value){L("TargetLabel").Text=Message("Binding")+"  "+Math.Ceiling((bindAt.Value-now).TotalSeconds);return;}
            target=(now-bindAt.Value).TotalSeconds>2?null:desktop.Capture();bindAt=null;
            Status(target==null?"Invalid":"Bound");Refresh();
        }
        bool running=Engine.Running;
        Engine.Tick(now);
        if(running && !Engine.Running)Status("Finished");
        Clock(now);
    }
    void Status(string code){last=code;L("Status").Text=Message(code);L("Status").ToolTip=L("Status").Text;}
    string Message(string key){
        switch(key){
            case "Pending":return Tr("Pending","待执行");
            case "Executing":return Tr("Executing","执行中");
            case "InputAttempted":return Tr("Input attempted","已尝试粘贴");
            case "SubmissionAttempted":return Tr("Submission attempted","已尝试提交");
            case "Failed":return Tr("Failed","失败");
            case "Cancelled":return Tr("Cancelled","已取消");
            case "Empty":return Tr("No enabled pending tasks.","没有已启用的待执行任务。");
            case "Busy":return Tr("Already running.","正在调度。");
            case "Past":return Tr("Enter a valid future local time. Avoid daylight saving overlaps.","请输入有效的未来时间，避开夏令时重复时段。");
            case "Invalid":return Tr("Target missing or changed. Bind each enabled task again.","目标窗口缺失或已变化，请重新绑定已启用的任务。");
            case "Duplicate":return Tr("Use a separate window for each enabled task.","每个启用的任务需要独立的窗口。");
            case "Power":return Tr("Windows could not prevent sleep. Scheduler stopped.","无法阻止系统睡眠，未启动调度。");
            case "Started":return Tr("Scheduler started. Keep Windows awake and unlocked.","调度已启动，请保持电脑唤醒并解锁。");
            case "Stopped":return Tr("Stopped. Pending tasks are retained.","已停止，保留待执行任务。");
            case "Late":return Tr("Skipped after a delay of over five minutes.","延误超过五分钟，已跳过。");
            case "Interrupted":return Tr("Interrupted. Verify the target before rescheduling.","操作中断。再次安排前请检查目标窗口。");
            case "Focus":return Tr("Focus or desktop changed. Check the target.","焦点或桌面已变化，请检查目标窗口。");
            case "Clipboard":return Tr("Clipboard or keyboard unavailable or changed. Check the target.","剪贴板或键盘不可用或已变化，请检查目标窗口。");
            case "Review":return Tr("Paste only. Verify the input in the target.","仅尝试粘贴，请检查输入框。");
            case "Finished":return Tr("Queue finished. Check the target apps for actual results.","队列结束，请在目标应用中核实实际结果。");
            case "Hint":return Tr("Bind a window, click its empty prompt field within 5 seconds, then save.","点击绑定，5 秒内点到目标窗口的空白输入框，绑定后返回保存。");
            case "Binding":return Tr("Click the empty target input now.","请立即点击目标空白输入框。");
            case "Bound":return Tr("Bound. Return here to save changes.","绑定完成，请返回保存。");
            case "Copy":return Tr("Draft copied. Bind a new window and save.","草稿已复制，请绑定新窗口并保存。");
            case "Deleted":return Tr("Task deleted.","已删除任务。");
            case "Unsaved":return Tr("Save your changes before starting.","启动前请先保存修改。");
            case "Missing":return Tr("Enter a task name and a prompt.","请填写任务名称和提示词。");
            case "Range":return Tr("Enter an integer from 5 to 120.","请输入 5 至 120 的整数。");
            case "Applied":return Tr("Settings saved.","设置已保存。");
            case "Cleared":return Tr("History cleared.","历史已清除。");
            case "Shortcut":return Tr("Desktop shortcut created.","已创建桌面快捷方式。");
            case "ShortcutError":return Tr("Shortcut already exists or desktop is unavailable.","快捷方式已存在或桌面不可写。");
            case "Saved":return Tr("Saved locally.","已保存到本机。");
            default:return key;
        }
    }
 }
}
