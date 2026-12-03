using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enity
{
    public class FileHelper
    {
        #region 文件是否被占用
        [DllImport("kernel32.dll")]
        private static extern IntPtr _lopen(string lpPathName, int iReadWrite);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr hObject);

        private const int OF_READWRITE = 2;
        private const int OF_SHARE_DENY_NONE = 0x40;
        private readonly IntPtr HFILE_ERROR = new IntPtr(-1);

        #endregion

        public enum EFormat
        {
            E_None = 0,
            E_Txt = 1,
            E_Ini = 2,
            E_Doc = 3,
            E_Docx = 4,
            E_Dat = 5,
            E_Vpp = 6,
            E_Bmp = 7,
            E_Png = 8,
            E_BmpPng = 9,
            E_Jpg = 10,
            E_Jpeg = 11,
            E_Dxf = 12
        }

        /// <summary>
        /// 获取指定格式的所有文件名，不带扩展名
        /// </summary>
        /// <param name="path">路径</param>
        /// <param name="format">格式</param>
        /// <returns></returns>
        public static List<string> GetAllFileNames(string path, EFormat format = EFormat.E_None)
        {
            DirectoryInfo folder = new DirectoryInfo(path);
            string _format;
            List<string> filename = new List<string>();
            switch (format)
            {
                case EFormat.E_None:
                    _format = null;
                    foreach (FileInfo file in folder.GetFiles())
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Txt:
                    _format = "*.txt";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Ini:
                    _format = "*.ini";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Doc:
                    _format = "*.doc";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Docx:
                    _format = "*.docx";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Dat:
                    _format = "*.dat";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Vpp:
                    _format = "*.vpp";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Bmp:
                    _format = "*.bmp";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Png:
                    _format = "*.png";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_BmpPng:
                    _format = "*.bmp";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    _format = "*.png";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Jpg:
                    _format = "*.jpg";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Jpeg:
                    _format = "*.jpeg";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
                case EFormat.E_Dxf:
                    _format = "*.dxf";
                    foreach (FileInfo file in folder.GetFiles(_format))
                    {
                        filename.Add(file.Name);
                    }
                    break;
            }
            return filename;
        }

        /// <summary>
        /// 文件扩展名称
        /// </summary>
        /// <param name="format">文件格式</param>
        /// <returns></returns>
        public static string GetExName(EFormat format = EFormat.E_None)
        {
            switch (format)
            {
                case EFormat.E_None:
                    return "";
                case EFormat.E_Txt:
                    return ".txt";
                case EFormat.E_Ini:
                    return ".ini";
                case EFormat.E_Doc:
                    return ".doc";
                case EFormat.E_Docx:
                    return ".docx";
                case EFormat.E_Dat:
                    return ".dat";
                case EFormat.E_Vpp:
                    return ".vpp";
                case EFormat.E_Bmp:
                    return ".bmp";
                case EFormat.E_Jpg:
                    return ".jpg";
                case EFormat.E_Jpeg:
                    return ".jpeg";
                case EFormat.E_Dxf:
                    return ".dxf";
                default:
                    return "";
            }
        }

        /// <summary>
        /// 一个目录下的文件完整拷贝到另一个目录下。
        /// </summary>
        /// <param name="varFromDirectory">源目录</param>
        /// <param name="varToDirectory">目的目录</param>
        /// <returns>true：拷贝成功；false：拷贝失败</returns> 
        public static bool CopyFiles(string varFromDirectory, string varToDirectory)
        {
            try
            {
                if (!Directory.Exists(varFromDirectory))
                {
                    MessageBox.Show("对不起，您要拷贝的目录不存在。");
                    return false;
                }

                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    System.IO.Directory.CreateDirectory(varToDirectory);
                }

                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    MessageBox.Show("对不起，目的目录创建失败。");
                    return false;
                }

                string[] directories = Directory.GetDirectories(varFromDirectory);
                if (directories.Length > 0)
                {
                    foreach (string d in directories)
                    {
                        CopyFiles(d, varToDirectory + d.Substring(d.LastIndexOf("\\")));//递归拷贝文件和文件夹
                    }
                }

                string[] files = Directory.GetFiles(varFromDirectory);//取文件夹下所有文件名，放入数组；
                if (files.Length > 0)
                {
                    foreach (string s in files)
                    {
                        File.Copy(s, varToDirectory + s.Substring(s.LastIndexOf("\\")));
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 单个文件拷贝
        /// </summary>
        /// <param name="varFromFile">源文件</param>
        /// <param name="varToFile">目的文件</param>
        /// <param name="isOverWrite">true：覆盖同名文件；false：不覆盖同名文件</param>
        /// <returns>true：拷贝成功；false：拷贝失败</returns>
        public static bool CopyFile(string varFromFile, string varToFile, bool isOverWrite = false)
        {
            try
            {
                if (!File.Exists(varFromFile))
                {
                    MessageBox.Show("对不起，您要拷贝的文件不存在。");
                    return false;
                }
                if (File.Exists(varToFile) && isOverWrite == false)
                {
                    MessageBox.Show("对不起，已经存在同名文件。");
                    return false;
                }

                string varToDirectory = Path.GetDirectoryName(varToFile) + @"";
                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    System.IO.Directory.CreateDirectory(varToDirectory);
                }

                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    MessageBox.Show("对不起，目的目录创建失败。");
                    return false;
                }

                System.IO.File.Copy(varFromFile, varToFile, isOverWrite);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 单个文件拷贝，可以指定格式
        /// </summary>
        /// <param name="varFromFile">源文件</param>
        /// <param name="varToFile">目的文件</param>
        /// <param name="format">文件格式</param>
        /// <param name="isOverWrite">true：覆盖同名文件；false：不覆盖同名文件</param>
        /// <returns>true：拷贝成功；false：拷贝失败</returns> 
        public static bool CopyFile(string varFromFile, string varToFile, EFormat format = EFormat.E_None, bool isOverWrite = false)
        {
            try
            {
                if (format != EFormat.E_None)
                {
                    string exname = GetExName(format);
                    string filename = Path.GetFileName(varFromFile);
                    if (filename.Substring(filename.LastIndexOf('.')).ToLower() != exname)
                    {
                        MessageBox.Show("对不起，您要拷贝的文件格式与指定的格式不符合。");
                        return false;
                    }
                }

                if (!File.Exists(varFromFile))
                {
                    MessageBox.Show("对不起，您要拷贝的文件不存在。");
                    return false;
                }
                if (File.Exists(varToFile) && isOverWrite == false)
                {
                    MessageBox.Show("对不起，已经存在同名文件。");
                    return false;
                }

                string varToDirectory = Path.GetDirectoryName(varToFile) + @"";
                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    System.IO.Directory.CreateDirectory(varToDirectory);
                }

                if (!System.IO.Directory.Exists(varToDirectory))
                {
                    MessageBox.Show("对不起，目的目录创建失败。");
                    return false;
                }

                System.IO.File.Copy(varFromFile, varToFile, isOverWrite);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 一个目录下的文件移动到另一个目录下（如果移动到同级目录，则可以实现文件重命名）。
        /// </summary>
        /// <param name="varFromFile">源文件</param>
        /// <param name="varToFile">目的文件</param>
        /// <returns>true：移动成功；false：移动失败</returns> 
        public static bool MoveFile(string varFromFile, string varToFile)
        {
            try
            {
                if (!File.Exists(varFromFile))
                {
                    MessageBox.Show("对不起，您要移动的文件不存在。");
                    return false;
                }

                FileInfo fi = new FileInfo(varToFile);
                if (!fi.Directory.Exists)
                    fi.Directory.Create();

                if (!fi.Directory.Exists)
                {
                    MessageBox.Show("对不起，目的目录创建失败。");
                    return false;
                }

                File.Move(varFromFile, varToFile);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 一个目录下的所有文件移动到另一个目录下（不能同一目录）
        /// </summary>
        /// <param name="varFromDirectory">源目录</param>
        /// <param name="varToDirectory">目的目录</param>
        /// <returns>true：移动成功；false：移动失败</returns> 
        //public static bool MoveFiles(string varFromDirectory, string varToDirectory)
        //{
        //    try
        //    {
        //        if (!Directory.Exists(varFromDirectory))
        //        {
        //            MessageBox.Show("对不起，您要移动的文件的目录不存在。");
        //            return false;
        //        }

        //        if (!System.IO.Directory.Exists(varToDirectory))
        //        {
        //            System.IO.Directory.CreateDirectory(varToDirectory);
        //        }

        //        if (!System.IO.Directory.Exists(varToDirectory))
        //        {
        //            MessageBox.Show("对不起，目的目录创建失败。");
        //            return false;
        //        }

        //        string[] directories = Directory.GetDirectories(varFromDirectory);
        //        if (directories.Length > 0)
        //        {
        //            foreach (string d in directories)
        //            {
        //                CopyFiles(d, varToDirectory + d.Substring(d.LastIndexOf("\\")));//递归拷贝文件和文件夹
        //            }
        //        }

        //        string[] files = Directory.GetFiles(varFromDirectory);//取文件夹下所有文件名，放入数组；
        //        if (files.Length > 0)
        //        {
        //            foreach (string s in files)
        //            {
        //                File.Copy(s, varToDirectory + s.Substring(s.LastIndexOf("\\")));
        //            }
        //        }
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        /// <summary>
        /// 拷贝源目录下所有子目录及文件到新目录
        /// </summary>
        /// <param name="varFromDir">源目录</param>
        /// <param name="varToDir">目标目录</param>
        /// <returns>返回:true-拷贝成功;false:拷贝失败</returns>
        public static bool CopyDirFilesToNewDir(string varFromDir, string varToDir)
        {
            if (!Directory.Exists(varToDir))
            {
                Directory.CreateDirectory(varToDir);
            }

            #region  
            try
            {
                string[] tmpDirs = Directory.GetDirectories(varFromDir);//目录
                string[] tmpFiles = Directory.GetFiles(varFromDir);//文件
                if (tmpFiles.Length > 0)
                {
                    for (int i = 0; i < tmpFiles.Length; i++)
                    {
                        //if (Path.GetFileName(tmpFiles[i]) != ".lab")//排除.lab文件
                        //{
                        File.Copy(varFromDir + "\\" + Path.GetFileName(tmpFiles[i]), varToDir + "\\" + Path.GetFileName(tmpFiles[i]), true);
                        //}
                    }
                }
                if (tmpDirs.Length > 0)
                {
                    for (int j = 0; j < tmpDirs.Length; j++)
                    {
                        Directory.GetDirectories(varFromDir + "\\" + Path.GetFileName(tmpDirs[j]));

                        //递归调用
                        CopyDirFilesToNewDir(varFromDir + "\\" + Path.GetFileName(tmpDirs[j]), varToDir + "\\" + Path.GetFileName(tmpDirs[j]));
                    }
                }
            }
            catch
            {
                return false;
            }
            #endregion

            return true;
        }

        /// <summary>
        /// 删除指定目录（同时删除目录下的所有文件）
        /// </summary>
        /// <param name="path">路径</param>
        /// <returns>true：删除成功；false：删除失败</returns> 
        public static bool DeleteDirectory(string path)
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(path);
                di.Delete(true);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 删除指定文件 
        /// </summary>
        /// <param name="path">路径</param>
        /// <returns>true：删除成功；false：删除失败</returns> 
        public static bool DeleteFile(string path)
        {
            try
            {
                File.Delete(path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool FileOccupied(string vFileName)
        {
            if (!File.Exists(vFileName))
            {
                return false;
            }

            IntPtr vHandle = _lopen(vFileName, OF_READWRITE | OF_SHARE_DENY_NONE);
            if (vHandle == HFILE_ERROR)
            {
                return true;
            }
            CloseHandle(vHandle);
            return false;
        }

        public static bool IsOccupied(string filePath)
        {
            FileStream stream = null;
            try
            {
                //FileStream fs = File.OpenWrite(filePath);
                //fs.Close();
                stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                return !stream.CanWrite;
                //return false;
            }
            catch
            {
                return true;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }
        }
    }
}
