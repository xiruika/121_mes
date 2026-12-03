using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConfigModule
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
                mutex = new Mutex(true, "ConfigTool", out isAllow);
                if (isAllow)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);

                    Form form = new ConfigForm();

                    if (!form.IsDisposed)
                        Application.Run(form);
                }
                else
                {
                    MessageBox.Show("配置工具已在运行中...", "系统提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        static Program()
        {
            string path = Application.StartupPath + "\\MESAPP.exe";
            LoadResourceDll.RegistDLL(path);
            LoadResourceDll.RegisterEnvironmentVar();
        }

        private static Mutex mutex;
    }
}
