// Nobunaga's Ambition: Ranseiki with Power Up Kit (Steam 628120), English. One source, two programs (csc of the .NET Framework):
//   full setup (tools/build_installer.py): carries the finished English files. Not for sharing.
//   public patch (/define:PUBLIC, public/build_public.py): carries only the differences (.delta, see Formats.cs); the English files are made from the player's own copy of the game.
// Window: double click. Command line: --check|--install|--install-fullscreen "<game folder>" (writes installer.log next to the exe; exit code 0 = fine).
// No backup: Steam's "Verify integrity of game files" brings the Japanese files back; the added files (Old = "-") stay behind then and can be deleted.
// By default the game runs in a window (cnc-ddraw, Alt+Enter: full screen); without that option it uses its own full screen, which goes wrong with several monitors, also in the original.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO; using System.IO.Compression;
using System.Linq; using System.Reflection; using System.Security.Cryptography; using System.Text; using System.Text.RegularExpressions; using System.Threading; using System.Threading.Tasks; using System.Windows.Forms; using Microsoft.Win32;
#if PUBLIC
[assembly: AssemblyTitle("Nobunaga's Ambition: Ranseiki - unofficial English patch")]
#else
[assembly: AssemblyTitle("Nobunaga's Ambition: Ranseiki - English translation")]
#endif
[assembly: AssemblyVersion("1.2.0.0")]

class Stop : Exception { public Stop(string m) : base(m) { } }
class Item { public string Path, Old, New, Kind, Src, SrcHash, Delta; public long Size; public bool Win, Keep; }   // Old = "-": not in the original game; New = "=": must be unchanged; Win: only for playing in a window; Keep: settings, the player may change them

class Engine {
    public const string EXE = "Nobunaga9WPK.exe", VERIFY = "Steam > right-click the game > Properties > Installed Files > \"Verify integrity of game files\"";
    public Action<string> Log = s => { }; public Action<int> Progress = p => { };
    public List<Item> Files = new List<Item>(), Must = new List<Item>(), Ups = new List<Item>(); public string Version = "";
    static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    public Engine() {
        using (var r = new StreamReader(Res("manifest.txt"), Encoding.UTF8)) { string l; Version = r.ReadLine();
            while ((l = r.ReadLine()) != null) { var c = l.Split('\t'); if (c.Length < 5) continue; var i = new Item { Old = c[0], New = c[1], Size = long.Parse(c[2]), Win = c[3].Contains("w"), Keep = c[3].Contains("k"), Path = c[4] };
                if (c.Length > 7) { i.Kind = c[5]; i.Src = c[6]; i.SrcHash = c[7]; i.Delta = i.Path + ".delta"; } if (c[3].Contains("u")) { i.Delta = "update/" + i.Old.Substring(0, 12) + "/" + i.Delta; Ups.Add(i); } else (i.New == "=" ? Must : Files).Add(i); } }
    }
    static string Hex(byte[] b) { return BitConverter.ToString(b).Replace("-", "").ToLower(); }
    public static string Hash(string f) { if (!File.Exists(f)) return "-"; using (var s = SHA256.Create()) using (var i = File.OpenRead(f)) return Hex(s.ComputeHash(i)); }
    static string Hash(byte[] b) { using (var s = SHA256.Create()) return Hex(s.ComputeHash(b)); }
    static string P(string d, string rel) { return Path.Combine(d, rel.Replace('/', '\\')); }

