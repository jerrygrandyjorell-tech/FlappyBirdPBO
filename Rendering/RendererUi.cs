using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBirdPBO;

public class RendererUi
{
    public RectangleF TombolBgm { get; } = new(326, 14, 146, 28);
    public RectangleF TombolSfx { get; } = new(326, 48, 146, 28);

    public void GambarHud(Graphics g, ManajerSkor skor)
    {
        var hudRect = new RectangleF(12, 14, 260, 62);

        using var shadowBrush = new SolidBrush(Color.FromArgb(30, 30, 35));
        using var bgBrush = new SolidBrush(Color.FromArgb(252, 248, 227));
        using var borderPen = new Pen(Color.FromArgb(40, 40, 45), 2f);
        using var accentBrush = new SolidBrush(Color.FromArgb(225, 165, 35));
        using var sepPen = new Pen(Color.FromArgb(215, 200, 155), 1.5f);

        g.FillRectangle(shadowBrush, hudRect.X + 3, hudRect.Y + 3, hudRect.Width, hudRect.Height);
        g.FillRectangle(bgBrush, hudRect);
        g.FillRectangle(accentBrush, hudRect.X, hudRect.Y, 10, hudRect.Height);
        g.DrawRectangle(borderPen, hudRect.X, hudRect.Y, hudRect.Width, hudRect.Height);
        g.DrawLine(borderPen, hudRect.X + 10, hudRect.Y, hudRect.X + 10, hudRect.Bottom);

        using var fLabel = new Font("Consolas", 8f, FontStyle.Bold);
        using var fNilai = new Font("Consolas", 11.5f, FontStyle.Bold);
        using var brushLabel = new SolidBrush(Color.FromArgb(110, 105, 90));
        using var brushNilai = new SolidBrush(Color.FromArgb(30, 30, 35));
        using var brushHigh = new SolidBrush(Color.FromArgb(195, 110, 15));
        using var sf = BuatFormatTengah();

        string[] labels = { "SKOR", "HIGH", "PIPA", "LV" };
        string[] values = { skor.Skor.ToString(), skor.HighScore.ToString(), skor.PipaDilewati.ToString(), skor.Level.ToString() };

        float startX = hudRect.X + 10;
        float colWidth = (hudRect.Width - 10) / 4f;

        for (int i = 0; i < 4; i++)
        {
            float colX = startX + i * colWidth;
            if (i > 0) g.DrawLine(sepPen, colX, hudRect.Y + 10, colX, hudRect.Bottom - 10);

            g.DrawString(labels[i], fLabel, brushLabel, new RectangleF(colX, hudRect.Y + 8, colWidth, 18), sf);
            g.DrawString(values[i], fNilai, i == 1 ? brushHigh : brushNilai, new RectangleF(colX, hudRect.Y + 26, colWidth, 26), sf);
        }
    }

    public void GambarTombolAudio(Graphics g, ManajerAudio audio)
    {
        GambarSatuTombolAudio(g, TombolBgm, $"BGM: {audio.VolumeBgm}%", audio.VolumeBgm > 0, Color.FromArgb(65, 115, 215));
        GambarSatuTombolAudio(g, TombolSfx, $"SFX: {audio.VolumeSfx}%", audio.VolumeSfx > 0, Color.FromArgb(55, 165, 110));
    }

    public void GambarLayarJudul(Graphics g, Size clientSize, Burung burung, bool tombolDitekan)
    {
        using var sf = BuatFormatTengah();
        using var fJudul = new Font("Consolas", 24f, FontStyle.Bold);
        using var fInfo = new Font("Consolas", 12f, FontStyle.Bold);

        GambarTeksOutline(g, "FLAPPY BIRD", fJudul, new RectangleF(0, 158, clientSize.Width, 56), Color.FromArgb(255, 222, 65), Color.FromArgb(40, 40, 45), 6f, 4f, sf);
        GambarPreviewBurung(g, burung, clientSize.Width / 2f, 258);
        GambarTeksOutline(g, $"< {burung.NamaSkin.ToUpper()} >", fInfo, new RectangleF(0, 304, clientSize.Width, 32), Color.White, Color.FromArgb(40, 40, 45), 4f, 2f, sf);
        GambarTombolSpasi(g, (clientSize.Width - 336) / 2f, 356, 336, "TEKAN [SPASI] UNTUK MULAI", tombolDitekan, sf);
    }

