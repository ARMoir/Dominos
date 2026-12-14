using System;
using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Util;
using Android.Widget;

namespace Dominos
{
    // A normal TextView for the existing tile handlers. Only its symbol drawing changes.
    [Register("dominos.GlyphTileView")]
    public class GlyphTileView : TextView
    {
        public GlyphTileView(Context context, IAttributeSet attrs) : base(context, attrs) { }

        protected override void OnDraw(Canvas canvas)
        {
            string glyph = Text?.Trim();
            // Leave ordinary text and empty placeholders to the standard TextView.
            if (string.IsNullOrEmpty(glyph) || glyph.Length != 2 ||
                !char.IsSurrogatePair(glyph, 0) || Width <= 0 || Height <= 0)
            {
                base.OnDraw(canvas);
                return;
            }

            using (var paint = new Paint(this.Paint))
            using (var bounds = new Rect())
            {
                paint.Color = new Color(CurrentTextColor);
                paint.AntiAlias = true;
                paint.TextAlign = Android.Graphics.Paint.Align.Left;
                paint.TextSize = 100f;
                paint.GetTextBounds(glyph, 0, glyph.Length, bounds);
                if (bounds.Width() <= 0 || bounds.Height() <= 0)
                {
                    base.OnDraw(canvas);
                    return;
                }

                // Fit the actual visible glyph, not the font's much larger ascent/descent.
                // Center the ink bounds, so even fonts with generous metrics use the cell.
                float scale = Math.Min(Width * 0.90f / bounds.Width(),
                                       Height * 0.90f / bounds.Height());
                paint.TextSize *= scale;
                paint.GetTextBounds(glyph, 0, glyph.Length, bounds);
                float x = (Width - bounds.Width()) / 2f - bounds.Left;
                float y = (Height - bounds.Height()) / 2f - bounds.Top;
                canvas.DrawText(glyph, x, y, paint);
            }
        }
    }
}
