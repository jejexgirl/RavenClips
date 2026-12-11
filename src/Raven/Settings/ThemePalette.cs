namespace Raven.Settings;

/// <summary>
/// The few colours a theme is made of (RGB). <see cref="ThemePalette.From"/> derives every Theme.xaml key from them;
/// <see cref="Overrides"/> (ARGB) pins a key to an exact value instead.
/// </summary>
public sealed record ThemeSeed(string Id, uint Base, uint Surface, uint SurfaceHover, uint Stroke, uint Text, uint Subtext,
    uint Accent, uint Success, uint Warning, uint Danger)
{
    /// <summary>Missing means 8% of the way from Base to black.</summary>
    public uint? Mantle { get; init; }
    /// <summary>Missing means 16% of the way from Base to black.</summary>
    public uint? Crust { get; init; }
    public uint? BgEnd { get; init; }
    public IReadOnlyDictionary<string, uint> Overrides { get; init; } = new Dictionary<string, uint>();
}

/// <summary>Every colour key of Theme.xaml (ARGB) for one theme.</summary>
public sealed partial class ThemePalette
{
    readonly Dictionary<string, uint> _colours;

    ThemePalette(string id, Dictionary<string, uint> colours, uint? bgEnd)
    {
        Id = id;
        _colours = colours;
        BgEnd = bgEnd;
    }

    public string Id { get; }
    public uint? BgEnd { get; }
    /// <summary>A light Discord palette (dark text on veils of white).</summary>
    public bool IsLight { get; private set; }
    /// <summary>How far down the window the first colour holds before the gradient starts (0 to 1).</summary>
    public double BgHold { get; private set; }
    public IReadOnlyCollection<string> Keys => _colours.Keys;
    public uint this[string key] => _colours[key];

