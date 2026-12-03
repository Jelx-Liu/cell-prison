using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;

static class Program {
  static byte[] ReadResource() {
    using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("game.html")) {
      if (s == null) return null;
      using (MemoryStream ms = new MemoryStream()) { s.CopyTo(ms); return ms.ToArray(); }
    }
  }

  static string WriteHtml(string path, byte[] data) {
    Directory.CreateDirectory(Path.GetDirectoryName(path));
    using (FileStream f = new FileStream(path, FileMode.Create, FileAccess.Write)) { f.Write(data, 0, data.Length); }
    return path;
  }

  [STAThread]
  static void Main(string[] args) {
    byte[] data = ReadResource();
    if (data == null) return;

    string html;
    try {
      html = WriteHtml(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CellPrison_data", "game.html"), data);
    } catch {
      string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CellPrison15");
      html = WriteHtml(Path.Combine(dir, "game.html"), data);
    }

    if (args.Length > 0 && args[0] == "--extract-only") { Console.WriteLine(html); return; }

    string edge = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
    if (!File.Exists(edge)) edge = @"C:\Program Files\Microsoft\Edge\Application\msedge.exe";
    string uri = new Uri(html).AbsoluteUri;
    try {
      Process.Start(new ProcessStartInfo(edge, "--app=\"" + uri + "\" --window-size=1320,840") { UseShellExecute = false });
    } catch {
      Process.Start(new ProcessStartInfo(html) { UseShellExecute = true });
    }
  }
}