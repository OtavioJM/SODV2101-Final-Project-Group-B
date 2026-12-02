using System;
using System.Collections.Generic;
using System.Text;

namespace MenuMate
{
    public class LiveTrackerBar : ProgressBar
    {
        public LiveTrackerBar()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle bar = e.ClipRectangle;

            bar.Width = (int)(bar.Width * ((double)Value / Maximum)) - 4;
            if (ProgressBarRenderer.IsSupported)
            {
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, e.ClipRectangle);
            }
            bar.Height = bar.Height - 4;
            using(Brush barBrush = new SolidBrush(Color.FromArgb(47, 107, 79)))
            e.Graphics.FillRectangle(barBrush, 2, 2, bar.Width, bar.Height);
        }
    }
}
