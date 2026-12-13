// Space Hulk Steam wrapper - WinExe (no console window)
// Launches DOSBox Staging with the Space Hulk conf via ShellExecute and waits on it.
using System;
using System.Diagnostics;

class HulkSteam
{
    static void Main()
    {
        ProcessStartInfo di = new ProcessStartInfo();
        di.FileName = @"C:\Users\steva\AppData\Local\Programs\DOSBox Staging\dosbox.exe";
        di.Arguments = "--conf \"C:\\Games\\W40K-DOS\\hulk.conf\"";
        di.UseShellExecute = true;
        di.WorkingDirectory = @"C:\Games\W40K-DOS";
        Process p = Process.Start(di);
        if (p != null) p.WaitForExit();
    }
}
