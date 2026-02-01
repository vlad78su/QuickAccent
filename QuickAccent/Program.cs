using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using System.Drawing;

namespace QuickAccent
{
    static class Program
    {
        private static AccentForm _form;
        private static bool _isShown = false;
        private static Keys _currentBaseKey = Keys.None;
        private static Dictionary<Keys, List<string>> _map = new Dictionary<Keys, List<string>>();

        // Настройки и трей
        private static AppSettings s;
        private static NotifyIcon trayIcon;

        [DllImport("user32.dll")]
        public static extern short GetKeyState(int nVirtKey);

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [STAThread]
        static void Main()
        {
            // Проверка на повторный запуск (Mutex)
            bool createdNew;
            using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "QuickAccent_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    // Если программа уже запущена, открываем окно настроек и выходим
                    Application.EnableVisualStyles();
                    InitMap();
                    SettingsForm sf = new SettingsForm(_map);
                    sf.ShowDialog();
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                s = AppSettings.Load();
                InitMap();

                _form = new AccentForm();
                _hookID = SetHook(_proc);

                InitTray();

                Application.Run();

                if (trayIcon != null) trayIcon.Dispose();
                UnhookWindowsHookEx(_hookID);
            }
        }

        private static void InitTray()
        {
            if (s.HideTrayIcon) return;

            trayIcon = new NotifyIcon();
            try
            {
                // Попытка загрузить иконку из ресурсов
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("QuickAccent.QuickAccent.ico"))
                {
                    if (stream != null) trayIcon.Icon = new Icon(stream);
                    else trayIcon.Icon = SystemIcons.Application;
                }
            }
            catch { trayIcon.Icon = SystemIcons.Application; }

