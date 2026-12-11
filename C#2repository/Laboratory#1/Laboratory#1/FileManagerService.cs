using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Laboratory_1
{
    public class FolderAnalysisResult
    {
        public double TotalSizeMb { get; set; }
        public double VideoMb { get; set; }
        public double AudioMb { get; set; }
        public double ImagesMb { get; set; }
        public double DocsMb { get; set; }
        public double ExecutablesMb { get; set; } 
        public double OtherMb { get; set; }
        public List<string> Recommendations { get; set; } = new List<string>();
    }

    public static class FileManagerService
    {
        public static void BuildFolderTree(string rootPath, TreeView treeView)
        {
            treeView.Nodes.Clear();

            if (!Directory.Exists(rootPath)) return;

            TreeNode rootNode = new TreeNode(rootPath) { Tag = rootPath };
            treeView.Nodes.Add(rootNode);

            DirectoryInfo dir = new DirectoryInfo(rootPath);

            try
            {
                foreach (DirectoryInfo subDir in dir.GetDirectories())
                {
                    if ((subDir.Attributes & FileAttributes.Hidden) != 0) continue;

                    TreeNode dirNode = new TreeNode($"📁 {subDir.Name} [Папка]") { Tag = subDir.FullName };
                    rootNode.Nodes.Add(dirNode);
                }

                foreach (FileInfo f in dir.GetFiles())
                {
                    double sizeMb = f.Length / (1024.0 * 1024.0);
                    string ext = string.IsNullOrEmpty(f.Extension) ? "Файл" : f.Extension.ToUpper();

                    string nodeText = $"📄 {f.Name} ({sizeMb:F2} MB | {ext})";

                    TreeNode fileNode = new TreeNode(nodeText) { Tag = f.FullName };
                    rootNode.Nodes.Add(fileNode);
                }

                rootNode.Expand();
            }
            catch { }
        }

        public static FolderAnalysisResult AnalyzeFolder(string path)
        {
            var result = new FolderAnalysisResult();

            if (!Directory.Exists(path)) return result;

            SafeScanDirectory(path, result, depth: 0, maxDepth: 2);

            return result;
        }

        private static void SafeScanDirectory(string currentPath, FolderAnalysisResult result, int depth, int maxDepth)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(currentPath);

                foreach (FileInfo f in dir.GetFiles())
                {
                    try
                    {
                        double sizeMb = f.Length / (1024.0 * 1024.0);
                        result.TotalSizeMb += sizeMb;
                        string ext = f.Extension.ToLower();

                        if (new[] { ".mp4", ".mkv", ".avi", ".mov", ".wmv" }.Contains(ext))
                            result.VideoMb += sizeMb;
                        else if (new[] { ".mp3", ".wav", ".flac", ".aac" }.Contains(ext))
                            result.AudioMb += sizeMb;
                        else if (new[] { ".jpg", ".png", ".bmp", ".gif", ".ico", ".svg" }.Contains(ext))
                            result.ImagesMb += sizeMb;
                        else if (new[] { ".pdf", ".docx", ".xlsx", ".txt", ".pptx", ".doc" }.Contains(ext))
                            result.DocsMb += sizeMb;
                        else if (new[] { ".exe", ".dll", ".sys", ".msi", ".zip", ".rar", ".7z", ".iso" }.Contains(ext))
                            result.ExecutablesMb += sizeMb;
                        else
                            result.OtherMb += sizeMb;

                        bool isTemp = new[] { ".tmp", ".log", ".bak", ".chk", ".old" }.Contains(ext);
                        if ((sizeMb > 50 || isTemp) && result.Recommendations.Count < 20)
                        {
                            result.Recommendations.Add($"{f.Name} ({sizeMb:F1} MB)");
                        }
                    }
                    catch { }
                }

                if (depth < maxDepth)
                {
                    foreach (DirectoryInfo subDir in dir.GetDirectories())
                    {
                        if ((subDir.Attributes & FileAttributes.Hidden) != 0 ||
                            (subDir.Attributes & FileAttributes.System) != 0) continue;

                        SafeScanDirectory(subDir.FullName, result, depth + 1, maxDepth);
                    }
                }
            }
            catch { }
        }
    }
}