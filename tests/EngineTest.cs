using System;
using System.IO;
using System.Linq;
using NightShift;
class Fake:IDesktop{
 public bool Live=true,Focus=true,Active=true,Clip=true,Power=true,Awake=false;
 public int PasteCount,EnterCount;
 public bool Valid(Target t){return Live&&t!=null;}
 public bool Wake(bool on){return Awake=Power&&on;}
 public bool Activate(Target t){return Active;}
 public bool Ready(Target t){return Live&&Focus;}
 public bool Paste(Target t,string text){PasteCount++;return Clip&&Focus;}
 public bool Enter(Target t){if(!Clip||!Focus)return false;EnterCount++;return true;}
}
class EngineTest{
 static int checks;
 static void Check(bool pass,string what){if(!pass)throw new Exception(what);Console.WriteLine("PASS "+what);checks++;}
 static DateTime now=new DateTime(2032,1,1,1,0,0);
 static DateTime at=now.AddMinutes(2);
 static Job j,k;static Data data;static Fake fake;static Scheduler engine;static string file;
 static void Reset(bool pair=false){
    fake=new Fake();data=new Data();
    j=new Job{At=at,Window=new Target{Handle=(IntPtr)1,Title="private window"},Name="Sample",Text="secret sample",Send=true};
    k=j.Copy(at);k.Window=new Target{Handle=(IntPtr)2};
    data.Jobs.Add(j);if(pair)data.Jobs.Add(k);
    engine=new Scheduler(data,fake,()=>data.Save(file));
 }
 static void Tick(double ms){engine.Tick(at.AddMilliseconds(ms));}
 static void Start(){if(engine.Start(now)!=null)throw new Exception("Cannot start fixture");}
 static int Main(string[] args){
    try{
    file=Path.Combine(Path.GetFullPath(args[0]),"engine.xml");
    Reset();Check(engine.Check(now)==null,"valid future task");
    Check(engine.Check(at)=="Past" && engine.Check(at.AddSeconds(1))=="Past","past and present refused");
    Check(Scheduler.Later(new DateTime(2031,12,31,23,59,30),1,now)==new DateTime(2032,1,1,0,0,30),"year rollover");
    Check(j.Copy(at).Window==null&&j.Copy(at).Send,"copy loses binding and preserves send preference");
    j.Enabled=false;Check(engine.Check(now)=="Empty","disabled omitted");
    j.Enabled=true;j.Window=null;Check(engine.Check(now)=="Invalid","restart requires rebind");
    Reset(true);k.Window=j.Window;Check(engine.Check(now)=="Duplicate","duplicate windows refused");
    Reset();fake.Power=false;Check(engine.Start(now)=="Power"&&!engine.Running,"power failure blocks start");
    Reset();Start();Check(fake.Awake,"requests sleep prevention");
    Tick(-1);Check(j.State==Stage.Pending,"not early");
    Tick(0);Check(Data.Load(file).Jobs[0].State==Stage.Failed,"interrupted execution not replayed after crash");
    Check(!File.ReadAllText(file).Contains("private window"),"title not stored");
    Tick(700);Check(j.State==Stage.InputAttempted && fake.EnterCount==0,"paste before enter");
    Check(Data.Load(file).Jobs.First().Window==null,"handle not stored");
    Tick(1900);Check(j.State==Stage.SubmissionAttempted && fake.EnterCount==1,"enter attempted once");
    Tick(3000);Check(fake.EnterCount==1&&!fake.Awake&&!engine.Running,"no retry and sleep restored");
    Check(!string.Join(" ",data.Log).Contains("secret sample"),"prompt excluded from log");
    Reset();j.Send=false;Start();Tick(0);Tick(700);Tick(1900);Check(j.State==Stage.InputAttempted&&fake.EnterCount==0,"paste only");
    Reset();Start();fake.Live=false;Tick(0);Check(j.State==Stage.Failed&&fake.PasteCount==0,"closed window rejected");
    Reset();Start();fake.Active=false;Tick(0);Check(j.State==Stage.Failed&&fake.PasteCount==0,"activation failure");
    Reset();Start();Tick(0);fake.Focus=false;Tick(700);Check(fake.PasteCount==0,"focus lost before paste");
    Reset();Start();Tick(0);Tick(700);fake.Focus=false;Tick(1900);Check(fake.EnterCount==0 && j.State==Stage.Failed,"focus lost before enter");
    Reset();Start();Tick(0);Tick(700);fake.Focus=false;Tick(950);fake.Focus=true;Tick(1900);Check(fake.EnterCount==0 && j.State==Stage.Failed,"transient focus loss blocks enter");
    Reset();Start();Tick(0);fake.Clip=false;Tick(700);Tick(2000);Check(fake.EnterCount==0&&j.Events[0].EndsWith("Clipboard"),"clipboard busy logged");
    Reset();Start();Tick(0);Tick(700);fake.Clip=false;Tick(1900);Check(fake.EnterCount==0&&j.State==Stage.Failed,"changed clipboard blocks enter");
    Reset();Start();Tick(301000);Check(j.State==Stage.Failed&&fake.PasteCount==0,"late after resume");
    Reset();Start();Tick(0);Tick(700);Tick(9000);Check(fake.EnterCount==0,"mid-dispatch stall");
    Reset(true);data.Gap=10;Start();Tick(0);Tick(700);Tick(1900);Tick(11899);Check(k.State==Stage.Pending,"configured dispatch gap");
    Tick(11900);Tick(12600);Tick(13800);Check(fake.PasteCount==2&&fake.EnterCount==2,"two windows serially dispatched");
    data.ClearHistory();Check(data.Log.Count==0&&data.Jobs.Count==0,"clear history");
    Reset(true);Start();engine.Cancel(k,now);Check(engine.Next==j&&k.State==Stage.Cancelled,"cancel one");
    engine.Stop(now);Tick(0);Check(fake.PasteCount==0&&j.Waiting&&!fake.Awake,"stop before due");
    data.ClearHistory();Check(data.Jobs.Count==1&&data.Log.Count==0,"pending survives clearing");
    Reset();Start();Tick(0);Tick(700);engine.Stop(at.AddMilliseconds(800));Tick(2000);Check(fake.EnterCount==0&&j.State==Stage.InputAttempted,"stop after paste");
    Reset();data.Jobs.Remove(j);data.Save(file);Check(Data.Load(file).Jobs.Count==0,"deletion persists");
    File.WriteAllText(file,"broken");try{Data.Load(file);throw new Exception("bad data accepted");}catch(InvalidOperationException){Check(File.ReadAllText(file)=="broken","corrupt file preserved");}
    Console.WriteLine(checks+" scheduler checks passed");return 0;
    }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
