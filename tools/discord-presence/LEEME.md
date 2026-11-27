# Estado de Discord mientras juegas

`GTA6Live` pone "Grand Theft Auto VI" como actividad de Discord mientras el juego
(victory.exe) está abierto y la quita al cerrarlo. Lo lanza `scripts\jugar.bat`.

1. Crea una aplicación en https://discord.com/developers/applications con el nombre que
   quieras que se vea (por ejemplo "Grand Theft Auto VI") y copia su *Application ID*.
2. Guarda el código de abajo como `GTA6Live.cs` y compílalo con el compilador de C# que trae Windows:

       C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe -target:winexe -out:GTA6Live.exe GTA6Live.cs

3. Deja `GTA6Live.exe` y un `client_id.txt` (ver `client_id.example.txt`) con tu Application ID en la carpeta
   `discord\` junto a `victory.exe`.

## GTA6Live.cs

```csharp
// GTA6Live: shows "Grand Theft Auto VI" as the Discord activity while the
// game (VIctory running game_scarlett_master.exe) is open, and clears it when
// it closes. Started by the game's .bat; waits up to 2 minutes for the game,
// then follows it and exits with it. Uses the Discord application id in
// client_id.txt next to it (the same one GTA6Presence used).
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;

static class GTA6Live
{
    static string dir = AppDomain.CurrentDomain.BaseDirectory;
    static string logFile = Path.Combine(dir, "live-log.txt");

    static void Log(string s)
    {
        try { File.AppendAllText(logFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + Environment.NewLine); } catch { }
    }

    // The emulator's process running the game, if there is one.
    static Process FindGame()
    {
        foreach (Process p in Process.GetProcessesByName("victory"))
        {
            try
            {
                // Its window (or long life) tells the game from "victory warm".
                if (p.MainWindowHandle != IntPtr.Zero || (DateTime.Now - p.StartTime).TotalSeconds > 20)
                    return p;
            }
            catch { }
        }
        return null;
    }

    static NamedPipeClientStream Connect()
    {
        for (int i = 0; i < 10; i++)
        {
            try
            {
                var pipe = new NamedPipeClientStream(".", "discord-ipc-" + i, PipeDirection.InOut);
                pipe.Connect(500);
                return pipe;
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

    static string Receive(Stream s)
    {
        byte[] head = ReadExact(s, 8);
        int len = BitConverter.ToInt32(head, 4);
        return Encoding.UTF8.GetString(ReadExact(s, len));
    }

    static byte[] ReadExact(Stream s, int n)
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

    static void SetActivity(Stream s, int pid, long start)
    {
        string json = "{\"cmd\":\"SET_ACTIVITY\",\"args\":{\"pid\":" + pid +
            ",\"activity\":{\"details\":\"Grand Theft Auto VI\",\"state\":\"Leonida\",\"timestamps\":{\"start\":" + start +
            "}}},\"nonce\":\"" + Guid.NewGuid().ToString() + "\"}";
        Send(s, 1, json);
        Receive(s);
    }

    static void Clear(Stream s, int pid)
    {
        string json = "{\"cmd\":\"SET_ACTIVITY\",\"args\":{\"pid\":" + pid + "},\"nonce\":\"" + Guid.NewGuid().ToString() + "\"}";
        Send(s, 1, json);
        Receive(s);
    }

    [STAThread]
    static void Main()
    {
        // Only one at a time.
        bool fresh;
        using (var once = new Mutex(true, "GTA6Live-once", out fresh))
        {
            if (!fresh) return;
            string id;
            try { id = File.ReadAllText(Path.Combine(dir, "client_id.txt")).Trim(); }
            catch { Log("no client_id.txt"); return; }

            // Wait for the game to start.
            Process game = null;
            DateTime until = DateTime.Now.AddMinutes(2);
            while (game == null && DateTime.Now < until)
            {
                game = FindGame();
                if (game == null) Thread.Sleep(2000);
            }
            if (game == null) { Log("game not found"); return; }
            Log("game found, pid " + game.Id);
            long start = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            int me = Process.GetCurrentProcess().Id;

            NamedPipeClientStream pipe = null;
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
                            SetActivity(pipe, me, start);
                            Log("activity set");
                        }
                    }
                }
                catch (Exception e) { Log("discord: " + e.Message); pipe = null; }
                game.WaitForExit(5000);
            }
            try { if (pipe != null && pipe.IsConnected) { Clear(pipe, me); pipe.Dispose(); } } catch { }
            Log("game closed, activity cleared");
        }
    }
}
```
