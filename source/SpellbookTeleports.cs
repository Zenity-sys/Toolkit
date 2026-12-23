using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace KavrosClueHelper
{
    public sealed class SpellbookTeleport : CompassPosition
    {
        public string Spellbook;
        public string Key;
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Spellbook)) return Name;
            return Spellbook + ": " + Name;
        }
        public bool MatchesQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return false;
            string text = query.Trim();
            if (Name != null && Name.StartsWith(text, StringComparison.OrdinalIgnoreCase)) return true;
            if (ToString().StartsWith(text, StringComparison.OrdinalIgnoreCase)) return true;
            if (Spellbook != null && Spellbook.StartsWith(text, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }

    public static class SpellbookTeleports
    {
        public static readonly string[] Spellbooks = { "All", "Standard", "Ancient", "Lunar" };

        public static List<SpellbookTeleport> Load(string assets)
        {
            string file = Path.Combine(assets ?? "", "compass", "spellbook-teleports.tsv");
            if (!File.Exists(file)) return new List<SpellbookTeleport>();
            return Read(File.ReadAllLines(file));
        }

        public static List<SpellbookTeleport> Read(IEnumerable<string> lines)
        {
            var list = new List<SpellbookTeleport>();
            if (lines == null) return list;
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#")) continue;
                string[] p = line.Split('\t');
                int x, y; double radius;
                if (p.Length < 6) continue;
                if (!Int32.TryParse(p[2].Trim(), out x) || !Int32.TryParse(p[3].Trim(), out y)) continue;
                if (!Double.TryParse(p[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out radius)) continue;
                list.Add(new SpellbookTeleport {
                    Name = p[0].Trim(),
                    Spellbook = p[1].Trim(),
                    X = x, Y = y, Radius = radius,
                    Key = p[5].Trim()
                });
            }
            return list;
        }

        public static bool OnCompassMap(CompassPosition position)
        {
            return position != null && position.X >= 2031 && position.X <= 4079 && position.Y >= 2543 && position.Y <= 4079;
        }
    }
}
