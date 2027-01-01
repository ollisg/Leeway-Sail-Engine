using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using Debug = UnityEngine.Debug;

/// <summary>
/// Tools > Boat > Tests > Run Headless Queue: runs the built headless player (Build Headless Player) once per line of Temp/headless_queue.txt,
/// three at a time, and keeps each run's outputs apart. A line is "name | test | extra player arguments", for example
///     waves_new | Speed | -speedopt waves
/// Results: Logs/headless/(name)/TestResults, the player's log beside it (Logs/ is not in git). Only this project's own player is started, and
/// the test has to be one of BoatTest. Writes Logs/headless/done.txt when the queue is empty. Play mode is not used and the Editor stays usable.
/// </summary>
public static class HeadlessQueueMenu
{
    const int AtOnce = 3;
    static readonly Queue<(string name, string test, string extra)> Waiting = new();
    static readonly List<(string name, Process run)> Running = new();
    static readonly List<string> Done = new();

    [MenuItem("Tools/Boat/Tests/Run Headless Queue")]
    static void Run()
    {
        string file = Path.Combine(ProjectPaths.Root, "Temp", "headless_queue.txt");
        if (Running.Count > 0 || Waiting.Count > 0) { Debug.LogWarning("HeadlessQueue: still running."); return; }
        if (!File.Exists(file)) { Debug.LogError("HeadlessQueue: no Temp/headless_queue.txt."); return; }
        Done.Clear(); File.Delete(DoneFile);
        foreach (string line in File.ReadAllLines(file))
        {
            string[] p = line.Split('|');
            if (p.Length < 2) continue;
            string name = Path.GetFileName(p[0].Trim()), test = p[1].Trim();
            if (name.Length == 0 || !System.Enum.TryParse(test, true, out BoatTest _)) { Debug.LogError($"HeadlessQueue: can't read \"{line}\"."); continue; }
            Waiting.Enqueue((name, test, p.Length > 2 ? p[2].Trim() : ""));
        }
        EditorApplication.update -= Step; EditorApplication.update += Step;
        Debug.Log($"HeadlessQueue: {Waiting.Count} runs.");
    }

    static string Folder => Path.Combine(ProjectPaths.Root, "Logs", "headless");
    static string DoneFile => Path.Combine(Folder, "done.txt");

    static void Step()
    {
        for (int i = Running.Count - 1; i >= 0; i--)
        {
            if (!Running[i].run.HasExited) continue;
            Done.Add($"{Running[i].name}: exit {Running[i].run.ExitCode}");
            File.WriteAllLines(Path.Combine(Folder, "progress.txt"), Done);
            Running[i].run.Dispose(); Running.RemoveAt(i);
        }
        while (Running.Count < AtOnce && Waiting.Count > 0) Start(Waiting.Dequeue());
        if (Running.Count > 0 || Waiting.Count > 0) return;
        EditorApplication.update -= Step;
        File.WriteAllLines(DoneFile, Done);
        Debug.Log("HeadlessQueue: done. " + string.Join(", ", Done));
    }

    static void Start((string name, string test, string extra) q)
    {
        string root = ProjectPaths.Root, dir = Path.Combine(Folder, q.name), exeDir = Path.Combine(root, "Builds", "Headless", "Sailing.app", "Contents", "MacOS");
        Directory.CreateDirectory(Path.Combine(dir, "TestResults"));
        // the player reads the reference data and writes its results under the folder it is told is the project
        string refs = Path.Combine(dir, "ReferenceData");
        Directory.CreateDirectory(refs);
        foreach (string f in Directory.GetFiles(Path.Combine(root, "ReferenceData"), "*.csv")) File.Copy(f, Path.Combine(refs, Path.GetFileName(f)), true);
        string[] exe = Directory.Exists(exeDir) ? Directory.GetFiles(exeDir) : new string[0];
        if (exe.Length == 0) { Done.Add($"{q.name}: no player, build it first"); return; }
        var run = Process.Start(new ProcessStartInfo(exe[0],
            $"-batchmode -nographics -sailtest {q.test} -project \"{dir}\" -logFile \"{Path.Combine(dir, "player.log")}\" {q.extra}") { UseShellExecute = false });
        Running.Add((q.name, run));
    }
}
