using System;
using System.Diagnostics;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;

namespace NightShift {
 public static class Shortcut {
    public static void Create(string exe,string destination){
        if(File.Exists(destination))throw new IOException("Shortcut already exists.");
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(destination);
        link.TargetPath=exe;link.WorkingDirectory=Path.GetDirectoryName(exe);
        link.Description="NightShift";link.IconLocation=exe+",0";link.Save();
        if(!File.Exists(destination))throw new IOException();
    }
 }
}