    public void GambarGameOver(Graphics g, Size clientSize, ManajerSkor skor, bool tombolDitekan)
    {
        var panelRect = new RectangleF((clientSize.Width - 380) / 2f, (clientSize.Height - 178) / 2f - 14, 380, 178);
        var headerRect = new RectangleF(panelRect.X, panelRect.Y, panelRect.Width, 54);

        using var sf = BuatFormatTengah();
        using var shadowBrush = new SolidBrush(Color.FromArgb(35, 35, 40));
        using var bgBrush = new SolidBrush(Color.FromArgb(252, 248, 227));
        using var headerBrush = new SolidBrush(Color.FromArgb(200, 50, 45));
        using var borderPen = new Pen(Color.FromArgb(40, 40, 45), 3f);
        using var innerBorderPen = new Pen(Color.FromArgb(215, 200, 155), 2f);
        using var fJudul = new Font("Consolas", 18f, FontStyle.Bold);
        using var fInfo = new Font("Consolas", 10.5f, FontStyle.Bold);
        using var brushInfo = new SolidBrush(Color.FromArgb(40, 40, 45));

        g.FillRectangle(shadowBrush, panelRect.X + 6, panelRect.Y + 6, panelRect.Width, panelRect.Height);
        g.FillRectangle(bgBrush, panelRect);
        g.FillRectangle(headerBrush, headerRect);
        g.DrawRectangle(borderPen, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height);
        g.DrawLine(borderPen, panelRect.X, headerRect.Bottom, panelRect.Right, headerRect.Bottom);
        g.DrawRectangle(innerBorderPen, panelRect.X + 6, headerRect.Bottom + 6, panelRect.Width - 12, panelRect.Height - headerRect.Height - 12);

        g.DrawString("GAME OVER", fJudul, Brushes.Black, new RectangleF(headerRect.X + 2, headerRect.Y + 2, headerRect.Width, headerRect.Height), sf);
        g.DrawString("GAME OVER", fJudul, Brushes.White, headerRect, sf);
        g.DrawString($"SKOR: {skor.Skor}  |  HIGH: {skor.HighScore}", fInfo, brushInfo, new RectangleF(panelRect.X + 12, panelRect.Y + 70, panelRect.Width - 24, 34), sf);

        GambarTombolSpasi(g, panelRect.X + 22, panelRect.Y + 116, panelRect.Width - 44, "TEKAN [SPASI] UNTUK ULANG", tombolDitekan, sf);
    }

    private void GambarSatuTombolAudio(Graphics g, RectangleF rect, string teks, bool aktif, Color warnaAksen)
    {
        using var shadowBrush = new SolidBrush(Color.FromArgb(30, 30, 35));
        using var bgBrush = new SolidBrush(aktif ? Color.FromArgb(252, 248, 227) : Color.FromArgb(210, 210, 205));
        using var borderPen = new Pen(Color.FromArgb(40, 40, 45), 2f);
        using var accentBrush = new SolidBrush(aktif ? warnaAksen : Color.FromArgb(140, 140, 140));
        using var font = new Font("Consolas", 8.5f, FontStyle.Bold);
        using var textBrush = new SolidBrush(aktif ? Color.FromArgb(30, 30, 35) : Color.FromArgb(100, 100, 100));
        using var sf = BuatFormatTengah();

        g.FillRectangle(shadowBrush, rect.X + 3, rect.Y + 3, rect.Width, rect.Height);
        g.FillRectangle(bgBrush, rect);
        g.FillRectangle(accentBrush, rect.X, rect.Y, 10, rect.Height);
        g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
        g.DrawLine(borderPen, rect.X + 10, rect.Y, rect.X + 10, rect.Bottom);
        g.DrawString(teks, font, textBrush, new RectangleF(rect.X + 10, rect.Y, rect.Width - 10, rect.Height), sf);
    }

    private void GambarTombolSpasi(Graphics g, float x, float y, float lebar, string teks, bool ditekan, StringFormat sf)
    {
        float offset = ditekan ? 3f : 0f;
        var rect = new RectangleF(x + offset, y + offset, lebar, 36);

        using var shadowBrush = new SolidBrush(Color.FromArgb(35, 35, 40));
        using var pillBg = new SolidBrush(ditekan ? Color.FromArgb(38, 46, 58) : Color.FromArgb(55, 65, 80));
        using var borderPen = new Pen(Color.FromArgb(40, 40, 45), 3f);
        using var font = new Font("Consolas", 8.5f, FontStyle.Bold);

        if (!ditekan) g.FillRectangle(shadowBrush, rect.X + 3, rect.Y + 3, rect.Width, rect.Height);
        g.FillRectangle(pillBg, rect);
        g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
        g.DrawString(teks, font, Brushes.White, rect, sf);
    }

    private void GambarPreviewBurung(Graphics g, Burung burung, float centerX, float centerY)
    {
        var state = g.Save();
        const float skala = 1.25f;
        g.TranslateTransform(centerX, centerY);
        g.ScaleTransform(skala, skala);
        g.TranslateTransform(-(burung.X + burung.Lebar / 2f), -(burung.Y + burung.Tinggi / 2f));
        burung.Gambar(g);
        g.Restore(state);
    }

    private void GambarTeksOutline(Graphics g, string teks, Font font, RectangleF rect, Color warnaIsi, Color warnaOutline, float tebalOutline, float offsetShadow, StringFormat sf)
    {
        using var path = new GraphicsPath();
        float emSize = g.DpiY * font.SizeInPoints / 72f;
        path.AddString(teks, font.FontFamily, (int)font.Style, emSize, rect, sf);

        if (offsetShadow > 0)
        {
            using var matrix = new Matrix();
            matrix.Translate(offsetShadow, offsetShadow);
            using var shadowPath = (GraphicsPath)path.Clone();
            shadowPath.Transform(matrix);
            using var shadowBrush = new SolidBrush(Color.FromArgb(140, 20, 25, 35));
            g.FillPath(shadowBrush, shadowPath);
        }

        using var outlinePen = new Pen(warnaOutline, tebalOutline) { LineJoin = LineJoin.Round };
        using var fillBrush = new SolidBrush(warnaIsi);
        g.DrawPath(outlinePen, path);
        g.FillPath(fillBrush, path);
    }

    private static StringFormat BuatFormatTengah() => new()
    {
        Alignment = StringAlignment.Center,
        LineAlignment = StringAlignment.Center,
        FormatFlags = StringFormatFlags.NoWrap
    };
}