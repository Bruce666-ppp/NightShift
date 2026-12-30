using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace NightShift {
 public enum Stage { Pending, Executing, InputAttempted, SubmissionAttempted, Failed, Cancelled }
 public class Job {
    public string Name, Text;
    public DateTime At;
    public bool Send, Enabled=true;
    public Stage State;
    public List<string> Events=new List<string>();
    [XmlIgnore] public Target Window;
    public bool Waiting { get { return Enabled && State==Stage.Pending; } }
    public Job Copy(DateTime when) {
        return new Job{Name=Name,Text=Text,At=when,Send=Send,Enabled=Enabled};
    }
 }
 public class Target {
    public IntPtr Handle,Focus;
    public uint Pid,Thread;
    public long Started;
    public string App,Title;
    public override string ToString(){return App+"  ·  #"+Handle.ToInt64().ToString("X");}
 }
 public class Data {
    public bool Chinese=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh";
    public int Gap=5;
    public List<Job> Jobs=new List<Job>();
    public List<string> Log=new List<string>();
    public void Record(DateTime now,string code,Job job){
        string stamp=now.ToString("yyyy-MM-dd HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture)+"|"+code;
        if(job!=null){job.Events.Insert(0,stamp); if(job.Events.Count>50) job.Events.RemoveAt(50);}
        Log.Insert(0,stamp+"|"+(job==null?"":job.Name));
        if(Log.Count>500)Log.RemoveAt(500);
    }
    public void ClearHistory(){
        Jobs.RemoveAll(j=>j.State!=Stage.Pending);
        foreach(var j in Jobs)j.Events.Clear();
        Log.Clear();
    }
    public void Save(string path){
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var tmp=path+".tmp";
        using(var f=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){
            new XmlSerializer(typeof(Data)).Serialize(f,this);
            f.Flush(true);
        }
        if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
    }
    public static Data Load(string path){
        if(!File.Exists(path))return new Data();
        using(var xml=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null})){
            var d=(Data)new XmlSerializer(typeof(Data)).Deserialize(xml);
            if(d.Gap<5 || d.Gap>120)d.Gap=5;
            foreach(var j in d.Jobs){
                if(j.State==Stage.Executing){
                    j.State=Stage.Failed; d.Record(DateTime.Now,"Interrupted",j);
                }
            }
            return d;
        }
    }
 }
 public interface IDesktop {
    bool Valid(Target t);
    bool Wake(bool on);
    bool Activate(Target t);
    bool Ready(Target t);
    bool Paste(Target t,string text);
    bool Enter(Target t);
 }
 public class Scheduler {
    public readonly Data Data;
    readonly IDesktop desktop;
    readonly Action save;
    public bool Running {get;private set;}
    public Job Current {get;private set;}
    public DateTime NextAllowed {get;private set;}
    DateTime until;
    public Scheduler(Data data,IDesktop io,Action persist){Data=data;desktop=io;save=persist;}
    public static DateTime Later(DateTime now,int minutes,DateTime chosen) {
        var t=minutes==0?now.Date.AddDays(1).Add(chosen.TimeOfDay):now.AddMinutes(minutes);
        return new DateTime(t.Year,t.Month,t.Day,t.Hour,t.Minute,t.Second);
    }
    public static bool Future(DateTime at,DateTime now){
        return at>now && !TimeZoneInfo.Local.IsInvalidTime(at) && !TimeZoneInfo.Local.IsAmbiguousTime(at);
    }
    public Job Next {get{return Data.Jobs.Where(j=>j.Waiting).OrderBy(j=>j.At).FirstOrDefault();}}
    public string Check(DateTime now){
        var pending=Data.Jobs.Where(j=>j.Waiting).ToList();
        if(pending.Count==0)return "Empty";
        if(pending.Any(j=>!Future(j.At,now)))return "Past";
        if(pending.Any(j=>j.Window==null || !desktop.Valid(j.Window)))return "Invalid";
        if(pending.GroupBy(j=>j.Window.Handle).Any(g=>g.Count()>1))return "Duplicate";
        return null;
    }
    public string Start(DateTime now){
        if(Running)return "Busy";
        var error=Check(now);if(error!=null)return error;
        if(!desktop.Wake(true))return "Power";
        Running=true;Data.Record(now,"Started",null);save();return null;
    }
    public void Release(){
        if(Running)desktop.Wake(false);
        Running=false;Current=null;
    }
    public void Stop(DateTime now){
        if(!Running)return;
        if(Current!=null){
            if(Current.State==Stage.Executing)Current.State=Stage.Cancelled;
            Data.Record(now,"Stopped",Current);
            NextAllowed=now.AddSeconds(Data.Gap);
        }
        Release(); Data.Record(now,"Stopped",null);save();
    }
    public void Cancel(Job job,DateTime now){
        if(job==null || job.State!=Stage.Pending)return;
        job.State=Stage.Cancelled;Data.Record(now,"Cancelled",job);
        if(Running && Current==null && Next==null)Release();
        save();
    }
    void Finish(DateTime now,Stage state,string code){
        Current.State=state;Data.Record(now,code,Current);Current=null;
        NextAllowed=now.AddSeconds(Data.Gap);
        if(Next==null){Release();Data.Record(now,"Finished",null);}
        save();
    }
    // One state change per dispatcher tick. Persist intent before interacting with another process.
    public void Tick(DateTime now){
        if(!Running)return;
        if(Current==null){
            var job=Next;
            if(job==null){Release();return;}
            if(now<NextAllowed || now<job.At)return;
            Current=job;
            if((now-job.At).TotalMinutes>5){Finish(now,Stage.Failed,"Late");return;}
            job.State=Stage.Executing;Data.Record(now,"Executing",job);save();
            if(!desktop.Valid(job.Window)||!desktop.Activate(job.Window)){
                Finish(now,Stage.Failed,"Invalid");return;
            }
            until=now.AddMilliseconds(650);return;
        }
        if(now<until){
            if(Current.State==Stage.InputAttempted && Current.Send && !desktop.Ready(Current.Window))
                Finish(now,Stage.Failed,"Focus");
            return;
        }
        if((now-until).TotalSeconds>5){Finish(now,Stage.Failed,"Interrupted");return;}
        if(!desktop.Ready(Current.Window)){Finish(now,Stage.Failed,"Focus");return;}
        if(Current.State==Stage.Executing){
            if(!desktop.Paste(Current.Window,Current.Text)){Finish(now,Stage.Failed,"Clipboard");return;}
            Current.State=Stage.InputAttempted;
            Data.Record(now,"InputAttempted",Current);save();
            until=now.AddMilliseconds(1200);return;
        }
        if(!Current.Send){Finish(now,Stage.InputAttempted,"Review");return;}
        if(!desktop.Enter(Current.Window)){Finish(now,Stage.Failed,"Clipboard");return;}
        Finish(now,Stage.SubmissionAttempted,"SubmissionAttempted");
    }
 }
}
