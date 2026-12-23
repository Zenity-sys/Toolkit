using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace KavrosClueHelper
{
    internal static class SpellbookIcons
    {
        public static bool Visible = true;
        private static readonly Dictionary<string, Bitmap> cache = new Dictionary<string, Bitmap>();
        private static readonly List<SpellbookTeleport> spots = new List<SpellbookTeleport>();
        private static string spotsFrom;

        public static string Resolve(string assets, SpellbookTeleport teleport)
        {
            if (teleport == null || string.IsNullOrEmpty(teleport.Key) || string.IsNullOrEmpty(assets)) return null;
            string file = Path.Combine(assets, "map-icons", "spellbook", teleport.Key + ".png");
            return File.Exists(file) ? file : null;
        }

        public static void DrawInView(Graphics g, Rectangle box, float cx, float cy, float span, float panX, float panY, string assets)
        {
            if (!Visible || g == null || string.IsNullOrEmpty(assets) || span <= 0 || box.Width < 8) return;
            Ensure(assets);
            foreach (SpellbookTeleport teleport in spots)
            {
                PointF screen;
                if (!LodestoneIcons.InView(box, cx, cy, span, panX, panY, teleport.X, teleport.Y, out screen)) continue;
                Draw(g, screen, teleport, false, assets);
            }
        }

        public static void Draw(Graphics g, PointF p, SpellbookTeleport teleport, bool selected, string assets)
        {
            Bitmap icon = Load(assets, teleport);
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            if (icon != null) g.DrawImage(icon, p.X - 11, p.Y - 11, 22, 22);
            else
            {
                Color edge = Edge(teleport);
                using (Brush fill = new SolidBrush(Color.FromArgb(24, 36, 48))) g.FillRectangle(fill, p.X - 10, p.Y - 10, 20, 20);
                using (Pen ring = new Pen(edge, 1.5F)) g.DrawRectangle(ring, p.X - 10, p.Y - 10, 20, 20);
            }
            if (selected) using (Pen pen = new Pen(Color.Lime, 2.5F)) g.DrawRectangle(pen, p.X - 13, p.Y - 13, 26, 26);
            g.Restore(state);
        }

        private static Color Edge(SpellbookTeleport teleport)
        {
            string book = teleport == null ? "" : teleport.Spellbook;
            if (book == "All") return Color.FromArgb(92, 214, 118);
            if (book == "Ancient") return Color.FromArgb(196, 122, 232);
            if (book == "Lunar") return Color.FromArgb(232, 196, 96);
            return Color.FromArgb(96, 176, 232);
        }

        private static void Ensure(string assets)
        {
            if (spotsFrom == assets) return;
            spots.Clear();
            spotsFrom = assets;
            foreach (SpellbookTeleport teleport in SpellbookTeleports.Load(assets))
                if (SpellbookTeleports.OnCompassMap(teleport)) spots.Add(teleport);
        }

        private static Bitmap Load(string assets, SpellbookTeleport teleport)
        {
            if (teleport == null || string.IsNullOrEmpty(teleport.Key)) return null;
            Bitmap found;
            if (cache.TryGetValue(teleport.Key, out found)) return found;
            string file = Resolve(assets, teleport);
            if (file == null) { cache[teleport.Key] = null; return null; }
            using (Bitmap loaded = new Bitmap(file)) found = new Bitmap(loaded);
            cache[teleport.Key] = found;
            return found;
        }
    }
}
