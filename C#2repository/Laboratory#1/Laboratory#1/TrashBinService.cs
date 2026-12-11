using System;
using System.Collections.Generic;
using System.IO;

namespace Laboratory_1
{
    public static class TrashBinService
    {
        public static List<string> DeletedItems { get; private set; } = new List<string>();

        public static bool DeletePath(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    DeletedItems.Add(path);
                    return true;
                }
                else if (Directory.Exists(path))
                {
                    Directory.Delete(path, true);
                    DeletedItems.Add(path);
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static void ClearTrash()
        {
            DeletedItems.Clear();
        }
    }
}