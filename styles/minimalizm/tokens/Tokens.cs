// Apricot · Minimalizm — токены для десктопных приложений на C# (WinForms). Сгенерированы из tokens.json.
// Размеры заданы в пикселях при 96 DPI: умножайте на коэффициент DPI (k = DpiX / 96).
using System.Drawing;

namespace Apricot.Minimalizm
{
    public static class Tokens
    {
        // Цвета (только тёмная тема)
        public static readonly Color Bg = Color.FromArgb(0x0c, 0x0c, 0x0c);   // bg
        public static readonly Color Surface = Color.FromArgb(0x11, 0x11, 0x11);   // surface
        public static readonly Color Surface2 = Color.FromArgb(0x18, 0x18, 0x18);   // surface-2
        public static readonly Color Surface3 = Color.FromArgb(0x24, 0x24, 0x24);   // surface-3
        public static readonly Color Line = Color.FromArgb(0x23, 0x23, 0x23);   // line
        public static readonly Color LineStrong = Color.FromArgb(0x33, 0x33, 0x33);   // line-strong
        public static readonly Color ControlBorder = Color.FromArgb(0x6e, 0x6e, 0x6e);   // control-border
        public static readonly Color TrackOff = Color.FromArgb(0x24, 0x24, 0x24);   // track-off
        public static readonly Color Knob = Color.FromArgb(0x8f, 0x8f, 0x8f);   // knob
        public static readonly Color Ink = Color.FromArgb(0xed, 0xed, 0xed);   // ink
        public static readonly Color Ink2 = Color.FromArgb(0x8f, 0x8f, 0x8f);   // ink-2
        public static readonly Color Ink3 = Color.FromArgb(0x6e, 0x6e, 0x6e);   // ink-3
        public static readonly Color Accent = Color.FromArgb(0xed, 0xed, 0xed);   // accent
        public static readonly Color AccentHover = Color.FromArgb(0xff, 0xff, 0xff);   // accent-hover
        public static readonly Color AccentFill = Color.FromArgb(0xed, 0xed, 0xed);   // accent-fill
        public static readonly Color AccentFillHover = Color.FromArgb(0xff, 0xff, 0xff);   // accent-fill-hover
        public static readonly Color OnAccent = Color.FromArgb(0x0c, 0x0c, 0x0c);   // on-accent
        public static readonly Color AccentText = Color.FromArgb(0xff, 0xff, 0xff);   // accent-text
        public static readonly Color AccentSoft = Color.FromArgb(0x1f, 0x1f, 0x1f);   // accent-soft
        public static readonly Color FocusRing = Color.FromArgb(115, 237, 237, 237);   // focus-ring
        public static readonly Color Danger = Color.FromArgb(0xff, 0x6b, 0x61);   // danger
        public static readonly Color Success = Color.FromArgb(0x3d, 0xd1, 0x6a);   // success
        public static readonly Color Warning = Color.FromArgb(0xff, 0xcc, 0x33);   // warning

        // Отступы, px. Скруглений и теней нет.
        public const int Space1 = 4;
        public const int Space2 = 8;
        public const int Space3 = 12;
        public const int Space4 = 16;
        public const int Space6 = 24;
        public const int Space8 = 32;
        public const int SpaceIconGap = 8;
        public const int Radius = 0;
        public const int BorderWidth = 1;

        // Длительности анимаций, мс
        public const int DurationHover = 120;
        public const int DurationCheck = 120;
        public const int DurationTrack = 160;
        public const int DurationSwitch = 160;
        public const int DurationAppear = 200;
        public const int DurationFlip = 240;
        public const int DurationSpin = 500;

        // Иконки Lucide: линия на сетке 24×24 (умножать на размер / 24), концы и стыки прямые
        public const float IconStroke = 1.5f;

        // Шрифт: IBM Plex Mono (установить), иначе Cascadia Mono / Consolas
        public const string FontSans = "IBM Plex Mono";
        public const string FontSansFallback = "Cascadia Mono";
        public const string FontSansFallback2 = "Consolas";
    }
}
