using System;
using System.IO;
using System.Windows.Forms;

namespace Laboratory_1
{
    public static class DrivesService
    {       
        public static void PopulateDrives(ComboBox comboWork, ComboBox comboGraf)
        {
            comboWork.Items.Clear();
            comboGraf.Items.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    comboWork.Items.Add(drive.Name);
                    comboGraf.Items.Add(drive.Name);
                }
            }

            if (comboWork.Items.Count > 0)
            {
                comboWork.SelectedIndex = 0;
                comboGraf.SelectedIndex = 0;
            }
        }
        public static (double usedGb, double freeGb) GetDiskSpaceGb(string driveName)
        {
            DriveInfo drive = new DriveInfo(driveName);
            if (!drive.IsReady) return (0, 0);

            double freeGb = Math.Round(drive.AvailableFreeSpace / (1024.0 * 1024 * 1024), 1);
            double usedGb = Math.Round((drive.TotalSize - drive.AvailableFreeSpace) / (1024.0 * 1024 * 1024), 1);

            return (usedGb, freeGb);
        }
    }
}