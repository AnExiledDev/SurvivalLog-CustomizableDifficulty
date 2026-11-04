using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using CustomizableDifficulty.Core;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The player's presets in the config folder. Read once at start; each change is written on a worker from a copy of
/// the text, and a failure is kept for the main thread to report.
/// </summary>
internal sealed class PresetFile
{
    private readonly string _path;
    private readonly Action<string> _log;
    private readonly List<Preset> _presets;
    private string? _failure;

    public PresetFile(string path, Action<string> log)
    {
        _path = path;
        _log = log;
        _presets = Load(path, log);
    }

    public IReadOnlyList<Preset> All => _presets;

    public bool Put(Preset preset)
    {
        if (!Presets.Put(_presets, preset)) return false;

        Save();

        return true;
    }

    public bool Remove(string name)
    {
        if (!Presets.Remove(_presets, name)) return false;

        Save();

        return true;
    }

    /// <summary>Called each frame: reports a failed write from the main thread.</summary>
    public void ReportFailure()
    {
        if (Interlocked.Exchange(ref _failure, null) is { } failure) _log("could not write the presets file: " + failure);
    }

    private void Save()
    {
        var text = Presets.Write(_presets);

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

    private static List<Preset> Load(string path, Action<string> log)
    {
        try
        {
            if (!File.Exists(path)) return new List<Preset>();

            var presets = Presets.Parse(File.ReadAllText(path));

            log($"{presets.Count} presets read");

            return presets;
        }
        catch (Exception ex)
        {
            log("could not read the presets file, starting with none: " + ex.Message);

            return new List<Preset>();
        }
    }
}
