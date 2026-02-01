using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace QuickAccent
{
    public class AppSettings
    {
        public string Language = "ru_RU";
        public bool HideTrayIcon = false;
        public int StartNavigationMode = 0; // 0: Центр, 1: Слева, 2: Справа
        public List<string> DisabledChars = new List<string>();

        private static string Path = System.IO.Path.Combine(Application.StartupPath, "settings.xml");

        public static AppSettings Load()
        {
            if (!File.Exists(Path)) return new AppSettings();
            try
            {
                using (var fs = new FileStream(Path, FileMode.Open))
                {
                    var xs = new XmlSerializer(typeof(AppSettings));
                    return (AppSettings)xs.Deserialize(fs);
                }
            }
            catch { return new AppSettings(); }
        }

        public void Save()
        {
            try
            {
                using (var fs = new FileStream(Path, FileMode.Create))
                {
                    var xs = new XmlSerializer(typeof(AppSettings));
                    xs.Serialize(fs, this);
                }
            }
            catch { }
        }
    }
}