    public static ThemePalette From(ThemeSeed s)
    {
        static uint Mix(uint a, uint b, double amount) => ThemeColors.Mix(a, b, amount);
        uint mantle = s.Mantle ?? Mix(s.Base, 0, 0.08), crust = s.Crust ?? Mix(s.Base, 0, 0.16);
        uint fieldFill = Mix(s.Base, crust, 0.5);
        uint controlStroke = Mix(s.Stroke, s.Text, 0.35), strokeStrong = Mix(s.Stroke, s.Text, 0.12);
        uint onAccent = ThemeColors.Contrast(s.Accent, crust) >= ThemeColors.Contrast(s.Accent, s.Text) ? crust : s.Text;
        uint pointerOver = Mix(fieldFill, s.Surface, 0.5);
        uint Soft(uint x) => Mix(s.Base, x, 0.15);

        var c = new Dictionary<string, uint>
        {
            ["Bg"] = s.Base, ["NavBg"] = mantle, ["Surface"] = s.Surface, ["CardHover"] = s.SurfaceHover, ["FlyoutRaised"] = s.SurfaceHover,
            ["Stroke"] = s.Stroke, ["StrokeStrong"] = strokeStrong, ["ControlStroke"] = controlStroke,
            ["TextPrimary"] = s.Text, ["TextSecondary"] = s.Subtext, ["Idle"] = Mix(s.Subtext, s.Base, 0.15),
            // The video area never follows the theme: a clip's colours are judged on Raven's near black.
            ["FieldFill"] = fieldFill, ["Hero"] = crust, ["Player"] = 0x07080C,
            ["FloatingBar"] = crust | 0xE8000000u,
            ["Accent"] = s.Accent, ["AccentHover"] = Mix(s.Accent, 0xFFFFFF, 0.15), ["AccentSoft"] = Mix(s.Base, s.Accent, 0.13),
            ["AccentPressed"] = Mix(s.Accent, s.Base, 0.12), ["AccentChosen"] = Mix(s.Surface, s.Accent, 0.18),
            ["OnAccent"] = onAccent,
            ["Success"] = s.Success, ["SuccessSoft"] = Soft(s.Success),
            ["Warning"] = s.Warning, ["WarningSoft"] = Soft(s.Warning),
            ["Danger"] = s.Danger, ["DangerSoft"] = Soft(s.Danger),
            ["HoverFill"] = 0x14FFFFFF, ["PressFill"] = 0x0FFFFFFF,
            // White tints a dark page needs (a choice card at rest and held, a ghost button and an icon button hovered), the
            // keyboard focus ring, and the icon on a StrokeStrong disc: a light theme turns them to black.
            ["ChoiceFill"] = 0x0DFFFFFF, ["ChoicePress"] = 0x0AFFFFFF, ["GhostHover"] = 0x26FFFFFF, ["IconHover"] = 0x1FFFFFFF,
            ["FocusRing"] = 0xFFFFFFFF, ["OnStrokeStrong"] = 0xFFFFFFFF, ["NumberFill"] = crust,
            ["AccentText"] = s.Accent, ["OnVideoText"] = 0xEEF1FA, ["OnVideoAccent"] = s.Accent, ["EditorFrame"] = s.Base,
            ["Panel"] = crust, ["PanelSolid"] = crust, ["TimelineCard"] = s.Base, ["BoxFill"] = s.Base,
            // Fluent's own keys, by role.
            ["ComboBoxBorderBrushPointerOver"] = controlStroke, ["TextControlBorderBrushPointerOver"] = controlStroke,
            ["ComboBoxBackgroundPointerOver"] = pointerOver, ["TextControlBackgroundPointerOver"] = pointerOver,
            ["ComboBoxBackgroundFocused"] = fieldFill, ["TextControlBackgroundFocused"] = fieldFill,
            ["ComboBoxBorderBrushFocused"] = strokeStrong,
            ["ComboBoxBackgroundDisabled"] = fieldFill, ["TextControlBackgroundDisabled"] = fieldFill,
            ["ComboBoxBorderBrushDisabled"] = s.Stroke, ["TextControlBorderBrushDisabled"] = s.Stroke,
            ["ComboBoxDropDownBackground"] = s.Surface, ["ContextMenuBackground"] = s.Surface,
            ["FlyoutBackground"] = s.Surface, ["ToolTipBackground"] = s.Surface,
            ["ComboBoxDropDownBorderBrush"] = s.Stroke, ["ContextMenuBorderBrush"] = s.Stroke,
            ["FlyoutBorderBrush"] = s.Stroke, ["ToolTipBorderBrush"] = s.Stroke,
            ["ComboBoxItemBackgroundSelected"] = s.SurfaceHover,
        };
        foreach (var key in c.Keys.ToList())
            if ((c[key] >> 24) == 0) c[key] |= 0xFF000000u;
        // Veils and fades keep their own alpha (HeroClear is see-through), so they are added after the opaque fix.
        foreach (var (key, alpha, rgb) in new (string, uint, uint)[]
        {
            ("Scrim", 0xB0, crust), ("ScrimSaving", 0xC0, crust), ("ScrimShare", 0xC8, crust), ("ScrimDeep", 0xD8, crust),
            ("HeroFade", 0x99, crust), ("HeroClear", 0x00, crust),
            ("Strip", 0xFF, crust), ("StripShade", 0xC0, crust), ("TileFill", 0xFF, crust), ("RingDisc", 0xEE, crust), ("SeekTip", 0xD0, crust),
        })
            c[key] = alpha << 24 | (rgb & 0xFFFFFF);
        c["TimelineChosen"] = 0xFF000000u | Mix(s.Stroke, s.Subtext, 0.1);
        foreach (var (key, argb) in s.Overrides) c[key] = argb;
        return new ThemePalette(s.Id, c, s.BgEnd);
    }

