using System;
using System.IO;

namespace RevitTools.Framework
{
    internal static class SettingsMigration
    {
        // The previous application name is intentionally retained only as a migration source.
        private const string LegacyDirectory = "LemoineTools";
        private const string CurrentDirectory = "RevitTools";
        private const string MarkerName = ".settings-migrated-v1";

        internal static void MigrateOnce()
        {
            try
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string source = Path.Combine(appData, LegacyDirectory);
                string target = Path.Combine(appData, CurrentDirectory);
                if (!Directory.Exists(source)) return;
                string marker = Path.Combine(target, MarkerName);
                if (File.Exists(marker)) return;
                Directory.CreateDirectory(target);
                CopyMissingFiles(source, target);
                File.WriteAllText(marker, "Migration completed " + DateTime.UtcNow.ToString("o"));
            }
            catch (Exception ex)
            {
                // Retry on next startup. Never delete legacy data or block Revit startup.
                try { DiagnosticsLog.Error("Settings migration failed; will retry", ex); }
                catch { }
            }
        }

        private static void CopyMissingFiles(string source, string target)
        {
            foreach (string file in Directory.GetFiles(source))
            {
                string destination = Path.Combine(target, Path.GetFileName(file));
                if (!File.Exists(destination)) File.Copy(file, destination, false);
            }
            foreach (string directory in Directory.GetDirectories(source))
            {
                string destination = Path.Combine(target, Path.GetFileName(directory));
                Directory.CreateDirectory(destination);
                CopyMissingFiles(directory, destination);
            }
        }
    }
}
