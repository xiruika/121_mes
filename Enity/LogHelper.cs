using DataSet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enity
{
    public class LogHelper
    {
        private FileHelper fileHelper;
        Dictionary<string, List<LogDataClass>> dictionary = new Dictionary<string, List<LogDataClass>>();

        public LogHelper()
        {
            fileHelper = new FileHelper();
        }

        public void WriteToCSV(string filePath, bool newLine, params string[] Datas)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.GetEncoding("gb2312")))
                {
                    string data = "";
                    for (int i = 0; i < Datas.Length; i++)
                        data += Datas[i] + ",";

                    if (newLine)
                        sw.WriteLine("");
                    sw.Write(data);
                }
            }
        }

        public void WriteToCSV(string filePath, List<LogDataClass> DataList)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.GetEncoding("gb2312")))
                {
                    for (int i = 0; i < DataList.Count; i++)
                    {
                        string data = "";
                        for (int j = 0; j < DataList[i].Datas.Length; j++)
                            data += DataList[i].Datas[j] + ",";

                        if (DataList[i].NewLine)
                            sw.WriteLine("");
                        sw.Write(data);
                    }
                }
            }
        }

        public void WriteToCSV(string[] headTitle, string filePath, List<LogDataClass> DataList)
        {
            FileInfo fi = new FileInfo(filePath);
            if (!fi.Directory.Exists)
                fi.Directory.Create();

            //写入文件头部
            if (!File.Exists(filePath))
                WriteToCSV(filePath, false, headTitle);

            bool isOccupied = fileHelper.FileOccupied(filePath);
            if (!isOccupied)
                WriteToCSV(filePath, DataList);
        }

        public void WriteToCSV(string[] headTitle, string filePath, bool newLine, bool Replace, params string[] Datas)
        {
            FileInfo fi = new FileInfo(filePath);
            if (!fi.Directory.Exists)
                fi.Directory.Create();

            //写入文件头部
            if (!fi.Exists)
                WriteToCSV(filePath, false, headTitle);
            else
            {
                if (Replace && !fileHelper.FileOccupied(filePath))
                {
                    fi.Delete();
                    WriteToCSV(filePath, false, headTitle);
                }
            }

            bool isOccupied = fileHelper.FileOccupied(filePath);
            if (!isOccupied)
            {
                if (dictionary.ContainsKey(filePath))
                {
                    WriteToCSV(filePath, dictionary[filePath]);
                    dictionary.Remove(filePath);
                }

                WriteToCSV(filePath, newLine, Datas);
            }
            else
            {
                if (dictionary.ContainsKey(filePath))
                {
                    dictionary[filePath].Add(new LogDataClass(newLine, Datas));

                    if (dictionary[filePath].Count > 200)
                    {
                        string path = Path.GetDirectoryName(filePath) + @"\" + Path.GetFileNameWithoutExtension(filePath) + "_副本_" +
                                      DateTime.Now.ToLongTimeString().Replace('/', '-').Replace(':', '-') + Path.GetExtension(filePath);
                        WriteToCSV(headTitle, path, dictionary[filePath]);

                        dictionary.Remove(filePath);
                    }
                }
                else
                {
                    dictionary.Add(filePath, new List<LogDataClass>());
                    dictionary[filePath].Add(new LogDataClass(newLine, Datas));
                }
            }
        }
    }

    public class LogDataClass
    {
        public bool NewLine;
        public string[] Datas;

        public LogDataClass(bool newLine, params string[] datas)
        {
            NewLine = newLine;
            Datas = datas;
        }
    }
}
