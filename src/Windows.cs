using System;
using System.Diagnostics;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;

namespace NightShift {
 public class WindowsDesktop:IDesktop {
    const string User="user32.dll";
    [DllImport(User)] static extern IntPtr GetForegroundWindow();
    [DllImport(User)] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport(User)] static extern bool IsWindow(IntPtr h);
    [DllImport(User)] static extern bool IsWindowVisible(IntPtr h);
    [DllImport(User)] static extern bool IsIconic(IntPtr h);
    [DllImport(User)] static extern bool ShowWindowAsync(IntPtr h,int n);
    [DllImport(User)] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport(User,CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder s,int n);
    [DllImport(User)] static extern bool GetGUIThreadInfo(uint tid,ref Gui info);
    [DllImport(User)] static extern IntPtr OpenInputDesktop(uint flags,bool inherit,uint access);
    [DllImport(User)] static extern bool CloseDesktop(IntPtr h);
    [DllImport(User,CharSet=CharSet.Unicode)] static extern bool GetUserObjectInformation(IntPtr obj,int index,StringBuilder value,int count,out uint size);
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
    [DllImport(User)] static extern short GetAsyncKeyState(int code);
    [DllImport(User)] static extern uint GetClipboardSequenceNumber();
    [DllImport(User)] static extern IntPtr GetClipboardOwner();
    [DllImport(User)] static extern bool OpenClipboard(IntPtr owner);
    [DllImport(User)] static extern bool EmptyClipboard();
    [DllImport(User)] static extern bool CloseClipboard();
    [DllImport(User)] static extern IntPtr SetClipboardData(uint type,IntPtr data);
    [DllImport(User,CharSet=CharSet.Unicode)] static extern uint RegisterClipboardFormat(string name);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalAlloc(uint flags,UIntPtr size);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr mem);
    [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr mem);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalFree(IntPtr mem);
    [DllImport(User)] static extern uint SendInput(uint n,Input[] inputs,int size);
    [StructLayout(LayoutKind.Sequential)] struct Gui {
        public int size,flags;
        public IntPtr active,focus,capture,menu,move,caret;
        public int left,top,right,bottom;
    }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard { public ushort key,scan; public uint flags,time;public UIntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct Mouse { public int x,y;public uint data,flags,time;public UIntPtr extra; }
    [StructLayout(LayoutKind.Explicit)] struct Union { [FieldOffset(0)]public Keyboard key; [FieldOffset(0)]public Mouse mouse; }
    [StructLayout(LayoutKind.Sequential)] struct Input {public uint type;public Union value;}
    public IntPtr Owner;
    uint sequence;
    static bool Unlocked(){
        var d=OpenInputDesktop(0,false,1);
        if(d==IntPtr.Zero)return false;
        try{
            var name=new StringBuilder(256);uint n;
            return GetUserObjectInformation(d,2,name,512,out n) && string.Equals(name.ToString(),"Default",StringComparison.OrdinalIgnoreCase);
        }finally{CloseDesktop(d);}
    }
    static string Title(IntPtr hwnd){
        var s=new StringBuilder(2048);GetWindowText(hwnd,s,s.Capacity);return s.ToString();
    }
    static IntPtr Focus(uint tid,IntPtr root){
        Gui g=new Gui{size=Marshal.SizeOf(typeof(Gui))};
        if(!GetGUIThreadInfo(tid,ref g)||g.active!=root||(g.flags&30)!=0)return IntPtr.Zero;
        return g.focus;
    }
    public Target Capture(){
        try{
            var h=GetForegroundWindow();uint pid;
            var tid=GetWindowThreadProcessId(h,out pid);
            if(pid==0 || pid==Process.GetCurrentProcess().Id || !Unlocked())return null;
            using(var p=Process.GetProcessById((int)pid)){
                var t=new Target{Handle=h,Pid=pid,Thread=tid,Focus=Focus(tid,h),App=p.ProcessName,Started=p.StartTime.ToFileTimeUtc(),Title=Title(h)};
                return t.Focus!=IntPtr.Zero && Ready(t)?t:null;
            }
        }catch{return null;}
    }
    public bool Valid(Target t){
        try{
            uint p;
            if(t==null||!IsWindow(t.Handle)||!IsWindowVisible(t.Handle)||!IsWindow(t.Focus)||
                GetWindowThreadProcessId(t.Handle,out p)!=t.Thread || p!=t.Pid || Title(t.Handle)!=t.Title)return false;
            using(var proc=Process.GetProcessById((int)p))return proc.StartTime.ToFileTimeUtc()==t.Started;
        }catch{return false;}
    }
    public bool Wake(bool on){return SetThreadExecutionState(on?0x80000001u:0x80000000u)!=0;}
    public bool Activate(Target t){
        if(!Unlocked()||!Valid(t))return false;
        if(IsIconic(t.Handle))ShowWindowAsync(t.Handle,9);
        return SetForegroundWindow(t.Handle)||GetForegroundWindow()==t.Handle;
    }
    public bool Ready(Target t){
        if(!Unlocked() || !Valid(t) || IsIconic(t.Handle))return false;
        foreach(int key in new[]{1,2,16,17,18,91,92})if(GetAsyncKeyState(key)<0)return false;
        return Focus(t.Thread,t.Handle)==t.Focus && GetForegroundWindow()==t.Handle;
    }
    static Input Key(ushort k,bool up){
        var i=new Input{type=1};i.value.key.key=k;i.value.key.flags=up?2u:0u;return i;
    }
    static bool Put(uint type,byte[] bytes){
        var mem=GlobalAlloc(2,(UIntPtr)bytes.Length);
        if(mem==IntPtr.Zero)return false;
        try{
            var ptr=GlobalLock(mem);if(ptr==IntPtr.Zero)return false;
            Marshal.Copy(bytes,0,ptr,bytes.Length);GlobalUnlock(mem);
            if(SetClipboardData(type,mem)==IntPtr.Zero)return false;
            mem=IntPtr.Zero;return true;
        }finally{if(mem!=IntPtr.Zero)GlobalFree(mem);}
    }
    bool Keys(Target t,params Input[] keys){
        if(!Ready(t)||sequence==0||GetClipboardOwner()!=Owner||GetClipboardSequenceNumber()!=sequence || GetForegroundWindow()!=t.Handle)return false;
        return SendInput((uint)keys.Length,keys,Marshal.SizeOf(typeof(Input)))==keys.Length;
    }
    public bool Paste(Target t,string text){
        if(!Ready(t)||Owner==IntPtr.Zero||!OpenClipboard(Owner))return false;
        try{
            if(!EmptyClipboard() || !Put(RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing"),new byte[4])
                || !Put(13,Encoding.Unicode.GetBytes(text+"\0")))return false;
        }finally{CloseClipboard();}
        // Windows can synthesize additional clipboard formats on close.
        sequence=GetClipboardSequenceNumber();
        return Keys(t,Key(17,false),Key(86,false),Key(86,true),Key(17,true));
    }
    public bool Enter(Target t){return Keys(t,Key(13,false),Key(13,true));}
 }
}
