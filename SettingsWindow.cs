using System;
using GamesByMalcs.Melvor2.CustomControls;
using Godot;
using MelvorModLoader;

namespace EventFilter;

/// <summary>
/// The mod's own window, opened from the loader's Mods menu: one tick box per filter. It is made of the game's own
/// styles, the frame like its questions and the rows like "Enable Auto Sort" in the bank's settings. A style that a
/// game update takes away is left out: that part then shows in the default look.
/// </summary>
sealed class SettingsWindow
{
    const string Panels = "res://Assets/UI/StyleBoxes/", Labels = "res://Assets/Styles/LabelSettings/", Outlines = "res://Assets/Styles/Panel/UI/Buttons/";

    readonly ModContext _ctx;
    readonly EventFilterMod.Settings _settings;
    readonly Action _save;
    readonly ModWindow _window;
    PanelContainerPopup? _popup;
    Button? _close;

    public SettingsWindow(ModContext ctx, EventFilterMod.Settings settings, Action save)
    {
        _ctx = ctx;
        _settings = settings;
        _save = save;
        // The mod's name, not a Lang text: the game has not set its language yet when the mods are loaded.
        _window = ctx.AddWindow("Event Filter", Toggle);
        _window.Changed += UpdateClose;
    }

    /// <summary>Made anew each time it is opened. Esc, a click next to it and its button close it, too.</summary>
    void Toggle()
    {
        if (_popup != null && GodotObject.IsInstanceValid(_popup)) { _popup.Close(); return; }

        var layer = new CanvasLayer { Name = "EventFilterSettings", Layer = 100 };
        var popup = new PanelContainerPopup { Theme = Load<Theme>("res://Assets/Styles/Themes/default.tres") };
        popup.AddThemeStyleboxOverride("panel", Load<StyleBox>("res://Assets/Styles/Panel/panel_flat_popup_background.tres") ?? new StyleBoxFlat { BgColor = new Color(0, 0, 0, 0.75f) });
        var frame = new PanelContainer { CustomMinimumSize = new Vector2(560, 0), SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        SetStyle(frame, "panel", Panels + "panel_textured_enemy_options_16x.tres");
        var inner = new PanelContainer();
        SetStyle(inner, "panel", Panels + "panel_inner_1_8x.tres");
        var list = new VBoxContainer();
        list.AddThemeConstantOverride("separation", 16);
        list.AddChild(Text(Lang.T("Event Filter"), "fs16_bold_shop_quantity", HorizontalAlignment.Center));
        list.AddChild(Filters());

        var close = new Button
        {
            ThemeTypeVariation = "TexturedButton8x", CustomMinimumSize = new Vector2(150, 0), SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
        };
        close.AddThemeFontSizeOverride("font_size", 16);
        close.Pressed += popup.Close;
        list.AddChild(close);

        inner.AddChild(list);
        frame.AddChild(inner);
        popup.AddChild(frame);
        popup.Closed += (_, _) =>
        {
            if (_popup == popup) { _popup = null; _close = null; }
            layer.QueueFree();
        };
        layer.AddChild(popup);
        _ctx.Tree.Root.AddChild(layer);
        popup.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _popup = popup;
        _close = close;
        UpdateClose();
        popup.Open();
    }

    Control Filters()
    {
        var rows = new VBoxContainer();
        rows.AddThemeConstantOverride("separation", 8);
        rows.AddChild(Text(Lang.T("Ticked messages are kept out of Recent Events. Messages already taken out do not come back."), "fs12_regular_grey", HorizontalAlignment.Center));
        rows.AddChild(Row(Lang.T("Lack of resources"), Lang.T("An action stopped because the materials or Hunting traps ran out."),
            _settings.HideLackOfResources, on => _settings.HideLackOfResources = on));
        rows.AddChild(Row(Lang.T("Hunting: animal level ups"), Lang.T("An animal in the Hunting journal reached a new level."),
            _settings.HideHuntingAnimalLevelUps, on => _settings.HideHuntingAnimalLevelUps = on));
        rows.AddChild(Row(Lang.T("Ranching: animals growing up"), Lang.T("An animal has grown into an adult."),
            _settings.HideRanchingGrownUps, on => _settings.HideRanchingGrownUps = on));
        rows.AddChild(Row(Lang.T("Ranching: animal deaths"), Lang.T("An animal has lived its best life and passed away."),
            _settings.HideRanchingDeaths, on => _settings.HideRanchingDeaths = on));
        rows.AddChild(Row(Lang.T("Ranching: failed purchases"), Lang.T("An animal could not be bought again automatically because you cannot afford it."),
            _settings.HideRanchingFailedPurchases, on => _settings.HideRanchingFailedPurchases = on));
        return rows;
    }

    /// <summary>A filter's name and what it covers over one large tick box, with the same measures as the game's.</summary>
    Control Row(string name, string about, bool on, Action<bool> set)
    {
        var row = new MarginContainer();
        var box = new CheckButton { MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        box.AddThemeConstantOverride("h_separation", 8);
        box.AddThemeConstantOverride("icon_max_width", 24);
        SetStyle(box, "normal", Outlines + "button_outline_normal.tres");
        SetStyle(box, "pressed", Outlines + "button_outline_normal.tres");
        SetStyle(box, "hover", Outlines + "button_outline_hover.tres");
        SetStyle(box, "hover_pressed", Outlines + "button_outline_hover.tres");
        box.SetPressedNoSignal(on);
        box.Toggled += now => { set(now); _save(); };
        row.AddChild(box);

        // (the texts let clicks through to the tick box; the space on the right is for its tick)
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_top", 4);
        margin.AddThemeConstantOverride("margin_right", 50);
        margin.AddThemeConstantOverride("margin_bottom", 4);
        var texts = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        texts.AddChild(Text(name, "fs14_bold_shop_quantity"));
        texts.AddChild(Text(about, "fs12_regular_grey"));
        margin.AddChild(texts);
        row.AddChild(margin);
        return row;
    }

    /// <summary>The key is shown on the button when the player gave the window one in the Mods menu.</summary>
    void UpdateClose()
    {
        if (_close == null || !GodotObject.IsInstanceValid(_close)) return;
        string close = Lang.T("Close");
        _close.Text = _window.KeyLabel == "" ? close : $"{close}  ({_window.KeyLabel})";
    }

    static T? Load<T>(string path) where T : Resource => ResourceLoader.Exists(path) ? ResourceLoader.Load(path) as T : null;

    static void SetStyle(Control control, string name, string path)
    {
        if (Load<StyleBox>(path) is { } box) control.AddThemeStyleboxOverride(name, box);
    }

    static Label Text(string text, string style, HorizontalAlignment alignment = HorizontalAlignment.Left) => new()
    {
        Text = text, LabelSettings = Load<LabelSettings>(Labels + style + ".tres"), HorizontalAlignment = alignment,
        AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore,
    };
}
