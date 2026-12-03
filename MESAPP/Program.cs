using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESAPP
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                bool isAllow;
                mutex = new Mutex(true, "MESAPP", out isAllow);
                if (isAllow)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new MainForm());
                }
                else
                {
                    MessageBox.Show("MESAPP已在运行中...", "系统提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        static Program()
        {
            LoadResourceDll.RegistDLL();
            LoadResourceDll.RegisterEnvironmentVar();
        }

        private static Mutex mutex;
    }
}
