using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ArizonaOptimizer
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool noAuto = false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, "--no-auto", StringComparison.OrdinalIgnoreCase))
                {
                    noAuto = true;
                }
            }
            Application.Run(new MainForm(!noAuto));
        }
    }

    internal static class UiTheme
    {
        public static readonly Color Canvas = Color.FromArgb(13, 15, 20);
        public static readonly Color Surface = Color.FromArgb(20, 24, 33);
        public static readonly Color SurfaceHover = Color.FromArgb(27, 33, 46);
        public static readonly Color SurfaceDeep = Color.FromArgb(11, 13, 18);
        public static readonly Color Border = Color.FromArgb(35, 42, 58);
        public static readonly Color BorderLight = Color.FromArgb(52, 62, 84);
        public static readonly Color TextPrimary = Color.FromArgb(242, 245, 252);
        public static readonly Color TextSecondary = Color.FromArgb(148, 160, 182);
        public static readonly Color TextMuted = Color.FromArgb(100, 112, 134);
        public static readonly Color AccentViolet = Color.FromArgb(124, 92, 255);
        public static readonly Color AccentCyan = Color.FromArgb(0, 210, 211);
        public static readonly Color AccentEmerald = Color.FromArgb(16, 185, 129);
        public static readonly Color AccentAmber = Color.FromArgb(245, 158, 11);
        public static readonly Color AccentRose = Color.FromArgb(239, 68, 68);

        public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal class RoundedCard : Panel
    {
        public int Radius { get; set; }
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }
        public bool UseTopGradientGlow { get; set; }

        public RoundedCard()
        {
            DoubleBuffered = true;
            Radius = 12;
            FillColor = UiTheme.Surface;
            BorderColor = UiTheme.Border;
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = UiTheme.CreateRoundedRect(rect, Radius))
            {
                if (UseTopGradientGlow)
                {
                    using (LinearGradientBrush br = new LinearGradientBrush(ClientRectangle, Color.FromArgb(26, 30, 44), FillColor, LinearGradientMode.Vertical))
                    {
                        g.FillPath(br, path);
                    }
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(FillColor))
                    {
                        g.FillPath(br, path);
                    }
                }

                using (Pen pen = new Pen(BorderColor, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }
    }

    internal class ModernToggleRow : Control
    {
        private bool _checked = true;
        private bool _hovered;

        public string Title { get; set; }
        public string Subtitle { get; set; }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
                }
            }
        }

        public event EventHandler CheckedChanged;

        public ModernToggleRow(string title, string subtitle)
        {
            Title = title;
            Subtitle = subtitle;
            Height = 52;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnClick(EventArgs e)
        {
            if (Enabled)
            {
                Checked = !Checked;
            }
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            RectangleF bgRect = new RectangleF(2, 2, Width - 4, Height - 4);
            if (_hovered)
            {
                using (GraphicsPath bgPath = UiTheme.CreateRoundedRect(bgRect, 9))
                using (SolidBrush bgBr = new SolidBrush(UiTheme.SurfaceHover))
                {
                    g.FillPath(bgBr, bgPath);
                }
            }

            // Status accent bar on left
            Color dotColor = _checked ? UiTheme.AccentEmerald : UiTheme.TextMuted;
            using (SolidBrush dotBr = new SolidBrush(dotColor))
            {
                g.FillEllipse(dotBr, 12, (Height - 8) / 2f, 8, 8);
            }

            // Title & Subtitle
            using (Font titleFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 8.2f))
            using (SolidBrush titleBr = new SolidBrush(_checked ? UiTheme.TextPrimary : UiTheme.TextSecondary))
            using (SolidBrush subBr = new SolidBrush(UiTheme.TextSecondary))
            {
                g.DrawString(Title, titleFont, titleBr, new RectangleF(28, 7, Width - 88, 20));
                g.DrawString(Subtitle, subFont, subBr, new RectangleF(28, 27, Width - 88, 18));
            }

            // Pill Toggle Switch on right
            int swW = 40;
            int swH = 22;
            int swX = Width - swW - 14;
            int swY = (Height - swH) / 2;
            RectangleF swRect = new RectangleF(swX, swY, swW, swH);

            using (GraphicsPath swPath = UiTheme.CreateRoundedRect(swRect, swH / 2f))
            {
                if (_checked)
                {
                    using (LinearGradientBrush br = new LinearGradientBrush(swRect, UiTheme.AccentViolet, UiTheme.AccentEmerald, LinearGradientMode.Horizontal))
                    {
                        g.FillPath(br, swPath);
                    }
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(Color.FromArgb(45, 53, 72)))
                    {
                        g.FillPath(br, swPath);
                    }
                }
            }

            // Switch Knob
            int knobSize = 16;
            int knobX = _checked ? (swX + swW - knobSize - 3) : (swX + 3);
            int knobY = swY + 3;
            using (SolidBrush knobBr = new SolidBrush(Color.White))
            {
                g.FillEllipse(knobBr, knobX, knobY, knobSize, knobSize);
            }
        }
    }

    internal class ModernButton : Control
    {
        private bool _hovered;
        private bool _pressed;

        public bool IsPrimary { get; set; }
        public int Radius { get; set; }

        public ModernButton()
        {
            Radius = 10;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = UiTheme.CreateRoundedRect(rect, Radius))
            {
                if (!Enabled)
                {
                    using (SolidBrush br = new SolidBrush(Color.FromArgb(36, 42, 56)))
                        g.FillPath(br, path);
                }
                else if (IsPrimary)
                {
                    Color c1 = _pressed ? Color.FromArgb(95, 70, 210) : (_hovered ? Color.FromArgb(142, 112, 255) : UiTheme.AccentViolet);
                    Color c2 = _pressed ? Color.FromArgb(12, 150, 105) : (_hovered ? Color.FromArgb(24, 210, 148) : UiTheme.AccentEmerald);
                    using (LinearGradientBrush br = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Horizontal))
                        g.FillPath(br, path);
                }
                else
                {
                    Color bg = _pressed ? Color.FromArgb(24, 29, 40) : (_hovered ? Color.FromArgb(36, 43, 60) : Color.FromArgb(26, 31, 44));
                    using (SolidBrush br = new SolidBrush(bg))
                        g.FillPath(br, path);
                    using (Pen pen = new Pen(_hovered ? UiTheme.BorderLight : UiTheme.Border, 1f))
                        g.DrawPath(pen, path);
                }
            }

            using (SolidBrush txtBr = new SolidBrush(Enabled ? Color.White : UiTheme.TextMuted))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(Text, Font, txtBr, rect, sf);
            }
        }
    }

    internal class GradientProgressBar : Control
    {
        private int _value;
        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = Math.Max(0, Math.Min(100, value));
                if (_value != clamped)
                {
                    _value = clamped;
                    Invalidate();
                }
            }
        }

        public GradientProgressBar()
        {
            Height = 10;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF track = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath trackPath = UiTheme.CreateRoundedRect(track, Height / 2f))
            using (SolidBrush trackBr = new SolidBrush(UiTheme.SurfaceDeep))
            {
                g.FillPath(trackBr, trackPath);
            }

            if (_value > 0)
            {
                float fillW = Math.Max(Height, (Width - 1) * (_value / 100f));
                RectangleF fill = new RectangleF(0, 0, fillW, Height - 1);
                using (GraphicsPath fillPath = UiTheme.CreateRoundedRect(fill, Height / 2f))
                using (LinearGradientBrush fillBr = new LinearGradientBrush(track, UiTheme.AccentViolet, UiTheme.AccentEmerald, LinearGradientMode.Horizontal))
                {
                    g.FillPath(fillBr, fillPath);
                }
            }
        }
    }

    public class MainForm : Form
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;

            public MEMORYSTATUSEX()
            {
                dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        private readonly bool _autoRun;
        private Icon _appIcon;
        private Bitmap _headerIconBmp;

        private TextBox _txtGamePath;
        private Panel _pathDot;
        private ModernButton _btnBrowse;

        private ModernToggleRow _chkLauncher;
        private ModernToggleRow _chkGameConfigs;
        private ModernToggleRow _chkGpuAndDx9;
        private ModernToggleRow _chkWindowsGaming;
        private ModernToggleRow _chkPowerAndCooling;
        private ModernToggleRow _chkCleanLogs;

        private GradientProgressBar _progressBar;
        private Label _lblStatusTitle;
        private Label _lblStatusSub;
        private Label _lblPercent;
        private RichTextBox _logBox;
        private ModernButton _btnOptimize;
        private ModernButton _btnRestore;
        private bool _isBusy;

        private string _detectedGtaExe;
        private string _detectedLauncherSettings;
        private string _detectedSampCfg;
        private double _totalRamGb;

        public MainForm(bool autoRun)
        {
            _autoRun = autoRun;
            _totalRamGb = GetTotalRamGb();
            LoadEmbeddedIcon();
            InitializeUi();
            DetectPaths();
            TryEnableWin11RoundedCorners();
        }

        private void LoadEmbeddedIcon()
        {
            try
            {
                _appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (_appIcon != null)
                {
                    Icon = _appIcon;
                    _headerIconBmp = _appIcon.ToBitmap();
                }
            }
            catch
            {
            }
        }

        private void TryEnableWin11RoundedCorners()
        {
            try
            {
                int preference = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
            }
            catch
            {
            }
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            // Subtle outer 1px window border
            using (Pen borderPen = new Pen(UiTheme.Border, 1f))
            {
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
            // Top vibrant accent gradient strip (3px)
            Rectangle topStrip = new Rectangle(1, 1, Width - 2, 3);
            using (LinearGradientBrush br = new LinearGradientBrush(topStrip, UiTheme.AccentViolet, UiTheme.AccentEmerald, LinearGradientMode.Horizontal))
            {
                g.FillRectangle(br, topStrip);
            }
        }

        private void InitializeUi()
        {
            Text = "Arizona RP Optimizer";
            FormBorderStyle = FormBorderStyle.None;
            Size = new Size(840, 610);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.Canvas;
            ForeColor = UiTheme.TextPrimary;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            // === CUSTOM HEADER BAR ===
            Panel header = new Panel
            {
                Location = new Point(1, 4),
                Size = new Size(Width - 2, 58),
                BackColor = Color.FromArgb(16, 19, 26)
            };
            header.MouseDown += DragWindow;

            PictureBox picIcon = new PictureBox
            {
                Location = new Point(20, 14),
                Size = new Size(30, 30),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = _headerIconBmp
            };
            picIcon.MouseDown += DragWindow;
            header.Controls.Add(picIcon);

            Label lblBrand = new Label
            {
                Text = "Arizona RP Optimizer",
                Font = new Font("Segoe UI Semibold", 13f, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(58, 16)
            };
            lblBrand.MouseDown += DragWindow;
            header.Controls.Add(lblBrand);

            // Version / Badge Pill
            RoundedCard pillBadge = new RoundedCard
            {
                Location = new Point(252, 18),
                Size = new Size(82, 22),
                Radius = 11,
                FillColor = Color.FromArgb(38, 30, 68),
                BorderColor = Color.FromArgb(88, 66, 168)
            };
            Label lblBadge = new Label
            {
                Text = "FPS BOOST",
                Font = new Font("Segoe UI Semibold", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(182, 162, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pillBadge.Controls.Add(lblBadge);
            header.Controls.Add(pillBadge);

            // Hardware Pill
            RoundedCard pillRam = new RoundedCard
            {
                Location = new Point(560, 16),
                Size = new Size(182, 26),
                Radius = 13,
                FillColor = UiTheme.Surface,
                BorderColor = UiTheme.Border
            };
            Label lblRam = new Label
            {
                Text = string.Format("ОЗУ: {0:0.0} ГБ  •  Лимит {1} МБ", _totalRamGb, GetRecommendedMemoryMb()),
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = UiTheme.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pillRam.Controls.Add(lblRam);
            header.Controls.Add(pillRam);

            // Window control buttons
            Label btnMin = CreateWinControlButton("—", Width - 82, 13, Color.FromArgb(34, 40, 56));
            btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            header.Controls.Add(btnMin);

            Label btnClose = CreateWinControlButton("✕", Width - 44, 13, UiTheme.AccentRose);
            btnClose.Click += (s, e) => Close();
            header.Controls.Add(btnClose);

            // Bottom subtle divider for header
            Panel headerDivider = new Panel
            {
                Location = new Point(0, 57),
                Size = new Size(header.Width, 1),
                BackColor = UiTheme.Border
            };
            header.Controls.Add(headerDivider);
            Controls.Add(header);

            // === PATH SELECTOR CARD ===
            RoundedCard pathCard = new RoundedCard
            {
                Location = new Point(22, 76),
                Size = new Size(796, 54),
                Radius = 12
            };

            _pathDot = new Panel
            {
                Location = new Point(16, 22),
                Size = new Size(10, 10),
                BackColor = UiTheme.AccentEmerald
            };
            _pathDot.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(UiTheme.Surface);
                using (SolidBrush br = new SolidBrush(_pathDot.BackColor))
                    e.Graphics.FillEllipse(br, 0, 0, 9, 9);
            };
            pathCard.Controls.Add(_pathDot);

            Label lblPathTitle = new Label
            {
                Text = "ИГРА:",
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(34, 19)
            };
            pathCard.Controls.Add(lblPathTitle);

            _txtGamePath = new TextBox
            {
                Location = new Point(84, 17),
                Width = 588,
                BackColor = UiTheme.Surface,
                ForeColor = UiTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.5f),
                BorderStyle = BorderStyle.None,
                TabStop = false
            };
            pathCard.Controls.Add(_txtGamePath);

            _btnBrowse = new ModernButton
            {
                Text = "Выбрать...",
                Location = new Point(686, 11),
                Size = new Size(96, 32),
                Radius = 8,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold)
            };
            _btnBrowse.Click += BtnBrowse_Click;
            pathCard.Controls.Add(_btnBrowse);
            Controls.Add(pathCard);

            // === LEFT COLUMN: OPTIMIZATION MODULES ===
            RoundedCard modulesCard = new RoundedCard
            {
                Location = new Point(22, 144),
                Size = new Size(444, 384),
                Radius = 14
            };

            Label lblModulesHeader = new Label
            {
                Text = "МОДУЛИ ОПТИМИЗАЦИИ",
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(18, 16)
            };
            modulesCard.Controls.Add(lblModulesHeader);

            Label lblModulesHint = new Label
            {
                Text = "Нажмите, чтобы вкл/выкл",
                Font = new Font("Segoe UI", 8f),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(282, 16)
            };
            modulesCard.Controls.Add(lblModulesHint);

            int rowY = 44;
            int rowW = 420;
            _chkLauncher = AddToggle(modulesCard, "Настройки лаунчера", "Слабый ПК, выкл. Графика+ и Трава, авто-ОЗУ", rowY, rowW);
            _chkGameConfigs = AddToggle(modulesCard, "Конфиги движка игры", "sa-mp.cfg, crashes.cfg, RealSkybox, откл. логов SF", rowY += 55, rowW);
            _chkGpuAndDx9 = AddToggle(modulesCard, "Видеокарта и DirectX 9", "Дискретная GPU + фикс статтеров во весь экран", rowY += 55, rowW);
            _chkWindowsGaming = AddToggle(modulesCard, "Игровой режим Windows", "Game Mode + отключение Xbox Game Bar и DVR", rowY += 55, rowW);
            _chkPowerAndCooling = AddToggle(modulesCard, "Процессор и охлаждение", "Turbo Boost 100% от сети + активный обдув", rowY += 55, rowW);
            _chkCleanLogs = AddToggle(modulesCard, "Очистка мусора и логов", "Удаление краш-дампов (скрины и моды не трогает)", rowY += 55, rowW);

            Controls.Add(modulesCard);

            // === RIGHT COLUMN TOP: HERO STATUS CARD ===
            RoundedCard statusCard = new RoundedCard
            {
                Location = new Point(480, 144),
                Size = new Size(338, 126),
                Radius = 14,
                UseTopGradientGlow = true
            };

            _lblStatusTitle = new Label
            {
                Text = "Готов к оптимизации",
                Font = new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(18, 18)
            };
            statusCard.Controls.Add(_lblStatusTitle);

            _lblStatusSub = new Label
            {
                Text = "Все модули безопасны для ноутбука и ПК",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = UiTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(19, 46)
            };
            statusCard.Controls.Add(_lblStatusSub);

            _lblPercent = new Label
            {
                Text = "0%",
                Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                ForeColor = UiTheme.AccentEmerald,
                AutoSize = true,
                Location = new Point(282, 74)
            };
            statusCard.Controls.Add(_lblPercent);

            Label lblProgLabel = new Label
            {
                Text = "Прогресс выполнения",
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(19, 76)
            };
            statusCard.Controls.Add(lblProgLabel);

            _progressBar = new GradientProgressBar
            {
                Location = new Point(19, 98),
                Size = new Size(300, 10)
            };
            statusCard.Controls.Add(_progressBar);
            Controls.Add(statusCard);

            // === RIGHT COLUMN BOTTOM: TERMINAL LOG CARD ===
            RoundedCard logCard = new RoundedCard
            {
                Location = new Point(480, 282),
                Size = new Size(338, 246),
                Radius = 14,
                FillColor = UiTheme.SurfaceDeep
            };

            Label lblLogHeader = new Label
            {
                Text = "ЖУРНАЛ ОПТИМИЗАЦИИ",
                Font = new Font("Segoe UI Semibold", 8.2f, FontStyle.Bold),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(16, 13)
            };
            logCard.Controls.Add(lblLogHeader);

            _logBox = new RichTextBox
            {
                Location = new Point(14, 36),
                Size = new Size(310, 198),
                BackColor = UiTheme.SurfaceDeep,
                ForeColor = Color.FromArgb(205, 214, 228),
                Font = new Font("Consolas", 8.5f),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                ReadOnly = true,
                TabStop = false
            };
            _logBox.HandleCreated += (s, e) =>
            {
                try { SetWindowTheme(_logBox.Handle, "DarkMode_Explorer", null); } catch { }
            };
            logCard.Controls.Add(_logBox);
            Controls.Add(logCard);

            // === BOTTOM ACTION FOOTER ===
            _btnOptimize = new ModernButton
            {
                Text = "Оптимизировать Arizona RP",
                IsPrimary = true,
                Location = new Point(22, 544),
                Size = new Size(270, 44),
                Radius = 11,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold)
            };
            _btnOptimize.Click += async (s, e) => await RunOptimizationAsync();
            Controls.Add(_btnOptimize);

            _btnRestore = new ModernButton
            {
                Text = "Откатить изменения (.bak)",
                IsPrimary = false,
                Location = new Point(304, 544),
                Size = new Size(206, 44),
                Radius = 11,
                Font = new Font("Segoe UI Semibold", 9.2f, FontStyle.Bold)
            };
            _btnRestore.Click += async (s, e) => await RunRestoreAsync();
            Controls.Add(_btnRestore);

            Label lblSafeNote = new Label
            {
                Text = "Бэкапы (.bak) создаются автоматически",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Location = new Point(575, 558)
            };
            Controls.Add(lblSafeNote);

            Shown += async (s, e) =>
            {
                _txtGamePath.SelectionLength = 0;
                ActiveControl = _btnOptimize;
                if (_autoRun)
                {
                    await RunOptimizationAsync();
                }
            };
        }

        private ModernToggleRow AddToggle(Control parent, string title, string subtitle, int y, int width)
        {
            ModernToggleRow row = new ModernToggleRow(title, subtitle)
            {
                Location = new Point(12, y),
                Width = width
            };
            parent.Controls.Add(row);
            return row;
        }

        private Label CreateWinControlButton(string symbol, int x, int y, Color hoverBg)
        {
            Label btn = new Label
            {
                Text = symbol,
                Location = new Point(x, y),
                Size = new Size(32, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = hoverBg;
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = UiTheme.TextSecondary;
            };
            return btn;
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите gta_sa.exe в папке Arizona RP";
                ofd.Filter = "GTA San Andreas (gta_sa.exe)|gta_sa.exe|Все исполняемые (*.exe)|*.exe";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _detectedGtaExe = ofd.FileName;
                    _txtGamePath.Text = _detectedGtaExe;
                    UpdatePathIndicator(true);
                }
            }
        }

        private void UpdatePathIndicator(bool found)
        {
            _pathDot.BackColor = found ? UiTheme.AccentEmerald : UiTheme.AccentAmber;
            _pathDot.Invalidate();
        }

        private static double GetTotalRamGb()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                {
                    return mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                }
            }
            catch
            {
            }
            return 8.0;
        }

        private int GetRecommendedMemoryMb()
        {
            if (_totalRamGb >= 12.0) return 4096;
            if (_totalRamGb >= 7.5) return 3072;
            if (_totalRamGb >= 5.5) return 2048;
            return 1024;
        }

        private void DetectPaths()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string launcherSettings = Path.Combine(appData, "arizona-launcher", "settings.json");
            if (File.Exists(launcherSettings))
            {
                _detectedLauncherSettings = launcherSettings;
            }

            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string sampCfg = Path.Combine(docs, "GTA San Andreas User Files", "SAMP", "sa-mp.cfg");
            if (File.Exists(sampCfg))
            {
                _detectedSampCfg = sampCfg;
            }
            else
            {
                string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string[] altDocs =
                {
                    Path.Combine(userProfile, "Documents", "GTA San Andreas User Files", "SAMP", "sa-mp.cfg"),
                    Path.Combine(userProfile, "OneDrive", "Documents", "GTA San Andreas User Files", "SAMP", "sa-mp.cfg"),
                    Path.Combine(userProfile, "OneDrive", "Документы", "GTA San Andreas User Files", "SAMP", "sa-mp.cfg")
                };
                foreach (string candidate in altDocs)
                {
                    if (File.Exists(candidate))
                    {
                        _detectedSampCfg = candidate;
                        break;
                    }
                }
            }

            _detectedGtaExe = FindGtaSaExe();
            bool found = !string.IsNullOrEmpty(_detectedGtaExe);
            _txtGamePath.Text = found ? _detectedGtaExe : "Не найдено автоматически — нажмите «Выбрать...»";
            UpdatePathIndicator(found);
        }

        private string FindGtaSaExe()
        {
            List<string> candidates = new List<string>();

            if (!string.IsNullOrEmpty(_detectedLauncherSettings) && File.Exists(_detectedLauncherSettings))
            {
                try
                {
                    string raw = File.ReadAllText(_detectedLauncherSettings, Encoding.UTF8);
                    MatchCollection matches = Regex.Matches(raw, @"[A-Za-z]:\\\\[^""]+?bin\\\\arizona", RegexOptions.IgnoreCase);
                    foreach (Match m in matches)
                    {
                        string dir = m.Value.Replace("\\\\", "\\");
                        string exe = Path.Combine(dir, "gta_sa.exe");
                        if (File.Exists(exe)) return exe;
                    }
                }
                catch
                {
                }
            }

            string[] relativeSubPaths =
            {
                @"Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Arizona\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Arizona RP\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Games\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Games\Arizona\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Games\Arizona RP\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Program Files\Arizona Games Launcher\bin\arizona\gta_sa.exe",
                @"Program Files (x86)\Arizona Games Launcher\bin\arizona\gta_sa.exe"
            };

            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            candidates.Add(Path.Combine(localApp, @"Programs\Arizona Games Launcher\bin\arizona\gta_sa.exe"));

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType != DriveType.Fixed || !drive.IsReady) continue;
                foreach (string rel in relativeSubPaths)
                {
                    candidates.Add(Path.Combine(drive.RootDirectory.FullName, rel));
                }
            }

            foreach (string path in candidates)
            {
                if (File.Exists(path)) return path;
            }

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType != DriveType.Fixed || !drive.IsReady) continue;
                try
                {
                    foreach (string dir in Directory.GetDirectories(drive.RootDirectory.FullName))
                    {
                        string name = Path.GetFileName(dir);
                        if (name.IndexOf("arizona", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("game", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string p1 = Path.Combine(dir, @"bin\arizona\gta_sa.exe");
                            if (File.Exists(p1)) return p1;
                            string p2 = Path.Combine(dir, @"Arizona Games Launcher\bin\arizona\gta_sa.exe");
                            if (File.Exists(p2)) return p2;
                        }
                    }
                }
                catch
                {
                }
            }

            return null;
        }

        private void Log(string message, Color? color = null)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Log(message, color)));
                return;
            }
            _logBox.SelectionStart = _logBox.TextLength;
            _logBox.SelectionLength = 0;
            _logBox.SelectionColor = UiTheme.TextMuted;
            _logBox.AppendText(string.Format("[{0:HH:mm:ss}] ", DateTime.Now));

            _logBox.SelectionStart = _logBox.TextLength;
            _logBox.SelectionColor = color ?? Color.FromArgb(215, 222, 232);
            _logBox.AppendText(message + Environment.NewLine);
            _logBox.ScrollToCaret();
        }

        private void SetStatus(string title, string sub, int progress)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetStatus(title, sub, progress)));
                return;
            }
            _lblStatusTitle.Text = title;
            _lblStatusSub.Text = sub;
            _progressBar.Value = progress;
            _lblPercent.Text = progress + "%";
        }

        private void SetControlsEnabled(bool enabled)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetControlsEnabled(enabled)));
                return;
            }
            _isBusy = !enabled;
            _btnOptimize.Enabled = enabled;
            _btnRestore.Enabled = enabled;
            _btnBrowse.Enabled = enabled;
        }

        private static void EnsureBackup(string filePath)
        {
            if (!File.Exists(filePath)) return;
            string bakPath = filePath + ".bak";
            if (!File.Exists(bakPath))
            {
                File.Copy(filePath, bakPath, false);
            }
        }

        private async Task RunOptimizationAsync()
        {
            if (_isBusy) return;
            SetControlsEnabled(false);
            _logBox.Clear();

            string gtaPath = _txtGamePath.Text.Trim();
            _detectedGtaExe = File.Exists(gtaPath) ? gtaPath : null;
            UpdatePathIndicator(!string.IsNullOrEmpty(_detectedGtaExe));

            bool doLauncher = _chkLauncher.Checked;
            bool doGameCfg = _chkGameConfigs.Checked;
            bool doGpu = _chkGpuAndDx9.Checked;
            bool doWinGame = _chkWindowsGaming.Checked;
            bool doPower = _chkPowerAndCooling.Checked;
            bool doClean = _chkCleanLogs.Checked;

            await Task.Run(() =>
            {
                int doneSteps = 0;
                Log("Запуск оптимизации Arizona RP...", Color.FromArgb(167, 139, 250));

                if (Process.GetProcessesByName("gta_sa").Length > 0)
                {
                    Log("Игра gta_sa.exe запущена — перезапустите её после завершения.", UiTheme.AccentAmber);
                }

                SetStatus("Настройка лаунчера...", "Отключаем Графика+, Траву и настраиваем ОЗУ", 18);
                if (doLauncher) { OptimizeLauncherSettings(); doneSteps++; }

                SetStatus("Конфиги движка...", "Оптимизируем sa-mp.cfg, crashes.cfg и RealSkybox", 36);
                if (doGameCfg) { OptimizeGameConfigs(); doneSteps++; }

                SetStatus("Видеокарта и DirectX 9...", "Привязка к дискретной GPU и фикс статтеров", 55);
                if (doGpu) { OptimizeGpuAndDx9(); doneSteps++; }

                SetStatus("Игровой режим Windows...", "Отключаем Xbox Game Bar и фоновую запись DVR", 72);
                if (doWinGame) { OptimizeWindowsGaming(); doneSteps++; }

                SetStatus("Питание и охлаждение...", "Turbo Boost от сети 100% + активный обдув", 88);
                if (doPower) { OptimizePowerAndCooling(); doneSteps++; }

                SetStatus("Очистка логов...", "Удаляем старые краш-дампы", 96);
                if (doClean) { CleanGameLogs(); doneSteps++; }

                SetStatus("Оптимизация завершена!", string.Format("Успешно применено модулей: {0}", doneSteps), 100);
                Log("Готово! Можно запускать Arizona RP.", UiTheme.AccentEmerald);
                Log("На ЦР используйте /fd 100 и отключите чужие аксессуары в /settings.", Color.FromArgb(147, 197, 253));
            });

            SetControlsEnabled(true);
        }

        private void OptimizeLauncherSettings()
        {
            if (string.IsNullOrEmpty(_detectedLauncherSettings) || !File.Exists(_detectedLauncherSettings))
            {
                Log("Лаунчер: settings.json не найден.", UiTheme.AccentAmber);
                return;
            }

            try
            {
                Process[] launcherProcs = Process.GetProcessesByName("Arizona Games Launcher");
                foreach (Process p in launcherProcs)
                {
                    try { p.Kill(); p.WaitForExit(3000); } catch { }
                }

                EnsureBackup(_detectedLauncherSettings);

                string raw = File.ReadAllText(_detectedLauncherSettings, Encoding.UTF8);
                JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = 50 * 1024 * 1024 };

                Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(raw);
                if (root == null || !root.ContainsKey("arizona")) return;

                Dictionary<string, object> arizona = root["arizona"] as Dictionary<string, object>;
                if (arizona == null) return;

                int memMb = GetRecommendedMemoryMb();
                if (arizona.ContainsKey("memory"))
                {
                    Dictionary<string, object> memObj = arizona["memory"] as Dictionary<string, object>;
                    if (memObj != null) memObj["value"] = memMb;
                }

                if (arizona.ContainsKey("options"))
                {
                    IEnumerable options = arizona["options"] as IEnumerable;
                    if (options != null)
                    {
                        foreach (object item in options)
                        {
                            Dictionary<string, object> opt = item as Dictionary<string, object>;
                            if (opt == null || !opt.ContainsKey("id")) continue;
                            string id = Convert.ToString(opt["id"]);
                            if (id == "newGraphics" || id == "grass" || id == "hdrResolution") opt["value"] = false;
                            else if (id == "shitPc") opt["value"] = true;
                        }
                    }
                }

                string updatedJson = serializer.Serialize(root);
                File.WriteAllText(_detectedLauncherSettings, updatedJson, new UTF8Encoding(false));
                Log(string.Format("Лаунчер ОК: ОЗУ={0} МБ, Слабый ПК=ВКЛ, Графика+=ВЫКЛ.", memMb), UiTheme.AccentEmerald);
            }
            catch (Exception ex)
            {
                Log("Лаунчер ошибка: " + ex.Message, UiTheme.AccentRose);
            }
        }

        private void OptimizeGameConfigs()
        {
            if (!string.IsNullOrEmpty(_detectedSampCfg) && File.Exists(_detectedSampCfg))
            {
                try
                {
                    EnsureBackup(_detectedSampCfg);
                    string content = File.ReadAllText(_detectedSampCfg, Encoding.UTF8);
                    content = UpsertIniKey(content, "multicore", "1", "=");
                    content = UpsertIniKey(content, "fpslimit", "90", "=");
                    content = UpsertIniKey(content, "disableheadmove", "1", "=");
                    File.WriteAllText(_detectedSampCfg, content, new UTF8Encoding(false));
                    Log("sa-mp.cfg ОК (multicore=1, fpslimit=90).", UiTheme.AccentEmerald);
                }
                catch (Exception ex) { Log("sa-mp.cfg ошибка: " + ex.Message, UiTheme.AccentRose); }
            }

            if (string.IsNullOrEmpty(_detectedGtaExe)) return;
            string gameDir = Path.GetDirectoryName(_detectedGtaExe);

            string crashesPath = Path.Combine(gameDir, "crashes.cfg");
            if (File.Exists(crashesPath))
            {
                try
                {
                    EnsureBackup(crashesPath);
                    string content = File.ReadAllText(crashesPath, Encoding.UTF8);
                    string[] offKeys = { "shadows", "heathaze", "clouds", "flashes", "interiorreflections", "vehiclelighting", "specularvehicle" };
                    foreach (string key in offKeys) content = ReplaceSpaceKey(content, key, "0");
                    content = ReplaceSpaceKey(content, "fpslimit", "1");
                    File.WriteAllText(crashesPath, content, new UTF8Encoding(false));
                    Log("crashes.cfg ОК (тени, отражения, блики отключены).", UiTheme.AccentEmerald);
                }
                catch (Exception ex) { Log("crashes.cfg ошибка: " + ex.Message, UiTheme.AccentRose); }
            }

            string skyPath = Path.Combine(gameDir, "RealSkybox.SA.ini");
            if (File.Exists(skyPath))
            {
                try
                {
                    EnsureBackup(skyPath);
                    string content = File.ReadAllText(skyPath, Encoding.UTF8);
                    content = Regex.Replace(content, @"(?im)^(MinDrawDistance\s*=\s*).*$", "${1}300.0");
                    content = Regex.Replace(content, @"(?im)^(NoVolumetricClouds\s*=\s*).*$", "${1}1");
                    content = Regex.Replace(content, @"(?im)^(NoLowClouds\s*=\s*).*$", "${1}1");
                    content = Regex.Replace(content, @"(?im)^(NoHorizonClouds\s*=\s*).*$", "${1}1");
                    File.WriteAllText(skyPath, content, new UTF8Encoding(false));
                    Log("RealSkybox ОК (дистанция=300, облака отключены).", UiTheme.AccentEmerald);
                }
                catch (Exception ex) { Log("RealSkybox ошибка: " + ex.Message, UiTheme.AccentRose); }
            }

            string sfPath = Path.Combine(gameDir, "SAMPFUNCS", "sampfuncs-settings.ini");
            if (File.Exists(sfPath))
            {
                try
                {
                    EnsureBackup(sfPath);
                    string content = File.ReadAllText(sfPath, Encoding.UTF8);
                    content = Regex.Replace(content, @"(?im)^logging\s*=\s*true", "logging=false");
                    File.WriteAllText(sfPath, content, new UTF8Encoding(false));
                    Log("SAMPFUNCS ОК (логирование отключено).", UiTheme.AccentEmerald);
                }
                catch (Exception ex) { Log("SAMPFUNCS ошибка: " + ex.Message, UiTheme.AccentRose); }
            }
        }

        private static string UpsertIniKey(string content, string key, string value, string sep)
        {
            string pattern = string.Format(@"(?im)^{0}\s*{1}.*$", Regex.Escape(key), Regex.Escape(sep));
            if (Regex.IsMatch(content, pattern)) return Regex.Replace(content, pattern, key + sep + value);
            return content.TrimEnd('\r', '\n') + Environment.NewLine + key + sep + value + Environment.NewLine;
        }

        private static string ReplaceSpaceKey(string content, string key, string value)
        {
            string pattern = string.Format(@"(?im)^{0}\s+\S+", Regex.Escape(key));
            return Regex.IsMatch(content, pattern) ? Regex.Replace(content, pattern, key + " " + value) : content;
        }

        private void OptimizeGpuAndDx9()
        {
            if (string.IsNullOrEmpty(_detectedGtaExe))
            {
                Log("GPU/DX9: путь к gta_sa.exe не задан.", UiTheme.AccentAmber);
                return;
            }

            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (key != null) key.SetValue(_detectedGtaExe, "GpuPreference=2;", RegistryValueKind.String);
                }
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers"))
                {
                    if (key != null) key.SetValue(_detectedGtaExe, "~ DISABLEDXMAXIMIZEDWINDOWEDMODE", RegistryValueKind.String);
                }
                Log("GPU/DX9 ОК: дискретная видеокарта + фикс полного экрана.", UiTheme.AccentEmerald);
            }
            catch (Exception ex) { Log("GPU/DX9 ошибка: " + ex.Message, UiTheme.AccentRose); }
        }

        private void OptimizeWindowsGaming()
        {
            try
            {
                using (RegistryKey gb = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar"))
                {
                    if (gb != null)
                    {
                        gb.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                        gb.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                        gb.SetValue("UseNexusForGameBarEnabled", 0, RegistryValueKind.DWord);
                    }
                }
                using (RegistryKey dvr = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore"))
                {
                    if (dvr != null) dvr.SetValue("GameDVR_Enabled", 0, RegistryValueKind.DWord);
                }
                Log("Windows ОК: Game Mode ВКЛ, Game Bar и DVR ВЫКЛ.", UiTheme.AccentEmerald);
            }
            catch (Exception ex) { Log("Windows ошибка: " + ex.Message, UiTheme.AccentRose); }
        }

        private void OptimizePowerAndCooling()
        {
            try
            {
                RunHiddenProcess("powercfg", "/setacvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMAX 100");
                RunHiddenProcess("powercfg", "/setacvalueindex SCHEME_CURRENT SUB_PROCESSOR SYSCOOLPOL 1");
                RunHiddenProcess("powercfg", "/setactive SCHEME_CURRENT");
                Log("Питание ОК: Turbo Boost 100% + активное охлаждение.", UiTheme.AccentEmerald);
            }
            catch (Exception ex) { Log("Питание ошибка: " + ex.Message, UiTheme.AccentRose); }
        }

        private void CleanGameLogs()
        {
            if (string.IsNullOrEmpty(_detectedGtaExe)) return;

            try
            {
                string gameDir = Path.GetDirectoryName(_detectedGtaExe);
                int removed = 0;

                string crashDir = Path.Combine(gameDir, "crashlog");
                if (Directory.Exists(crashDir))
                {
                    foreach (string file in Directory.GetFiles(crashDir))
                    {
                        try { File.Delete(file); removed++; } catch { }
                    }
                }

                string[] safeLogs = { "arizona.log", "cleo.log", "fastman92limitAdjuster.log", "!GAMELOG.log", "!GAMELOG.txt" };
                foreach (string name in safeLogs)
                {
                    string path = Path.Combine(gameDir, name);
                    if (File.Exists(path))
                    {
                        try { File.Delete(path); removed++; } catch { }
                    }
                }

                Log(string.Format("Очистка ОК: удалено логов и дампов: {0}.", removed), UiTheme.AccentEmerald);
            }
            catch (Exception ex) { Log("Очистка ошибка: " + ex.Message, UiTheme.AccentRose); }
        }

        private async Task RunRestoreAsync()
        {
            if (_isBusy) return;
            SetControlsEnabled(false);
            _logBox.Clear();

            string gtaPath = _txtGamePath.Text.Trim();
            if (File.Exists(gtaPath)) _detectedGtaExe = gtaPath;

            await Task.Run(() =>
            {
                SetStatus("Восстановление бэкапов...", "Возвращаем исходные файлы из .bak", 35);
                Log("Запуск отката изменений...", UiTheme.AccentAmber);

                int restored = 0;

                if (!string.IsNullOrEmpty(_detectedLauncherSettings))
                {
                    foreach (Process p in Process.GetProcessesByName("Arizona Games Launcher"))
                    {
                        try { p.Kill(); p.WaitForExit(2000); } catch { }
                    }
                    if (RestoreBackup(_detectedLauncherSettings)) restored++;
                }

                if (!string.IsNullOrEmpty(_detectedSampCfg) && RestoreBackup(_detectedSampCfg)) restored++;

                if (!string.IsNullOrEmpty(_detectedGtaExe))
                {
                    string gameDir = Path.GetDirectoryName(_detectedGtaExe);
                    if (RestoreBackup(Path.Combine(gameDir, "crashes.cfg"))) restored++;
                    if (RestoreBackup(Path.Combine(gameDir, "RealSkybox.SA.ini"))) restored++;
                    if (RestoreBackup(Path.Combine(gameDir, "SAMPFUNCS", "sampfuncs-settings.ini"))) restored++;

                    try
                    {
                        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers", true))
                        {
                            if (key != null && key.GetValue(_detectedGtaExe) != null)
                            {
                                key.DeleteValue(_detectedGtaExe, false);
                                Log("Удалена настройка совместимости DX9.");
                            }
                        }
                    }
                    catch { }
                }

                SetStatus("Откат завершён", string.Format("Восстановлено файлов: {0}", restored), 100);
                Log(string.Format("Готово! Восстановлено файлов: {0}.", restored), UiTheme.AccentEmerald);
            });

            SetControlsEnabled(true);
        }

        private bool RestoreBackup(string targetPath)
        {
            string bak = targetPath + ".bak";
            if (!File.Exists(bak)) return false;
            try
            {
                File.Copy(bak, targetPath, true);
                Log("Восстановлен: " + Path.GetFileName(targetPath), UiTheme.AccentEmerald);
                return true;
            }
            catch (Exception ex)
            {
                Log("Ошибка отката " + Path.GetFileName(targetPath) + ": " + ex.Message, UiTheme.AccentRose);
                return false;
            }
        }

        private static void RunHiddenProcess(string fileName, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            using (Process p = Process.Start(psi))
            {
                if (p != null) p.WaitForExit(5000);
            }
        }
    }
}
