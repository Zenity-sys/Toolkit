using System;
using System.Drawing;
using System.Windows.Forms;

namespace KavrosClueHelper
{
    public sealed partial class FloatingCluePanel
    {
        private void ApplyOverlayPolish()
        {
            ((PaintedLabel)title).Renderer = DrawOverlayTitle;
            title.AccessibleName = "Clue status";
            summary.Font = KavrosTheme.Ui(9.5F, false);
            heading.Font = KavrosTheme.Ui(9F, true);
            summary.ForeColor = KavrosTheme.Ok;
            foreach (Control c in footer.Controls)
            {
                OpaqueButton b = c as OpaqueButton;
                if (b == null) continue;
                b.Tone = b.Text == "Rescan" ? ButtonTone.Primary : ButtonTone.Secondary;
            }
            foreach (Control c in Controls)
            {
                OpaqueButton b = c as OpaqueButton;
                if (b != null) { b.Tone = ButtonTone.Ghost; if (b.Top < title.Bottom) b.Surface = KavrosTheme.BgRaise; }
                NumericUpDown number = c as NumericUpDown;
                if (number != null) { number.BackColor = KavrosTheme.Input; number.ForeColor = KavrosTheme.Text; }
            }
            foreach (NumericUpDown number in new[] { x, y, radius }) { number.BackColor = KavrosTheme.Input; number.ForeColor = KavrosTheme.Text; }
            StyleCompassCombo(positions);
            StyleCompassCombo(spellbooks);
            KavrosTheme.StyleCombo(scanFloor);
            // Keep the 400px panel width and every mode's original geometry:
            // compass/scan/slider tools and footer must continue to fit.
        }

        private static void StyleCompassCombo(ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = Color.White;
            combo.ForeColor = Color.FromArgb(16, 24, 32);
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.ItemHeight = 18;
            combo.DrawItem += DrawCompassComboItem;
        }
        private static void DrawCompassComboItem(object sender, DrawItemEventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = selected ? Color.FromArgb(220, 232, 242) : Color.White;
            Color ink = Color.FromArgb(16, 24, 32);
            using (Brush fill = new SolidBrush(back)) e.Graphics.FillRectangle(fill, e.Bounds);
            string text = e.Index >= 0 ? combo.Items[e.Index].ToString() : combo.Text;
            TextRenderer.DrawText(e.Graphics, text ?? "", combo.Font, e.Bounds, ink, back, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        // A saved clue stays on the panel after its scroll closes, but it is
        // marked as closed so Found only shows while the scroll is open.
        internal static string TitlePill(bool notFound, bool retained, PuzzleKind mode)
        {
            return notFound ? "Not found" : retained ? "Scroll closed" : mode == PuzzleKind.EmoteClue ? "Clue found" : "Found";
        }

        private void DrawOverlayTitle(Graphics g, PaintedLabel label)
        {
            Color surface = KavrosTheme.BgRaise;
            using (Brush b = new SolidBrush(surface)) g.FillRectangle(b, label.ClientRectangle);
            using (Brush gold = new SolidBrush(KavrosTheme.Gold)) g.FillRectangle(gold, 1, 1, label.Width - 1, 2);
            string text = label.Text ?? "";
            bool idle = mode == PuzzleKind.None;
            bool notFound = idle && summary.Text.StartsWith("Waiting for Kavros", StringComparison.OrdinalIgnoreCase);
            int width;
            // Nothing detected: no Searching strip, only the plain hint in
            // the summary ("Open a clue or puzzle in Kavros.").
            if (idle && !notFound) width = -8;
            else
            {
                string pill = TitlePill(notFound, retained, mode);
                PillTone tone = notFound ? PillTone.Bad : retained ? PillTone.Example : PillTone.Ok;
                width = KavrosTheme.DrawPill(g, 10, 17, pill, tone, surface);
            }
            // Existing status/title remains visible alongside the pill. The
            // unchanged Text value remains the accessibility / test source.
            Font font = KavrosTheme.Display(8F);
            KavrosTheme.DrawTracked(g, text, font, width + 18, 17 - font.Height / 2, KavrosTheme.Text, surface, 1.4F, label.Width - 6);
            using (Pen line = new Pen(KavrosTheme.LineSoft)) g.DrawLine(line, 0, label.Height - 1, label.Width, label.Height - 1);
        }
    }
}
