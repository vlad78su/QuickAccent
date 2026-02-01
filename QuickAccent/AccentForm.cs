using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QuickAccent
{
    public partial class AccentForm : Form
    {
        private List<string> characters = new List<string>();
        private int selectedIndex = 0;
        private const int ItemWidth = 48;
        private const int TotalHeight = 48; // Высота окна с рамкой
        private const int WM_NCACTIVATE = 0x0086;

        private Timer fadeTimer = new Timer();
        private bool isClosing = false;
        private static VisualStyleRenderer hoverRenderer;

        // Константы для стиля окна
        private const int WM_NCHITTEST = 0x0084;
        private const int HTCLIENT = 1;

        public AccentForm()
        {
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = Color.White;
            this.Opacity = 0;

            fadeTimer.Interval = 10;
            fadeTimer.Tick += new EventHandler(fadeTimer_Tick);

            if (Application.RenderWithVisualStyles)
            {
                try { hoverRenderer = new VisualStyleRenderer("Explorer::ListView", 1, 3); }
                catch { }
            }

            // Принудительно создаем дескриптор
            IntPtr forceHandle = this.Handle;
        }

        private void fadeTimer_Tick(object sender, EventArgs e)
        {
            if (!isClosing)
            {
                if (this.Opacity < 1) this.Opacity += 0.2;
                else fadeTimer.Stop();
            }
            else
            {
                if (this.Opacity > 0) this.Opacity -= 0.2;
                else { fadeTimer.Stop(); this.Hide(); isClosing = false; }
            }
        }

        public void ShowAccents(List<string> options, int startIndex)
        {
            if (options == null || options.Count == 0) return;
            this.isClosing = false;
            this.characters = options;
            this.selectedIndex = startIndex; // Устанавливаем стартовый индекс

            int contentWidth = options.Count * ItemWidth;

            // 16 пикселей запаса, чтобы правую букву не резало рамкой
            this.Width = contentWidth + 14;
            this.Height = TotalHeight;

            this.Left = (Screen.PrimaryScreen.Bounds.Width - this.Width) / 2;
            this.Top = 25;

            this.Show();
            fadeTimer.Start();
            this.Invalidate();
        }

        public void HideWithAnimation()
        {
            this.isClosing = true;
            fadeTimer.Start();
        }

        public void MoveSelection(int delta)
        {
            if (characters.Count == 0) return;
            selectedIndex = (selectedIndex + delta + characters.Count) % characters.Count;
            this.Invalidate();
        }

        public string GetSelected()
        {
            return (characters.Count > 0) ? characters[selectedIndex] : "";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int clientH = this.ClientRectangle.Height;
            g.FillRectangle(Brushes.White, this.ClientRectangle);

            using (Font font = new Font("Segoe UI", 12F))
            {
                for (int i = 0; i < characters.Count; i++)
                {
                    // Рисуем от 0, так как ClientRectangle — это уже чистая область без рамок
                    Rectangle itemRect = new Rectangle(i * ItemWidth, 0, ItemWidth, clientH);

                    if (i == selectedIndex)
                    {
                        // Выделение чуть меньше, чтобы был отступ от краев
                        Rectangle selRect = new Rectangle(itemRect.X + 2, 2, itemRect.Width - 4, clientH - 4);

                        if (hoverRenderer != null)
                        {
                            hoverRenderer.DrawBackground(g, selRect);
                        }
                        else
                        {
                            using (LinearGradientBrush b = new LinearGradientBrush(selRect,
                                Color.FromArgb(232, 243, 253), Color.FromArgb(209, 232, 250), 90f))
                            {
                                g.FillRectangle(b, selRect);
                            }
                            using (Pen p = new Pen(Color.FromArgb(126, 180, 234)))
                            {
                                g.DrawRectangle(p, selRect.X, selRect.Y, selRect.Width - 1, selRect.Height - 1);
                            }
                        }
                    }

                    TextRenderer.DrawText(g, characters[i], font, itemRect, Color.Black,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST)
            {
                m.Result = (IntPtr)HTCLIENT;
                return;
            }

            // Хак для "активной" рамки: всегда говорим системе рисовать её как активную
            if (m.Msg == WM_NCACTIVATE)
            {
                if (m.WParam == IntPtr.Zero)
                {
                    m.WParam = (IntPtr)1; // Принудительно ставим флаг "активно"
                }
            }

            base.WndProc(ref m);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                cp.Style |= 0x00040000;   // WS_THICKFRAME (Aero-рамка и тень)
                cp.Style &= ~0x00C00000;  // WS_CAPTION (убираем заголовок)
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }
    }
}