    /// <summary>Today's look (beta 75): every key pinned to the value Theme.xaml has had.</summary>
    public static readonly ThemeSeed RavenSeed = new("raven",
        Base: 0x10131B, Surface: 0x191D28, SurfaceHover: 0x222736, Stroke: 0x2A3042, Text: 0xEEF1FA, Subtext: 0xA4ACC4,
        Accent: 0x8F7CFF, Success: 0x2ED47A, Warning: 0xFFB020, Danger: 0xFF7A7A)
    {
        Mantle = 0x0C0E14,
        Crust = 0x0A0C11,
        Overrides = new Dictionary<string, uint>
        {
            ["Bg"] = 0xFF10131B, ["NavBg"] = 0xFF0C0E14, ["Surface"] = 0xFF191D28, ["CardHover"] = 0xFF222736,
            ["HoverFill"] = 0x14FFFFFF, ["PressFill"] = 0x0FFFFFFF,
            ["Stroke"] = 0xFF2A3042, ["StrokeStrong"] = 0xFF3B4460, ["ControlStroke"] = 0xFF6E7898,
            ["TextPrimary"] = 0xFFEEF1FA, ["TextSecondary"] = 0xFFA4ACC4,
            ["Accent"] = 0xFF8F7CFF, ["AccentHover"] = 0xFFA394FF, ["AccentSoft"] = 0xFF21213A, ["OnAccent"] = 0xFF0A0C11,
            ["AccentPressed"] = 0xFF7A68EE, ["AccentChosen"] = 0xFF2E2E4F,
            ["Success"] = 0xFF2ED47A, ["SuccessSoft"] = 0xFF143029, ["Warning"] = 0xFFFFB020, ["WarningSoft"] = 0xFF342B1C,
            ["Danger"] = 0xFFFF7A7A, ["DangerSoft"] = 0xFF342229, ["FieldFill"] = 0xFF0E1119,
            ["Hero"] = 0xFF0A0C11, ["FloatingBar"] = 0xE80A0C11, ["Player"] = 0xFF07080C, ["Idle"] = 0xFF8F98B2,
            ["Scrim"] = 0xB005060A, ["ScrimSaving"] = 0xC005060A, ["ScrimShare"] = 0xC805060A, ["ScrimDeep"] = 0xD805060A,
            ["HeroFade"] = 0x990A0C11, ["HeroClear"] = 0x000A0C11,
            ["Strip"] = 0xFF0B0D13, ["StripShade"] = 0xC0090B10, ["TileFill"] = 0xFF090B10, ["RingDisc"] = 0xEE0B0D13,
            ["SeekTip"] = 0xD00A0C11, ["TimelineChosen"] = 0xFF3A4262,
            ["AccentText"] = 0xFF8F7CFF, ["OnVideoText"] = 0xFFEEF1FA, ["OnVideoAccent"] = 0xFF8F7CFF, ["EditorFrame"] = 0xFF10131B, // the pages' colour, as every other theme's (the player's black read as another theme: owner, 2026-11-28)
            ["Panel"] = 0xFF0A0C11, ["PanelSolid"] = 0xFF0A0C11, ["TimelineCard"] = 0xFF10131B, ["BoxFill"] = 0xFF10131B,
            ["ComboBoxBorderBrushPointerOver"] = 0xFF6E7898, ["TextControlBorderBrushPointerOver"] = 0xFF6E7898,
            ["ComboBoxBackgroundPointerOver"] = 0xFF151925, ["ComboBoxBackgroundFocused"] = 0xFF0E1119,
            ["ComboBoxBorderBrushFocused"] = 0xFF3B4460, ["TextControlBackgroundPointerOver"] = 0xFF151925,
            ["TextControlBackgroundFocused"] = 0xFF0E1119,
            ["ComboBoxBackgroundDisabled"] = 0xFF191D28, ["ComboBoxBorderBrushDisabled"] = 0xFF2A3042,
            ["TextControlBackgroundDisabled"] = 0xFF191D28, ["TextControlBorderBrushDisabled"] = 0xFF2A3042,
            ["ComboBoxDropDownBackground"] = 0xFF191D28, ["ComboBoxDropDownBorderBrush"] = 0xFF2A3042,
            ["ComboBoxItemBackgroundSelected"] = 0xFF262B3C, ["ContextMenuBackground"] = 0xFF191D28,
            ["ContextMenuBorderBrush"] = 0xFF2A3042, ["FlyoutBackground"] = 0xFF191D28, ["FlyoutBorderBrush"] = 0xFF2A3042,
            ["ToolTipBackground"] = 0xFF191D28, ["ToolTipBorderBrush"] = 0xFF2A3042,
        },
    };
}
