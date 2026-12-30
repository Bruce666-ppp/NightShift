using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.IO.Compression;
using System.Drawing;
class PackageTest {
 static int count;
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
 [STAThread]static int Main(string[] args){
    try{
        string dir=Path.GetFullPath(args[0]),exe=Path.GetFullPath(@"dist\NightShift.exe");
        var raw=File.ReadAllBytes(exe);
        Check(AssemblyName.GetAssemblyName(exe).Version.ToString()=="0.3.0.0","PE version");
        using(var icon=Icon.ExtractAssociatedIcon(exe))Check(icon!=null&&icon.Width>=16,"shell icon");
        byte[] ico=File.ReadAllBytes(@"brand\nightshift-icon.ico");
        Check(BitConverter.ToInt16(ico,4)==7,"ICO count");
        for(int i=0;i<7;i++)Check(ico[6+16*i]==new int[]{16,24,32,48,64,128,0}[i],"ICO resolution "+i);
        var link=Path.Combine(dir,"NightShift.lnk");
        var install=Path.Combine(dir,"programs");
        var setup=Assembly.LoadFile(Path.GetFullPath(@"dist\NightShift-Setup.exe"));
        var fn=setup.GetType("Setup").GetMethod("Install");
        string target=(string)fn.Invoke(null,new object[]{install,link});
        Check(raw.SequenceEqual(File.ReadAllBytes(target)),"installer extracts exact application");
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic shortcut=shell.CreateShortcut(link);
        Check(string.Equals(shortcut.TargetPath,target,StringComparison.OrdinalIgnoreCase),"shortcut target");
        Check(((string)shortcut.IconLocation).StartsWith(target,StringComparison.OrdinalIgnoreCase),"shortcut icon");
        File.WriteAllText(Path.Combine(install,"example.txt"),"preserve");
        fn.Invoke(null,new object[]{install,link});
        Check(File.ReadAllText(Path.Combine(install,"example.txt"))=="preserve","upgrade preserves neighbors");
        Check(raw.SequenceEqual(File.ReadAllBytes(target)),"upgrade matches");
        string zip=Path.Combine(dir,"zip");
        ZipFile.ExtractToDirectory(@"dist\NightShift-Portable.zip",zip);
        Check(raw.SequenceEqual(File.ReadAllBytes(Path.Combine(zip,"NightShift.exe"))),"portable exact application");
        Check(File.Exists(Path.Combine(zip,"Readme.txt")),"portable guide");
        Console.WriteLine(count+" packaging checks passed");return 0;
    }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
