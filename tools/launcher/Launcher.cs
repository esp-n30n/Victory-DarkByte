// VIctory DarkByte launcher: picks the language on first start, then starts
// victory.exe with the tuned settings, shows the Discord status while the game
// runs, and offers updates from the project's GitHub releases.
//
// Build with the C# compiler that ships with Windows (see build.cmd).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.IO.Pipes;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Reflection;

// Identity in the file itself (a blank version 0.0.0.0 makes antivirus
// machine-learning flag a new unsigned .exe; real metadata lowers that).
[assembly: AssemblyTitle("VIctory DarkByte")]
[assembly: AssemblyProduct("VIctory DarkByte")]
[assembly: AssemblyDescription("Launcher for the VIctory DarkByte compatibility layer")]
[assembly: AssemblyCompany("DarkByte")]
[assembly: AssemblyCopyright("GPL-3.0-or-later")]
[assembly: AssemblyVersion("1.2.1.0")]
[assembly: AssemblyFileVersion("1.2.1.0")]

static class Theme
{
    public static readonly Color Back = Color.FromArgb(10, 10, 18);
    public static readonly Color Card = Color.FromArgb(20, 20, 34);
    public static readonly Color Field = Color.FromArgb(28, 28, 46);
    public static readonly Color Line = Color.FromArgb(48, 48, 76);
    public static readonly Color Text = Color.FromArgb(236, 236, 248);
    public static readonly Color Muted = Color.FromArgb(140, 140, 170);
    public static readonly Color Pink = Color.FromArgb(255, 43, 214);
    public static readonly Color Cyan = Color.FromArgb(0, 229, 255);
    public static readonly Color Good = Color.FromArgb(80, 250, 160);
    public static readonly Color Bad = Color.FromArgb(255, 90, 110);

    public static Font Ui(float size, FontStyle style)
    {
        return new Font("Segoe UI", size, style, GraphicsUnit.Point);
    }

    public static GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        float d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    /// The app icon, drawn: a neon "V" on a dark rounded square.
    public static Bitmap Logo(int size)
    {
        var b = new Bitmap(size, size);
        using (var g = Graphics.FromImage(b))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = size;
            using (var path = Round(new RectangleF(0.5f, 0.5f, s - 1, s - 1), s * 0.22f))
            using (var bg = new SolidBrush(Color.FromArgb(14, 14, 24)))
            using (var edge = new LinearGradientBrush(new RectangleF(0, 0, s, s), Pink, Cyan, 45f))
            using (var pen = new Pen(edge, Math.Max(1f, s / 22f)))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }
            var v = new PointF[] {
                new PointF(s * 0.22f, s * 0.24f), new PointF(s * 0.38f, s * 0.24f), new PointF(s * 0.50f, s * 0.58f),
                new PointF(s * 0.62f, s * 0.24f), new PointF(s * 0.78f, s * 0.24f), new PointF(s * 0.58f, s * 0.78f),
                new PointF(s * 0.42f, s * 0.78f) };
            using (var fill = new LinearGradientBrush(new RectangleF(0, 0, s, s), Pink, Cyan, 90f))
                g.FillPolygon(fill, v);
        }
        return b;
    }
}

/// A rounded button: neon gradient when primary, dark outline otherwise.
class NeonButton : Control
{
    public bool Primary;
    public float Radius = 8;
    bool hover, down;
    public float Shift; // animates the gradient

    public NeonButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Cursor = Cursors.Hand;
        ForeColor = Theme.Text;
        BackColor = Color.Transparent;
        Font = Theme.Ui(10, FontStyle.Bold);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new RectangleF(1, 1, Width - 3, Height - 3);
        if (down) r.Inflate(-1, -1);
        using (var path = Theme.Round(r, Radius))
        {
            if (Primary && Enabled)
            {
                float w = Width * 2;
                var rect = new RectangleF(-Shift * Width, 0, w, Height);
                using (var br = new LinearGradientBrush(rect, Theme.Pink, Theme.Cyan, 0f))
                {
                    var blend = new ColorBlend();
                    blend.Colors = new Color[] { Theme.Pink, Theme.Cyan, Theme.Pink };
                    blend.Positions = new float[] { 0f, 0.5f, 1f };
                    br.InterpolationColors = blend;
                    br.WrapMode = WrapMode.TileFlipX;
                    g.FillPath(br, path);
                }
                if (hover)
                    using (var shine = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                        g.FillPath(shine, path);
            }
            else
            {
                Color fill = !Enabled ? Theme.Card : hover ? Color.FromArgb(36, 36, 60) : Theme.Field;
                using (var br = new SolidBrush(fill)) g.FillPath(br, path);
                Color edge = hover && Enabled ? Theme.Cyan : Theme.Line;
                using (var pen = new Pen(edge, 1f)) g.DrawPath(pen, path);
            }
        }
        Color fg = !Enabled ? Theme.Muted : Primary ? Color.FromArgb(12, 8, 24) : ForeColor;
        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

/// An on/off switch with a label.
class Toggle : Control
{
    bool on;
    public event EventHandler Changed;

    public bool Checked
    {
        get { return on; }
        set { if (on != value) { on = value; Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty); } }
    }

    public Toggle()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        ForeColor = Theme.Text;
        BackColor = Theme.Card;
        Font = Theme.Ui(9.5f, FontStyle.Regular);
        Height = 30;
    }

    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var pill = new RectangleF(1, (Height - 20) / 2f, 38, 20);
        using (var path = Theme.Round(pill, 10))
        {
            if (on)
                using (var br = new LinearGradientBrush(pill, Theme.Pink, Theme.Cyan, 0f)) g.FillPath(br, path);
            else
            {
                using (var br = new SolidBrush(Theme.Field)) g.FillPath(br, path);
                using (var pen = new Pen(Theme.Line)) g.DrawPath(pen, path);
            }
        }
        float kx = on ? pill.Right - 17 : pill.X + 3;
        using (var knob = new SolidBrush(on ? Color.White : Theme.Muted))
            g.FillEllipse(knob, kx, pill.Y + 3, 14, 14);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(50, 0, Width - 50, Height), ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }
}

/// A setting with a few values: click for the next one, right-click for the
/// one before.
class Cycle : Control
{
    string[] items = new string[0];
    int index;
    public event EventHandler Changed;
    public string Caption = "";

    public string[] Items
    {
        get { return items; }
        set { items = value ?? new string[0]; if (index >= items.Length) index = 0; Invalidate(); }
    }

    public int Index
    {
        get { return index; }
        set
        {
            int n = items.Length == 0 ? 0 : ((value % items.Length) + items.Length) % items.Length;
            if (n != index) { index = n; Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty); }
        }
    }

    public Cycle()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        ForeColor = Theme.Text;
        BackColor = Theme.Card;
        Font = Theme.Ui(9.5f, FontStyle.Regular);
        Height = 32;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (items.Length > 0) Index = index + (e.Button == MouseButtons.Right ? -1 : 1);
        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var box = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var path = Theme.Round(box, 8))
        {
            using (var br = new SolidBrush(Theme.Field)) g.FillPath(br, path);
            using (var pen = new Pen(Theme.Line)) g.DrawPath(pen, path);
        }
        int split = Width > 330 ? 165 : Math.Min(118, Width / 3);
        TextRenderer.DrawText(g, Caption, Theme.Ui(8.5f, FontStyle.Regular), new Rectangle(10, 0, split - 10, Height), Theme.Muted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        string value = items.Length > 0 ? items[index] : "";
        TextRenderer.DrawText(g, "◂  " + value + "  ▸", Theme.Ui(9.5f, FontStyle.Bold), new Rectangle(split, 0, Width - split - 8, Height),
            Theme.Cyan, TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.EndEllipsis);
    }
}

/// A frameless dark window that can be dragged by its top band.
class DarkForm : Form
{
    protected int DragBand = 44;
    readonly NeonButton closeButton;

    public DarkForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Theme.Back;
        ForeColor = Theme.Text;
        Font = Theme.Ui(9.5f, FontStyle.Regular);
        DoubleBuffered = true;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.None;
        try { using (var b = Theme.Logo(64)) Icon = Icon.FromHandle(b.GetHicon()); } catch { }
        closeButton = new NeonButton { Text = "✕", Size = new Size(36, 28), Radius = 6, Font = Theme.Ui(10, FontStyle.Regular) };
        closeButton.Click += delegate { Close(); };
        Controls.Add(closeButton);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (closeButton != null) closeButton.Location = new Point(Width - 48, 10);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
            cp.Style |= 0x20000;      // WS_MINIMIZEBOX: minimize from the taskbar
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x84 && (int)m.Result == 1) // WM_NCHITTEST, HTCLIENT
        {
            Point p = PointToClient(new Point(m.LParam.ToInt32() & 0xFFFF, (short)(m.LParam.ToInt32() >> 16)));
            if (p.Y < DragBand && GetChildAtPoint(p) == null) m.Result = (IntPtr)2; // HTCAPTION
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using (var pen = new Pen(Theme.Line)) e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, Width, 2), Theme.Pink, Theme.Cyan, 0f))
            e.Graphics.FillRectangle(br, 0, 0, Width, 2);
    }
}

