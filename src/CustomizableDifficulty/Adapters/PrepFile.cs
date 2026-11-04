using System;
using System.IO;
using System.Threading;
using CustomizableDifficulty.Core;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// <see cref="PrepMemory"/> in the config folder. Read once at start; each change is written on a worker from a copy
/// of the text, and a failure is kept for the main thread to report.
/// </summary>
internal sealed class PrepFile
{
    private readonly string _path;
    private readonly Action<string> _log;
    private string? _failure;

    public PrepFile(string path, Action<string> log)
    {
        _path = path;
        _log = log;
        Memory = Load(path, log);
    }

    public PrepMemory Memory { get; }

    public void Set(string? file, double? raw)
    {
        if (Memory.Set(file, raw)) Save();
    }

    /// <summary>Called each frame: reports a failed write from the main thread.</summary>
    public void ReportFailure()
    {
        if (Interlocked.Exchange(ref _failure, null) is { } failure) _log("could not write the prep time file: " + failure);
    }

    private void Save()
    {
        var text = Memory.Write();

        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                var temp = _path + ".tmp";

                File.WriteAllText(temp, text);
                File.Move(temp, _path, overwrite: true);
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref _failure, ex.Message);
            }
        });
    }

    private static PrepMemory Load(string path, Action<string> log)
    {
        try
        {
            return File.Exists(path) ? PrepMemory.Parse(File.ReadAllText(path)) : new PrepMemory();
        }
        catch (Exception ex)
        {
            log("could not read the prep time file, starting with none: " + ex.Message);

            return new PrepMemory();
        }
    }
}