            trayIcon.Text = "QuickAccent";

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Настройки", null, (snd, e) =>
            {
                SettingsForm sf = new SettingsForm(_map);
                sf.ShowDialog();
                s = AppSettings.Load(); // Перезагружаем после закрытия настроек
                if (trayIcon != null) trayIcon.Visible = !s.HideTrayIcon;
            });
            menu.Items.Add("-");
            menu.Items.Add("Выход", null, (snd, e) => Application.Exit());

            trayIcon.ContextMenuStrip = menu;
            trayIcon.Visible = true;
        }

        static void InitMap()
        {
            _map[Keys.Q] = new List<string> { "ℚ" };
            _map[Keys.W] = new List<string> { "ŵ", "ẅ", "ẁ", "ẃ", "ɰ", "ɯ", "₩", "ẇ" };
            _map[Keys.E] = new List<string> { "é", "€", "è", "ê", "ë", "ε", "έ", "η", "ή", "ə", "ę", "ė", "ě", "ѐ", "ē", "ê̄", "ế", "ề", "ɘ", "ɵ", "ɜ", "ɞ", "ĕ", "∈", "∃", "∄", "∉" };
            _map[Keys.R] = new List<string> { "ρ", "ř", "ŕ", "ʁ", "ɹ", "ɻ", "ɾ", "ɽ", "ʀ", "ṙ", "ṛ", "₹", "៛", "﷼", "®", "ℝ" };
            _map[Keys.T] = new List<string> { "τ", "θ", "ϑ", "ﭏ", "₺", "ť", "þ", "ț", "ẗ", "ţ", "ṭ", "ṯ", "₮", "₸", "ṫ", "ŧ", "™" };
            _map[Keys.Y] = new List<string> { "ŷ", "ÿ", "ỳ", "ý", "υ", "¥", "ʏ", "̀y", "ẏ" };
            _map[Keys.U] = new List<string> { "ú", "ù", "û", "ü", "ű", "υ", "ύ", "וֹ", "וּ", "ų", "ū", "ů", "ŭ", "ǔ", "ǖ", "ǘ", "ǚ", "ǜ", "ʉ", "ʊ" };
            _map[Keys.I] = new List<string> { "í", "ì", "й", "î", "ï", "ι", "ί", "ı", "İ", "į", "ѝ", "ī", "ǐ", "ɨ", "ɪ", "ı̇̄" };
            _map[Keys.O] = new List<string> { "ó", "ò", "ô", "ö", "ő", "ο", "ό", "ω", "ώ", "ø", "õ", "º", "œ", "ō", "ǒ", "ɤ", "ɔ", "ɶ", "ŏ", "ȫ", "ȯ", "∅", "⌀" };
            _map[Keys.P] = new List<string> { "£", "π", "φ", "ψ", "p̄", "ṗ", "℗", "∏", "¶" };
            _map[Keys.A] = new List<string> { "á", "à", "â", "ä", "α", "ά", "å", "æ", "שׂ", "ą", "ã", "ª", "ā", "ǎ", "ɑ", "ɑ̄", "ɑ́", "ɑ̌", "ɑ̀", "ă", "ɐ", "ɒ", "ȧ", "ǽ", "∀" };
            _map[Keys.S] = new List<string> { "σ", "ς", "ş", "š", "ß", "$", "ś", "ŝ", "ș", "ʃ", "ʂ", "ṣ", "s̱", "ṣ̄", "₪", "ṡ", "§", "∑" };
            _map[Keys.D] = new List<string> { "δ", "ђ", "џ", "ď", "đ", "ð", "ḑ", "ḍ", "ḏ", "ḏ̣", "₫", "ḋ", "∂" };
            _map[Keys.F] = new List<string> { "φ", "ɟ", "ɸ", "ƒ", "ḟ", "°F" };
            _map[Keys.G] = new List<string> { "γ", "ğ", "ĝ", "ɢ", "ɣ", "ġ", "ǧ", "ḡ", "g̃", "g̱", "ģ", "ǥ" };
            _map[Keys.H] = new List<string> { "ḥ", "₴", "ĥ", "ɦ", "ʜ", "ḧ", "ḩ", "ḫ", "ẖ", "ḣ", "ħ" };
            _map[Keys.J] = new List<string> { "ĵ", "ʝ", "ǰ", "j̱" };
            _map[Keys.K] = new List<string> { "κ", "ḳ", "ḵ", "₭", "ķ", "ǩ" };
            _map[Keys.L] = new List<string> { "λ", "ḷ", "ł", "љ", "ľ", "ĺ", "ɬ", "ɮ", "ꞎ", "ɭ", "ʎ", "ʟ", "ɺ", "ļ", "₺" };
            _map[Keys.Z] = new List<string> { "ζ", "ž", "ż", "ź", "ẑ", "ʒ", "ʐ", "ʑ", "z̄", "z̧", "ẓ", "z̤", "ẕ", "z", "ǯ", "ℤ" };
            _map[Keys.X] = new List<string> { "ξ", "ẋ", "×" };
            _map[Keys.C] = new List<string> { "χ", "ç", "č", "ć", "ћ", "ĉ", "¢", "₡", "ċ", "°C", "©", "ℂ", "∁" };
            _map[Keys.V] = new List<string> { "ʋ", "ⱱ", "ʌ", "v̇", "ṿ", "ᵛ", "V̇" };
            _map[Keys.B] = new List<string> { "β", "ʙ", "ḇ", "฿", "в", "ḃ" };
            _map[Keys.N] = new List<string> { "ν", "ñ", "ň", "ń", "њ", "n̄", "ǹ", "ŋ", "ŋ̄", "ŋ́", "ŋ̌", "ŋ̀", "ɳ", "ɲ", "ɴ", "ⁿ", "л", "ņ", "ṅ", "ℕ", "№" };
            _map[Keys.M] = new List<string> { "μ", "m̄", "ḿ", "m̌", "m̀", "ṁ" };

        }

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
                return SetWindowsHookEx(13, proc, GetModuleHandle(curModule.ModuleName), 0);
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys key = (Keys)vkCode;

                // KeyDown
                if (wParam == (IntPtr)0x0100 || wParam == (IntPtr)0x0104)
                {
                    if (_map.ContainsKey(key)) _currentBaseKey = key;

                    if (_currentBaseKey != Keys.None && (key == Keys.Left || key == Keys.Right))
                    {
                        if (!_isShown)
                        {
                            _isShown = true;
                            bool isShift = (GetKeyState(0x10) & 0x8000) != 0;
                            bool isCaps = (GetKeyState(0x14) & 0x0001) != 0;
                            bool useUpper = isShift ^ isCaps;

                            List<string> options = new List<string>();
                            foreach (string charStr in _map[_currentBaseKey])
                            {
                                // Фильтр отключенных символов
                                if (s.DisabledChars.Contains(charStr)) continue;
                                options.Add(useUpper ? charStr.ToUpper() : charStr.ToLower());
                            }

                            if (options.Count == 0) { _isShown = false; return CallNextHookEx(_hookID, nCode, wParam, lParam); }

                            // Начальный индекс на основе настроек
                            int startIndex = 0;
                            if (s.StartNavigationMode == 0) // Центр
                            {
                                if (options.Count % 2 != 0) startIndex = options.Count / 2;
                                else startIndex = (key == Keys.Right) ? (options.Count / 2) : (options.Count / 2 - 1);
                            }
                            else if (s.StartNavigationMode == 1) startIndex = 0; // Слева
                            else startIndex = options.Count - 1; // Справа

                            _form.Invoke((MethodInvoker)delegate { _form.ShowAccents(options, startIndex); });
                            return (IntPtr)1;
                        }
                        else
                        {
                            _form.Invoke((MethodInvoker)delegate { _form.MoveSelection(key == Keys.Right ? 1 : -1); });
                            return (IntPtr)1;
                        }
                    }
                    if (_isShown && key == _currentBaseKey) return (IntPtr)1;
                }

                // KeyUp
                if (wParam == (IntPtr)0x0101 || wParam == (IntPtr)0x0105)
                {
                    if (key == _currentBaseKey)
                    {
                        if (_isShown)
                        {
                            string selected = _form.GetSelected();
                            _form.Invoke((MethodInvoker)delegate { _form.HideWithAnimation(); });
                            _isShown = false;

                            if (!string.IsNullOrEmpty(selected))
                            {
                                SendKeys.SendWait("{BACKSPACE}");
                                SendKeys.SendWait(selected);
                            }
                        }
                        _currentBaseKey = Keys.None;
                    }
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }
    }
}