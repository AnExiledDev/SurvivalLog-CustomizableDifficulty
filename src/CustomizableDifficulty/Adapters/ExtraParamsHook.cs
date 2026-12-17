using System;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using HarmonyLib;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Answers <c>DifficultyExtraParams.Read(type, slot)</c>, the one method the game reads Struggling Survivor's
/// Self-Production, Prices and Power Load values through, with the values the running world sets. Power furniture and
/// defenses read it often, so the hook goes in only the first time a world sets one of these values. It then stays in,
/// and while no world sets any it returns at its first line. Main thread only, like the game's calls.
/// </summary>
internal static class ExtraParamsHook
{
    private const string Reading = "reading the Self-Production, Prices and Power Load values";

    private static PatchKit? _hooks;
    private static Action<string>? _log;
    private static float[]? _values;
    private static bool _tried;

    public static void Init(Harmony harmony, Action<string> log)
    {
        _hooks = new PatchKit(harmony, log);
        _log = log;
    }

    /// <summary>The values the running world sets (<see cref="ExtraParams.Overrides"/>), or null to leave every one to the game.</summary>
    public static void Use(float[]? values)
    {
        // Hook once. If it fails, the error is logged once, not on every change.
        if (values != null && !_tried && _hooks != null)
        {
            _tried = true;
            Hook();
        }

        _values = values;
    }

    private static bool Hook()
    {
        if (_hooks == null) return false;

        var isHooked = _hooks.Patch(typeof(ExtraParamsHook), typeof(DifficultyExtraParams), "Read", new[] { typeof(int), typeof(int) },
            prefix: nameof(BeforeRead), consequence: "Self-Production, Prices and Power Load stay at the game's values");

        if (isHooked) _log?.Invoke("Self-Production, Prices and Power Load values hooked");

        return isHooked;
    }

    private static bool BeforeRead(int paramType, int slot, ref float __result)
    {
        if (_values == null) return true;

        try
        {
            var value = ExtraParams.Find(_values, paramType, slot);

            if (float.IsNaN(value)) return true;

            __result = value;

            return false;
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Reading, ex);

            return true;
        }
    }
}
