using System;
using System.Drawing;
using System.Windows.Forms;

namespace Supershop_Management
{
    /// <summary>
    /// Shared look for every form: one font and palette, flat buttons whose colour eases in on hover,
    /// styled tables and a short fade-in when a form opens. Call UiTheme.Apply(this) after InitializeComponent().
    /// </summary>
    internal static class UiTheme
    {
        public static readonly Color Background = Color.FromArgb(246, 244, 238);
        public static readonly Color Surface = Color.White;
        public static readonly Color Ink = Color.FromArgb(29, 42, 34);
        public static readonly Color Ink2 = Color.FromArgb(93, 106, 98);
        public static readonly Color Line = Color.FromArgb(230, 226, 216);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color GreenDark = Color.FromArgb(15, 122, 55);
        public static readonly Color Leaf = Color.FromArgb(220, 252, 231);
        public static readonly Color Red = Color.FromArgb(220, 38, 38);

        public static void Apply(Form form)
        {
            form.Font = new Font("Segoe UI", 10f);
            form.BackColor = Background;
            form.ForeColor = Ink;
            Style(form.Controls);
            FadeIn(form);
        }

        private static void Style(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                Button b = c as Button;
                DataGridView g = c as DataGridView;
                TextBox t = c as TextBox;
                if (b != null) StyleButton(b);
                else if (g != null) StyleGrid(g);
                else if (t != null) { t.BorderStyle = BorderStyle.FixedSingle; t.BackColor = Surface; t.ForeColor = Ink; }
                else if (c is Label) { c.ForeColor = Ink; c.BackColor = Color.Transparent; }
                else if (c is Panel || c is GroupBox) { if (c.BackgroundImage == null) c.BackColor = Surface; c.ForeColor = Ink; }
                if (c.HasChildren) Style(c.Controls);
            }
        }

        private static void StyleButton(Button b)
        {
            bool danger = b.Text.IndexOf("delete", StringComparison.OrdinalIgnoreCase) >= 0
                       || b.Text.IndexOf("remove", StringComparison.OrdinalIgnoreCase) >= 0
                       || b.Text.IndexOf("log out", StringComparison.OrdinalIgnoreCase) >= 0
                       || b.Text.IndexOf("logout", StringComparison.OrdinalIgnoreCase) >= 0;
            Color rest = danger ? Red : Green;
            Color hover = danger ? Color.FromArgb(185, 28, 28) : GreenDark;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = rest;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 10f);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;

            // ease the colour in and out instead of switching at once
            float t = 0f, target = 0f;
            Timer timer = new Timer { Interval = 15 };
            timer.Tick += (s, e) =>
            {
                t += (target - t) * 0.25f;
                if (Math.Abs(target - t) < 0.01f) { t = target; timer.Stop(); }
                b.BackColor = Mix(rest, hover, t);
            };
            b.MouseEnter += (s, e) => { target = 1f; timer.Start(); };
            b.MouseLeave += (s, e) => { target = 0f; timer.Start(); };
            b.Disposed += (s, e) => timer.Dispose();
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Line;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = GreenDark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.ColumnHeadersHeight = 36;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 32;
            g.DefaultCellStyle.BackColor = Surface;
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.SelectionBackColor = Leaf;
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 244);
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void FadeIn(Form form)
        {
            form.Opacity = 0;
            Timer timer = new Timer { Interval = 15 };
            timer.Tick += (s, e) =>
            {
                form.Opacity = Math.Min(1.0, form.Opacity + 0.08);
                if (form.Opacity >= 1.0) timer.Stop();
            };
            form.Shown += (s, e) => timer.Start();
            form.FormClosed += (s, e) => timer.Dispose();
        }

        private static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
    }
}
