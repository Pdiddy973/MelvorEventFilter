using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Core;
using GamesByMalcs.Melvor2.Entities.Hunting;
using GamesByMalcs.Melvor2.EventLog;
using GamesByMalcs.Melvor2.Localization;
using Godot;
using MelvorModLoader;

namespace EventFilter;

/// <summary>
/// Keeps "{Skill} Stopped: Lack of resources available." and "Hunting stopped due to no {trap} left in Bank." out of
/// Recent Events. The entries are taken out of the game's event log as they come in, so they neither show nor count
/// as unread. A tick box under the game's own ones in the events filter list switches this on and off; the choice is
/// kept in settings.json next to the DLL.
/// </summary>
public class EventFilterMod : IMod
{
    /// <summary>The game's own text for a recipe that runs out of materials (CraftingActionComponent.LackOfResources).</summary>
    const string LackOfResources = "Lack of resources available.";

    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly FieldInfo? s_entries = typeof(EventLogManager).GetField("_entries", Private);
    static readonly FieldInfo? s_entryRemoved = typeof(EventLogManager).GetField("EntryRemoved", Private);
    static readonly MethodInfo? s_readChanged = typeof(EventLogManager).GetMethod("EntryIsReadChangedHandler", Private);
    static readonly MethodInfo? s_updateUnread = typeof(EventLogManager).GetMethod("UpdateUnreadCount", Private);
    static readonly PropertyInfo? s_stoppedAction = typeof(ActionStoppedWithReasonEventLogEntry).GetProperty("Action", Private);
    static readonly PropertyInfo? s_templateBox = typeof(EventLogView).GetProperty("ItemLostBankFull", Private);

    ModContext _ctx = null!;
    Settings _settings = new();
    string _settingsFile = "";
    int _frame;
    CheckBox? _box;
    readonly HashSet<string> _told = new();

    public sealed class Settings
    {
        /// <summary>True keeps the "Lack of resources" and "Hunting stopped" entries out of Recent Events.</summary>
        public bool HideLackOfResources { get; set; } = true;
    }

    public void OnLoad(ModContext ctx)
    {
        _ctx = ctx;
        _settingsFile = Path.Combine(ctx.Directory, "settings.json");
        try { if (File.Exists(_settingsFile)) _settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(_settingsFile)) ?? new Settings(); }
        catch (Exception e) { ctx.Log("settings.json could not be read, using the defaults: " + e.Message); }
        if (s_entries == null || s_entryRemoved == null || s_updateUnread == null)
            ctx.Log("This game version's event log is not the one this mod knows: nothing will be filtered.");
        ctx.Frame += Tick;
    }

    /// <summary>Four times a second the event log; once a second the tick box in the filter list.</summary>
    void Tick()
    {
        if (++_frame % 15 != 0 || GameAccess.IsComputingOffline) return;
        Game? game = GameAccess.CurrentGame;
        if (game is not { IsSaveLoaded: true }) return;
        if (_frame % 60 == 0) try { AddBox(); } catch (Exception e) { Once("the filter tick box could not be added: " + e.Message); }
        try { if (_settings.HideLackOfResources) Filter(game.EventLog); } catch (Exception e) { Once("the event log could not be filtered: " + e.Message); }
    }

    /// <summary>True for a stopped Hunting action; having no trap left is the only reason the game logs for one.</summary>
    static bool IsHunting(IEventLogEntry entry) => s_stoppedAction?.GetValue(entry) is HuntingActionComponent;

    /// <summary>Takes every "Lack of resources" and "Hunting stopped" entry out of the log, as the game does with one that drops off the end.</summary>
    void Filter(EventLogManager log)
    {
        if (s_entries?.GetValue(log) is not List<IEventLogEntry> entries) return;
        var reasons = new HashSet<string> { LackOfResources, new LocalizedString(LackOfResources).Text };
        bool any = false;
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            IEventLogEntry entry = entries[i];
            if (entry is not ActionStoppedWithReasonEventLogEntry) continue;
            if (!IsHunting(entry) && !reasons.Contains(entry.GetDescription())) continue;
            entries.RemoveAt(i);
            if (s_readChanged != null)
                entry.IsReadChanged -= (EventHandler<ValueChangedEventArgs<bool>>)Delegate.CreateDelegate(typeof(EventHandler<ValueChangedEventArgs<bool>>), log, s_readChanged);
            (s_entryRemoved?.GetValue(log) as EventHandler<ItemRemovedEventArgs<IEventLogEntry>>)?.Invoke(log, new ItemRemovedEventArgs<IEventLogEntry>(i, entry));
            any = true;
        }
        if (any) s_updateUnread?.Invoke(log, null);
    }

    /// <summary>
    /// A tick box under the game's own in the events filter list, made from the "Item Lost due to Bank Full" one so it
    /// looks the same. Ticked shows the entries, as the game's boxes do. Made again when the game builds a new list.
    /// </summary>
    void AddBox()
    {
        if (_box != null && GodotObject.IsInstanceValid(_box) && _box.IsInsideTree()) return;
        EventLogView? view = GameAccess.FindNode<EventLogView>();
        if (view == null || s_templateBox?.GetValue(view) is not CheckBox template || template.GetParent() is not Node list) return;
        var box = (CheckBox)template.Duplicate((int)(Node.DuplicateFlags.Groups | Node.DuplicateFlags.UseInstantiation));
        box.Name = "EventFilterLackOfResources";
        box.Text = Lang.T("Lack of Resources");
        box.SetPressedNoSignal(!_settings.HideLackOfResources);
        box.Toggled += on =>
        {
            _settings.HideLackOfResources = !on;
            Save();
        };
        list.AddChild(box);
        list.MoveChild(box, template.GetIndex() + 1);
        _box = box;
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
