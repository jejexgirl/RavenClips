using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Raven.Settings;

namespace Raven.App;

/// <summary>
/// Raven's mark: a rounded plate in the window's brown, a raven in the theme color. Drawn for the
/// settings window and for app.ico (<c>Raven.exe --write-icon</c>).
/// </summary>
public static class AppIconArt
{
    public static readonly int[] Sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];

    /// <summary>
    /// The ring's arcs (start, sweep; degrees clockwise from 3 o'clock), measured from the logo in the window's sidebar
    /// (an 18 px circle with StrokeDashArray "6 1.4"), so the icons look the same.
    /// </summary>
    static readonly (float Start, float Sweep)[] Arcs = [(354.5f, 101.5f), (118.5f, 95.5f), (236.5f, 95.5f)];

    /// <summary>The ring, its centre line on <paramref name="box"/>.</summary>
    public static void DrawRing(Graphics g, Pen pen, RectangleF box)
    {
        foreach (var (start, sweep) in Arcs)
            g.DrawArc(pen, box, start, sweep);
    }

    /// <summary>The raven's outline (facing right) in a 0..100 square; its eye is a circle at <see cref="Eye"/>.</summary>
    public static readonly PointF[] RavenOutline =
    [
        new(97f, 47f), new(96.7f, 46.5f), new(96f, 45.3f), new(94.9f, 43.6f), new(93.7f, 41.7f), new(92.3f, 39.7f),
        new(91f, 38f), new(89.7f, 36.5f), new(88.3f, 34.9f), new(86.8f, 33.4f), new(85.2f, 31.9f), new(83.6f, 30.4f),
        new(82f, 29f), new(80.4f, 27.7f), new(78.8f, 26.4f), new(77.1f, 25.2f), new(75.4f, 24f), new(73.7f, 23f),
        new(72f, 22f), new(70.2f, 21.1f), new(68.4f, 20.2f), new(66.6f, 19.4f), new(64.7f, 18.7f), new(62.8f, 18.2f),
        new(61f, 18f), new(59.1f, 18f), new(57.3f, 18.3f), new(55.4f, 18.7f), new(53.5f, 19.3f), new(51.7f, 20.1f),
        new(50f, 21f), new(48.4f, 22.1f), new(46.9f, 23.4f), new(45.4f, 24.8f), new(44f, 26.4f), new(42.5f, 28.1f),
        new(41f, 30f), new(39.4f, 32f), new(37.8f, 34.2f), new(36.1f, 36.5f), new(34.4f, 38.9f), new(32.7f, 41.4f),
        new(31f, 44f), new(29.2f, 46.6f), new(27.4f, 49.4f), new(25.6f, 52.2f), new(23.8f, 55.1f), new(21.9f, 58.1f),
        new(20f, 61f), new(18f, 64f), new(15.9f, 67f), new(13.7f, 70.1f), new(11.6f, 73.1f), new(9.7f, 76.1f),
        new(8f, 79f), new(6.5f, 82.2f), new(5.1f, 85.7f), new(3.9f, 89.1f), new(2.9f, 92.1f), new(2.2f, 94.2f),
        new(2f, 95f), new(2.6f, 94.8f), new(4.1f, 94.3f), new(6.4f, 93.6f), new(9f, 92.7f), new(11.6f, 91.8f),
        new(14f, 91f), new(16.2f, 90.2f), new(18.5f, 89.4f), new(20.9f, 88.6f), new(23.3f, 87.7f), new(25.6f, 86.8f),
        new(28f, 86f), new(30.4f, 85.2f), new(32.7f, 84.4f), new(35.1f, 83.6f), new(37.5f, 82.8f), new(39.8f, 81.9f),
        new(42f, 81f), new(44.2f, 80f), new(46.3f, 78.9f), new(48.4f, 77.8f), new(50.4f, 76.6f), new(52.3f, 75.4f),
        new(54f, 74f), new(55.6f, 72.5f), new(57.1f, 70.8f), new(58.5f, 69f), new(59.8f, 67.2f), new(60.9f, 65.5f),
        new(62f, 64f), new(62.8f, 62.6f), new(63.4f, 61.3f), new(63.9f, 60.1f), new(64.4f, 58.9f), new(65f, 57.9f),
        new(66f, 57f), new(67.3f, 56.3f), new(68.8f, 55.7f), new(70.5f, 55.2f), new(72.3f, 54.9f), new(74.1f, 54.5f),
        new(76f, 54f), new(77.9f, 53.5f), new(80f, 53f), new(82.1f, 52.6f), new(84.1f, 52.1f), new(86.2f, 51.6f),
        new(88f, 51f), new(89.9f, 50.3f), new(91.9f, 49.4f), new(93.8f, 48.6f), new(95.4f, 47.8f), new(96.6f, 47.2f)
    ];

    /// <summary>The raven's eye: centre and radius in the 0..100 square.</summary>
    public static readonly (float X, float Y, float R) Eye = (64f, 31f, 3.4f);

    public static Bitmap Draw(int size, uint accent)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);
        float d = size * 0.44f, w = size - 1;
        Color plateColor = TrayMenu.Rgb(ThemeColors.BrandPlate);
        using (var plate = GdiShapes.Rounded(new RectangleF(0, 0, w, w), d / 2))
        {
            using var fill = new SolidBrush(plateColor);
            g.FillPath(fill, plate);
        }
        // The raven fills 62% of the plate, a hair up and to the right (its tail is long, its beak points that way).
        float box = size * 0.62f, off = (size - box) / 2, scale = box / 100f, nudgeX = size * 0.01f, nudgeY = -size * 0.01f;
        PointF At(float x, float y) => new(off + x * scale + nudgeX, off + y * scale + nudgeY);
        using (var brush = new SolidBrush(TrayMenu.Rgb(accent)))
        {
            g.FillPolygon(brush, RavenOutline.Select(p => At(p.X, p.Y)).ToArray());
        }
        using (var eye = new SolidBrush(plateColor))
        {
            var c = At(Eye.X, Eye.Y);
            float r = Eye.R * scale;
            g.FillEllipse(eye, c.X - r, c.Y - r, 2 * r, 2 * r);
        }
        return bmp;
    }

    /// <summary>An .ico file (PNG frames) with the mark at every size in <see cref="Sizes"/>.</summary>
    public static byte[] Ico(uint accent = ThemeColors.Brand)
    {
        var frames = Sizes.Select(s =>
        {
            using var bmp = Draw(s, accent);
            using var png = new MemoryStream();
            bmp.Save(png, ImageFormat.Png);
            return png.ToArray();
        }).ToList();
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write((ushort)0);
        w.Write((ushort)1);
        w.Write((ushort)Sizes.Length);
        int offset = 6 + 16 * Sizes.Length;
        for (int i = 0; i < Sizes.Length; i++)
        {
            byte side = (byte)(Sizes[i] >= 256 ? 0 : Sizes[i]);
            w.Write(side);
            w.Write(side);
            w.Write((byte)0);
            w.Write((byte)0);
            w.Write((ushort)1);
            w.Write((ushort)32);
            w.Write((uint)frames[i].Length);
            w.Write((uint)offset);
            offset += frames[i].Length;
        }
        foreach (var f in frames)
            w.Write(f);
        w.Flush();
        return ms.ToArray();
    }

}
