using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enity
{
    public class ProcessHelper
    {
        public static Process CurrentProcess = Process.GetCurrentProcess();

        public static Process CmdProcess = GetCmdProcess();

        public static Process GetCmdProcess()
        {
            Process process = new Process();
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;
            return process;
        }

        public static void Cmd(string cmd)
        {
            CmdProcess.Start();
            CmdProcess.StandardInput.WriteLine(cmd);
            CmdProcess.StandardInput.AutoFlush = true;
            CmdProcess.StandardInput.Close();
        }

        public static string Cmd2(string cmd)
        {
            CmdProcess.Start();
            CmdProcess.StandardInput.WriteLine(cmd);
            CmdProcess.StandardInput.AutoFlush = true;
            CmdProcess.StandardInput.Close();
            string result = CmdProcess.StandardOutput.ReadToEndAsync().Result;
            string result2 = CmdProcess.StandardError.ReadToEndAsync().Result;
            return result + result2;
        }

        public static string CurrentMemory()
        {
            long workingSet = CurrentProcess.WorkingSet64;
            return ((int)(workingSet / 1048576)).ToString();
        }
    }
}
