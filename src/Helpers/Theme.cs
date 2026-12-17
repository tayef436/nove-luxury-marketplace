using System.Drawing;

namespace Nove.Helpers
{
    /// <summary>Colours and fonts taken from the UI mock-ups (one place, so every screen matches).</summary>
    public static class Theme
    {
        public static readonly Color Black = ColorTranslator.FromHtml("#121212");
        public static readonly Color BlackSoft = ColorTranslator.FromHtml("#2b2b2b");
        public static readonly Color Gold = ColorTranslator.FromHtml("#c9a24b");
        public static readonly Color GoldLight = ColorTranslator.FromHtml("#e3c476");
        public static readonly Color Page = ColorTranslator.FromHtml("#f7f4ee");
        public static readonly Color Border = ColorTranslator.FromHtml("#d6cfbd");
        public static readonly Color RowSelected = ColorTranslator.FromHtml("#f1e2b0");
        public static readonly Color RowTotal = ColorTranslator.FromHtml("#efe8d3");
        public static readonly Color HeadingFill = ColorTranslator.FromHtml("#f1ead6");
        public static readonly Color White = Color.White;
        public static readonly Color Text = ColorTranslator.FromHtml("#1f1f1f");
        public static readonly Color Muted = ColorTranslator.FromHtml("#5a5a5a");

        public static readonly Color Red = ColorTranslator.FromHtml("#b3261e");
        public static readonly Color Amber = ColorTranslator.FromHtml("#c77d0a");
        public static readonly Color Green = ColorTranslator.FromHtml("#2e7d4f");
        public static readonly Color ErrorFill = ColorTranslator.FromHtml("#fff4f3");
        public static readonly Color ErrorBanner = ColorTranslator.FromHtml("#fdeceb");
        public static readonly Color WarnBanner = ColorTranslator.FromHtml("#fff8e1");
        public static readonly Color OkBanner = ColorTranslator.FromHtml("#eaf5ee");

        // Segoe UI, sizes from the mock-ups (11 / 12 / 17 / 22 px  ->  points = px * 0.75)
        public static readonly Font Small = new Font("Segoe UI", 8.25f);
        public static readonly Font Body = new Font("Segoe UI", 9f);
        public static readonly Font BodyBold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font Heading = new Font("Segoe UI", 12.75f, FontStyle.Bold);
        public static readonly Font Title = new Font("Segoe UI", 16.5f, FontStyle.Bold);
        public static readonly Font Logo = new Font("Georgia", 21f, FontStyle.Bold);
        public static readonly Font LogoSmall = new Font("Georgia", 14f, FontStyle.Bold);
        public static readonly Font Kpi = new Font("Segoe UI", 15f, FontStyle.Bold);
    }
}
