// Paper Pocket installer. Built by build.py with the .NET Framework compiler (C# 5)
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO; using System.IO.Compression;
using System.Reflection; using System.Security.Cryptography; using System.Text; using System.Text.RegularExpressions; using System.Threading; using System.Windows.Forms;
[assembly: AssemblyTitle("Paper Pocket: skin for Pocket")][assembly: AssemblyVersion("15.0.0.0")]

class UserError : Exception { public UserError(string m) : base(m) { } }

static class Core
{
    const string OUR = "particles/heroes/paperpocket", HERO = "models/heroes_wip/pocket";
    static readonly Encoding L1 = Encoding.GetEncoding(28591);   // keeps every byte of the file as it is

    public static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    public static bool IsGame(string d) { return !string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, @"game\citadel\gameinfo.gi")); }

    public static string FindGame()
    {
        var steam = new List<string>();
        foreach (var k in new[] { @"HKEY_CURRENT_USER\Software\Valve\Steam|SteamPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam|InstallPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam|InstallPath" })
        { var p = k.Split('|'); var v = Microsoft.Win32.Registry.GetValue(p[0], p[1], null) as string; if (!string.IsNullOrEmpty(v)) steam.Add(v.Replace('/', '\\')); }
        var libs = new List<string>(steam);
        foreach (var s in steam)
        {
            var f = Path.Combine(s, @"steamapps\libraryfolders.vdf");
            try { if (File.Exists(f)) foreach (Match m in Regex.Matches(File.ReadAllText(f), "\"path\"\\s+\"([^\"]+)\"")) libs.Add(m.Groups[1].Value.Replace(@"\\", @"\")); } catch (IOException) { }
        }
        foreach (var l in libs)
        {
            string name = "Deadlock"; var acf = Path.Combine(l, @"steamapps\appmanifest_1422450.acf");
            try { if (File.Exists(acf)) { var m = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s+\"([^\"]+)\""); if (m.Success) name = m.Groups[1].Value; } } catch (IOException) { }
            var d = Path.Combine(l, @"steamapps\common\" + name); if (IsGame(d)) return d;
        }
        return "";
    }

    static bool Running(string dir)
    {
        foreach (var p in Process.GetProcessesByName("deadlock"))
        {
            string path; try { path = p.MainModule.FileName; } catch (Exception) { return true; }
            if (path.StartsWith(Path.GetFullPath(dir).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    // only the file list at the head of the package is read
    static string Tree(string vpk)
    {
        try
        {
            using (var f = new FileStream(vpk, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) using (var r = new BinaryReader(f))
            {
                if (f.Length < 12 || r.ReadUInt32() != 0x55aa1234) return "";
                uint ver = r.ReadUInt32(); uint size = r.ReadUInt32(); if (ver == 2) f.Position = 28;
                return L1.GetString(r.ReadBytes((int)Math.Min(size, 64u << 20)));
            }
        }
        catch (IOException) { return ""; } catch (UnauthorizedAccessException) { return ""; }
    }
    static string Addons(string dir) { return Path.Combine(dir, @"game\citadel\addons"); }
    static List<string> Find(string addons, string what, string not)
    {
        var o = new List<string>(); if (!Directory.Exists(addons)) return o;
        foreach (var f in Directory.GetFiles(addons, "pak*_dir.vpk"))
        {
            if (!Regex.IsMatch(Path.GetFileName(f), @"^pak\d\d_dir\.vpk$", RegexOptions.IgnoreCase)) continue;
            var t = Tree(f); if (t.Contains(what) && (not == null || !t.Contains(not))) o.Add(f);
        }
        o.Sort(StringComparer.OrdinalIgnoreCase); return o;
    }
    static void Check(string dir)
    {
        if (!IsGame(dir)) throw new UserError("Это не папка Deadlock. Нужна папка, внутри которой лежит game\\citadel.");
        if (Running(dir)) throw new UserError("Deadlock сейчас запущен. Закрой игру и нажми ещё раз.");
    }

    // null = mods are on already
    public static string Patch(string s)
    {
        var sp = Regex.Match(s, @"(?m)^[ \t]*""?SearchPaths""?[ \t]*(//[^\r\n]*)?\r?\n\s*\{");
        int end = sp.Success ? s.IndexOf('}', sp.Index + sp.Length) : -1;
        if (end < 0) throw new UserError("Не узнаю файл gameinfo.gi: видимо, игра обновилась. Файл не тронут, скин не поставлен.");
        int a = sp.Index + sp.Length; string b = s.Substring(a, end - a);
        if (Regex.IsMatch(b, @"(?mi)^[ \t]*Game[ \t]+""?citadel/addons/?""?[ \t]*(//[^\r\n]*)?\r?$")) return null;
        var g = Regex.Match(b, @"(?mi)^([ \t]*)Game([ \t]+)""?citadel""?[ \t]*(//[^\r\n]*)?(\r?\n)");
        if (!g.Success) throw new UserError("Не нашёл в gameinfo.gi строку Game citadel: видимо, игра обновилась. Файл не тронут, скин не поставлен.");
        string i = g.Groups[1].Value, w = g.Groups[2].Value, nl = g.Groups[4].Value;
        bool rw = Regex.IsMatch(b, @"(?mi)^[ \t]*(Mod|Write)[ \t]");
        string add = i + "Game" + w + "citadel/addons" + nl; if (!rw) add += i + "Mod" + w + "citadel" + nl + i + "Write" + w + "citadel" + nl;
        string n = b.Insert(g.Index, add);
        if (!rw) { var c = Regex.Match(n, @"(?mi)^([ \t]*)Game([ \t]+)""?core""?[ \t]*(//[^\r\n]*)?\r?\n"); if (c.Success) n = n.Insert(c.Index, i + "Mod" + w + "core" + nl + i + "Write" + w + "core" + nl); }
        return s.Substring(0, a) + n + s.Substring(end);
    }

    public static string Install(string dir, Action<int> progress)
    {
        Check(dir);
        string cit = Path.Combine(dir, @"game\citadel"), addons = Addons(dir), gi = Path.Combine(cit, "gameinfo.gi");
        string text = L1.GetString(File.ReadAllBytes(gi)), patched = Patch(text);   // fails before anything is written
        Directory.CreateDirectory(addons);
        var ours = Find(addons, OUR, null); string target = ours.Count > 0 ? ours[0] : null;
        for (int n = 10; target == null && n < 109; n++) { var p = Path.Combine(addons, string.Format("pak{0:00}_dir.vpk", n < 100 ? n : n - 99)); if (!File.Exists(p)) target = p; }
        if (target == null) throw new UserError("В папке addons заняты все номера от 01 до 99. Убери лишние моды.");

        string tmp = Path.Combine(addons, "paperpocket_install.tmp"), want; long total;
        using (var r = new StreamReader(Res("info"))) { want = r.ReadLine(); total = long.Parse(r.ReadLine()); }
        long free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(addons))).AvailableFreeSpace;
        if (free < total + (20L << 20)) throw new UserError("Мало места на диске: нужно около " + ((total >> 20) + 20) + " МБ.");
        try
        {
            using (var sha = SHA256.Create())
            {
                using (var src = new GZipStream(Res("skin"), CompressionMode.Decompress)) using (var dst = File.Create(tmp))
                {
                    var buf = new byte[1 << 20]; long done = 0; int k;
                    while ((k = src.Read(buf, 0, buf.Length)) > 0) { dst.Write(buf, 0, k); sha.TransformBlock(buf, 0, k, null, 0); done += k; progress((int)(done * 100 / total)); }
                }
                sha.TransformFinalBlock(new byte[0], 0, 0);
                if (BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant() != want) throw new UserError("Файл установщика повреждён. Скачай его заново.");
            }
            if (File.Exists(target)) File.Replace(tmp, target, null); else File.Move(tmp, target);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }

        var msg = new StringBuilder("Готово! Скин установлен: " + Path.GetFileName(target) + "\r\n");
        if (patched != null)
        {
            File.Copy(gi, gi + ".paperpocket.bak", true);
            File.WriteAllBytes(gi + ".new", L1.GetBytes(patched)); File.Replace(gi + ".new", gi, null);
            msg.Append("Моды включены, копия старого файла: gameinfo.gi.paperpocket.bak\r\n");
        }
        else msg.Append("Моды уже были включены.\r\n");
        var other = Find(addons, HERO, OUR);
        if (ours.Count > 1) msg.Append("Есть ещё копии этого скина. Нажми «Удалить скин», потом «Установить».\r\n");
        if (other.Count > 0) { msg.Append("Внимание: есть другой мод на Покета, он может мешать: "); foreach (var o in other) msg.Append(Path.GetFileName(o) + " "); msg.Append("\r\n"); }
        return msg.ToString() + "Запускай игру и выбирай Покета (Pocket).";
    }

    public static string Uninstall(string dir)
    {
        Check(dir); var ours = Find(Addons(dir), OUR, null);
        if (ours.Count == 0) return "Скин не найден, удалять нечего.";
        foreach (var f in ours) File.Delete(f);
        return "Скин удалён. Другие моды и настройки игры не тронуты.";
    }
    public static string Explain(Exception e)
    {
        if (e is UserError) return e.Message;
        if (e is UnauthorizedAccessException) return "Windows не даёт записать в папку игры. Запусти установщик правой кнопкой: «Запуск от имени администратора».\r\n" + e.Message;
        if (e is InvalidDataException) return "Файл установщика повреждён. Скачай его заново.";
        return "Не получилось: " + e.Message;
    }
}

class Win : Form
{
    readonly TextBox path = new TextBox(); readonly Label log = new Label(); readonly ProgressBar bar = new ProgressBar(); readonly Button go = new Button(), del = new Button(), pick = new Button(); bool busy;
    static readonly Color BG = Color.FromArgb(20, 17, 25), PANEL = Color.FromArgb(34, 29, 41), FG = Color.FromArgb(240, 232, 224);
    Button Style(Button b, string t, int x, int y, int w, int h, Color c) { b.Text = t; b.SetBounds(x, y, w, h); b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.BackColor = c; b.ForeColor = FG; b.Cursor = Cursors.Hand; Controls.Add(b); return b; }
    public Win()
    {
        AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Бумажный Покет: установка"; ClientSize = new Size(700, 400); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen; BackColor = BG; ForeColor = FG; Font = new Font("Segoe UI", 10f);
        Icon = new Icon(Core.Res("icon"));
        Controls.Add(new PictureBox { Image = Image.FromStream(Core.Res("art")), SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(0, 0, 230, 400) });
        Controls.Add(new Label { Text = "Бумажный Покет", Font = new Font("Segoe UI Semibold", 20f), Bounds = new Rectangle(250, 18, 440, 42) });
        Controls.Add(new Label { Text = "Скин на Покета для Deadlock, версия 15", ForeColor = Color.FromArgb(190, 178, 172), Bounds = new Rectangle(253, 60, 430, 24) });
        Controls.Add(new Label { Text = "Папка игры", Bounds = new Rectangle(253, 100, 300, 22) });
        path.SetBounds(255, 124, 325, 26); path.BackColor = PANEL; path.ForeColor = FG; path.BorderStyle = BorderStyle.FixedSingle; Controls.Add(path);
        Style(pick, "Обзор", 590, 123, 90, 27, PANEL).Click += delegate { using (var d = new FolderBrowserDialog { Description = "Выбери папку Deadlock", SelectedPath = path.Text }) if (d.ShowDialog(this) == DialogResult.OK) path.Text = d.SelectedPath; };
        Style(go, "Установить", 255, 168, 270, 44, Color.FromArgb(176, 34, 36)).Click += delegate { Run(p => Core.Install(p, v => BeginInvoke((Action)(() => bar.Value = Math.Min(100, v))))); };
        Style(del, "Удалить скин", 535, 168, 145, 44, PANEL).Click += delegate { Run(Core.Uninstall); };
        bar.SetBounds(255, 224, 425, 8); Controls.Add(bar);
        log.SetBounds(253, 244, 430, 146); Controls.Add(log); AcceptButton = go;
        path.Text = Core.FindGame();
        log.Text = path.Text != "" ? "Игра найдена. Закрой Deadlock и жми «Установить»." : "Не нашёл Deadlock сам. Нажми «Обзор» и укажи папку игры.";
        FormClosing += (s, e) => { if (busy) e.Cancel = true; };
    }
    void Run(Func<string, string> job)
    {
        string p = path.Text.Trim(); busy = true; bar.Value = 0; go.Enabled = del.Enabled = pick.Enabled = path.Enabled = false; log.Text = "Работаю…";
        new Thread(() => { string r; bool ok = true; try { r = job(p); } catch (Exception e) { r = Core.Explain(e); ok = false; }
            BeginInvoke((Action)(() => { log.Text = r; if (!ok) bar.Value = 0; busy = false; go.Enabled = del.Enabled = pick.Enabled = path.Enabled = true; })); }) { IsBackground = true }.Start();
    }
}

static class Program
{
    [STAThread] static int Main(string[] a)
    {
        // quiet mode: --install <dir> | --uninstall <dir> | --find , answer goes to the file in the last argument
        if (a.Length >= 2 && a[0].StartsWith("--"))
        {
            string r; int c = 0;
            try { r = a[0] == "--install" ? Core.Install(a[1], v => { }) : a[0] == "--uninstall" ? Core.Uninstall(a[1]) : Core.FindGame(); } catch (Exception e) { r = Core.Explain(e); c = 1; }
            File.WriteAllText(a[a.Length - 1], r, Encoding.UTF8); return c;
        }
        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Win()); return 0;
    }
}
