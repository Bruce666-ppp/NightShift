using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Globalization;
using System.Security.Cryptography;
using NightShift;
[assembly:AssemblyVersion("0.3.0.0")]
[assembly:AssemblyProduct("NightShift Setup")]
public static class Setup {
    static readonly bool zh=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh";
    static string T(string en,string cn){return zh?cn:en;}
    public static string Install(string dir,string link){
        Directory.CreateDirectory(dir);
        var exe=Path.Combine(dir,"NightShift.exe");
        var tmp=Path.Combine(dir,"NightShift."+Guid.NewGuid().ToString("N")+".tmp");
        if(File.Exists(exe) && AssemblyName.GetAssemblyName(exe).Name!="NightShift")throw new IOException();
        using(var input=typeof(Setup).Assembly.GetManifestResourceStream("NightShift.exe")){
            using(var output=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write)){
                input.CopyTo(output);output.Flush(true);
            }
            input.Position=0;
            using(var hash=SHA256.Create())
            using(var check=File.OpenRead(tmp))
                if(!System.Linq.Enumerable.SequenceEqual(hash.ComputeHash(input),hash.ComputeHash(check)))throw new IOException();
        }
        if(File.Exists(exe))File.Replace(tmp,exe,null);else File.Move(tmp,exe);
        if(link!=null && !File.Exists(link))NightShift.Shortcut.Create(exe,link);
        return exe;
    }
    [STAThread] public static int Main(){
        var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","NightShift");
        var link=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"NightShift.lnk");
        string title="NightShift 0.3.0";
        if(MessageBox.Show(T("Install or update NightShift for this account? Close NightShift first. Local tasks are preserved.",
            "为当前用户安装或更新 NightShift？请先关闭正在运行的程序。保留本机任务。")+"\n\n"+dir,title,MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;
        bool shortcut=!File.Exists(link) && MessageBox.Show(T("Create a desktop shortcut?","创建桌面快捷方式吗？"),title,MessageBoxButtons.YesNo)==DialogResult.Yes;
        try{
            string exe=Install(dir,shortcut?link:null);
            MessageBox.Show(T("Installed. Double-click NightShift.exe to start.\nExisting shortcuts are kept. To uninstall, remove the application folder and shortcut.",
              "安装成功。双击 NightShift.exe 启动。保留已有快捷方式。卸载时移除安装目录和快捷方式。")+"\n\n"+exe,title);return 0;
        }catch{
            MessageBox.Show(T("Could not finish setup. Close NightShift and check folder and shortcut permissions.",
             "安装未完成。请关闭 NightShift 并检查安装目录和桌面权限。")+"\n\n"+dir,title,MessageBoxButtons.OK,MessageBoxIcon.Warning);return 1;
        }
    }
}