    public static string FindGame() {
        var libs = new List<string>();
        foreach (var k in new[] { @"HKEY_CURRENT_USER\Software\Valve\Steam|SteamPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam|InstallPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam|InstallPath" }) {
            var c = k.Split('|'); var v = Registry.GetValue(c[0], c[1], null) as string; if (!string.IsNullOrEmpty(v)) libs.Add(v.Replace('/', '\\')); }
        foreach (var s in libs.ToArray()) { var f = Path.Combine(s, @"steamapps\libraryfolders.vdf"); if (!File.Exists(f)) continue;
            foreach (Match m in Regex.Matches(File.ReadAllText(f), "\"path\"\\s+\"([^\"]+)\"")) libs.Add(m.Groups[1].Value.Replace(@"\\", @"\")); }
        foreach (var s in libs) { var a = Path.Combine(s, @"steamapps\appmanifest_628120.acf"); if (!File.Exists(a)) continue;
            var m = Regex.Match(File.ReadAllText(a), "\"installdir\"\\s+\"([^\"]+)\""); if (!m.Success) continue;
            var g = Path.Combine(s, @"steamapps\common", m.Groups[1].Value); if (File.Exists(Path.Combine(g, EXE))) return g; }
        return "";
    }
    void Basics(string g) {
        if (string.IsNullOrEmpty(g) || !File.Exists(P(g, EXE))) throw new Stop(EXE + " is not in this folder. Please choose the game's folder.");
        foreach (var n in new[] { "Nobunaga9WPK", "Nobunaga9WPK_Launcher" }) foreach (var p in Process.GetProcessesByName(n)) {
            string f = null; try { f = p.MainModule.FileName; } catch (Exception) { }
            if (f == null || string.Equals(Path.GetFullPath(Path.GetDirectoryName(f)), Path.GetFullPath(g).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) throw new Stop("The game or its launcher is running. Please close it first."); }
    }
    // state of every file: J original Japanese, E this English version, U an older English version the public patch can update (Ups: Old = its checksum), X anything else (missing ...)
    public Dictionary<Item, char> Scan(string g) {
        var r = new Dictionary<Item, char>(); int n = 0;
        foreach (var i in Files) { var h = Hash(P(g, i.Path)); r[i] = h == i.New || i.Keep && h != "-" ? 'E' : h == i.Old ? 'J' : Ups.Any(u => u.Path == i.Path && u.Old == h) ? 'U' : 'X'; Progress(++n * 100 / Files.Count); }
        return r;
    }
    public bool English(string g) { return Files.Any(i => i.Old != "-" && Hash(P(g, i.Path)) == i.New); }
    public bool HasWindow(string g) { return Files.Any(i => i.Win && !i.Keep && Hash(P(g, i.Path)) == i.New); }
    public string Check(string g) {
        Basics(g); foreach (var i in Must) if (Hash(P(g, i.Path)) != i.Old) throw new Stop(i.Path + " is a different version from the one this translation was made for. Nothing was changed.");
        var s = Scan(g); var main = Files.Where(i => !i.Win).ToList(); int e = main.Count(i => s[i] == 'E'), j = main.Count(i => s[i] == 'J'); bool w = Files.Any(i => i.Win && s[i] == 'E');
        int up = main.Count(i => s[i] == 'U'); return (e == main.Count ? "English translation is installed" : up > 0 && e + up == main.Count ? "An older version of the English translation is installed" : j == main.Count ? "Original Japanese game" : e + " of " + main.Count + " files are English, " + j + " Japanese, " + (main.Count - e - j) + " other") + (w ? ", played in a window." : ".");
    }
    static void Free(string f) { if (File.Exists(f)) { File.SetAttributes(f, FileAttributes.Normal); using (File.Open(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } } }    // throws if in use
    static void Del(string f) { if (File.Exists(f)) { File.SetAttributes(f, FileAttributes.Normal); File.Delete(f); } }
    static void Tidy(string g, string rel) { for (var d = Path.GetDirectoryName(P(g, rel)); d.Length > g.TrimEnd('\\').Length && Directory.Exists(d) && !Directory.EnumerateFileSystemEntries(d).Any(); d = Path.GetDirectoryName(d)) Directory.Delete(d); }
#if PUBLIC
    static byte[] Make(ZipArchive z, Item i, string g) {          // the English file, made from the original one and the differences
        byte[] d; lock (z) { var m = new MemoryStream(); using (var e = z.GetEntry(i.Delta).Open()) e.CopyTo(m); d = m.ToArray(); }
        var a = i.Src == "-" ? new byte[0] : File.ReadAllBytes(P(g, i.Src)); if (i.Src != "-" && Hash(a) != i.SrcHash) throw new Stop("Not the original file: " + i.Src);
        return Formats.Close(i.Kind, Formats.Apply(Formats.Open(i.Kind, a), d, (int)i.Size));
    }
#else
    static byte[] Make(ZipArchive z, Item i, string g) { lock (z) { var m = new MemoryStream(); using (var e = z.GetEntry(i.Path).Open()) e.CopyTo(m); return m.ToArray(); } }
#endif
    // new files stand ready as *.new~ and are checked before the first old one is touched
    public void Install(string g, bool window) {
        Log("Checking the game..."); Log(Check(g)); var s = Scan(g);
        var put = Files.Where(i => s[i] != 'E' && (window || !i.Win)).ToList(); var del = window ? new List<Item>() : Files.Where(i => i.Win && s[i] == 'E').ToList();
        var w = put.FirstOrDefault(i => i.Win && s[i] == 'X'); if (w != null) throw new Stop(w.Path + " is already there (another window tool?). Nothing was changed.\r\nRemove it first, or install without the window option.");
#if PUBLIC
        var x = put.Where(i => i.Old != "-" && s[i] == 'X').ToList(); if (x.Count > 0) throw new Stop(x.Count + " file(s) are neither original nor from this version of the patch, e.g. " + x[0].Path + ".\r\nThe patch needs the original game: " + VERIFY + ", then install again. Nothing was changed.");
        foreach (var i in put) if (s[i] != 'U' && i.Src != "-" && Hash(P(g, i.Src)) != i.SrcHash) throw new Stop("The original " + i.Src + " is needed. " + VERIFY + ", then install again. Nothing was changed.");
#endif
        if (put.Count == 0 && del.Count == 0) { OldBackup(g); Log("The translation is already installed."); return; }
        if (new DriveInfo(Path.GetPathRoot(Path.GetFullPath(g))).AvailableFreeSpace < 400000000) throw new Stop("Not enough free disk space (about 400 MB needed). Nothing was changed.");
        var old = put.Where(i => s[i] == 'U').ToDictionary(i => i, i => { var h = Hash(P(g, i.Path)); return Ups.First(u => u.Path == i.Path && u.Old == h); }); Log("Installing " + put.Count + " files..."); bool swapping = false; int n = 0;
        try {
            foreach (var i in put.Concat(del)) Free(P(g, i.Path));
            using (var z = new ZipArchive(Res("payload.zip"), ZipArchiveMode.Read))
                try { Parallel.ForEach(put, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(3, Environment.ProcessorCount - 1)) }, i => {
                    var b = Make(z, s[i] == 'U' ? old[i] : i, g); if (Hash(b) != i.New) throw new Stop("The file came out wrong (checksum): " + i.Path); var t = P(g, i.Path) + ".new~"; Directory.CreateDirectory(Path.GetDirectoryName(t)); Del(t); File.WriteAllBytes(t, b); if (Hash(t) != i.New) throw new Stop("Writing failed (checksum): " + i.Path); Progress(Interlocked.Increment(ref n) * 90 / put.Count); }); }
                catch (AggregateException a) { throw a.Flatten().InnerExceptions[0]; }
            foreach (var i in put.Concat(del)) Free(P(g, i.Path));
            swapping = true; foreach (var i in put) { var f = P(g, i.Path); Del(f); File.Move(f + ".new~", f); }
            foreach (var i in del) { Del(P(g, i.Path)); Tidy(g, i.Path); } Progress(100);
        } catch (Exception e) {
            throw new Stop(e.Message + "\r\n" + (swapping ? "Some files are already changed. " + VERIFY + ", then install again." : "Nothing was changed. If the game is open, close it and try again. If permission is missing, right-click the setup and choose \"Run as administrator\"."));
        } finally { foreach (var i in put) try { Del(P(g, i.Path) + ".new~"); Tidy(g, i.Path); } catch (Exception) { } }
        OldBackup(g); Log("Done. The game is in English now" + (window ? " and runs in a window (Alt+Enter: full screen)." : ".") + "\r\nTo go back to Japanese: " + VERIFY + ".");
    }
    // the first setup (26 December 2026) kept the Japanese files in the game folder; Steam has them, so this copy goes (only files that are exactly the original ones)
    void OldBackup(string g) {
        var d = Path.Combine(g, "Japanese backup"); if (!Directory.Exists(d)) return; foreach (var i in Files.Where(i => i.Old != "-" && Hash(P(d, i.Path)) == i.Old)) { Del(P(d, i.Path)); Tidy(d, i.Path); }
        if (!Directory.EnumerateFileSystemEntries(d).Any()) { Directory.Delete(d); Log("The old \"Japanese backup\" folder is gone; Steam has these files."); }
    }
}

class Win : Form {
    Engine e = new Engine(); TextBox dir = new TextBox(), log = new TextBox(); Button br = new Button(), ins = new Button(); CheckBox win = new CheckBox(); ProgressBar bar = new ProgressBar();
    public Win() {
#if PUBLIC
        Text = "Nobunaga's Ambition: Ranseiki - unofficial English patch " + e.Version;
#else
        Text = "Nobunaga's Ambition: Ranseiki - English translation " + e.Version;
#endif
        Font = new Font("Segoe UI", 9f); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(620, 360); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        var l = new Label { Text = "Folder of the game (Steam):", Left = 14, Top = 14, AutoSize = true }; dir.SetBounds(14, 36, 492, 24); br.SetBounds(514, 34, 92, 27); br.Text = "Browse...";
        win.SetBounds(14, 68, 592, 24); win.Text = "Play in a window (recommended; Alt+Enter: full screen)"; win.Checked = true; var h = new Label { Text = "Without the tick the game uses its own full screen. With several monitors that can leave\r\nthe main one black and show the game on another.", Left = 31, Top = 92, AutoSize = true, ForeColor = SystemColors.GrayText }; ins.SetBounds(14, 134, 200, 34); ins.Text = "Install English";
        bar.SetBounds(14, 178, 592, 16); log.SetBounds(14, 204, 592, 142); log.Multiline = true; log.ReadOnly = true; log.ScrollBars = ScrollBars.Vertical; Controls.AddRange(new Control[] { l, dir, br, win, h, ins, bar, log });
        e.Log = s => BeginInvoke((Action)(() => log.AppendText(s + "\r\n"))); e.Progress = p => BeginInvoke((Action)(() => bar.Value = Math.Max(0, Math.Min(100, p))));
        br.Click += (o, a) => { using (var f = new FolderBrowserDialog { SelectedPath = dir.Text, Description = "Folder with " + Engine.EXE }) if (f.ShowDialog(this) == DialogResult.OK) dir.Text = f.SelectedPath; };
        ins.Click += (o, a) => { string g = dir.Text; bool w = win.Checked; Run(() => e.Install(g, w)); };
        Shown += (o, a) => { dir.Text = Engine.FindGame(); string g = dir.Text; if (g == "") log.AppendText("The game was not found by itself. Please choose its folder.\r\n"); else Run(() => { e.Log(e.Check(g)); bool w = e.HasWindow(g) || !e.English(g); BeginInvoke((Action)(() => win.Checked = w)); }); };      // the tick shows how the game is set up now; on for a fresh install
        FormClosing += (o, a) => { if (!ins.Enabled) a.Cancel = true; };
    }
    void On(bool v) { ins.Enabled = br.Enabled = dir.Enabled = win.Enabled = v; }
    void Run(Action w) {
        On(false); bar.Value = 0;
        new Thread(() => { string m = null; try { w(); } catch (UnauthorizedAccessException x) { m = "No permission: " + x.Message + "\r\nClose the game, or right-click the setup and choose \"Run as administrator\"."; } catch (Exception x) { m = x.Message; }
            BeginInvoke((Action)(() => { if (m != null) log.AppendText("STOPPED: " + m + "\r\n"); On(true); })); }) { IsBackground = false }.Start();
    }
}
static class Program {
    [STAThread] static int Main(string[] a) {
        if (a.Length == 2 && a[0].StartsWith("--")) { var e = new Engine(); var L = new StringBuilder(); e.Log = s => L.AppendLine(s); int rc = 0;
            try { if (a[0] == "--install") e.Install(a[1], true); else if (a[0] == "--install-fullscreen") e.Install(a[1], false); else if (a[0] == "--check") L.AppendLine(e.Check(a[1])); else rc = 2; } catch (Exception x) { L.AppendLine("STOPPED: " + x.Message); rc = 1; }
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "installer.log"), L.ToString()); return rc; }
        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Win()); return 0;
    }
}
