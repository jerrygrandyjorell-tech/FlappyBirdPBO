using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBirdPBO;

public class RendererLatar
{
    private readonly int _tinggiTanah;
    private float _offsetTanah;
    private float _offsetAwan;
    private float _offsetBukitBelakang;
    private float _offsetBukitDepan;

    public RendererLatar(int tinggiTanah)
    {
        _tinggiTanah = tinggiTanah;
    }

    public void UpdateIdle(float lebarLayar)
    {
        _offsetAwan = (_offsetAwan - 0.5f) % lebarLayar;
        _offsetBukitBelakang = (_offsetBukitBelakang - 0.45f) % 220f;
        _offsetBukitDepan = (_offsetBukitDepan - 0.8f) % 170f;
    }

    public void Update(float kecepatan, float lebarLayar)
    {
        _offsetTanah = (_offsetTanah - kecepatan) % 40;
        _offsetAwan = (_offsetAwan - kecepatan * 0.25f) % lebarLayar;
        _offsetBukitBelakang = (_offsetBukitBelakang - kecepatan * 0.22f) % 220f;
        _offsetBukitDepan = (_offsetBukitDepan - kecepatan * 0.4f) % 170f;
    }

    public void GambarLangitDanAwan(Graphics g, Size clientSize)
    {
        using var skyBrush = new LinearGradientBrush(
            new Rectangle(Point.Empty, clientSize),
            Color.FromArgb(85, 185, 240),
            Color.FromArgb(200, 240, 255),
            LinearGradientMode.Vertical);

        g.FillRectangle(skyBrush, new Rectangle(Point.Empty, clientSize));

        for (int i = -1; i <= 2; i++)
        {
            float baseX = _offsetAwan + i * clientSize.Width;
            GambarAwan(g, baseX + 40, 90, 1.0f);
            GambarAwan(g, baseX + 260, 160, 0.85f);
            GambarAwan(g, baseX + 150, 250, 0.7f);
        }

        int tanahY = clientSize.Height - _tinggiTanah;
        GambarBukit(g, clientSize.Width, tanahY, _offsetBukitBelakang, 220f, 62f, Color.FromArgb(148, 212, 162), Color.FromArgb(118, 190, 134));
        GambarBukit(g, clientSize.Width, tanahY, _offsetBukitDepan, 170f, 42f, Color.FromArgb(116, 196, 120), Color.FromArgb(86, 166, 90));
    }

    private void GambarBukit(Graphics g, int lebarLayar, int tanahY, float offset, float periode, float tinggiBukit, Color warnaAtas, Color warnaBawah)
    {
        using var path = new GraphicsPath();
        const float langkah = 8f;
        float startX = (offset % periode) - periode;

        path.AddLine(startX, tanahY, startX, tanahY - tinggiBukit * 0.5f);

        for (float x = startX; x <= lebarLayar + periode; x += langkah)
        {
            double sudut = ((x - offset) / periode) * Math.PI * 2.0;
            float y = tanahY - (tinggiBukit * 0.45f) - (float)(Math.Sin(sudut) * tinggiBukit * 0.4f);
            path.AddLine(x, y, x, y);
        }

        path.AddLine(lebarLayar + periode, tanahY, startX, tanahY);
        path.CloseFigure();

        using var brush = new LinearGradientBrush(
            new RectangleF(0, tanahY - tinggiBukit, lebarLayar, tinggiBukit),
            warnaAtas,
            warnaBawah,
            LinearGradientMode.Vertical);

        g.FillPath(brush, path);
    }

    private void GambarAwan(Graphics g, float x, float y, float scale)
    {
        using var shadowBrush = new SolidBrush(Color.FromArgb(45, 70, 130, 175));
        using var cloudBrush = new SolidBrush(Color.FromArgb(242, 255, 255, 255));
        using var highlightBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255));

        float w = 104 * scale;
        float h = 24 * scale;

        g.FillEllipse(shadowBrush, x + 2 * scale, y + 6 * scale, w, h);
        g.FillEllipse(cloudBrush, x, y, 42 * scale, 26 * scale);
        g.FillEllipse(cloudBrush, x + 20 * scale, y - 16 * scale, 48 * scale, 38 * scale);
        g.FillEllipse(cloudBrush, x + 48 * scale, y - 10 * scale, 40 * scale, 32 * scale);
        g.FillEllipse(cloudBrush, x + 64 * scale, y + 2 * scale, 38 * scale, 22 * scale);
        g.FillRectangle(cloudBrush, x + 16 * scale, y + 8 * scale, 68 * scale, 18 * scale);

        g.FillEllipse(highlightBrush, x + 28 * scale, y - 12 * scale, 28 * scale, 16 * scale);
    }

    public void GambarTanah(Graphics g, Size clientSize)
    {
        int tanahY = clientSize.Height - _tinggiTanah;

        using var dirtBrush = new LinearGradientBrush(
            new Rectangle(0, tanahY + 14, clientSize.Width, _tinggiTanah - 14),
            Color.FromArgb(222, 198, 128),
            Color.FromArgb(198, 168, 98),
            LinearGradientMode.Vertical);

        using var grassBrush = new LinearGradientBrush(
            new Rectangle(0, tanahY, clientSize.Width, 15),
            Color.FromArgb(128, 215, 72),
            Color.FromArgb(84, 172, 46),
            LinearGradientMode.Vertical);

        using var darkLinePen = new Pen(Color.FromArgb(52, 92, 28), 2);
        using var highlightPen = new Pen(Color.FromArgb(170, 255, 255, 255), 1.5f);

        g.FillRectangle(dirtBrush, 0, tanahY + 14, clientSize.Width, _tinggiTanah - 14);
        g.FillRectangle(grassBrush, 0, tanahY, clientSize.Width, 15);

        using var tuftBrush = new SolidBrush(Color.FromArgb(108, 198, 58));
        for (float x = _offsetTanah; x < clientSize.Width + 40; x += 40)
        {
            g.FillEllipse(tuftBrush, x, tanahY + 10, 24, 9);
        }

        g.DrawLine(highlightPen, 0, tanahY + 2, clientSize.Width, tanahY + 2);
        g.DrawLine(darkLinePen, 0, tanahY, clientSize.Width, tanahY);
        g.DrawLine(darkLinePen, 0, tanahY + 15, clientSize.Width, tanahY + 15);
    }
}