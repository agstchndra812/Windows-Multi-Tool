using System;
using System.IO;

namespace Wmt
{
    internal static class Config
    {
        private static string ConfigPath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "WindowsMultiTool");
                return Path.Combine(dir, "config.ini");
            }
        }

        public static void Load()
        {
            bool isDark = false;
            int lang = 0;

            try
            {
                string path = ConfigPath;
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    foreach (string raw in lines)
                    {
                        string line = raw.Trim();
                        if (line.Length == 0 || line.StartsWith("#")) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                        string val = line.Substring(eq + 1).Trim().ToLowerInvariant();
                        if (key == "theme")
                        {
                            isDark = val != "light";
                        }
                        else if (key == "lang")
                        {
                            lang = (val == "id" || val == "1") ? 1 : 0;
                        }
                    }
                }
            }
            catch
            {
            }

            Theme.Apply(isDark);
            Loc.Lang = lang;
        }

        public static void Save()
        {
            try
            {
                string path = ConfigPath;
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string content =
                    "theme=" + (Theme.IsDark ? "dark" : "light") + Environment.NewLine +
                    "lang=" + (Loc.Lang == 1 ? "id" : "en") + Environment.NewLine;
                File.WriteAllText(path, content);
            }
            catch
            {
            }
        }
    }
}
