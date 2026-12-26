using System;
using System.Drawing;

namespace KavrosClueHelper
{
    internal static class ReleaseNotes
    {
        internal static bool IsNewer(string seen, string current)
        {
            Version now, last;
            if (!TryParse(current, out now)) return false;
            if (!TryParse(seen, out last)) return true;
            return now > last;
        }
        static bool TryParse(string text, out Version version)
        {
            version = null;
            if (string.IsNullOrEmpty(text)) return false;
            string value = text.Trim();
            if (value.StartsWith("v") || value.StartsWith("V")) value = value.Substring(1);
            string[] parts = value.Split('.');
            if (parts.Length < 2) return false;
            int major, minor, patch = 0;
            if (!int.TryParse(parts[0], out major) || !int.TryParse(parts[1], out minor)) return false;
            if (parts.Length >= 3 && !int.TryParse(parts[2], out patch)) return false;
            version = new Version(major, minor, patch);
            return true;
        }
        internal static string Text()
        {
            return "v0.9.22\r\n"
                + "Northern Burthorpe drawers now say to pickpocket Penda for the key. You must have the clue. Drag the edge of the floating clue panel to make it bigger. The size is kept after a restart.\r\n"
                + "\r\n"
                + "v0.9.21\r\n"
                + "Compass dropdowns stay open when clicked. The two compass dropdowns are the same size and back to the dark colour. Four missing spellbook teleports were added: Western Kharazi Jungle, Mountain Camp, North-western Anachronia, and Eastern Anachronia.\r\n"
                + "\r\n"
                + "v0.9.20\r\n"
                + "Compass clues now have spellbook teleports, with map icons and a Spellbooks toggle beside Lodestones.\r\n"
                + "\r\n"
                + "v0.9.19\r\n"
                + "Ourania altar clue tidied up: removed the slow Amulet of farming route.\r\n"
                + "\r\n"
                + "v0.9.18\r\n"
                + "Faster routes for the Falador standing stones (Flickering Wisp), the Ourania altar (Lunar Ourania Teleport) and the Ice Mountain Oracle (Icefiends). Taverley Summoning teleport name corrected.\r\n"
                + "\r\n"
                + "v0.9.17\r\n"
                + "East of the Ranging Guild is now recognised, including on DarkScape. It was wrongly shown as the Champions' Guild.\r\n"
                + "\r\n"
                + "v0.9.16\r\n"
                + "Clicking Clue Helper in Companion opens the panel full size, even if it was collapsed. DarkScape lockbox boxes sit on the tiles, and the click numbers count down while a tile is highlighted.\r\n"
                + "\r\n"
                + "v0.9.15\r\n"
                + "Auto capture finds the Kavros client again, including when Windows hides the process name. Notepad, browsers, and other programs are still skipped when Kavros is only in the title.\r\n"
                + "\r\n"
                + "v0.9.14\r\n"
                + "DarkScape lockboxes and treasure maps are read when DarkScape is selected in Settings. Settings has separate Modern, DarkScape, and Legacy buttons. When an update is ready, the clue panel shows it without taking focus from Kavros. Auto capture stays on the game client, so Notepad and other programs are not picked up just because the title mentions Kavros.\r\n"
                + "\r\n"
                + "v0.9.13\r\n"
                + "Finding a puzzle or a scan no longer takes focus away from Kavros. The first lockbox on a large window shows up sooner. Scan clues note that live tracking can be finicky, and you can click spots on the map to cross them off. The Prifddinas scan lists ;;prif as the fastest way there.\r\n"
                + "\r\n"
                + "v0.9.12\r\n"
                + "What's new stays on the clue panel until you press Got it. Lockboxes are found during live play on a 1440p client, and the numbers update as soon as you click.\r\n"
                + "\r\n"
                + "v0.9.11\r\n"
                + "DarkScape sliding puzzles are found while the side panel is open. A Celtic Knot whose top edge is the only full line of parchment is found on the first look. The clue panel can open at launch, and the helper can start without a tray icon.\r\n"
                + "\r\n"
                + "v0.9.10\r\n"
                + "Celtic Knot guidance appears on the first clean look, including when it asks you to turn one ring. The click counts update as soon as a ring settles.\r\n"
                + "\r\n"
                + "v0.9.9\r\n"
                + "Celtic Knot puzzles are found on the angled window, on Modern and DarkScape.\r\n"
                + "\r\n"
                + "v0.9.8\r\n"
                + "Towers puzzles are detected during live play. Each look checks the Towers board first, so a full-size client no longer skips it.\r\n";
        }
    }

    internal static class WhatsNewLayout
    {
        internal const int BannerHeight = 168;
        internal const int Side = 12;
        internal const int Bottom = 12;
        internal const int Pad = 8;
        internal const int Header = 32;
        internal const int ClientGap = 14;
        internal const int PanelGap = 12;
        internal const int PanelBottom = 12;
        // The idle card already keeps 10 px under the button row. The notes
        // replace that tail with a 12 px gap, the banner, and 12 px below it.
        internal static int PanelExtra { get { return PanelGap + BannerHeight + PanelBottom - 10; } }
        internal static int Extra { get { return BannerHeight + Bottom; } }
        internal static Rectangle Host(Size client)
        {
            int y = client.Height - AppBranding.FooterHeight - Bottom - BannerHeight;
            int width = Math.Max(40, client.Width - Side * 2);
            return new Rectangle(Side, Math.Max(0, y), width, BannerHeight);
        }
        // Inside the banner, under the header, with padding on the sides and the bottom.
        internal static Rectangle Body(Rectangle host)
        {
            return new Rectangle(Pad, Header, Math.Max(20, host.Width - Pad * 2), Math.Max(20, host.Height - Header - Pad));
        }
    }
}
