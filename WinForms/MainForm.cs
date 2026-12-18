using System;
using System.Linq;
using System.Collections.Generic;
using FlowersVsMushrooms.Core;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using FlowersVsMushrooms.Persistence;
using FlowersVsMushrooms.AI;
namespace FlowersVsMushrooms.WinForms
{
using System.Threading.Tasks;
using System.Diagnostics;
public partial class MainForm : Form
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();
    [STAThread]
    static void Main(string[] args)
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        try
        {
            Application.Run(new MainForm(args.Length > 0 && args[0] == "--capture"));
        }
        catch (Exception e)
        {
            MessageBox.Show("Не удалось запустить игру. Проверьте комплектность папки. " + e.Message);
        }
    }
    readonly SpriteRenderer art = new SpriteRenderer();
    readonly BoardRenderer board = new BoardRenderer();
    readonly AudioManager audio = new AudioManager();
    readonly Storage store, examples = new Storage(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Examples"));
    GameSettings opt;
    History history;
    Profiles profiles;
    GameRules rules;
    GameEngine engine;
    GameState S
    {
        get {
            return engine.State;
        }
    }
    Unit selected;
    List<int> changed = new List<int>();
    string page = "menu", back = "menu", message = "", input = "";
    bool tutorial, busy;
    int profile;
    double now, last, entered, noticeUntil, moved = -5;
    Stopwatch clock = Stopwatch.StartNew();
    System.Threading.CancellationTokenSource pending;
    Timer timer = new Timer { Interval = 16 };
    Graphics g;
    Point mouse;
    float scale, dx, dy;
    List<Tuple<Rectangle, Action>> buttons = new List<Tuple<Rectangle, Action>>();
    Dictionary<int, Font> fonts = new Dictionary<int, Font>();
    Dictionary<Rectangle, double> hover = new Dictionary<Rectangle, double>();
    static readonly Color Gold = Color.FromArgb(255, 215, 119), Cream = Color.FromArgb(255, 249, 220);
    static readonly string[] levels = { "Лёгкий", "Средний", "Сложный" },
                             modes = { "Стандартная", "Случайная", "Ручная" };
    public MainForm(bool shots)
    {

        store = new Storage(shots ? Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())
                                  : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                 "FlowersVsMushrooms"));
        opt = store.Read<GameSettings>("settings") ?? new GameSettings();
        history = store.Read<History>("history") ?? new History();
        profiles = store.Read<Profiles>("filters") ?? new Profiles();
        Text = "Цветы против грибов";
        DoubleBuffered = true;
        ResizeRedraw = true;
        KeyPreview = true;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(880, 540);
        ClientSize = new Size(1280, 720);
        if (!opt.Introduced && !shots)
            page = "welcome";
        MouseMove += (o, e) =>
        {
            mouse = Virtual(e.Location);
            Cursor = buttons.Any(b => b.Item1.Contains(mouse)) ? Cursors.Hand : Cursors.Default;
        };
        MouseDown += (o, e) =>
        {
            if (e.Button != MouseButtons.Left)
                return;
            Point p = Virtual(e.Location);
            var b = buttons.LastOrDefault(v => v.Item1.Contains(p));
            if (b != null)
            {
                audio.Play("click", opt);
                b.Item2();
            }
            else if (page == "game" || page == "place")
                ClickCell(board.Cell(p.X, p.Y));
            Invalidate();
        };
        KeyPress += (o, e) =>
        {
            if (page == "name")
            {
                if (e.KeyChar == '\b' && input.Length > 0)
                    input = input.Substring(0, input.Length - 1);
                else if (e.KeyChar == '\r')
                    SaveFilter();
                else if (!char.IsControl(e.KeyChar) && input.Length < 18)
                    input += e.KeyChar;
            }
        };
        KeyDown += (o, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Escape();
        };
        Shown += (o, e) =>
        {
            WindowMode();
            if (shots)
                CaptureAll();
            else
            {
                audio.Music(false, opt);
                timer.Start();
            }
        };
        timer.Tick += (o, e) => TickGame();
        FormClosed += (o, e) =>
        {
            timer.Stop();
            if (pending != null)
                pending.Cancel();
            audio.Dispose();
            board.Dispose();
            art.Dispose();
            if (scenery != null)
                scenery.Dispose();
            if (grass != null)
                grass.Dispose();
            foreach (var f in fonts.Values)
                f.Dispose();
            timer.Dispose();
        };
    }
    void WindowMode()
    {
        WindowState = FormWindowState.Normal;
        FormBorderStyle = opt.Full ? FormBorderStyle.None : FormBorderStyle.Sizable;
        if (opt.Full)
            WindowState = FormWindowState.Maximized;
        else
        {
            var a = Screen.FromControl(this).WorkingArea;
            int w = Math.Min(1440, Math.Min(a.Width - 24, (a.Height - 54) * 16 / 9));
            ClientSize = new Size(w, w * 9 / 16);
            CenterToScreen();
        }
    }
    void Notice(string text)
    {
        message = text;
        noticeUntil = now + 3;
    }
    void Guard(Action action)
    {
        try
        {
            action();
        }
        catch (Exception)
        {
            Notice("Ошибка записи. Проверьте доступ и место на диске.");
        }
    }
    void SaveOptions()
    {
        Guard(() => store.Write("settings", opt));
    }
    void Navigate(string target)
    {
        if (pending != null)
        {
            pending.Cancel();
            pending.Dispose();
            pending = null;
        }
        busy = false;
        if (engine != null)
            engine.Pause(target != "game");
        if ((page == "game") != (target == "game"))
            audio.Music(target == "game", opt);
        slots.Clear();
        page = target;
        entered = now;
        last = clock.Elapsed.TotalSeconds;
        buttons.Clear();
        hover.Clear();
        Invalidate();
    }
    void Open(string target)
    {
        back = page;
        Navigate(target);
    }
    void Escape()
    {
        switch (page)
        {
        case "menu":
            return;
        case "game":
            Navigate(tutorial ? "menu" : "pause");
            return;
        case "pause":
            Navigate("game");
            return;
        case "filters":
            Navigate("settings");
            return;
        case "name":
            Navigate("filters");
            return;
        case "place":
            Navigate("config");
            return;
        case "team":
        case "result":
        case "welcome":
            Navigate("menu");
            return;
        case "config":
            Navigate("team");
            return;
        case "demos":
            Navigate("load");
            return;
        case "restart":
            Navigate("pause");
            return;
        case "ending":
            return;
        default:
            Navigate(back);
            return;
        }
    }
    void Attach(GameState state)
    {
        engine = new GameEngine(state);
        engine.Moved += OnMove;
        selected = null;
        changed.Clear();
        moved = -5;
        tutorial = false;
    }
    void LoadGame(Storage source, string key)
    {
        var state = source.Read<GameState>(key);
        if (state == null)
        {
            Notice("Сохранение отсутствует или повреждено");
            return;
        }
        Attach(state);
        engine.CheckPass();
        Navigate(S.Outcome == Result.Playing ? "game" : "result");
    }
    void OnMove(List<int> ids)
    {
        selected = null;
        moved = now;
        changed = ids;
        audio.Play(ids.Count > 0 ? "change" : "step", opt);
        if (tutorial)
        {
            Navigate("rules");
            back = "menu";
            return;
        }
        Guard(() => store.Write("auto", S));
        if (S.Outcome != Result.Playing)
        {
            if (S.Captured > 0)
                audio.Play("flag", opt);
            history.Add(S);
            Guard(() => store.Write("history", history));
            Navigate("ending");
        }
    }
    async void Think()
    {
        var current = engine;
        int rev = current.Revision;
        pending = new System.Threading.CancellationTokenSource();
        var token = pending.Token;
        busy = true;
        var copy = S.Branch();
        IComputerPlayer ai = new IComputerPlayer[] { new EasyAI(), new MediumAI(), new HardAI() }[S.Rules.Level];
        try
        {
            Move answer = await Task.Run(() => ai.Choose(copy, token), token);
            // После смены экрана прежний расчёт уже не относится к этой позиции.
            if (!token.IsCancellationRequested && engine == current && page == "game")
                current.Play(answer, rev);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                busy = false;
                pending.Dispose();
                pending = null;
            }
        }
    }
    void TickGame()
    {
        now = clock.Elapsed.TotalSeconds;
        if (page == "game")
        {
            S.Seconds += Math.Max(0, now - last);
            if (!busy && S.Turn != S.Rules.Human && now - Math.Max(moved, entered) > .85)
                Think();
        }
        if (page == "ending" && now - entered > 1.3)
        {
            audio.Play(Won() ? "win" : "loss", opt);
            Navigate("result");
        }
        timer.Interval = page == "game" && now - moved < .9 || page == "ending" ? 16 : 40;
        last = now;
        Invalidate();
    }
    bool Won()
    {
        return (int)S.Outcome == (int)S.Rules.Human + 1;
    }
    void ClickCell(Position p)
    {
        Board b = S.Field;
        if (!b.Inside(p) || S.Outcome != Result.Playing)
            return;
        bool placing = page == "place";
        if (!placing && (engine.Paused || S.Turn != S.Rules.Human || now - moved < .3))
            return;
        Unit u = b.Units.FirstOrDefault(v => v.At.Equals(p));
        if (u != null)
        {
            if (u.Side == S.Rules.Human || !placing)
                selected = u;
            return;
        }
        if (placing)
        {
            if (!PlacementService.Zone(p, b.Size, S.Rules.Human) || !b.Free(p))
            {
                Notice("Выберите свободную клетку своей зоны");
                return;
            }
            if (selected != null)
                selected.At = p;
            else if (b.Units.Count < 2 * S.Rules.Count)
                b.Units.Add(
                    Unit.Create(S.Rules.Human,
                                Enumerable.Range(0, 2 * S.Rules.Count).First(id => !b.Units.Any(v => v.Id == id)), p));
            selected = null;
            return;
        }
        if (selected != null && selected.Side == S.Turn && !engine.Play(new Move(selected, p), engine.Revision))
            Notice("Нужна свободная клетка по прямой");
    }
    Point Virtual(Point p)
    {
        return new Point((int)((p.X - dx) / scale), (int)((p.Y - dy) / scale));
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        g = e.Graphics;
        g.Clear(Color.FromArgb(13, 34, 27));
        scale = Math.Max(.01f, Math.Min(ClientSize.Width / 1440f, ClientSize.Height / 810f));
        dx = (ClientSize.Width - 1440 * scale) / 2;
        dy = (ClientSize.Height - 810 * scale) / 2;
        g.TranslateTransform(dx, dy);
        g.ScaleTransform(scale, scale);
        g.SetClip(new Rectangle(0, 0, 1440, 810));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        buttons.Clear();
        Layer(ref scenery, art.Forest, 0, 0, 1440, 810);
        if (opt.View.Effects && opt.Animation)
            for (int i = 1; i < 45; i++)
                g.FillEllipse(Brushes.LightGoldenrodYellow, (float)(i * 151 % 1440 + 13 * Math.Sin(now + i)),
                              (float)((8100 + i * 97 - now * 10 % 810) % 810), 3 + i % 3, 3 + i % 3);
        if (page == "game" || page == "place" || page == "ending" || page == "pause")
            DrawGame();
        if (page != "game" && page != "place" && page != "ending")
            Screens();
        if (now < noticeUntil)
        {
            Panel(320, 738, 800, 58);
            Label(message, 320, 738, 800, 58, 21);
        }
    }
    void Label(string text, int x, int y, int w, int h, int size, bool gold = false)
    {
        if (!fonts.ContainsKey(size))
            fonts[size] = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
        using (var brush = new SolidBrush(gold ? Gold : Cream)) using (
            var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center,
                                         Trimming = StringTrimming.EllipsisCharacter })
            g.DrawString(text, fonts[size], brush, new RectangleF(x, y, w, h), fmt);
    }
    void Panel(int x, int y, int w, int h, int tone = 0)
    {
        using (var path = new GraphicsPath())
        {
            int d = Math.Min(32, h - 1);
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            using (var fill = new LinearGradientBrush(
                       new Rectangle(x, y, w, h),
                       tone == 0   ? Color.FromArgb(245, 29, 65, 52)
                       : tone == 1 ? Color.FromArgb(161, 99, 48)
                                   : Color.FromArgb(94, 149, 67),
                       tone == 0   ? Color.FromArgb(249, 11, 39, 35)
                       : tone == 1 ? Color.FromArgb(90, 45, 24)
                                   : Color.FromArgb(35, 91, 53),
                       90)) using (var outline =
                                       new Pen(Color.FromArgb(56, 29, 16),
                                               7)) using (var rim = new Pen(tone == 2 ? Color.LemonChiffon
                                                                                      : Color.FromArgb(215, 173, 92),
                                                                            2))
            {
                g.DrawPath(outline, path);
                g.FillPath(fill, path);
                g.DrawPath(rim, path);
            }
        }
    }
    void Btn(string text, int x, int y, int w, Action action, bool active = false, int h = 49, int size = 21)
    {
        var r = new Rectangle(x, y, w, h);
        buttons.Add(Tuple.Create(r, action));
        if (r.Contains(mouse))
            hover[r] = now;
        double fade = hover.ContainsKey(r) ? Math.Max(0, 1 - (now - hover[r]) * 5) : 0;
        int j = opt.Animation ? (int)(3 * fade) : 0;
        Panel(x - j, y - j, w + 2 * j, h + 2 * j, active || fade > .5 ? 2 : 1);
        Label(text, x, y, w, h, size);
    }
    void Sprite(int i, float x, float y, float d)
    {
        g.DrawImage(art.Images[i], x, y, d, d);
    }
}
}