/// First start (and "Language"): a grid of every language by its own name.
class LanguageForm : DarkForm
{
    public string Picked;
    readonly Label title;

    public LanguageForm(string current)
    {
        ClientSize = new Size(700, 520);
        Text = "VIctory DarkByte";
        title = new Label { AutoSize = false, Location = new Point(30, 48), Size = new Size(640, 40), ForeColor = Theme.Text,
                            Font = Theme.Ui(18, FontStyle.Bold), BackColor = Color.Transparent };
        Controls.Add(title);
        var sub = new Label { AutoSize = false, Location = new Point(32, 88), Size = new Size(640, 22), ForeColor = Theme.Muted,
                              Text = "Language · Idioma · Langue · Sprache · Язык · 言語 · 语言 · 언어 · لغة", BackColor = Color.Transparent };
        Controls.Add(sub);
        string guess = current ?? Strings.Guess();
        int cols = 3, w = 206, h = 36, gap = 10;
        for (int i = 0; i < Strings.All.Count; i++)
        {
            var lang = Strings.All[i];
            var b = new NeonButton { Text = lang.Name, Size = new Size(w, h), Font = Theme.Ui(10, FontStyle.Regular),
                                     Location = new Point(30 + (i % cols) * (w + gap), 124 + (i / cols) * (h + 6)) };
            if (lang.Code == guess) { b.Primary = true; b.Font = Theme.Ui(10, FontStyle.Bold); }
            string code = lang.Code;
            b.MouseEnter += delegate { title.Text = Strings.Find(code).Text[(int)K.ChooseLang]; };
            b.Click += delegate { Picked = code; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(b);
        }
        var g = Strings.Find(guess) ?? Strings.All[0];
        title.Text = g.Text[(int)K.ChooseLang];
    }
}

/// A themed message box.
class Dialog : DarkForm
{
    public static bool Ask(IWin32Window owner, string text, string yes, string no)
    {
        using (var d = new Dialog(text, yes, no)) return d.ShowDialog(owner) == DialogResult.Yes;
    }

    public static void Info(IWin32Window owner, string text)
    {
        using (var d = new Dialog(text, "OK", null)) d.ShowDialog(owner);
    }

    Dialog(string text, string yes, string no)
    {
        ClientSize = new Size(460, 210);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        var label = new Label { Text = text, Location = new Point(28, 50), Size = new Size(404, 96), ForeColor = Theme.Text,
                                Font = Theme.Ui(10.5f, FontStyle.Regular), BackColor = Color.Transparent };
        Controls.Add(label);
        var ok = new NeonButton { Text = yes, Primary = true, Size = new Size(150, 38), Location = new Point(no == null ? 282 : 126, 152) };
        ok.Click += delegate { DialogResult = DialogResult.Yes; Close(); };
        Controls.Add(ok);
        if (no != null)
        {
            var cancel = new NeonButton { Text = no, Size = new Size(140, 38), Location = new Point(292, 152) };
            cancel.Click += delegate { DialogResult = DialogResult.No; Close(); };
            Controls.Add(cancel);
        }
    }
}

/// settings.ini next to the launcher: key=value lines.
class Settings
{
    readonly string path;
    readonly Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public Settings(string path)
    {
        this.path = path;
        try
        {
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                int eq = line.IndexOf('=');
                if (eq > 0 && !line.StartsWith("#")) values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
            }
        }
        catch { }
    }

    public string Get(string key, string fallback)
    {
        string v;
        return values.TryGetValue(key, out v) ? v : fallback;
    }

    public bool Flag(string key, bool fallback) { return Get(key, fallback ? "1" : "0") == "1"; }
    public void Set(string key, string value) { values[key] = value ?? ""; }
    public void Set(string key, bool value) { values[key] = value ? "1" : "0"; }

    public void Save()
    {
        var sb = new StringBuilder("# VIctory DarkByte launcher settings\r\n");
        foreach (var kv in values) sb.Append(kv.Key).Append('=').Append(kv.Value).Append("\r\n");
        try { File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false)); } catch { }
    }
}

/// Discord "Playing ..." while the game runs, over Discord's local pipe.
class DiscordStatus
{
    /// The project's own Discord application ("Playing VIctory DarkByte"), so nobody needs
    /// one of their own; settings.ini's discord_id still overrides it.
    public const string BuiltInId = "1573501132582559744";
    public const string Page = "https://github.com/esp-n30n/Victory-DarkByte";

    readonly string id, state;
    readonly Process game;

    public DiscordStatus(string id, string state, Process game) { this.id = id; this.state = state; this.game = game; }

    static string Json(string s)
    {
        var sb = new StringBuilder();
        foreach (char c in s ?? "")
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < ' ') sb.Append(' ');
            else sb.Append(c);
        }
        return sb.ToString();
    }

    public void Start()
    {
        var t = new Thread(Run) { IsBackground = true, Name = "discord" };
        t.Start();
    }

    void Run()
    {
        long start = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        int me = Process.GetCurrentProcess().Id;
        NamedPipeClientStream pipe = null;
        try
        {
            while (!game.HasExited)
            {
                try
                {
                    if (pipe == null || !pipe.IsConnected)
                    {
                        pipe = Connect();
                        if (pipe != null)
                        {
                            Send(pipe, 0, "{\"v\":1,\"client_id\":\"" + id + "\"}");
                            Receive(pipe);
                            Send(pipe, 1, "{\"cmd\":\"SET_ACTIVITY\",\"args\":{\"pid\":" + me +
                                ",\"activity\":{\"details\":\"" + Page + "\",\"state\":\"" + Json(state) +
                                "\",\"timestamps\":{\"start\":" + start +
                                "},\"buttons\":[{\"label\":\"GitHub\",\"url\":\"" + Page + "\"}]}},\"nonce\":\"" + Guid.NewGuid() + "\"}");
                            Receive(pipe);
                        }
                    }
                }
                catch { pipe = null; }
                game.WaitForExit(5000);
            }
        }
        catch { }
        // Closing the pipe clears the status.
        try { if (pipe != null) pipe.Dispose(); } catch { }
    }

    static NamedPipeClientStream Connect()
    {
        for (int i = 0; i < 10; i++)
        {
            try
            {
                var p = new NamedPipeClientStream(".", "discord-ipc-" + i, PipeDirection.InOut);
                p.Connect(300);
                return p;
            }
            catch { }
        }
        return null;
    }

    static void Send(Stream s, int op, string json)
    {
        byte[] body = Encoding.UTF8.GetBytes(json);
        byte[] frame = new byte[8 + body.Length];
        BitConverter.GetBytes(op).CopyTo(frame, 0);
        BitConverter.GetBytes(body.Length).CopyTo(frame, 4);
        body.CopyTo(frame, 8);
        s.Write(frame, 0, frame.Length);
        s.Flush();
    }

    static void Receive(Stream s)
    {
        byte[] head = Read(s, 8);
        Read(s, BitConverter.ToInt32(head, 4));
    }

    static byte[] Read(Stream s, int n)
    {
        byte[] b = new byte[n];
        int at = 0;
        while (at < n)
        {
            int r = s.Read(b, at, n - at);
            if (r <= 0) throw new IOException("closed");
            at += r;
        }
        return b;
    }
}

/// A rough frame rate for this PC, per preset. The model: a frame takes as long as the
/// slower of the submit thread (one CPU core) and the GPU. Both are scaled from what the
/// reference PC (i5-14600K, RX 7800 XT, 2560x1440) measured in game.
static class Estimator
{
    // Reference milliseconds per frame: submit thread, GPU. perf, balanced, xbox, rt.
    static readonly double[] RefCpuMs = { 27, 27, 48, 50 };
    static readonly double[] RefGpuMs = { 39, 42, 46, 95 };
    // Benchmark score (see Bench) of the reference i5-14600K.
    public const double RefCpu = 10.3;

    public static double Cpu;           // 0 until the benchmark is done
    public static double Gpu = 1;       // relative to an RX 7800 XT
    public static string GpuName = "";
    public static double RamGb = 32;

    /// Fills everything. Slow (about a second): call it off the UI thread.
    public static void Measure()
    {
        try { RamGb = TotalRamGb(); } catch { }
        try { FindGpu(); } catch { }
        double best = 0;
        try { for (int i = 0; i < 3; i++) best = Math.Max(best, Bench()); } catch { }
        Cpu = best > 0 ? best : RefCpu;
    }

    /// Frames per second for a preset (0..3), before any frame cap.
    public static int Fps(int preset)
    {
        preset = Math.Max(0, Math.Min(3, preset));
        double cpu = Cpu > 0 ? Cpu : RefCpu;
        double cpuMs = RefCpuMs[preset] * RefCpu / cpu;
        var screen = Screen.PrimaryScreen.Bounds;
        double pixels = Math.Max(0.25, screen.Width * (double)screen.Height / (2560.0 * 1440.0));
        // The game renders at console resolution; only the final scaling grows with the screen.
        double gpuMs = RefGpuMs[preset] * Math.Pow(pixels, 0.25) / Math.Max(0.05, Gpu);
        double fps = 1000.0 / Math.Max(cpuMs, gpuMs);
        if (LowRam()) fps *= 0.7;
        return (int)Math.Max(1, Math.Round(fps));
    }

