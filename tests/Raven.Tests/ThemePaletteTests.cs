using System.Windows.Media;
using Raven.Settings;

namespace Raven.Tests;

public static class ThemePaletteTests
{
    [Test]
    public static void The_raven_palette_is_todays_theme_to_the_shade() => OnSta(() =>
    {
        var theme = (System.Windows.ResourceDictionary)System.Windows.Application.LoadComponent(
            new Uri("/Raven;component/Ui/Theme.xaml", UriKind.Relative));
        var palette = ThemePalette.From(ThemePalette.RavenSeed);
        int checkedKeys = 0;
        foreach (System.Collections.DictionaryEntry e in theme)
        {
            if (e.Key is not string key || e.Value is not SolidColorBrush brush) continue;
            var c = brush.Color;
            uint argb = ((uint)c.A << 24) | ((uint)c.R << 16) | ((uint)c.G << 8) | c.B;
            Assert.Equal(argb, palette[key], $"Theme.xaml's {key}");
            checkedKeys++;
        }
        Assert.True(checkedKeys >= 48, $"read Theme.xaml's brushes ({checkedKeys})");
        Assert.True(palette.Keys.Count >= checkedKeys, "the palette has every key");
        Assert.Equal(0x8F7CFFu, ThemeColors.Accent, "Accent");
        Assert.Equal(0x10131Bu, ThemeColors.Background, "Background");
        Assert.Equal(ThemeColors.Mix(0x8F7CFF, 0x10131B, 0.12), ThemeColors.Pressed, "Pressed");
        Assert.Equal(0x8F7CFFu, ThemeColors.Brand, "Brand");
    });
}
