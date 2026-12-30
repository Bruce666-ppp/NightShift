using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Globalization;
using NightShift;
class DesktopTest{
 static int count;
 static void Test(bool pass,string name){if(!pass)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
 static Editor ui;
 static void Click(string id){ui.Find<Button>(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 static void Render(string path){
    var w=ui.Win;
    w.UpdateLayout();
    w.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(()=>{}));
    var content=(FrameworkElement)w.Content;
    var bitmap=new RenderTargetBitmap((int)content.ActualWidth*2,(int)content.ActualHeight*2,192,192,PixelFormats.Pbgra32);
    bitmap.Render(content);
    var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
    using(var f=File.Create(path))encoder.Save(f);
 }
 [STAThread]static int Main(string[] args){
    try{
        string dir=Path.GetFullPath(args[0]);
        string file=Path.Combine(dir,"tasks.xml");
        var app=new Application();
        var d=new Data{Chinese=false};var io=new WindowsDesktop();
        var dt=DateTime.Today.AddDays(1).AddHours(2).AddMinutes(35);
        var demo=new[]{
          new Job{Name="Review the pull request",Text="Review the changes to the onboarding flow. Look for keyboard navigation issues and suggest a test for each one.",At=dt,Send=true,Window=new Target{App="Codex",Handle=(IntPtr)92342}},
          new Job{Name="Draft release notes",Text="Draft a short release note.",At=dt.AddMinutes(30),Window=new Target{App="ChatGPT",Handle=(IntPtr)77381}},
          new Job{Name="Outline the design brief",Text="Outline the brief.",At=dt.AddHours(-2),State=Stage.InputAttempted,Window=new Target{App="ChatGPT",Handle=(IntPtr)75321}}
        };
        d.Jobs.AddRange(demo);
        ui=new Editor(d,file,io);var w=ui.Win;w.WindowStartupLocation=WindowStartupLocation.Manual;w.Left=-20000;w.Top=-20000;w.ShowActivated=false;w.ShowInTaskbar=false;
        w.Width=1040;w.Height=750;w.Show();
        Test(w.IsLoaded&&io.Owner!=IntPtr.Zero,"real WPF window started without activation");
        Test(w.Icon!=null&&ui.Find<Image>("Logo").Source!=null,"embedded ICO and logo load");
        Test(!ui.Engine.Running,"startup is idle");
        Test(ui.Find<ListBox>("List").Items.Count==3,"three independent rows");
        Test(ui.Find<TextBox>("TaskName").Text==demo[0].Name,"selected task loads");
        Test(ui.Find<Button>("Save").Content.ToString()=="Save task","English text");
        Render(Path.Combine(dir,"nightshift-en.png"));
        Click("Lang");Test(d.Chinese&&ui.Find<Button>("Save").Content.ToString()=="保存任务","Chinese switch");
        demo[0].Name="检查合并请求";demo[0].Text="请检查新用户引导流程的改动，找出键盘导航方面的问题，并为每个问题建议一项测试。";
        demo[1].Name="起草更新说明";demo[2].Name="整理设计提纲";
        ui.Load(demo[0]);ui.Page("Home");Render(Path.Combine(dir,"nightshift-zh.png"));
        Test(Data.Load(file).Chinese,"language preference persisted");
        Click("Logs");Test(ui.Find<DockPanel>("LogPanel").IsVisible,"activity view");
        Click("Prefs");Test(ui.Find<ScrollViewer>("SettingsPanel").IsVisible,"settings view");
        ui.Find<TextBox>("Gap").Text="3";Click("Apply");Test(d.Gap==5,"interval below minimum blocked");
        ui.Find<TextBox>("Gap").Text="21";Click("Apply");Test(Data.Load(file).Gap==21,"interval saved");
        Click("About");Test(ui.Find<StackPanel>("AboutPanel").IsVisible,"about view");
        Click("Back");Click("Copy");Test(ui.Find<TextBox>("TaskName").Text.Contains("副本")&&ui.Find<TextBlock>("TargetLabel").Text.Contains("绑定"),"duplicate as unbound draft");
        ui.Load(null);Click("New");
        var time=ui.Find<TextBox>("When");DateTime at;
        time.Text="2032-02-29 16:43:09";Test(ui.Parse(out at)&&at.Second==9&&at.Hour==16,"manual date and seconds");
        Click("Tomorrow");Test(ui.Parse(out at)&&at.Date==DateTime.Today.AddDays(1)&&at.TimeOfDay==new TimeSpan(16,43,9),"tomorrow keeps custom time");
        time.Text="2031-02-29 11:00:00";Test(!ui.Parse(out at),"invalid calendar date rejected");
        int i=0;foreach(Button b in ui.Find<System.Windows.Controls.Primitives.UniformGrid>("Quick").Children){
           var now=DateTime.Now;b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
           Test(ui.Parse(out at)&&Math.Abs((at-now).TotalSeconds-new[]{1,5,10,30,60,180,1440}[i++]*60)<2,"relative preset "+i);
        }
        ui.Find<TextBox>("TaskName").Text="Test";ui.Find<TextBox>("Prompt").Text="hello";Click("Save");
        Test(d.Jobs.Count==3,"unbound enabled task refused");
        ui.Find<CheckBox>("Enabled").IsChecked=false;Click("Save");
        Test(Data.Load(file).Jobs.Count==4,"disabled draft saved");
        ui.Find<TextBox>("TaskName").Text="Updated";Click("Save");Test(Data.Load(file).Jobs.Last().Name=="Updated","task edited in place");
        Click("Cancel");Test(Data.Load(file).Jobs.Last().State==Stage.Cancelled,"cancel persisted");
        Click("Bind");Test(!ui.Find<Button>("Save").IsEnabled,"no saving while capturing");Click("Stop");
        Test(ui.Find<Button>("Save").IsEnabled,"binding can be stopped");
        Test(!io.Valid(demo[0].Window)&&!io.Valid(null),"invalid native targets rejected");
        w.Width=924;w.Height=590;w.UpdateLayout();Test(ui.Find<Button>("Save").ActualWidth>100,"minimum size layout");
        ui.Load(null);w.Close();
        Console.WriteLine(count+" desktop checks passed");return 0;
    }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