    /// The game keeps about 28 GB in use: below 32 GB installed, Windows pages it out.
    public static bool LowRam() { return RamGb < 30; }

    /// Single-core work like the submit thread's: dependent loads out of cache plus integer math.
    /// Returns millions of steps per second.
    public static double Bench()
    {
        int[] next = Chain(1 << 23); // 32 MB of ints: bigger than any desktop L3
        int at = 0; uint h = 2166136261;
        const int Steps = 4000000;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < Steps; i++)
        {
            at = next[at];
            h = (h ^ (uint)at) * 16777619u;
            h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15;
            at ^= (int)(h & 7); // the next load waits on the math too
        }
        sw.Stop();
        Sink = h;
        return Steps / sw.Elapsed.TotalSeconds / 1e6;
    }
    public static uint Sink;

    static int[] chain;
    static int[] Chain(int n)
    {
        if (chain != null) return chain;
        // One cycle through all slots in random order (Sattolo), so every load misses.
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = i;
        var r = new Random(1234);
        for (int i = n - 1; i > 0; i--) { int j = r.Next(i); int t = a[i]; a[i] = a[j]; a[j] = t; }
        var next = new int[n];
        for (int i = 0; i < n; i++) next[a[i]] = a[(i + 1) % n];
        return chain = next;
    }

    [StructLayout(LayoutKind.Sequential)]
    class MemoryStatus
    {
        public uint Length = (uint)Marshal.SizeOf(typeof(MemoryStatus));
        public uint Load;
        public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExtended;
    }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatus m);

    static double TotalRamGb()
    {
        var m = new MemoryStatus();
        return GlobalMemoryStatusEx(m) ? m.TotalPhys / (1024.0 * 1024 * 1024) : 32;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DisplayDevice
    {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
    }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool EnumDisplayDevices(string device, int index, ref DisplayDevice info, int flags);

    /// The graphics card's name as Windows lists the displays: the first that the
    /// table knows (a laptop lists its integrated graphics too), else the primary one's.
    static void FindGpu()
    {
        string primary = null, known = null;
        for (int i = 0; i < 16; i++)
        {
            var d = new DisplayDevice { Size = Marshal.SizeOf(typeof(DisplayDevice)) };
            if (!EnumDisplayDevices(null, i, ref d, 0)) break;
            if (string.IsNullOrEmpty(d.Description)) continue;
            if ((d.Flags & 4) != 0 && primary == null) primary = d.Description; // DISPLAY_DEVICE_PRIMARY_DEVICE
            if (known == null && Score(d.Description, 0) != Unknown) known = d.Description;
        }
        GpuName = known ?? primary ?? "";
        Gpu = Score(GpuName, 0);
        // A card the table does not know: a middling one, unless it is graphics built into the processor.
        if (Gpu == Unknown) Gpu = Integrated(GpuName) ? Unknown : 0.5;
    }

    static bool Integrated(string name)
    {
        string n = (name ?? "").ToUpperInvariant();
        return n.Contains("UHD") || n.Contains("IRIS") || n.Contains("HD GRAPHICS") || n == "INTEL(R) GRAPHICS" ||
               n.Contains("VEGA") || (n.Contains("RADEON") && !n.Contains(" RX ") && n.EndsWith("GRAPHICS")) ||
               n.Contains("BASIC DISPLAY") || n.Contains("BASIC RENDER");
    }

    const double Unknown = 0.12;

    // Rough 1440p raster speed relative to an RX 7800 XT.
    static readonly string[,] Table =
    {
        {"RTX 5090","2.3"},{"RTX 4090","2.0"},{"RTX 5080","1.55"},{"RTX 4080 SUPER","1.45"},{"RTX 4080","1.42"},
        {"RTX 5070 TI","1.35"},{"RTX 4070 TI SUPER","1.25"},{"RTX 4070 TI","1.15"},{"RTX 5070","1.05"},{"RTX 4070 SUPER","1.05"},
        {"RTX 4070","0.9"},{"RTX 5060 TI","0.75"},{"RTX 4060 TI","0.7"},{"RTX 5060","0.65"},{"RTX 4060","0.57"},
        {"RTX 3090 TI","1.1"},{"RTX 3090","1.0"},{"RTX 3080 TI","0.98"},{"RTX 3080","0.92"},{"RTX 3070 TI","0.78"},
        {"RTX 3070","0.72"},{"RTX 3060 TI","0.64"},{"RTX 3060","0.5"},{"RTX 3050","0.33"},
        {"RTX 2080 TI","0.75"},{"RTX 2080 SUPER","0.65"},{"RTX 2080","0.62"},{"RTX 2070 SUPER","0.57"},{"RTX 2070","0.5"},
        {"RTX 2060 SUPER","0.48"},{"RTX 2060","0.42"},{"GTX 1080 TI","0.5"},{"GTX 1080","0.4"},{"GTX 1070 TI","0.37"},
        {"GTX 1070","0.33"},{"GTX 1660 TI","0.32"},{"GTX 1660 SUPER","0.32"},{"GTX 1660","0.29"},{"GTX 1650","0.2"},
        {"RX 9070 XT","1.35"},{"RX 9070","1.2"},{"RX 9060 XT","0.75"},{"RX 7900 XTX","1.5"},{"RX 7900 XT","1.3"},
        {"RX 7900 GRE","1.1"},{"RX 7800 XT","1.0"},{"RX 7700 XT","0.85"},{"RX 7600 XT","0.6"},{"RX 7600","0.57"},
        {"RX 6950 XT","1.05"},{"RX 6900 XT","1.0"},{"RX 6800 XT","0.95"},{"RX 6800","0.82"},{"RX 6750 XT","0.72"},
        {"RX 6700 XT","0.68"},{"RX 6700","0.6"},{"RX 6650 XT","0.55"},{"RX 6600 XT","0.52"},{"RX 6600","0.47"},
        {"RX 6500 XT","0.25"},{"RX 5700 XT","0.45"},{"RX 5700","0.4"},{"RX 5600 XT","0.37"},
        {"ARC B580","0.6"},{"ARC B570","0.52"},{"ARC A770","0.55"},{"ARC A750","0.5"},{"ARC A580","0.42"},{"ARC A380","0.2"},
    };

    /// The longest table name found in the adapter name wins ("RTX 4070 TI SUPER" over "RTX 4070").
    public static double Score(string name, double vramGb)
    {
        string n = (name ?? "").ToUpperInvariant().Replace("NVIDIA", " ").Replace("GEFORCE", " ").Replace("AMD", " ").Replace("RADEON", " ").Replace("(TM)", " ").Replace("INTEL", " ");
        n = " " + System.Text.RegularExpressions.Regex.Replace(n, @"\s+", " ").Trim() + " ";
        string bestKey = null; double best = 0;
        for (int i = 0; i < Table.GetLength(0); i++)
        {
            string key = Table[i, 0];
            if (n.Contains(" " + key + " ") && (bestKey == null || key.Length > bestKey.Length))
            {
                bestKey = key;
                best = double.Parse(Table[i, 1], System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        if (bestKey != null) return best;
        // Integrated graphics or a card the table does not know: go by its memory.
        if (vramGb >= 15) return 0.9;
        if (vramGb >= 11) return 0.7;
        if (vramGb >= 7) return 0.5;
        if (vramGb >= 5) return 0.38;
        return 0.12;
    }
}

/// One setting of the "More settings" window: its key in settings.ini (with an "x_"
/// prefix), the values saved and what each is called (a string or a K to translate).
class Opt
{
    public string Key;
    public K Caption;
    public string[] Ids;
    public object[] Labels;
    public string Default { get { return Ids[0]; } }

    public Opt(string key, K caption, string[] ids, params object[] labels)
    {
        Key = key; Caption = caption; Ids = ids; Labels = labels;
    }

    public string[] Texts()
    {
        var t = new string[Labels.Length];
        for (int i = 0; i < t.Length; i++) t[i] = Labels[i] is K ? Strings.T((K)Labels[i]) : (string)Labels[i];
        return t;
    }

    public string Read(Settings s)
    {
        string v = s.Get("x_" + Key, Default);
        return Array.IndexOf(Ids, v) >= 0 ? v : Default;
    }

    // The first of each is the default: what the launcher did before this window.
    public static readonly Opt Output = new Opt("output", K.OutputSize,
        new[] { "auto", "1280x720", "1664x936", "1920x1080", "2560x1440", "3840x2160" },
        K.Default, "1280x720", "1664x936", "1920x1080", "2560x1440", "3840x2160");
    public static readonly Opt RealFullscreen = new Opt("fullscreen", K.RealFullscreen, new[] { "0", "1" }, K.Off, K.On);
    public static readonly Opt Smoothing = new Opt("smoothing", K.Smoothing, new[] { "game", "fsr" }, K.GameOwn, "AMD FidelityFX");
    public static readonly Opt RenderScale = new Opt("render_scale", K.RenderScale,
        new[] { "default", "1.0", "0.85", "0.75", "0.5" }, "67%", "100%", "85%", "75%", "50%");
    public static readonly Opt Reflections = new Opt("reflections", K.Reflections, new[] { "water", "all", "none" },
        K.WaterOnly, K.AllOf, K.NoneOf);
    public static readonly Opt Light = new Opt("light", K.Light, new[] { "preset", "flat", "dynamic", "game" },
        K.Default, K.LightFlat, K.LightDynamic, K.GameOwn);
    public static readonly Opt NightLight = new Opt("night_light", K.NightLight, new[] { "medium", "low", "high" },
        K.Medium, K.Low, K.High);
    public static readonly Opt ShaderWait = new Opt("shader_wait", K.ShaderWait, new[] { "150", "50", "500" },
        K.PresetBalanced, K.FewerStutters, K.LessPopIn);
    public static readonly Opt Priority = new Opt("priority", K.Priority, new[] { "high", "normal" }, K.High, K.PrioNormal);
    public static readonly Opt FastCores = new Opt("fast_cores", K.FastCores, new[] { "2", "3", "0" }, K.Default, K.MoreThreads, K.Off);
    public static readonly Opt Eco = new Opt("efficiency", K.EcoMode, new[] { "0", "1" }, K.Off, K.On);
    public static readonly Opt TextureMemory = new Opt("texture_mb", K.TextureMem,
        new[] { "auto", "4096", "6144", "8192", "12288" }, K.Default, "4 GB", "6 GB", "8 GB", "12 GB");
    public static readonly Opt Pads = new Opt("pads", K.Controller, new[] { "one", "separate", "keyboard" },
        K.PadsCombined, K.PadsSeparate, K.KeyboardOnly);
    public static readonly Opt OnPlay = new Opt("on_play", K.OnPlay, new[] { "nothing", "minimize" }, K.DoNothing, K.MinimizeIt);
    public static readonly Opt Log = new Opt("log", K.LogLevel, new[] { "info", "warn", "error" }, K.Default, K.WarnOnly, K.ErrorsOnly);

    public static readonly Opt[] All = { Output, RealFullscreen, Smoothing, RenderScale, Reflections, Light, NightLight,
        ShaderWait, Priority, FastCores, Eco, TextureMemory, Pads, OnPlay, Log };
}

/// "More settings": every option the main window has no room for, in sections.
class MoreForm : DarkForm
{
    readonly Settings settings;
    readonly string cacheDir;
    readonly bool gameRunning;
    readonly List<KeyValuePair<Opt, Cycle>> cycles = new List<KeyValuePair<Opt, Cycle>>();
    readonly TextBox discordId;

    public MoreForm(Settings settings, string cacheDir, bool gameRunning)
    {
        this.settings = settings;
        this.cacheDir = cacheDir;
        this.gameRunning = gameRunning;
        ClientSize = new Size(800, 640);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Text = "VIctory DarkByte";
        RightToLeft rtl = Strings.Current != null && Strings.Current.Code == "ar" ? RightToLeft.Yes : RightToLeft.No;

        Controls.Add(new Label { Text = Strings.T(K.MoreSettings), Location = new Point(30, 14), Size = new Size(600, 34),
                                 ForeColor = Theme.Text, Font = Theme.Ui(16, FontStyle.Bold), BackColor = Color.Transparent });

        int y = 64;
        Section(30, ref y, Strings.T(K.SecDisplay));
        Add(30, ref y, Opt.Output); Add(30, ref y, Opt.RealFullscreen);
        Section(30, ref y, Strings.T(K.SecImage));
        Add(30, ref y, Opt.Smoothing); Add(30, ref y, Opt.RenderScale); Add(30, ref y, Opt.Reflections);
        Add(30, ref y, Opt.Light); Add(30, ref y, Opt.NightLight);
        Section(30, ref y, Strings.T(K.SecInput));
        Add(30, ref y, Opt.Pads);

        y = 64;
        Section(420, ref y, Strings.T(K.PresetPerf).ToUpperInvariant());
        Add(420, ref y, Opt.ShaderWait); Add(420, ref y, Opt.Priority); Add(420, ref y, Opt.FastCores);
        Add(420, ref y, Opt.Eco); Add(420, ref y, Opt.TextureMemory);
        Section(420, ref y, Strings.T(K.SecLauncher));
        Add(420, ref y, Opt.OnPlay); Add(420, ref y, Opt.Log);
        Controls.Add(new Label { Text = Strings.T(K.DiscordOptional), Location = new Point(420, y + 2), Size = new Size(350, 18),
                                 ForeColor = Theme.Muted, Font = Theme.Ui(8.5f, FontStyle.Regular), BackColor = Color.Transparent });
        discordId = new TextBox { Location = new Point(420, y + 22), Size = new Size(350, 26), BorderStyle = BorderStyle.FixedSingle,
                                  BackColor = Theme.Field, ForeColor = Theme.Text, Font = Theme.Ui(10, FontStyle.Regular) };
        discordId.Text = settings.Get("discord_id", "");
        discordId.TextChanged += delegate { settings.Set("discord_id", discordId.Text.Trim()); settings.Save(); };
        Controls.Add(discordId);

        var hint = new Label { Text = Strings.T(K.ClickHint), Location = new Point(30, 520), Size = new Size(740, 40),
                               ForeColor = Theme.Muted, Font = Theme.Ui(8.5f, FontStyle.Regular), BackColor = Color.Transparent, RightToLeft = rtl };
        Controls.Add(hint);

        var clear = new NeonButton { Text = Strings.T(K.ClearCache), Size = new Size(250, 38), Location = new Point(30, 578),
                                     Font = Theme.Ui(9.5f, FontStyle.Regular) };
        clear.Click += delegate { ClearCache(); };
        clear.Enabled = !gameRunning;
        Controls.Add(clear);
        var reset = new NeonButton { Text = Strings.T(K.ResetAll), Size = new Size(170, 38), Location = new Point(290, 578),
                                     Font = Theme.Ui(9.5f, FontStyle.Regular) };
        reset.Click += delegate { foreach (var kv in cycles) kv.Value.Index = 0; };
        Controls.Add(reset);
        var ok = new NeonButton { Text = "OK", Primary = true, Size = new Size(150, 38), Location = new Point(620, 578) };
        ok.Click += delegate { Close(); };
        Controls.Add(ok);
    }

    void Section(int x, ref int y, string title)
    {
        Controls.Add(new Label { Text = title, Location = new Point(x, y), Size = new Size(350, 20), ForeColor = Theme.Cyan,
                                 Font = Theme.Ui(9, FontStyle.Bold), BackColor = Color.Transparent });
        y += 24;
    }

    void Add(int x, ref int y, Opt opt)
    {
        var c = new Cycle { Location = new Point(x, y), Size = new Size(350, 32), BackColor = Theme.Back, Caption = Strings.T(opt.Caption) };
        c.Items = opt.Texts();
        c.Index = Array.IndexOf(opt.Ids, opt.Read(settings));
        c.Changed += delegate { settings.Set("x_" + opt.Key, opt.Ids[c.Index]); settings.Save(); };
        Controls.Add(c);
        cycles.Add(new KeyValuePair<Opt, Cycle>(opt, c));
        y += 38;
    }

    void ClearCache()
    {
        if (gameRunning || !Dialog.Ask(this, Strings.T(K.ClearCacheAsk), Strings.T(K.ClearCache), Strings.T(K.Later))) return;
        try
        {
            if (Directory.Exists(cacheDir)) Directory.Delete(cacheDir, true);
            Dialog.Info(this, Strings.T(K.CacheCleared));
        }
        catch (Exception e) { Dialog.Info(this, e.Message); }
    }
}

class MainForm : DarkForm
{
    public const string Version = "1.2.1";
    public const string Repo = "esp-n30n/Victory-DarkByte";

    readonly string here = AppDomain.CurrentDomain.BaseDirectory;
    readonly Settings settings;
    readonly TextBox folder;
    readonly Label folderLabel, folderState, status, note, estimate, ownCopy, optionsTitle;
    readonly NeonButton play, browse, logButton, langButton, updateButton, minButton, moreButton;
    readonly Toggle borderless, fps, discord;
    readonly Cycle graphics, fpsLimit;

    // Graphics presets (ids saved in settings.ini) and frame limits.
    static readonly string[] PresetIds = { "perf", "balanced", "xbox", "rt" };
    static readonly string[] LimitIds = { "30", "25", "24", "20", "18", "15" };
    readonly System.Windows.Forms.Timer anim;
    Process game;
    float phase;

    string LogPath { get { return Path.Combine(here, "logs", "victory.log"); } }
    string UpdateDir { get { return Path.Combine(here, "update"); } }
    string VictoryExe { get { return Path.Combine(here, "victory.exe"); } }

    public MainForm(Settings settings)
    {
        this.settings = settings;
        Text = "VIctory DarkByte";
        ClientSize = new Size(880, 560);

        minButton = new NeonButton { Text = "—", Size = new Size(36, 28), Radius = 6, Font = Theme.Ui(10, FontStyle.Regular), Location = new Point(880 - 90, 10) };
        minButton.Click += delegate { WindowState = FormWindowState.Minimized; };
        Controls.Add(minButton);

        // Left column.
        folderLabel = MakeLabel(new Point(36, 182), new Size(440, 20), Theme.Muted, Theme.Ui(9, FontStyle.Bold), Theme.Back);
        folder = new TextBox { Location = new Point(36, 206), Size = new Size(340, 28), BorderStyle = BorderStyle.FixedSingle,
                               BackColor = Theme.Field, ForeColor = Theme.Text, Font = Theme.Ui(10.5f, FontStyle.Regular) };
        folder.Text = settings.Get("game_dir", "");
        folder.TextChanged += delegate { CheckFolder(); settings.Set("game_dir", folder.Text.Trim()); settings.Save(); };
        Controls.Add(folder);
        browse = new NeonButton { Location = new Point(384, 204), Size = new Size(100, 31), Font = Theme.Ui(9.5f, FontStyle.Regular) };
        browse.Click += delegate { PickFolder(); };
        Controls.Add(browse);
        folderState = MakeLabel(new Point(36, 240), new Size(448, 20), Theme.Muted, Theme.Ui(9, FontStyle.Regular), Theme.Back);

        play = new NeonButton { Primary = true, Location = new Point(36, 278), Size = new Size(448, 78), Radius = 14,
                                Font = Theme.Ui(22, FontStyle.Bold) };
        play.Click += delegate { if (game == null) StartGame(); else StopGame(); };
        Controls.Add(play);
        status = MakeLabel(new Point(36, 370), new Size(448, 30), Theme.Text, Theme.Ui(13, FontStyle.Bold), Theme.Back);
        note = MakeLabel(new Point(36, 402), new Size(448, 44), Theme.Muted, Theme.Ui(9, FontStyle.Regular), Theme.Back);
        estimate = MakeLabel(new Point(36, 446), new Size(448, 36), Theme.Cyan, Theme.Ui(9, FontStyle.Bold), Theme.Back);
        new Thread(delegate () { Estimator.Measure(); try { BeginInvoke((MethodInvoker)ShowEstimate); } catch { } }) { IsBackground = true, Priority = ThreadPriority.AboveNormal }.Start();

        // Options card.
        optionsTitle = MakeLabel(new Point(530, 182), new Size(300, 20), Theme.Cyan, Theme.Ui(9, FontStyle.Bold), Theme.Card);
        graphics = MakeCycle(210);
        fpsLimit = MakeCycle(248);
        // Before presets there was one switch: the Series X profile.
        string preset = settings.Get("preset", settings.Flag("series_x", false) ? "xbox" : "perf");
        graphics.Items = new string[PresetIds.Length];
        graphics.Index = Math.Max(0, Array.IndexOf(PresetIds, preset));
        fpsLimit.Items = new string[LimitIds.Length];
        fpsLimit.Index = Math.Max(0, Array.IndexOf(LimitIds, settings.Get("fps_limit", "30")));
        borderless = MakeToggle(288, settings.Flag("borderless", true));
        fps = MakeToggle(322, settings.Flag("fps", true));
        discord = MakeToggle(356, settings.Flag("discord", false));
        moreButton = new NeonButton { Location = new Point(530, 398), Size = new Size(306, 38), Font = Theme.Ui(10, FontStyle.Bold) };
        moreButton.Click += delegate
        {
            using (var f = new MoreForm(settings, Path.Combine(here, "cache"), game != null)) f.ShowDialog(this);
        };
        Controls.Add(moreButton);
        borderless.Changed += delegate { Save(); };
        fps.Changed += delegate { Save(); };
        graphics.Changed += delegate { Save(); ShowPresetNote(); };
        fpsLimit.Changed += delegate { Save(); ShowEstimate(); };
        discord.Changed += delegate { Save(); };

        // Bottom bar.
        logButton = MakeSmall(new Point(36, 506), 140);
        logButton.Click += delegate { OpenLog(); };
        langButton = MakeSmall(new Point(184, 506), 140);
        langButton.Click += delegate { ChangeLanguage(); };
        updateButton = MakeSmall(new Point(332, 506), 190);
        updateButton.Click += delegate { CheckUpdates(true); };
        ownCopy = MakeLabel(new Point(530, 500), new Size(320, 44), Theme.Muted, Theme.Ui(8.5f, FontStyle.Regular), Theme.Back);

        anim = new System.Windows.Forms.Timer { Interval = 33 };
        anim.Tick += delegate
        {
            phase += game != null ? 0.02f : 0.006f;
            if (phase > 1) phase -= 1;
            play.Shift = phase;
            play.Invalidate();
            Invalidate(new Rectangle(0, 150, 520, 6));
        };
        anim.Start();

        ApplyTexts();
        CheckFolder();
        Shown += delegate
        {
            if (InstallZip != null)
            {
                try { Install(InstallZip); }
                catch (Exception ex) { Failed(ex.Message); }
            }
            else if (PlayNow) StartGame();
            else CheckUpdates(false);
        };
    }

    /// `--play`: start the game right away (for a desktop shortcut).
    public bool PlayNow;
    /// `--install-zip <file>`: install a downloaded release by hand (offline update).
    public string InstallZip;

    Label MakeLabel(Point at, Size size, Color fg, Font font, Color back)
    {
        var l = new Label { Location = at, Size = size, ForeColor = fg, Font = font, BackColor = back, AutoEllipsis = true };
        Controls.Add(l);
        return l;
    }

    Toggle MakeToggle(int y, bool value)
    {
        var t = new Toggle { Location = new Point(530, y), Size = new Size(310, 32), Checked = value };
        Controls.Add(t);
        return t;
    }

    Cycle MakeCycle(int y)
    {
        var c = new Cycle { Location = new Point(530, y), Size = new Size(306, 32) };
        Controls.Add(c);
        return c;
    }

    /// Under the play button: what the chosen preset costs.
    void ShowPresetNote()
    {
        if (game != null) return;
        K[] notes = { K.NotePerf, K.NoteBalanced, K.NoteXbox, K.NoteRt };
        // The notes carry the reference PC's frame rate in brackets; this PC's goes below instead.
        string text = System.Text.RegularExpressions.Regex.Replace(Strings.T(notes[graphics.Index]), @"\s*[(（][^)）]*fps[^)）]*[)）]", "");
        note.Text = text + Environment.NewLine + Strings.T(K.FirstRun);
        ShowEstimate();
    }

    /// "On your PC: about N fps", capped by the chosen limit; empty until the benchmark ends.
    void ShowEstimate()
    {
        if (estimate == null || graphics == null || fpsLimit == null) return;
        if (Estimator.Cpu <= 0) { estimate.Text = ""; return; }
        int fps = Estimator.Fps(graphics.Index);
        fps = Math.Min(fps, int.Parse(LimitIds[Math.Max(0, Math.Min(LimitIds.Length - 1, fpsLimit.Index))]));
        string text = string.Format(Strings.T(K.Estimate), fps);
        if (Estimator.LowRam()) text += " " + Strings.T(K.LowRam);
        estimate.Text = text;
    }

    NeonButton MakeSmall(Point at, int width)
    {
        var b = new NeonButton { Location = at, Size = new Size(width, 32), Font = Theme.Ui(9, FontStyle.Regular) };
        Controls.Add(b);
        return b;
    }

    void Save()
    {
        settings.Set("borderless", borderless.Checked);
        settings.Set("fps", fps.Checked);
        settings.Set("preset", PresetIds[graphics.Index]);
        settings.Set("fps_limit", LimitIds[fpsLimit.Index]);
        settings.Set("discord", discord.Checked);
        settings.Save();
    }

    void ApplyTexts()
    {
        var lang = Strings.Current;
        RightToLeft rtl = lang != null && lang.Code == "ar" ? RightToLeft.Yes : RightToLeft.No;
        foreach (Control c in new Control[] { status, note, folderState, ownCopy }) c.RightToLeft = rtl;
        folderLabel.Text = Strings.T(K.GameFolder).ToUpperInvariant();
        browse.Text = Strings.T(K.Browse);
        optionsTitle.Text = Strings.T(K.Options);
        borderless.Text = Strings.T(K.Borderless);
        fps.Text = Strings.T(K.Fps);
        graphics.Caption = Strings.T(K.Graphics);
        graphics.Items = new[] { Strings.T(K.PresetPerf), Strings.T(K.PresetBalanced), Strings.T(K.PresetXbox), Strings.T(K.PresetRt) };
        fpsLimit.Caption = Strings.T(K.FpsLimit);
        fpsLimit.Items = new[] { Strings.T(K.LimitGame), "25", "24", "20", "18", "15" };
        discord.Text = Strings.T(K.Discord);
        moreButton.Text = "⚙  " + Strings.T(K.MoreSettings);
        logButton.Text = Strings.T(K.OpenLog);
        langButton.Text = Strings.T(K.Language);
        updateButton.Text = Strings.T(K.CheckUpdates);
        ownCopy.Text = Strings.T(K.OwnCopy);
        ShowPresetNote();
        play.Text = game == null ? "▶  " + Strings.T(K.Play) : "■  " + Strings.T(K.Stop);
        if (game == null) SetStatus(Strings.T(K.Ready), Theme.Text);
        else SetStatus(Strings.T(K.Running), Theme.Good);
        CheckFolder();
        Invalidate();
    }

    void SetStatus(string text, Color color)
    {
        status.Text = text;
        status.ForeColor = color;
    }

    bool CheckFolder()
    {
        string dir = folder.Text.Trim();
        bool ok = dir.Length > 0 && File.Exists(Path.Combine(dir, "game_scarlett_master.exe"));
        if (dir.Length == 0) { folderState.Text = Strings.T(K.PickFolder); folderState.ForeColor = Theme.Muted; }
        else if (ok) { folderState.Text = "✓  game_scarlett_master.exe"; folderState.ForeColor = Theme.Good; }
        else { folderState.Text = "✕  " + Strings.T(K.NotFound); folderState.ForeColor = Theme.Bad; }
        return ok;
    }

    void PickFolder()
    {
        using (var d = new FolderBrowserDialog())
        {
            d.Description = Strings.T(K.PickFolder);
            d.ShowNewFolderButton = false;
            if (Directory.Exists(folder.Text.Trim())) d.SelectedPath = folder.Text.Trim();
            if (d.ShowDialog(this) == DialogResult.OK) folder.Text = d.SelectedPath;
        }
    }

    void ChangeLanguage()
    {
        using (var f = new LanguageForm(Strings.Current == null ? null : Strings.Current.Code))
        {
            if (f.ShowDialog(this) == DialogResult.OK && f.Picked != null)
            {
                Strings.Use(f.Picked);
                settings.Set("lang", f.Picked);
                settings.Save();
                ApplyTexts();
            }
        }
    }

    void OpenLog()
    {
        try
        {
            if (File.Exists(LogPath)) Process.Start("notepad.exe", "\"" + LogPath + "\"");
            else Process.Start("explorer.exe", "\"" + here.TrimEnd('\\') + "\"");
        }
        catch { }
    }

    static string Quote(string s) { return "\"" + s + "\""; }

    void StartGame()
    {
        if (!File.Exists(VictoryExe)) { Dialog.Info(this, Strings.T(K.NoVictory)); return; }
        if (!CheckFolder()) { Dialog.Info(this, Strings.T(K.NotFound)); return; }
        string dir = folder.Text.Trim();
        Directory.CreateDirectory(Path.Combine(here, "logs"));

        string preset = PresetIds[graphics.Index];
        bool seriesX = preset == "xbox" || preset == "rt";
        string console = seriesX ? "series-x" : "series-s";
        var psi = ToLog("run " + Quote(Path.Combine(dir, "game_scarlett_master.exe")) + " --console " + console + " --execute");
        var env = psi.EnvironmentVariables;
        env["VICTORY_GAME_DIR"] = dir;
        env["VICTORY_CACHE_DIR"] = Path.Combine(here, "cache");
        env["VICTORY_DATA_DIR"] = Path.Combine(here, "data");
        foreach (var kv in Tuning) env[kv[0]] = kv[1];
        if (fps.Checked) env["VICTORY_PANEL"] = "1";
        if (borderless.Checked) env["VICTORY_BORDERLESS"] = "1";
        if (seriesX) env["VICTORY_OUTPUT"] = "1920x1080";
        // Presets past "perf" (the tuned Series S settings above).
        if (preset == "balanced" || preset == "xbox")
        {
            // Indirect light estimated from the frame (follows the hour and the
            // lamps), never below a floor (black sand at night otherwise).
            env["VICTORY_AMBIENT"] = "0.6";
            env["VICTORY_AMBIENT_FLOOR"] = "0.15";
        }
        if (preset == "rt")
        {
            // The title's own ray-traced light and shadows, as on the console.
            env["VICTORY_BVH_BUILDER"] = "1";
            env.Remove("VICTORY_AMBIENT");
        }
        int limit = int.Parse(LimitIds[fpsLimit.Index]);
        if (limit != 30)
            env["VICTORY_FRAME_INTERVAL_MS"] = (1000.0 / limit).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        ApplyMore(env, seriesX);

        try
        {
            game = StartToLog(psi, LogPath, out gameLog);
        }
        catch (Exception e)
        {
            Dialog.Info(this, e.Message);
            return;
        }
        startedAt = DateTime.Now;
        game.EnableRaisingEvents = true;
        game.SynchronizingObject = this;
        game.Exited += delegate { GameExited(); };
        play.Text = "■  " + Strings.T(K.Stop);
        SetStatus(Strings.T(K.Starting), Theme.Cyan);
        folder.Enabled = browse.Enabled = updateButton.Enabled = false;

        string id = settings.Get("discord_id", "").Trim();
        if (id.Length == 0 || !IsDigits(id)) id = DiscordStatus.BuiltInId;
        if (discord.Checked && id.Length > 0) new DiscordStatus(id, graphics.Items[graphics.Index], game).Start();
        if (Opt.OnPlay.Read(settings) == "minimize") WindowState = FormWindowState.Minimized;

        var started = game;
        var t = new System.Windows.Forms.Timer { Interval = 8000 };
        t.Tick += delegate
        {
            t.Stop();
            t.Dispose();
            if (game == started && !started.HasExited) SetStatus(Strings.T(K.Running), Theme.Good);
        };
        t.Start();
    }

    /// The "More settings" window's choices, over what the preset set.
    void ApplyMore(System.Collections.Specialized.StringDictionary env, bool seriesX)
    {
        string output = Opt.Output.Read(settings);
        if (output != "auto") env["VICTORY_OUTPUT"] = output;
        if (Opt.RealFullscreen.Read(settings) == "1")
        {
            env["VICTORY_FULLSCREEN"] = "1";
            if (env.ContainsKey("VICTORY_OUTPUT")) env["VICTORY_FULLSCREEN_SIZE"] = env["VICTORY_OUTPUT"];
        }
        if (Opt.Smoothing.Read(settings) == "fsr") env["VICTORY_TEMPORAL_RENDERER"] = "7";
        string scale = Opt.RenderScale.Read(settings);
        if (scale != "default" && seriesX) env["VICTORY_RENDER_SCALE"] = scale;
        switch (Opt.Reflections.Read(settings))
        {
            case "all": env.Remove("VICTORY_NO_SSR"); break;
            case "none": env["VICTORY_NO_SSR"] = "1"; break;
        }
        switch (Opt.Light.Read(settings))
        {
            case "flat": env["VICTORY_AMBIENT"] = "constant:0.3"; env.Remove("VICTORY_AMBIENT_FLOOR"); break;
            case "dynamic": env["VICTORY_AMBIENT"] = "0.6"; env["VICTORY_AMBIENT_FLOOR"] = "0.15"; break;
            case "game": env["VICTORY_AMBIENT"] = "0"; env.Remove("VICTORY_AMBIENT_FLOOR"); break;
        }
        if (env.ContainsKey("VICTORY_AMBIENT_FLOOR"))
        {
            string night = Opt.NightLight.Read(settings);
            env["VICTORY_AMBIENT_FLOOR"] = night == "low" ? "0.08" : night == "high" ? "0.25" : "0.15";
        }
        env["VICTORY_PIPELINE_WAIT_MS"] = Opt.ShaderWait.Read(settings);
        if (Opt.Priority.Read(settings) == "normal") env["VICTORY_PROCESS_PRIORITY"] = "normal";
        string cores = Opt.FastCores.Read(settings);
        if (cores != "2") env["VICTORY_FAST_CORES"] = cores;
        if (Opt.Eco.Read(settings) == "1") env["VICTORY_EFFICIENCY_MODE"] = "1";
        string textures = Opt.TextureMemory.Read(settings);
        if (textures != "auto") env["VICTORY_TEXTURE_BUDGET_MB"] = textures;
        string pads = Opt.Pads.Read(settings);
        if (pads == "separate") env["VICTORY_ONE_PAD"] = "0";
        else if (pads == "keyboard") env["VICTORY_NO_PADS"] = "1";
        if (!env.ContainsKey("VICTORY_LOG")) env["VICTORY_LOG"] = Opt.Log.Read(settings);
    }

    static bool IsDigits(string s)
    {
        foreach (char c in s) if (c < '0' || c > '9') return false;
        return true;
    }

    // The settings measured to run best (see ENHANCEMENTS.md).
    static readonly string[][] Tuning = {
        new[] { "VICTORY_PORT_CONSTANTS", "1" }, new[] { "VICTORY_PORT_JOURNAL", "1" }, new[] { "VICTORY_PORT_CBV", "1" },
        new[] { "VICTORY_PIPELINE_WAIT_MS", "150" }, new[] { "VICTORY_CARD_BUFFERS_MIN_KB", "256" }, new[] { "VICTORY_LAND_SKIP", "1" },
        new[] { "VICTORY_TEMPORAL_RENDERER", "6" }, new[] { "VICTORY_NO_SSR", "opaque" }, new[] { "VICTORY_AMBIENT", "constant:0.3" },
        new[] { "VICTORY_PIPELINE_BOOK", "1" }, new[] { "VICTORY_TEXTURE_NO_WAIT", "1" }, new[] { "VICTORY_RELAY", "2" },
        new[] { "VICTORY_WIDE_BACK", "1" }, new[] { "VICTORY_CARD_REHASH_RUNS", "1" }, new[] { "VICTORY_JOIN_COPIES", "1" },
        new[] { "VICTORY_INDIRECT_WINDOW", "1" }, new[] { "VICTORY_RELAY_COPY", "1" }, new[] { "VICTORY_CARD_STEPS", "2" },
        new[] { "VICTORY_INDIRECT_BATCH", "2" }, new[] { "VICTORY_MAP_THREADS", "1" }, new[] { "VICTORY_TITLE_PRIORITIES", "0" },
        new[] { "VICTORY_CARD_AWAKE", "1" }, new[] { "VICTORY_SHOW_AFTER", "1" }, new[] { "VICTORY_SKIP_PIPELINES", "none" },
        new[] { "VICTORY_THIN", "1" }, new[] { "VICTORY_JOIN_PARTS", "8" }, new[] { "VICTORY_UPLOAD_AHEAD", "1" },
    };

    void StopGame()
    {
        if (game == null) return;
        try { game.Kill(); } catch { }
        // And any other victory.exe of this folder (one the game started).
        foreach (var p in Process.GetProcessesByName("victory"))
        {
            try
            {
                if (string.Equals(p.MainModule.FileName, VictoryExe, StringComparison.OrdinalIgnoreCase)) p.Kill();
            }
            catch { }
        }
    }

    StreamWriter gameLog;

    /// victory.exe with these arguments, its output to be written by us.
    ProcessStartInfo ToLog(string arguments)
    {
        return new ProcessStartInfo(VictoryExe, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = here,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
    }

    /// Starts it and copies everything it prints into the log file, which others can read meanwhile.
    static Process StartToLog(ProcessStartInfo psi, string logPath, out StreamWriter log)
    {
        var w = new StreamWriter(new FileStream(logPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete),
                                 new UTF8Encoding(false)) { AutoFlush = true };
        DataReceivedEventHandler write = (s, e) =>
        {
            if (e.Data == null) return;
            lock (w) { try { w.WriteLine(e.Data); } catch { } }
        };
        Process p;
        try { p = Process.Start(psi); }
        catch { w.Dispose(); throw; }
        p.OutputDataReceived += write;
        p.ErrorDataReceived += write;
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        log = w;
        return p;
    }

    static void CloseLog(Process p, ref StreamWriter log)
    {
        if (log == null) return;
        try { p.WaitForExit(2000); } catch { }
        lock (log) { try { log.Dispose(); } catch { } }
        log = null;
    }

    void GameExited()
    {
        int code = 0;
        try { code = game.ExitCode; } catch { }
        CloseLog(game, ref gameLog);
        game = null;
        play.Text = "▶  " + Strings.T(K.Play);
        folder.Enabled = browse.Enabled = updateButton.Enabled = true;
        bool quick = (DateTime.Now - startedAt).TotalSeconds < 60;
        string why = StartError(code, quick);
        if (why == null && (code == 0 || code == 1)) SetStatus(Strings.T(K.Closed), Theme.Text);
        else SetStatus(Strings.T(K.Error), Theme.Bad);
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        if (why != null) { Dialog.Info(this, why); return; }
        Warm();
    }

    DateTime startedAt;

    /// Why the game did not start, said to the player (a closed game: null).
    /// victory.exe ends a failed start with "Error: ..." in its log and code 1;
    /// a crash before it writes anything leaves only its exit code.
    string StartError(int code, bool quick)
    {
        string error = null;
        try
        {
            if (File.Exists(LogPath))
            {
                string[] lines;
                using (var r = new StreamReader(new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
                    lines = r.ReadToEnd().Split('\n');
                for (int k = 0; k < lines.Length; k++) lines[k] = lines[k].TrimEnd('\r');
                for (int i = lines.Length - 1; i >= Math.Max(0, lines.Length - 40); i--)
                    if (lines[i].StartsWith("Error:")) { error = lines[i].Substring(6).Trim(); break; }
            }
        }
        catch { }
        if (error != null && error.Contains("AVX2")) return Strings.T(K.NoAvx2);
        if (error != null) return string.Format(Strings.T(K.StartFailed), error);
        if (quick && code != 0 && code != 1)
            return string.Format(Strings.T(K.StartFailed), "victory.exe: 0x" + code.ToString("X8"));
        return null;
    }

    /// Prepares in the background what the last session used, so the next one is smoother.
    void Warm()
    {
        try
        {
            var psi = ToLog("warm --used");
            psi.EnvironmentVariables["VICTORY_CACHE_DIR"] = Path.Combine(here, "cache");
            psi.EnvironmentVariables["VICTORY_DATA_DIR"] = Path.Combine(here, "data");
            psi.EnvironmentVariables["VICTORY_GAME_DIR"] = folder.Text.Trim();
            psi.EnvironmentVariables["VICTORY_TEMPORAL_RENDERER"] = "6";
            StreamWriter log;
            var p = StartToLog(psi, Path.Combine(here, "logs", "warm.log"), out log);
            p.EnableRaisingEvents = true;
            p.Exited += delegate { CloseLog(p, ref log); };
        }
        catch { }
    }

    // ---- Updates ----------------------------------------------------------

    void CheckUpdates(bool manual)
    {
        if (manual) SetStatus("...", Theme.Muted);
        var t = new Thread(delegate ()
        {
            string tag = null, url = null, error = null;
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
                using (var wc = new WebClient())
                {
                    wc.Headers[HttpRequestHeader.UserAgent] = "VIctory-DarkByte-Launcher";
                    wc.Headers[HttpRequestHeader.Accept] = "application/vnd.github+json";
                    wc.Encoding = Encoding.UTF8;
                    string json = wc.DownloadString("https://api.github.com/repos/" + Repo + "/releases/latest");
                    var root = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(json);
                    tag = root["tag_name"] as string;
                    var assets = root["assets"] as object[];
                    if (assets != null)
                        foreach (object o in assets)
                        {
                            var a = (Dictionary<string, object>)o;
                            string name = a["name"] as string;
                            if (name != null && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                            {
                                url = a["browser_download_url"] as string;
                                break;
                            }
                        }
                }
            }
            catch (Exception e) { error = e.Message; }
            try { BeginInvoke((MethodInvoker)delegate { UpdateChecked(manual, tag, url, error); }); } catch { }
        }) { IsBackground = true };
        t.Start();
    }

    static Version Parse(string tag)
    {
        if (tag == null) return null;
        string s = tag.Trim().TrimStart('v', 'V');
        int dash = s.IndexOfAny(new[] { '-', '+', ' ' });
        if (dash > 0) s = s.Substring(0, dash);
        Version v;
        return System.Version.TryParse(s, out v) ? v : null;
    }

    void UpdateChecked(bool manual, string tag, string url, string error)
    {
        if (game == null && manual) SetStatus(Strings.T(K.Ready), Theme.Text);
        Version latest = Parse(tag), mine = Parse(Version);
        if (error != null || latest == null)
        {
            if (manual) Dialog.Info(this, string.Format(Strings.T(K.UpdateFailed), error ?? "no release"));
            return;
        }
        if (latest <= mine || url == null)
        {
            if (manual) Dialog.Info(this, Strings.T(K.Latest));
            return;
        }
        string question = string.Format(Strings.T(K.UpdateQuestion), tag.TrimStart('v', 'V'), Version);
        if (!Dialog.Ask(this, question, Strings.T(K.Update), Strings.T(K.Later))) return;
        if (game != null || Process.GetProcessesByName("victory").Length > 0) { Dialog.Info(this, Strings.T(K.CloseFirst)); return; }
        Download(url);
    }

    void Download(string url)
    {
        Directory.CreateDirectory(UpdateDir);
        string zip = Path.Combine(UpdateDir, "update.zip");
        play.Enabled = updateButton.Enabled = false;
        SetStatus(Strings.T(K.Downloading), Theme.Cyan);
        var wc = new WebClient();
        wc.Headers[HttpRequestHeader.UserAgent] = "VIctory-DarkByte-Launcher";
        wc.DownloadProgressChanged += (s, e) => SetStatus(Strings.T(K.Downloading) + "  " + e.ProgressPercentage + "%", Theme.Cyan);
        wc.DownloadFileCompleted += (s, e) =>
        {
            wc.Dispose();
            if (e.Error != null) { Failed(e.Error.Message); return; }
            try { Install(zip); }
            catch (Exception ex) { Failed(ex.Message); }
        };
        try { wc.DownloadFileAsync(new Uri(url), zip); }
        catch (Exception ex) { Failed(ex.Message); }
    }

    void Failed(string message)
    {
        play.Enabled = updateButton.Enabled = true;
        SetStatus(Strings.T(K.Ready), Theme.Text);
        Dialog.Info(this, string.Format(Strings.T(K.UpdateFailed), message));
    }

    /// Unpacks the release over this folder. The running launcher is renamed
    /// to .old (Windows allows that) and replaced; settings, cache, saves and
    /// logs are kept.
    void Install(string zip)
    {
        string unpack = Path.Combine(UpdateDir, "files");
        if (Directory.Exists(unpack)) Directory.Delete(unpack, true);
        ZipFile.ExtractToDirectory(zip, unpack);
        // The release may hold everything in one top folder.
        string from = unpack;
        if (!File.Exists(Path.Combine(from, "victory.exe")))
        {
            string[] found = Directory.GetFiles(unpack, "victory.exe", SearchOption.AllDirectories);
            if (found.Length == 0) throw new IOException("victory.exe is not in the update");
            from = Path.GetDirectoryName(found[0]);
        }
        string root = here.TrimEnd('\\');
        var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "settings.ini" };
        var keepDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "cache", "data", "logs" };
        foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
        {
            string rel = file.Substring(from.Length).TrimStart('\\');
            string top = rel.Contains("\\") ? rel.Substring(0, rel.IndexOf('\\')) : "";
            if (keep.Contains(rel) || keepDirs.Contains(top)) continue;
            string dest = Path.Combine(root, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(dest));
            try { File.Copy(file, dest, true); }
            catch (IOException)
            {
                // In use (this launcher): move it aside, then copy.
                string old = dest + ".old";
                if (File.Exists(old)) File.Delete(old);
                File.Move(dest, old);
                File.Copy(file, dest, true);
            }
            catch (UnauthorizedAccessException)
            {
                string old = dest + ".old";
                if (File.Exists(old)) File.Delete(old);
                File.Move(dest, old);
                File.Copy(file, dest, true);
            }
        }
        try
        {
            Directory.Delete(unpack, true);
            if (zip.StartsWith(UpdateDir, StringComparison.OrdinalIgnoreCase)) Directory.Delete(UpdateDir, true); // ours, not one given by hand
        }
        catch { }
        Process.Start(Application.ExecutablePath);
        Application.Exit();
    }

    // ---- Painting ---------------------------------------------------------

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        // Title bar.
        using (var logo = Theme.Logo(22)) g.DrawImage(logo, 16, 14);
        TextRenderer.DrawText(g, "VIctory DarkByte  ·  v" + Version, Theme.Ui(9, FontStyle.Bold), new Point(46, 16), Theme.Muted);

        // Hero: a big gradient word with a soft glow.
        using (var path = new GraphicsPath())
        {
            path.AddString("VICTORY", new FontFamily("Segoe UI"), (int)FontStyle.Bold, 64f, new PointF(28, 50), StringFormat.GenericTypographic);
            for (int i = 6; i >= 1; i--)
                using (var glow = new Pen(Color.FromArgb(10, Theme.Pink), i * 3f) { LineJoin = LineJoin.Round })
                    g.DrawPath(glow, path);
            var bounds = path.GetBounds();
            using (var br = new LinearGradientBrush(bounds, Theme.Pink, Theme.Cyan, 0f)) g.FillPath(br, path);
        }
        TextRenderer.DrawText(g, "D A R K B Y T E", Theme.Ui(11, FontStyle.Bold), new Point(332, 98), Theme.Cyan);
        TextRenderer.DrawText(g, "Xbox Series → PC", Theme.Ui(9, FontStyle.Regular), new Point(334, 122), Theme.Muted);

        // Animated neon line under the hero.
        var line = new Rectangle(36, 152, 448, 3);
        using (var br = new LinearGradientBrush(new RectangleF(36 - phase * 448 * 2, 0, 896, 3), Theme.Pink, Theme.Cyan, 0f))
        {
            var blend = new ColorBlend();
            blend.Colors = new Color[] { Theme.Pink, Theme.Cyan, Theme.Pink };
            blend.Positions = new float[] { 0f, 0.5f, 1f };
            br.InterpolationColors = blend;
            br.WrapMode = WrapMode.TileFlipX;
            g.FillRectangle(br, line);
        }

        // Options card.
        using (var path = Theme.Round(new RectangleF(512, 168, 340, 284), 14))
        {
            using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, path);
            using (var pen = new Pen(Theme.Line)) g.DrawPath(pen, path);
        }

        // Bottom separator.
        using (var pen = new Pen(Theme.Line)) g.DrawLine(pen, 36, 486, Width - 36, 486);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        anim.Stop();
        base.OnFormClosed(e);
    }
}

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        string here = AppDomain.CurrentDomain.BaseDirectory;
        // Leftovers of an update (the old launcher may still be exiting: retry a while).
        new Thread(delegate ()
        {
            for (int i = 0; i < 20; i++)
            {
                bool left = false;
                try
                {
                    // Not the whole tree: cache and data can hold many thousands of files.
                    var olds = new List<string>(Directory.GetFiles(here, "*.old"));
                    if (Directory.Exists(Path.Combine(here, "D3D12"))) olds.AddRange(Directory.GetFiles(Path.Combine(here, "D3D12"), "*.old"));
                    foreach (string old in olds)
                        try { File.Delete(old); } catch { left = true; }
                }
                catch { }
                if (!left) return;
                Thread.Sleep(500);
            }
        }) { IsBackground = true }.Start();

        // --write-icon <file.ico>: the drawn logo as a multi-size icon (build.cmd embeds it).
        if (args.Length > 1 && args[0] == "--write-icon")
        {
            WriteIcon(args[1]);
            return;
        }

        // --bench: what the estimator sees here (for calibrating RefCpu).
        if (args.Length > 0 && args[0] == "--bench")
        {
            Estimator.Measure();
            var sb = new StringBuilder();
            sb.AppendLine("cpu " + Estimator.Cpu.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
            sb.AppendLine("gpu " + Estimator.GpuName + " = " + Estimator.Gpu);
            sb.AppendLine("ram " + Estimator.RamGb.ToString("F1"));
            for (int p = 0; p < 4; p++) sb.AppendLine("preset " + p + ": " + Estimator.Fps(p) + " fps");
            File.WriteAllText(Path.Combine(here, "bench.txt"), sb.ToString());
            return;
        }

        if (args.Length > 0 && args[0] == "--check-strings")
        {
            var sb = new StringBuilder();
            foreach (var l in Strings.All)
                sb.AppendLine(l.Code + " " + l.Text.Length + (l.Text.Length == (int)K.Count ? " ok" : " WRONG"));
            File.WriteAllText(Path.Combine(here, "strings-check.txt"), sb.ToString());
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // --snapshot <dir> [lang]: draws the windows to PNGs (for the README), shows nothing.
        if (args.Length > 1 && args[0] == "--snapshot")
        {
            Strings.Use(args.Length > 2 ? args[2] : "en");
            Estimator.Measure();
            Snap(new LanguageForm("en"), Path.Combine(args[1], "language.png"));
            var s = new Settings(Path.Combine(Path.GetTempPath(), "darkbyte-snapshot.ini"));
            s.Set("game_dir", @"C:\Games\MyGame");
            Snap(new MainForm(s), Path.Combine(args[1], "main-" + Strings.Current.Code + ".png"));
            Snap(new MoreForm(s, Path.Combine(Path.GetTempPath(), "darkbyte-no-cache"), false), Path.Combine(args[1], "more-" + Strings.Current.Code + ".png"));
            return;
        }

        var settings = new Settings(Path.Combine(here, "settings.ini"));
        string lang = settings.Get("lang", null);
        if (lang == null || Strings.Find(lang) == null)
        {
            using (var f = new LanguageForm(null))
            {
                if (f.ShowDialog() != DialogResult.OK || f.Picked == null) return;
                lang = f.Picked;
            }
            settings.Set("lang", lang);
            settings.Save();
        }
        Strings.Use(lang);
        var main = new MainForm(settings);
        main.PlayNow = Array.IndexOf(args, "--play") >= 0;
        int zipArg = Array.IndexOf(args, "--install-zip");
        if (zipArg >= 0 && zipArg + 1 < args.Length) main.InstallZip = Path.GetFullPath(args[zipArg + 1]);
        Application.Run(main);
    }

    /// An .ico of PNG images (Windows Vista and later read those).
    static void WriteIcon(string path)
    {
        int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
        var images = new List<byte[]>();
        foreach (int s in sizes)
            using (var b = Theme.Logo(s))
            using (var ms = new MemoryStream())
            {
                b.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                images.Add(ms.ToArray());
            }
        using (var w = new BinaryWriter(File.Create(path)))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                w.Write((byte)0); w.Write((byte)0);
                w.Write((short)1); w.Write((short)32);
                w.Write(images[i].Length);
                w.Write(offset);
                offset += images[i].Length;
            }
            foreach (byte[] img in images) w.Write(img);
        }
    }

    static void Snap(Form f, string path)
    {
        f.StartPosition = FormStartPosition.Manual;
        f.Location = new Point(-5000, -5000);
        f.ShowInTaskbar = false;
        f.Show();
        Application.DoEvents();
        using (var b = new Bitmap(f.Width, f.Height))
        {
            f.DrawToBitmap(b, new Rectangle(0, 0, f.Width, f.Height));
            b.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
        f.Close();
    }
}
