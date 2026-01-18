using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AnimatedGraphicStudio
{
    //         Боян Ангелов Мирчев 
    //              F113037

   
    /// Рисува сцената върху даден Graphics контекст.
    /// Демонстрира GDI+ техники: градиентен фон, трансформации, антиалайзинг, alpha blending.
    
    public class CanvasRenderer
    {
        public void Render(Graphics g, Rectangle bounds, Image? image, AnimationState anim)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            DrawBackground(g, bounds);

            // Център на платното
            var cx = bounds.Width / 2f;
            var cy = bounds.Height / 2f;

            // Орбитален offset
            float rad = anim.OrbitAngleDeg * (float)Math.PI / 180f;
            float ox = (float)Math.Cos(rad) * anim.OrbitRadius;
            float oy = (float)Math.Sin(rad) * anim.OrbitRadius;

            // Трансформации
            g.TranslateTransform(cx + ox, cy + oy);
            g.RotateTransform(anim.AngleDeg);
            g.ScaleTransform(anim.Scale, anim.Scale);

            if (image != null)
            {
                DrawImageWithAlpha(g, image, anim.Alpha);
            }
            else
            {
                // Ако няма изображение – рисуваме фигура, за да не е празно.
                using var pen = new Pen(Color.DodgerBlue, 6);
                using var brush = new SolidBrush(Color.FromArgb(80, Color.DodgerBlue));
                var size = 160;
                g.FillEllipse(brush, -size / 2, -size / 2, size, size);
                g.DrawEllipse(pen, -size / 2, -size / 2, size, size);
            }

            g.ResetTransform();
        }

        private static void DrawBackground(Graphics g, Rectangle bounds)
        {
            using var bg = new LinearGradientBrush(
                bounds,
                Color.White,
                Color.LightBlue,
                45f);

            g.FillRectangle(bg, bounds);

            // Лека “рамка”
            using var borderPen = new Pen(Color.FromArgb(120, Color.SteelBlue), 2);
            g.DrawRectangle(borderPen, 1, 1, bounds.Width - 2, bounds.Height - 2);
        }

        private static void DrawImageWithAlpha(Graphics g, Image image, float alpha01)
        {
            alpha01 = Math.Clamp(alpha01, 0f, 1f);

            // ColorMatrix за прозрачност
            var cm = new ColorMatrix
            {
                Matrix33 = alpha01
            };

            using var ia = new ImageAttributes();
            ia.SetColorMatrix(cm);

            var w = image.Width;
            var h = image.Height;

            var destRect = new Rectangle(-w / 2, -h / 2, w, h);

            g.DrawImage(
                image,
                destRect,
                0, 0, w, h,
                GraphicsUnit.Pixel,
                ia);
        }
    }
}
