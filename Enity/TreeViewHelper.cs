using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Enity
{
    public class TreeViewHelper
    {
        /// <summary>判断本机是否为主控上位机</summary>
        public static bool IsHostComputer(List<string> OutsideIPList)
        {
            bool ret = false;

            // 获取本机的IP地址列表
            IPAddress[] LocalIPArr = Dns.GetHostAddresses(Dns.GetHostName());

            for (int i = 0; i < OutsideIPList.Count; i++)
            {
                string itemValue = OutsideIPList[i];
                int startIndex = itemValue.IndexOf('(') + 1;
                int endIndex = itemValue.IndexOf(')');

                string IPAddress = "";
                if (startIndex != -1 && endIndex != -1)
                    IPAddress = itemValue.Substring(startIndex, endIndex - startIndex);
                else
                    IPAddress = itemValue;

                Ping ping = new Ping();
                PingReply reply = ping.Send(IPAddress);

                if (reply.Status == IPStatus.Success)
                {
                    ret = LocalIPArr.Any(x => x.ToString() == IPAddress);
                    break;
                }
            }

            return ret;
        }

        /// <summary>判断文件夹名称是否为日期格式</summary>
        public static bool IsDateFolder(string folderPath)
        {
            DateTime dateTime;
            return DateTime.TryParse(folderPath, out dateTime);
        }

        /// <summary>判断某路径是否于路径集合中的路径匹配</summary>
        public static bool IsPathMatch(List<string> pathList, string path)
        {
            string path1 = path.Trim('\\');
            string[] dirs1 = path1.Split(Path.DirectorySeparatorChar);

            for (int i = 0; i < pathList.Count; i++)
            {
                string path2 = pathList[i].Trim('\\');
                string[] dirs2 = path2.Split(Path.DirectorySeparatorChar);

                if (dirs1.Length == dirs2.Length && dirs1.Length >= 3)
                {
                    if (dirs1[1] == dirs2[1] && dirs1[2] == dirs2[2] &&
                       (dirs1[dirs1.Length - 1] == dirs2[dirs2.Length - 1] ||
                       (IsDateFolder(dirs1[dirs1.Length - 1]) && IsDateFolder(dirs2[dirs2.Length - 1]))))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>判断文件夹是否为共享文件夹</summary>
        public static bool IsFolderShared(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
                DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();

                foreach (FileSystemAccessRule rule in directorySecurity.GetAccessRules(true, true, typeof(System.Security.Principal.SecurityIdentifier)))
                {
                    if ((rule.FileSystemRights & FileSystemRights.ReadAndExecute) > 0 && rule.AccessControlType == AccessControlType.Allow)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>将文件夹结构递归添加到TreeNoode</summary>
        public static void AddSubfoldersToNode(string path, TreeNode parentNode, bool continueFlag = true)
        {
            // 获取当前文件夹下的所有子文件夹
            string[] subfolders = Directory.GetDirectories(path);
            if (subfolders.Length <= 0)
                return;

            if (!IsDateFolder(subfolders[0]) && continueFlag)
            {
                DateTime lastWriteTime = DateTime.MinValue;
                string recentFolder = "";

                foreach (string folderPath in subfolders)
                {
                    DateTime folderLastWriteTime = Directory.GetLastWriteTime(folderPath);
                    if (folderLastWriteTime > lastWriteTime)
                    {
                        lastWriteTime = folderLastWriteTime;
                        recentFolder = folderPath;
                    }
                }

                subfolders = new string[] { recentFolder };
            }

            Task[] tasks = new Task[subfolders.Length];
            TreeNode[] treeNodes = new TreeNode[subfolders.Length];
            for (int i = 0; i < tasks.Length; i++)
            {
                tasks[i] = new Task((index) =>
                {
                    // 检查文件夹是否为隐藏文件夹
                    if ((File.GetAttributes(subfolders[(int)index]) & FileAttributes.Hidden) != FileAttributes.Hidden)
                    {
                        // 创建一个子节点
                        string FileName = Path.GetFileName(subfolders[(int)index]);
                        treeNodes[(int)index] = new TreeNode(FileName);

                        bool ret = IsDateFolder(FileName);
                        if (continueFlag)
                        {
                            // 递归调用AddSubfoldersToNode函数，将子文件夹的子文件夹添加到子节点下
                            AddSubfoldersToNode(subfolders[(int)index], treeNodes[(int)index], !ret);
                        }
                    }
                }, i);
                tasks[i].Start();
            }

            Task.WaitAll(tasks);

            if (continueFlag)
            {
                List<string> list = new List<string>();
                TreeNode treeNode = new TreeNode(treeNodes[0].Text);
                for (int i = 0; i < treeNodes.Length; i++)
                {
                    for (int k = 0; k < treeNodes[i].Nodes.Count; k++)
                    {
                        if (!list.Contains(treeNodes[i].Nodes[k].Text))
                        {
                            treeNode.Nodes.Add(treeNodes[i].Nodes[k]);
                            list.Add(treeNodes[i].Nodes[k].Text);
                        }
                    }
                }

                // 将子节点添加到父节点下
                parentNode.Nodes.Add(treeNode);
            }
            else
            {
                // 将子节点添加到父节点下
                parentNode.Nodes.AddRange(treeNodes.Where(x => x != null).ToArray());
            }
        }

        /// <summary>获取所有传输文件的路径集合</summary>
        //public static List<string> GetTransferFileList(List<string> InsideIPList, Dictionary<string, FileShareDataKit> ShareFileDict)
        //{
        //    List<string> FilePathList = new List<string>();

        //    Ping ping = new Ping();
        //    PingReply reply;

        //    string itemValue, itemIP, itemAddr;
        //    int startIndex, endIndex;
        //    for (int i = 0; i < InsideIPList.Count; i++)
        //    {
        //        itemValue = InsideIPList[i];
        //        startIndex = itemValue.IndexOf('(') + 1;
        //        endIndex = itemValue.IndexOf(')');

        //        if (startIndex != -1 && endIndex != -1)
        //            itemIP = itemValue.Substring(startIndex, endIndex - startIndex);
        //        else
        //            itemIP = itemValue;
        //        itemAddr = $"\\\\{itemIP}\\share";

        //        reply = ping.Send(itemIP);
        //        if (reply.Status == IPStatus.Success)
        //        {
        //            if (!IsFolderShared(itemAddr))
        //                continue;

        //            List<string> rootPathList = new List<string>();

        //            // 获取当前文件夹下的所有子文件夹
        //            string[] subfolders = Directory.GetDirectories(itemAddr);
        //            foreach (string subfolder in subfolders)
        //            {
        //                // 检查文件夹是否为隐藏文件夹
        //                if ((File.GetAttributes(subfolder) & FileAttributes.Hidden) != FileAttributes.Hidden)
        //                {
        //                    if (ShareFileDict.ContainsKey(itemIP))
        //                    {
        //                        if (TreeViewHelper.IsPathMatch(ShareFileDict[itemIP].RootPathList, subfolder))
        //                            rootPathList.Add(subfolder);
        //                    }
        //                }
        //            }

        //            TreeView treeView = new TreeView();
        //            TreeNode rootNode = new TreeNode(itemAddr); // 添加根节点

        //            Task[] tasks = new Task[rootPathList.Count];
        //            TreeNode[] treeNodes = new TreeNode[rootPathList.Count];
        //            for (int z = 0; z < tasks.Length; z++)
        //            {
        //                tasks[z] = new Task((index) =>
        //                {
        //                    // 创建一个子节点
        //                    treeNodes[(int)index] = new TreeNode(Path.GetFileName(rootPathList[(int)index]));

        //                    // 调用递归函数，将子文件夹添加到根节点下
        //                    AddSubfoldersToNode(rootPathList[(int)index], treeNodes[(int)index]);
        //                }, z);
        //                tasks[z].Start();
        //            }

        //            Task.WaitAll(tasks);
        //            rootNode.Nodes.AddRange(treeNodes.Where(x => x != null).ToArray());

        //            treeView.Nodes.Add(rootNode);

        //            if (ShareFileDict.ContainsKey(itemIP))
        //            {
        //                TreeViewHelper.SetCheckedNodes(treeView, ShareFileDict[itemIP].ShareFileList);
        //                List<TreeNode> treeNodes1 = TreeViewHelper.GetCheckedNodes(treeView);
        //                FilePathList.AddRange(treeNodes1.Select(x => x.FullPath));
        //            }
        //        }
        //    }

        //    return FilePathList;
        //}

        /// <summary>递归设置TreeView的check属性</summary>
        public static void SetCheckedNodes(TreeView treeView, List<string> checkList, bool check = true)
        {
            if (treeView.Nodes.Count > 0)
            {
                foreach (TreeNode childNode in treeView.Nodes)
                {
                    if (checkList == null || IsPathMatch(checkList, childNode.FullPath))
                        childNode.Checked = check;
                    SetCheckNodeRecursive(childNode, checkList, check);
                }
            }
        }

        private static void SetCheckNodeRecursive(TreeNode node, List<string> checkList, bool check = true)
        {
            if (node.Nodes.Count > 0)
            {
                foreach (TreeNode childNode in node.Nodes)
                {
                    if (checkList == null || IsPathMatch(checkList, childNode.FullPath))
                        childNode.Checked = check;
                    SetCheckNodeRecursive(childNode, checkList, check);
                }
            }
        }

        /// <summary>获取TreeView的所有勾选项的TreeNode集合</summary>
        public static List<TreeNode> GetCheckedNodes(TreeView treeView)
        {
            List<TreeNode> checkedNodes = new List<TreeNode>();

            // 遍历TreeView的所有节点
            foreach (TreeNode node in treeView.Nodes)
            {
                // 递归检查节点及其子节点的勾选状态
                GetCheckNodeRecursive(node, checkedNodes);
            }

            return checkedNodes;
        }

        private static void GetCheckNodeRecursive(TreeNode node, List<TreeNode> checkedNodes)
        {
            // 检查当前节点是否被勾选
            if (node.Checked)
            {
                checkedNodes.Add(node);
            }

            // 递归检查子节点的勾选状态
            foreach (TreeNode childNode in node.Nodes)
            {
                GetCheckNodeRecursive(childNode, checkedNodes);
            }
        }

        /// <summary>将TreeView转化为XmlDocument，可进行xml保存</summary>
        public static XmlDocument GetXmlDocument(TreeView treeView)
        {
            XmlDocument xmlDoc = new XmlDocument();

            XmlElement[] rootElement = new XmlElement[treeView.Nodes.Count];
            for (int i = 0; i < treeView.Nodes.Count; i++)
            {
                rootElement[i] = ConvertToXmlElement(treeView.Nodes[i], xmlDoc);
                xmlDoc.AppendChild(rootElement[i]);
            }

            return xmlDoc;
        }

        private static XmlElement ConvertToXmlElement(TreeNode node, XmlDocument xmlDoc)
        {
            XmlElement nodeElement = xmlDoc.CreateElement("TreeNode");
            nodeElement.SetAttribute("Text", node.Text);
            nodeElement.SetAttribute("Checked", node.Checked.ToString());

            foreach (TreeNode childNode in node.Nodes)
            {
                XmlElement childNodeElement = ConvertToXmlElement(childNode, xmlDoc);
                nodeElement.AppendChild(childNodeElement);
            }

            return nodeElement;
        }

        /// <summary>将XmlDocument转化为TreeView</summary>
        public static TreeView ConvertToTreeView(XmlDocument xmlDocument)
        {
            TreeView treeView = new TreeView();

            foreach (XmlElement childElement in xmlDocument.ChildNodes)
            {
                TreeNode node = ConvertToTreeNode(childElement);
                treeView.Nodes.Add(node);
            }

            return treeView;
        }

        private static TreeNode ConvertToTreeNode(XmlElement nodeElement)
        {
            TreeNode node = new TreeNode();
            node.Text = nodeElement.GetAttribute("Text");
            node.Checked = bool.Parse(nodeElement.GetAttribute("Checked"));

            foreach (XmlElement childNodeElement in nodeElement.ChildNodes)
            {
                TreeNode childNode = ConvertToTreeNode(childNodeElement);
                node.Nodes.Add(childNode);
            }

            return node;
        }
    }
}
