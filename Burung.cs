using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBirdPBO;

public class Burung : ObjekGame
{
    private float _kecepatanY;
    private const float Gravitasi = 0.6f;
    private const float KekuatanLompat = -9.5f;

    public float KecepatanY => _kecepatanY;
    public int IndeksSkin { get; private set; }
    public string NamaSkin => IndeksSkin switch
    {
        1 => "Cyber Blue",
        2 => "Crimson",
        3 => "Emerald",
        _ => "Classic Gold"
    };

    public Burung(float x, float y, int indeksSkin = 0) : base(x, y, 38, 28)
    {
        _kecepatanY = 0;
        IndeksSkin = indeksSkin % 4;
    }

    public void GantiSkin(int arah)
    {
        IndeksSkin = (IndeksSkin + arah + 4) % 4;
    }

    public void Lompat()
    {
        _kecepatanY = KekuatanLompat;
    }

    public override void Bergerak(float kecepatan)
    {
        _kecepatanY += Gravitasi;
        Y += _kecepatanY;
        if (Y < 0)
        {
            Y = 0;
            _kecepatanY = 0;
        }
    }

    public override void Gambar(Graphics g)
    {
        var state = g.Save();
        float cx = X + Lebar / 2f;
        float cy = Y + Tinggi / 2f;
        float sudut = Math.Clamp(_kecepatanY * 3.5f, -30f, 65f);

        g.TranslateTransform(cx, cy);
        g.RotateTransform(sudut);
        g.TranslateTransform(-cx, -cy);

        (Color atas, Color bawah, Color sayap, Color paruh) = IndeksSkin switch
        {
            1 => (Color.FromArgb(110, 235, 255), Color.FromArgb(20, 120, 210), Color.AliceBlue, Color.Orange),
            2 => (Color.FromArgb(255, 95, 95), Color.FromArgb(175, 25, 45), Color.MistyRose, Color.Gold),
            3 => (Color.FromArgb(135, 240, 130), Color.FromArgb(35, 150, 75), Color.Honeydew, Color.Coral),
            _ => (Color.FromArgb(255, 225, 70), Color.FromArgb(245, 165, 20), Color.Cornsilk, Color.OrangeRed)
        };

        using var outline = new Pen(Color.FromArgb(50, 35, 20), 2f);
        using var bodyBrush = new LinearGradientBrush(Area, atas, bawah, LinearGradientMode.Vertical);

        g.FillEllipse(bodyBrush, Area);
        g.DrawEllipse(outline, Area);

        float wingOffset = _kecepatanY < 0 ? 3f : -2f;
        var wingRect = new RectangleF(X + 6, Y + 11 + wingOffset, 16, 11);
        using var wingBrush = new SolidBrush(sayap);
        g.FillEllipse(wingBrush, wingRect);
        g.DrawEllipse(outline, wingRect);

        var eyeRect = new RectangleF(X + 21, Y + 4, 11, 11);
        g.FillEllipse(Brushes.White, eyeRect);
        g.DrawEllipse(outline, eyeRect);
        g.FillEllipse(Brushes.Black, X + 26, Y + 7, 5, 5);
        g.FillEllipse(Brushes.White, X + 28, Y + 8, 2, 2);

        PointF[] beak =
        {
            new PointF(X + 33, Y + 13),
            new PointF(X + 44, Y + 17),
            new PointF(X + 33, Y + 21)
        };
        using var beakBrush = new SolidBrush(paruh);
        g.FillPolygon(beakBrush, beak);
        g.DrawPolygon(outline, beak);

        g.Restore(state);
    }
}