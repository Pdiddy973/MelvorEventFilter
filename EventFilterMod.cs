using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Core;
using GamesByMalcs.Melvor2.Entities.Hunting;
using GamesByMalcs.Melvor2.EventLog;
using GamesByMalcs.Melvor2.Localization;
using MelvorModLoader;

namespace EventFilter;

/// <summary>
/// Keeps chosen messages out of Recent Events: actions that ran out of resources or traps, Hunting animal level ups,
/// Ranching animals growing up, deaths and failed purchases. The entries are taken out of the game's event log as they
/// come in, so they neither show nor count as unread. Each filter is switched in the mod's window (<see cref="SettingsWindow"/>);
/// the choices are kept in settings.json next to the DLL.
/// </summary>
public class EventFilterMod : IMod
{
    /// <summary>The game's own text for a recipe that runs out of materials (CraftingActionComponent.LackOfResources).</summary>
    const string LackOfResources = "Lack of resources available.";

    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly FieldInfo? s_entries = typeof(EventLogManager).GetField("_entries", Private);
    static readonly FieldInfo? s_recentIndex = FindRecentIndex();
    static readonly FieldInfo? s_entryRemoved = typeof(EventLogManager).GetField("EntryRemoved", Private);
    static readonly MethodInfo? s_readChanged = typeof(EventLogManager).GetMethod("EntryIsReadChangedHandler", Private);
    static readonly MethodInfo? s_updateUnread = typeof(EventLogManager).GetMethod("UpdateUnreadCount", Private);
    static readonly PropertyInfo? s_stoppedAction = typeof(ActionStoppedWithReasonEventLogEntry).GetProperty("Action", Private);

    ModContext _ctx = null!;
    Settings _settings = new();
    string _settingsFile = "";
    int _frame;
    readonly HashSet<string> _told = new();

    public sealed class Settings
    {
        /// <summary>True keeps the "Lack of resources" and "Hunting stopped" entries out of Recent Events.</summary>
        public bool HideLackOfResources { get; set; } = true;

        /// <summary>True keeps "(animal) is now Level (n)" of Hunting out.</summary>
        public bool HideHuntingAnimalLevelUps { get; set; }

        /// <summary>True keeps "(animal) has grown into an adult." of Ranching out.</summary>
        public bool HideRanchingGrownUps { get; set; }

        /// <summary>True keeps "(animal) has lived their best life and passed away." of Ranching out.</summary>
        public bool HideRanchingDeaths { get; set; }

        /// <summary>True keeps "Failed to auto buy (animal). Cannot afford." of Ranching out.</summary>
        public bool HideRanchingFailedPurchases { get; set; }
    }

    public void OnLoad(ModContext ctx)
    {
        _ctx = ctx;
        _settingsFile = Path.Combine(ctx.Directory, "settings.json");
        try { if (File.Exists(_settingsFile)) _settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(_settingsFile)) ?? new Settings(); }
        catch (Exception e) { ctx.Log("settings.json could not be read, using the defaults: " + e.Message); }
        if (s_entries == null || s_entryRemoved == null || s_updateUnread == null)
            ctx.Log("This game version's event log is not the one this mod knows: nothing will be filtered.");
        else if (s_recentIndex == null)
            ctx.Log("This game version's event log is not the one this mod knows: the Hunting level up and Ranching filters do nothing.");
        try { AddWindow(); }
        catch (Exception e) when (e is MissingMethodException or TypeLoadException) { ctx.Log("The settings window needs Melvor Mod Loader 0.2.0 or newer."); }
        ctx.Frame += Tick;
    }

    /// <summary>On its own, so an older loader without ModWindow fails inside the try above.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    void AddWindow() => _ = new SettingsWindow(_ctx, _settings, Save);

    /// <summary>Four times a second the event log.</summary>
    void Tick()
    {
        if (++_frame % 15 != 0 || GameAccess.IsComputingOffline) return;
        Game? game = GameAccess.CurrentGame;
        if (game is not { IsSaveLoaded: true }) return;
        try { Filter(game.EventLog); } catch (Exception e) { Once("the event log could not be filtered: " + e.Message); }
    }

    /// <summary>True for a stopped Hunting action; having no trap left is the only reason the game logs for one.</summary>
    static bool IsHunting(IEventLogEntry entry) => s_stoppedAction?.GetValue(entry) is HuntingActionComponent;

    /// <summary>True when the player has the filter for this entry on.</summary>
    bool IsHidden(IEventLogEntry entry, HashSet<string> reasons) => entry switch
    {
        ActionStoppedWithReasonEventLogEntry => _settings.HideLackOfResources && (IsHunting(entry) || reasons.Contains(entry.GetDescription())),
        HuntingAnimalLevelUpEventLogEntry => _settings.HideHuntingAnimalLevelUps,
        RanchingAnimalGrownEventLogEntry => _settings.HideRanchingGrownUps,
        RanchingAnimalDiedEventLogEntry => _settings.HideRanchingDeaths,
        RanchingFailedToAutoBuyAnimal => _settings.HideRanchingFailedPurchases,
        _ => false,
    };

    /// <summary>Takes every hidden entry out of the log, as the game does with one that drops off the end.</summary>
    void Filter(EventLogManager log)
    {
        if (s_entries?.GetValue(log) is not List<IEventLogEntry> entries) return;
        var reasons = new HashSet<string> { LackOfResources, new LocalizedString(LackOfResources).Text };
        bool any = false;
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            IEventLogEntry entry = entries[i];
            if (!IsHidden(entry, reasons)) continue;
            if (entry is ICombiningEventLogEntry && !Forget(log, entry)) continue;
            entries.RemoveAt(i);
            if (s_readChanged != null)
                entry.IsReadChanged -= (EventHandler<ValueChangedEventArgs<bool>>)Delegate.CreateDelegate(typeof(EventHandler<ValueChangedEventArgs<bool>>), log, s_readChanged);
            (s_entryRemoved?.GetValue(log) as EventHandler<ItemRemovedEventArgs<IEventLogEntry>>)?.Invoke(log, new ItemRemovedEventArgs<IEventLogEntry>(i, entry));
            any = true;
        }
        if (any) s_updateUnread?.Invoke(log, null);
    }

    /// <summary>The game's index of entries that later ones are merged into, or null when it does not hold the entries themselves.</summary>
    static FieldInfo? FindRecentIndex()
    {
        FieldInfo? field = typeof(EventLogManager).GetField("_recentIndex", Private);
        return field?.FieldType.GenericTypeArguments is [_, var held] && held == typeof(ICombiningEventLogEntry) ? field : null;
    }

    /// <summary>
    /// Takes an entry out of the game's index of entries that later ones are merged into. The game looks an indexed
    /// entry up in the list without checking that it is there, so one must never leave the list alone. An entry that a
    /// newer one replaced is not in the index any more. False when the index is not the one this mod knows: the entry
    /// then has to stay.
    /// </summary>
    static bool Forget(EventLogManager log, IEventLogEntry entry)
    {
        if (s_recentIndex?.GetValue(log) is not IDictionary index) return false;
        object? key = null;
        foreach (DictionaryEntry pair in index)
            if (ReferenceEquals(pair.Value, entry)) { key = pair.Key; break; }
        if (key != null) index.Remove(key);
        return true;
    }

    void Save()
    {
        try { File.WriteAllText(_settingsFile, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true })); }
        catch (Exception e) { _ctx.Log("settings.json could not be written: " + e.Message); }
    }

    void Once(string message)
    {
        if (_told.Add(message)) _ctx.Log(message);
    }
}
