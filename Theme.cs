using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>Shared colours/fonts so every form looks consistent (design consideration: consistency).</summary>
    internal static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(0, 94, 135);
        public static readonly Color Background = Color.FromArgb(240, 244, 248);

        public static void StyleForm(Form f, string title)
        {
            f.Text = title;
            f.BackColor = Background;
            f.Font = new Font("Segoe UI", 10F);
            f.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Button MakeButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.BackColor = Primary;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            if (onClick != null) b.Click += onClick;
            return b;
        }

        public static Label MakeLabel(string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.TextAlign = ContentAlignment.MiddleLeft;
            return l;
        }
    }
}
