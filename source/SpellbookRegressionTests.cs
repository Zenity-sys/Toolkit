using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace KavrosClueHelper
{
    public static class SpellbookRegressionTests
    {
        private static int assertions;
        private static void Check(bool condition, string message)
        {
            assertions++;
            if (!condition) throw new Exception("FAILED: " + message);
        }
        public static int Run(string report)
        {
            try
            {
                string assets = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
                if (!File.Exists(Path.Combine(assets, "compass", "world.png"))) assets = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "assets"));
                Check(File.Exists(Path.Combine(assets, "compass", "spellbook-teleports.tsv")), "spellbook teleport table is installed");
                var session = new CompassSession(assets);
                Check(session.Positions.Count == 28, "lodestone list stays at 28");
                Check(session.Teleports.Count == 41, "all requested solo spellbook teleports are loaded");
                string[] forbidden = { "Home Teleport", "House Teleport", "War's Retreat", "Wendlewick", "Tele-other", "Tele Group", "Tele-group", "lodestone" };
                foreach (string bad in forbidden)
                    Check(!session.Teleports.Any(t => t.Name.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0 || t.ToString().IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0), "spellbook list omits " + bad);
                Check(session.Teleports.Any(t => t.Name == "Max Guild" && t.X == 2276 && t.Y == 3327), "Max Guild lands in the Prifddinas garden");
                Check(session.Teleports.Any(t => t.Name == "Varrock Teleport" && t.X == 3211 && t.Y == 3434), "Varrock Teleport uses the square landing");
                Check(session.Teleports.Any(t => t.Name == "Paddewwa" && t.Y == 9882), "Paddewwa keeps the Edgeville Dungeon landing");
                Check(session.Teleports.Any(t => t.Name == "Moonclan" && t.X == 2112 && t.Y == 3916), "Moonclan lands on Lunar Isle");
                Check(session.Teleports.Any(t => t.Name == "Western Kharazi Jungle Teleport" && t.Spellbook == "Lunar" && t.X == 2803 && t.Y == 2917), "Western Kharazi Jungle Teleport uses the wiki landing");
                Check(session.Teleports.Any(t => t.Name == "Mountain Camp Teleport" && t.Spellbook == "Lunar" && t.X == 2785 && t.Y == 3664), "Mountain Camp Teleport uses the wiki landing");
                Check(session.Teleports.Any(t => t.Name == "North-western Anachronia Teleport" && t.Spellbook == "Standard" && t.X == 5316 && t.Y == 2494), "North-western Anachronia Teleport uses the wiki surface landing");
                Check(session.Teleports.Any(t => t.Name == "Eastern Anachronia Teleport" && t.Spellbook == "Standard" && t.X == 5600 && t.Y == 2331), "Eastern Anachronia Teleport uses the wiki surface landing");
                Check(session.Teleports.Select(t => t.Spellbook).Distinct().OrderBy(s => s).SequenceEqual(new[] { "All", "Ancient", "Lunar", "Standard" }), "every teleport is labelled by spellbook");
                foreach (SpellbookTeleport teleport in session.Teleports)
                {
                    string icon = SpellbookIcons.Resolve(assets, teleport);
                    Check(icon != null && File.Exists(icon), "icon file for " + teleport.Name);
                    using (Bitmap image = new Bitmap(icon))
                        Check(image.Width >= 24 && image.Height >= 24 && image.GetPixel(0, 0).A == 0, "icon for " + teleport.Name + " is a transparent badge");
                }
                Check(session.Teleports.Count(SpellbookTeleports.OnCompassMap) >= 30, "most spellbook landings sit on the compass map");
                Check(!session.Teleports.Where(t => t.Name == "Mazcab" || t.Name == "Anachronia Teleport" || t.Name == "North-western Anachronia Teleport" || t.Name == "Eastern Anachronia Teleport" || t.Name == "Lost Grove" || t.Name == "Paddewwa").Any(SpellbookTeleports.OnCompassMap), "off-map and dungeon landings stay off the surface compass map");
                Check(session.Teleports.Where(t => t.Name == "Western Kharazi Jungle Teleport" || t.Name == "Mountain Camp Teleport").All(SpellbookTeleports.OnCompassMap), "Kharazi and Mountain Camp land on the compass map");

                string prefsPath = Path.Combine(Path.GetTempPath(), "kavros-spellbook-" + DateTime.UtcNow.Ticks.ToString() + ".txt");
                try
                {
                    var prefs = new OverlayPreferences(prefsPath);
                    Check(prefs.ShowSpellbookTeleports, "spellbook teleport icons default to on");
                    prefs.ShowSpellbookTeleports = false;
                    prefs.Save();
                    Check(!new OverlayPreferences(prefsPath).ShowSpellbookTeleports, "turning spellbook icons off persists");
                    prefs.ShowSpellbookTeleports = true;
                    prefs.Save();
                    Check(new OverlayPreferences(prefsPath).ShowSpellbookTeleports, "turning spellbook icons on persists");
                }
                finally { try { if (File.Exists(prefsPath)) File.Delete(prefsPath); } catch (IOException) { } }

                using (var map = new CompassMap(assets))
                {
                    map.Size = new Size(380, 260);
                    map.SetSession(session, false);
                    map.Overview();
                    SpellbookTeleport varrock = session.Teleports.Single(t => t.Name == "Varrock Teleport");
                    PointF pixel = map.ToScreen(varrock.Point);
                    Check(map.HitLodestone(Point.Round(pixel)) == varrock, "clicking a spellbook icon selects that teleport");
                    map.ShowSpellbookTeleports = false;
                    Check(map.HitLodestone(Point.Round(pixel)) == null || !(map.HitLodestone(Point.Round(pixel)) is SpellbookTeleport), "hiding spellbook icons stops those map clicks");
                    CompassPosition edgeville = session.Positions.Single(p => p.Name == "Edgeville lodestone");
                    Check(map.HitLodestone(Point.Round(map.ToScreen(edgeville.Point))) == edgeville, "lodestone icons stay clickable when spellbook icons are hidden");
                    map.ShowSpellbookTeleports = true;
                }

                string panelPrefs = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(report)), "unused-spellbook-prefs.txt");
                using (var panel = new FloatingCluePanel(assets, session, new OverlayPreferences(panelPrefs)))
                {
                    panel.SetCompass(false);
                    ComboBox picker = panel.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<ComboBox>()).Single(c => c.Name == "SpellbookPicker");
                    Check(picker.Items.OfType<SpellbookTeleport>().Count() == 41, "compass spellbook dropdown lists every teleport");
                    Check(picker.Items.OfType<SpellbookTeleport>().Any(t => t.ToString() == "Standard: Varrock Teleport"), "dropdown labels teleports by spellbook");
                    Check(picker.Items.OfType<SpellbookTeleport>().Any(t => t.ToString() == "Ancient: Paddewwa"), "dropdown includes Ancient teleports");
                    Check(picker.Items.OfType<SpellbookTeleport>().Any(t => t.ToString() == "Lunar: Ourania"), "dropdown includes Lunar teleports");
                    Check(picker.Items.OfType<SpellbookTeleport>().Any(t => t.ToString() == "All: Max Guild"), "dropdown includes all-spellbook teleports");
                    SpellbookTeleport camelot = picker.Items.OfType<SpellbookTeleport>().Single(t => t.Name == "Camelot Teleport");
                    picker.SelectedItem = camelot;
                    NumericUpDown x = panel.Controls.OfType<NumericUpDown>().Single(n => n.Maximum == 6400);
                    NumericUpDown y = panel.Controls.OfType<NumericUpDown>().Single(n => n.Maximum == 12800);
                    Label heading = (Label)panel.Controls["CompassHeading"];
                    Check(x.Top <= 40 && y.Top <= 40 && x.Left > heading.Right && y.Left > x.Right, "X and Y sit on the heading row without covering the bearing");
                    Check(x.Value == 2759 && y.Value == 3478, "choosing a spellbook teleport fills the same start coordinates as a lodestone");
                    var map = panel.Controls.OfType<CompassMap>().Single();
                    Check(map.SelectedOrigin == camelot, "choosing a spellbook teleport marks that map icon");
                    Check(picker.BackColor.ToArgb() == KavrosTheme.Input.ToArgb() && picker.ForeColor.ToArgb() == KavrosTheme.Text.ToArgb(), "spellbook dropdown uses the dark input background and light text");
                    ComboBox lodestones = panel.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<ComboBox>()).Single(c => c.Name == "LodestonePicker");
                    Check(lodestones.BackColor.ToArgb() == KavrosTheme.Input.ToArgb() && lodestones.ForeColor.ToArgb() == KavrosTheme.Text.ToArgb(), "lodestone dropdown uses the dark input background and light text");
                    Check(picker.Width == lodestones.Width && picker.Height == lodestones.Height, "the two compass dropdowns are the same width and height");
                    Check(picker.Top >= lodestones.Bottom, "the two compass dropdowns stack cleanly under the map");
                    Button save = panel.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<Button>()).Single(b => b.Text == "Save");
                    Check(save.Left >= lodestones.Right && save.Width >= 60, "Save stays beside the lodestone dropdown");
                    Check(picker.Items.OfType<SpellbookTeleport>().Any(t => t.Name == "Western Kharazi Jungle Teleport") && picker.Items.OfType<SpellbookTeleport>().Any(t => t.Name == "Mountain Camp Teleport") && picker.Items.OfType<SpellbookTeleport>().Any(t => t.Name == "North-western Anachronia Teleport") && picker.Items.OfType<SpellbookTeleport>().Any(t => t.Name == "Eastern Anachronia Teleport"), "dropdown includes the four added solo teleports");
                    typeof(CompassMap).GetMethod("OnMouseDown", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(map, new object[] { new MouseEventArgs(MouseButtons.Left, 1, 150, 12, 0) });
                    typeof(CompassMap).GetMethod("OnMouseUp", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(map, new object[] { new MouseEventArgs(MouseButtons.Left, 1, 150, 12, 0) });
                    Check(!map.ShowSpellbookTeleports && !SpellbookIcons.Visible, "the compass Spellbooks button hides spellbook icons immediately");
                    typeof(CompassMap).GetMethod("OnMouseDown", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(map, new object[] { new MouseEventArgs(MouseButtons.Left, 1, 150, 12, 0) });
                    typeof(CompassMap).GetMethod("OnMouseUp", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(map, new object[] { new MouseEventArgs(MouseButtons.Left, 1, 150, 12, 0) });
                    Check(map.ShowSpellbookTeleports && SpellbookIcons.Visible, "the compass Spellbooks button restores spellbook icons immediately");
                }

                using (var form = new PuzzleSuiteForm(new OverlayPreferences(Path.Combine(Path.GetTempPath(), "kavros-spellbook-settings-" + DateTime.UtcNow.Ticks.ToString() + ".txt")), false))
                {
                    Check(form.Controls.Find("SpellbookTeleports", true).Length == 0, "Settings does not host the spellbook teleport toggle");
                }

                File.AppendAllText(report, "SPELLBOOK TELEPORT PASS: " + assertions + " assertions.\r\n");
                return 0;
            }
            catch (Exception e)
            {
                File.AppendAllText(report, e + "\r\n");
                return 1;
            }
        }
        public static int Render(string directory)
        {
            try
            {
                Directory.CreateDirectory(directory);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                string assets = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
                var session = new CompassSession(assets);
                string prefsPath = Path.Combine(directory, "spellbook-render-prefs.txt");
                var prefs = new OverlayPreferences(prefsPath) { SeenNotes = AppBranding.DisplayVersion, ShowSpellbookTeleports = true };
                using (var panel = new FloatingCluePanel(assets, session, prefs))
                {
                    panel.StartPosition = FormStartPosition.Manual;
                    panel.Location = new Point(40, 40);
                    panel.Show();
                    panel.SetCompass(false);
                    DateTime stamp = DateTime.UtcNow.AddMilliseconds(-400);
                    for (int i = 0; i < 3; i++) session.Observe(new CompassReading { Angle = 0.7, Error = 0.01 }, stamp.AddMilliseconds(i * 125));
                    panel.RefreshCompass(false);
                    ComboBox lodestonePicker = panel.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<ComboBox>()).Single(c => c.Name == "LodestonePicker");
                    lodestonePicker.SelectedItem = session.Positions.Single(p => p.Name == "Varrock lodestone");
                    panel.Refresh();
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(250);
                    Application.DoEvents();
                    SaveScreen(panel, Path.Combine(directory, "compass-dropdowns-closed.png"), 0);
                    SaveScreen(panel, Path.Combine(directory, "compass-spellbook-toggles-on.png"), 0);
                    ClickCombo(lodestonePicker);
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(200);
                    Application.DoEvents();
                    if (!lodestonePicker.DroppedDown) throw new Exception("Lodestone dropdown closed after the click.");
                    SaveScreen(panel, Path.Combine(directory, "compass-lodestone-dropdown-open.png"), 280);
                    lodestonePicker.DroppedDown = false;
                    Application.DoEvents();
                    ComboBox picker = panel.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<ComboBox>()).Single(c => c.Name == "SpellbookPicker");
                    ClickCombo(picker);
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(200);
                    Application.DoEvents();
                    if (!picker.DroppedDown) throw new Exception("Spellbook dropdown closed after the click.");
                    SaveScreen(panel, Path.Combine(directory, "compass-spellbook-dropdown-open.png"), 320);
                    ShowDropdownItem(picker, "North-western Anachronia Teleport");
                    Application.DoEvents();
                    if (!picker.DroppedDown) throw new Exception("Spellbook dropdown closed while showing the Anachronia teleports.");
                    SaveScreen(panel, Path.Combine(directory, "compass-spellbook-dropdown-anachronia.png"), 320);
                    ShowDropdownItem(picker, "Western Kharazi Jungle Teleport");
                    Application.DoEvents();
                    if (!picker.DroppedDown) throw new Exception("Spellbook dropdown closed while showing the Lunar teleports.");
                    SaveScreen(panel, Path.Combine(directory, "compass-spellbook-dropdown-lunar.png"), 320);
                    picker.DroppedDown = false;
                    var map = panel.Controls.OfType<CompassMap>().Single();
                    map.Overview();
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-overview-spellbooks-on.png"));
                    Zoom(map, 3211, 3434, 280);
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-varrock-spellbooks-on.png"));
                    Zoom(map, 2660, 3303, 320);
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-ardougne-spellbooks-on.png"));
                    Zoom(map, 2973, 3900, 360);
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-wilderness-spellbooks-on.png"));
                    Zoom(map, 2803, 2917, 280);
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-kharazi-spellbooks-on.png"));
                    Zoom(map, 2785, 3664, 280);
                    Application.DoEvents();
                    SaveControl(map, Path.Combine(directory, "compass-map-mountain-camp-spellbooks-on.png"));
                    panel.ApplySpellbookTeleports(false);
                    map.Overview();
                    Application.DoEvents();
                    SaveScreen(panel, Path.Combine(directory, "compass-spellbook-toggle-off.png"), 0);
                    SaveControl(map, Path.Combine(directory, "compass-map-spellbooks-off.png"));
                    panel.ApplySpellbookTeleports(true);
                    panel.SetPuzzle(new DetectedPuzzle { Kind = PuzzleKind.EmoteClue, Master = MasterClues.ById(242) }, "");
                    Application.DoEvents();
                    SaveScreen(panel, Path.Combine(directory, "master-map-spellbook-icons.png"), 0);
                }
                using (var form = new PuzzleSuiteForm(new OverlayPreferences(Path.Combine(directory, "spellbook-settings-prefs.txt")) { SeenNotes = AppBranding.DisplayVersion }, false))
                {
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new Point(40, 40);
                    form.Show();
                    Application.DoEvents();
                    try { SaveScreen(form, Path.Combine(directory, "settings-without-spellbook-toggle.png"), 0); }
                    catch (Exception) { SaveForm(form, Path.Combine(directory, "settings-without-spellbook-toggle.png")); }
                }
                return 0;
            }
            catch (Exception e)
            {
                File.WriteAllText(Path.Combine(directory, "spellbook-render-error.txt"), e.ToString());
                return 1;
            }
        }
        private static void ShowDropdownItem(ComboBox combo, string name)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                SpellbookTeleport item = combo.Items[i] as SpellbookTeleport;
                if (item != null && item.Name == name) { combo.SelectedIndex = Math.Max(0, i - 1); return; }
            }
        }
        private static void ClickCombo(ComboBox combo)
        {
            Rectangle screen = combo.RectangleToScreen(combo.ClientRectangle);
            int x = screen.Right - 8;
            int y = screen.Top + screen.Height / 2;
            var start = new System.Diagnostics.ProcessStartInfo("xdotool", "mousemove " + x + " " + y + " click 1") { UseShellExecute = false };
            using (var process = System.Diagnostics.Process.Start(start)) process.WaitForExit();
        }
        private static void Zoom(CompassMap map, float x, float y, double span)
        {
            typeof(CompassMap).GetField("centre", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(map, new PointF(x, y));
            typeof(CompassMap).GetField("span", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(map, span);
            map.Invalidate();
        }
        private static void SaveForm(Form form, string file)
        {
            using (Bitmap image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                image.Save(file);
            }
        }
        private static void SaveControl(Control control, string file)
        {
            using (Bitmap image = new Bitmap(control.Width, control.Height))
            {
                control.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                image.Save(file);
            }
        }
        private static void SaveScreen(Form form, string file, int extraHeight)
        {
            using (Bitmap image = new Bitmap(form.Width, form.Height + extraHeight))
            using (Graphics g = Graphics.FromImage(image))
            {
                g.CopyFromScreen(form.Left, form.Top, 0, 0, image.Size);
                image.Save(file);
            }
        }
    }
}
