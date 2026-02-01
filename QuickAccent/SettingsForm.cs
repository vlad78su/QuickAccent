using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace QuickAccent
{
    public partial class SettingsForm : Form
    {
        private AppSettings s;
        private Dictionary<Keys, List<string>> _map;
        private TabControl tabControl;
        private TabPage tabMain, tabChars, tabAbout;
        private GroupBox gbMain, gbNavigation, gbLang, gbCharEditor;
        private CheckBox cbHideTray;
        private RadioButton rbStartCenter, rbStartLeft, rbStartRight;
        private ComboBox cmbLang, cmbBaseKey;
        private FlowLayoutPanel flpChars;
        private Button btnOK, btnCancel, btnApply;
        private PictureBox pbIcon;
        private Label lblAppName, lblDesc1, lblDesc2, lblVer, lblTech, lblCompat, lblCopyright, lblBaseKey;
        private Dictionary<string, string[]> langData = new Dictionary<string, string[]>();

        public SettingsForm(Dictionary<Keys, List<string>> map)
        {
            this._map = map;
            s = AppSettings.Load();
            InitTranslationData();

            this.Font = new Font("Tahoma", 8.25F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(385, 430);
            this.BackColor = SystemColors.Control;

            tabControl = new TabControl();
            tabControl.Location = new Point(7, 7);
            tabControl.Size = new Size(371, 380);
            this.Controls.Add(tabControl);

            tabMain = new TabPage();
            tabMain.BackColor = Color.White;
            tabChars = new TabPage();
            tabChars.BackColor = Color.White;
            tabAbout = new TabPage();
            tabAbout.BackColor = Color.White;
            tabControl.TabPages.AddRange(new TabPage[] { tabMain, tabChars, tabAbout });

            // --- Вкладка Основные ---
            gbMain = new GroupBox();
            gbMain.Location = new Point(9, 10);
            gbMain.Size = new Size(346, 60);
            gbMain.BackColor = Color.White;
            tabMain.Controls.Add(gbMain);

            cbHideTray = new CheckBox();
            cbHideTray.Location = new Point(12, 22);
            cbHideTray.AutoSize = true;
            cbHideTray.BackColor = Color.White;
            gbMain.Controls.Add(cbHideTray);

            gbNavigation = new GroupBox();
            gbNavigation.Location = new Point(9, gbMain.Bottom + 6);
            gbNavigation.Size = new Size(346, 100);
            gbNavigation.BackColor = Color.White;
            tabMain.Controls.Add(gbNavigation);

            rbStartCenter = AddRadio(gbNavigation, 22, "Center");
            rbStartLeft = AddRadio(gbNavigation, 44, "Left");
            rbStartRight = AddRadio(gbNavigation, 66, "Right");

            gbLang = new GroupBox();
            gbLang.Location = new Point(9, gbNavigation.Bottom + 6);
            gbLang.Size = new Size(346, 55);
            gbLang.BackColor = Color.White;
            tabMain.Controls.Add(gbLang);

            cmbLang = new ComboBox();
            cmbLang.Location = new Point(12, 20);
            cmbLang.Width = 160;
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.Items.AddRange(new string[] { "Русский", "English", "Polski", "Français" });
            gbLang.Controls.Add(cmbLang);

            // --- Вкладка Буквы ---
            gbCharEditor = new GroupBox();
            gbCharEditor.Location = new Point(9, 10);
            gbCharEditor.Size = new Size(346, 330);
            gbCharEditor.BackColor = Color.White;
            tabChars.Controls.Add(gbCharEditor);

            lblBaseKey = new Label();
            lblBaseKey.Location = new Point(12, 25);
            lblBaseKey.AutoSize = true;
            lblBaseKey.BackColor = Color.White;

            cmbBaseKey = new ComboBox();
            cmbBaseKey.Location = new Point(60, 22);
            cmbBaseKey.Width = 60;
            cmbBaseKey.DropDownStyle = ComboBoxStyle.DropDownList;

            string qwerty = "QWERTYUIOPASDFGHJKLZXCVBNM";
            foreach (char c in qwerty) cmbBaseKey.Items.Add(c.ToString());

            flpChars = new FlowLayoutPanel();
            flpChars.Location = new Point(12, 55);
            flpChars.Size = new Size(320, 260);
            flpChars.AutoScroll = true;
            flpChars.BackColor = Color.White;
            gbCharEditor.Controls.AddRange(new Control[] { lblBaseKey, cmbBaseKey, flpChars });

            // --- Вкладка О программе ---
            pbIcon = new PictureBox();
            pbIcon.SizeMode = PictureBoxSizeMode.Zoom;
            pbIcon.Size = new Size(64, 64);
            pbIcon.Location = new Point(153, 20);
            pbIcon.BackColor = Color.White;

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                // Используем about.png как внедренный ресурс
                using (Stream str = asm.GetManifestResourceStream("QuickAccent.about.png"))
                {
                    if (str != null) pbIcon.Image = Image.FromStream(str);
                }
            }
            catch { }

            lblAppName = CreateAboutLabel("QuickAccent", new Font("Segoe UI", 14F), Color.FromArgb(0, 51, 153), 90);
            lblDesc1 = CreateAboutLabel("", new Font("Segoe UI", 9F), Color.DimGray, 125);
            lblDesc2 = CreateAboutLabel("", new Font("Segoe UI", 9F), Color.DimGray, 142);
            lblVer = CreateAboutLabel("", new Font("Segoe UI", 9F), Color.Black, 180);
            lblTech = CreateAboutLabel("", new Font("Segoe UI", 9F), Color.Black, 198);
            lblCompat = CreateAboutLabel("", new Font("Segoe UI", 9F), Color.Black, 216);

            lblCopyright = new Label();
            lblCopyright.TextAlign = ContentAlignment.TopCenter;
            lblCopyright.AutoSize = false;
            lblCopyright.Size = new Size(350, 45);
            lblCopyright.Location = new Point(10, 265);
            lblCopyright.BackColor = Color.White;
            lblCopyright.Font = new Font("Segoe UI", 9F);

            tabAbout.Controls.AddRange(new Control[] { pbIcon, lblAppName, lblDesc1, lblDesc2, lblVer, lblTech, lblCompat, lblCopyright });

            // --- Кнопки ---
            btnApply = new Button { Size = new Size(75, 23), Location = new Point(303, 397), Enabled = false, UseVisualStyleBackColor = true };
            btnCancel = new Button { Size = new Size(75, 23), Location = new Point(223, 397), DialogResult = DialogResult.Cancel, UseVisualStyleBackColor = true };
            btnOK = new Button { Size = new Size(75, 23), Location = new Point(143, 397), UseVisualStyleBackColor = true };
            this.Controls.AddRange(new Control[] { btnOK, btnCancel, btnApply });

            LoadSettings();
            ApplyLanguageToUI();

            // --- Подписка на события ---
            cbHideTray.Click += delegate(object snd, EventArgs ea)
            {
                if (cbHideTray.Checked && !s.HideTrayIcon)
                {
                    MessageBox.Show(GetTrayWarning(), "QuickAccent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Control_Modified();
            };

            cmbBaseKey.SelectedIndexChanged += delegate(object snd, EventArgs ea) { RefreshCharList(); };
            cmbLang.SelectedIndexChanged += delegate(object snd, EventArgs ea) { Control_Modified(); };

            btnOK.Click += delegate(object snd, EventArgs ea)
            {
                Save();
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnApply.Click += delegate(object snd, EventArgs ea)
            {
                Save();
                ApplyLanguageToUI();
                btnApply.Enabled = false;
            };

            this.Shown += delegate(object snd, EventArgs ea) { CenterAboutLabels(); };

            cmbBaseKey.SelectedIndex = 0;
        }

        private void RefreshCharList()
        {
            flpChars.Controls.Clear();
            Keys key = (Keys)Enum.Parse(typeof(Keys), cmbBaseKey.Text);
            if (_map.ContainsKey(key))
            {
                foreach (string c in _map[key])
                {
                    CheckBox cb = new CheckBox();
                    cb.Text = c;
                    cb.Width = 50;
                    cb.Checked = !s.DisabledChars.Contains(c);
                    cb.BackColor = Color.White;
                    cb.CheckedChanged += delegate(object snd, EventArgs ea)
                    {
                        CheckBox target = (CheckBox)snd;
                        if (target.Checked) s.DisabledChars.Remove(target.Text);
                        else if (!s.DisabledChars.Contains(target.Text)) s.DisabledChars.Add(target.Text);
                        Control_Modified();
                    };
                    flpChars.Controls.Add(cb);
                }
            }
        }

        private string GetTrayWarning()
        {
            switch (s.Language)
            {
                case "ru_RU": return "Иконка в системном трее будет отключена. После этого:\n • Открыть панель с диакритическими символами можно будет как и раньше\n • Доступ к настройкам будет возможен только при повторном запуске файла QuickAccent.exe";
                case "pl_PL": return "Ikona w zasobniku zostanie ukryta. Po tej zmianie:\n • Panel znaków akcentowanych będzie nadal dostępny jak dotychczas\n • Dostęp do ustawień będzie możliwy tylko po ponownym uruchomieniu pliku QuickAccent.exe";
                case "fr_FR": return "L'icône de notification sera masquée. Après cela :\n • Le panneau des accents pourra toujours être ouvert comme d'habitude\n • L'accès aux paramètres ne sera possible qu'en relançant le fichier QuickAccent.exe";
                default: return "The icon in the system tray will be hidden. After this:\n • You will be able to open the accent panel as before\n • Access to settings will only be available by re-running QuickAccent.exe";
            }
        }

        private void InitTranslationData()
        {
            langData["ru_RU"] = new string[] { "Настройки QuickAccent", "Основные", "Буквы", "О программе", "Общее", "Скрыть иконку в системном трее", "Навигация (выбор символа)", "Начинать с центра списка", "Начинать с начала (слева)", "Начинать с конца (справа)", "Язык интерфейса", "Буква:", "Простая и удобная панель диакритических", "символов для старых Windows", "Версия 1.0", "Сделано на Visual Studio 2010, C# 4.0", "Совместимо с Windows Vista и выше", "Сделано с любовью\n© 2026, vlad78su", "Применить", "OK", "Отмена" };
            langData["en_GB"] = new string[] { "QuickAccent Settings", "General", "Characters", "About", "General", "Hide icon in system tray", "Navigation", "Start from center", "Start from beginning", "Start from end", "Interface language", "Key:", "A simple and convenient accent", "panel for legacy Windows", "Version 1.0", "Made with Visual Studio 2010", "Compatible with Windows Vista+", "Made with love\n© 2026, vlad78su", "Apply", "OK", "Cancel" };
            langData["pl_PL"] = new string[] { "Ustawienia QuickAccent", "Główne", "Litery", "O programie", "Ogólne", "Ukryj ikonę w zasobniku", "Nawigacja (wybór znaku)", "Zacznij od środka", "Zacznij od początku", "Zacznij od końca", "Język interfejsu", "Litera:", "Prosty i wygodny panel akcentowy", "do starszych systemów Windows", "Wersja 1.0", "Stworzone w Visual Studio 2010", "Zgodność z Windows Vista+", "Zrobione z miłością\n© 2026, vlad78su", "Zastosuj", "OK", "Anuluj" };
            langData["fr_FR"] = new string[] { "Paramètres QuickAccent", "Général", "Lettres", "À propos", "Général", "Masquer l'icône de notification", "Navigation (sélection)", "Commencer par le centre", "Commencer par le début", "Commencer par la fin", "Langue de l'interface", "Lettre:", "Un panneau d'accentuation simple et", "pratique pour les anciennes versions de Windows", "Version 1.0", "Développé avec Visual Studio 2010", "Compatible Windows Vista+", "Fait avec amour\n© 2026, vlad78su", "Appliquer", "OK", "Annuler" };
        }

        private void ApplyLanguageToUI()
        {
            string[] d = langData.ContainsKey(s.Language) ? langData[s.Language] : langData["en_GB"];
            this.Text = d[0]; tabMain.Text = d[1]; tabChars.Text = d[2]; tabAbout.Text = d[3];
            gbMain.Text = d[4]; cbHideTray.Text = d[5]; gbNavigation.Text = d[6];
            rbStartCenter.Text = d[7]; rbStartLeft.Text = d[8]; rbStartRight.Text = d[9];
            gbLang.Text = d[10]; lblBaseKey.Text = d[11];
            lblDesc1.Text = d[12]; lblDesc2.Text = d[13];
            lblVer.Text = d[14]; lblTech.Text = d[15]; lblCompat.Text = d[16]; lblCopyright.Text = d[17];
            btnApply.Text = d[18]; btnOK.Text = d[19]; btnCancel.Text = d[20];
            CenterAboutLabels();
        }

        private void LoadSettings()
        {
            cbHideTray.Checked = s.HideTrayIcon;
            rbStartCenter.Checked = s.StartNavigationMode == 0;
            rbStartLeft.Checked = s.StartNavigationMode == 1;
            rbStartRight.Checked = s.StartNavigationMode == 2;
            string[] codes = { "ru_RU", "en_GB", "pl_PL", "fr_FR" };
            int idx = Array.IndexOf(codes, s.Language);
            cmbLang.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void Save()
        {
            s.HideTrayIcon = cbHideTray.Checked;
            s.StartNavigationMode = rbStartCenter.Checked ? 0 : rbStartLeft.Checked ? 1 : 2;
            string[] codes = { "ru_RU", "en_GB", "pl_PL", "fr_FR" };
            s.Language = codes[cmbLang.SelectedIndex];
            s.Save();
        }

        private void Control_Modified() { btnApply.Enabled = true; }

        private Label CreateAboutLabel(string t, Font f, Color c, int y)
        {
            Label lbl = new Label();
            lbl.Text = t; lbl.Font = f; lbl.ForeColor = c; lbl.AutoSize = true;
            lbl.BackColor = Color.White; lbl.Location = new Point(0, y);
            return lbl;
        }

        private RadioButton AddRadio(GroupBox gb, int y, string t)
        {
            RadioButton rb = new RadioButton();
            rb.Text = t; rb.Location = new Point(12, y); rb.AutoSize = true;
            rb.BackColor = Color.White;
            gb.Controls.Add(rb);
            return rb;
        }

        private void CenterAboutLabels()
        {
            int mid = tabAbout.Width / 2;
            Label[] lbls = { lblAppName, lblDesc1, lblDesc2, lblVer, lblTech, lblCompat, lblCopyright };
            foreach (Label l in lbls)
            {
                if (l != null) l.Left = mid - (l.Width / 2);
            }
            if (pbIcon != null) pbIcon.Left = mid - (pbIcon.Width / 2);
        }
    }
}