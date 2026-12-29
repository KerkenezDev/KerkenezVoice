using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KerkenezVoice.Services
{
    public static class ShortcutService
    {
        public static string StartMenuFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            "Kerkenez");

        public static string StartMenuShortcutPath => Path.Combine(
            StartMenuFolder,
            "Kerkenez Voice.lnk");

        public static string LegacyStartMenuShortcutPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            "Kerkenez Voice.lnk");

        public static string DesktopShortcutPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            "Kerkenez Voice.lnk");

        public static bool ShortcutsExist =>
            File.Exists(StartMenuShortcutPath) ||
            File.Exists(LegacyStartMenuShortcutPath) ||
            File.Exists(DesktopShortcutPath);

        public static void MigrateLegacyStartMenuShortcut()
        {
            if (!File.Exists(LegacyStartMenuShortcutPath)) return;

            if (!File.Exists(StartMenuShortcutPath))
            {
                if (!CreateShortcuts(createDesktop: false, createStartMenu: true))
                {
                    return;
                }
            }

            DeleteLegacyStartMenuShortcut();
        }

        private static void DeleteLegacyStartMenuShortcut()
        {
            try
            {
                if (File.Exists(LegacyStartMenuShortcutPath)) File.Delete(LegacyStartMenuShortcutPath);
            }
            catch { }
        }

        public static bool CreateShortcuts(bool createDesktop = true, bool createStartMenu = true)
        {
            try
            {
                string exePath = Application.ExecutablePath;
                if (!File.Exists(exePath)) return false;

                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return false;

                dynamic shell = Activator.CreateInstance(shellType)!;

                if (createStartMenu)
                {
                    string dir = Path.GetDirectoryName(StartMenuShortcutPath) ?? "";
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                    dynamic startMenuShortcut = shell.CreateShortcut(StartMenuShortcutPath);
                    startMenuShortcut.TargetPath = exePath;
                    startMenuShortcut.WorkingDirectory = Path.GetDirectoryName(exePath);
                    startMenuShortcut.Description = "Kerkenez Voice - Local Text-to-Speech";
                    startMenuShortcut.IconLocation = exePath + ",0";
                    startMenuShortcut.Save();

                    DeleteLegacyStartMenuShortcut();
                }

                if (createDesktop)
                {
                    string dir = Path.GetDirectoryName(DesktopShortcutPath) ?? "";
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                    dynamic desktopShortcut = shell.CreateShortcut(DesktopShortcutPath);
                    desktopShortcut.TargetPath = exePath;
                    desktopShortcut.WorkingDirectory = Path.GetDirectoryName(exePath);
                    desktopShortcut.Description = "Kerkenez Voice - Local Text-to-Speech";
                    desktopShortcut.IconLocation = exePath + ",0";
                    desktopShortcut.Save();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ShortcutService] Error creating shortcuts: {ex.Message}");
                return false;
            }
        }

        public static void DeleteShortcuts()
        {
            try
            {
                if (File.Exists(StartMenuShortcutPath)) File.Delete(StartMenuShortcutPath);
            }
            catch { }

            DeleteLegacyStartMenuShortcut();

            try
            {
                if (Directory.Exists(StartMenuFolder) && !Directory.EnumerateFileSystemEntries(StartMenuFolder).Any())
                {
                    Directory.Delete(StartMenuFolder, recursive: false);
                }
            }
            catch { }

            try
            {
                if (File.Exists(DesktopShortcutPath)) File.Delete(DesktopShortcutPath);
            }
            catch { }
        }
    }
}
