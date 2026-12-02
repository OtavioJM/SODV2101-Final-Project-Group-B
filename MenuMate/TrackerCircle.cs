using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MenuMate
{
    public class TrackerCircle : Control
    {
        private int _state = 0;

        public TrackerCircle()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override Size DefaultSize
        {
            get { return new Size(35, 35); }
        }

        protected override Size DefaultMaximumSize
        {
            get { return new Size(35, 35); }
        }

        protected override Size DefaultMinimumSize
        {
            get { return new Size(35, 35); }
        }

        [Category("Behavior")]
        [Description("Occurs when the state of the tracker changes.")]
        public EventHandler ValueChanged;

        protected virtual void OnValueChanged(EventArgs e)
        {
            if (ValueChanged != null)
            {
                ValueChanged(this, e);
            }
        }

        [Category("Behavior")]
        [Description("The state of the current circle (0 - 2).")]
        [DefaultValue(0)]
        public int State
        {
            get { return _state; }
            set
            {
                _state = Math.Clamp(value, 0, 2);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if(State == 2)
            {
                using Brush CompleteBrush = new SolidBrush(Color.FromArgb(47, 107, 79));
                using Pen CheckmarkPen = new Pen(Color.White, 2);
                g.FillEllipse(CompleteBrush, 0, 0, Width - 1, Height - 1);
                g.DrawLine(CheckmarkPen, 5, 20, 15, 25);
                g.DrawLine(CheckmarkPen, 15, 25, 25, 5);
            }
            else if(State == 1)
            {
                using Brush ProgressBrush = new SolidBrush(Color.FromArgb(232, 131, 58));
                g.FillEllipse(ProgressBrush, 0, 0, Width - 1, Height - 1);
            }
            else
            {
                using Brush FutureBrush = new SolidBrush(Color.White);
                using Pen FuturePen = new Pen(Color.LightGray, 2);
                g.FillEllipse(FutureBrush, 0, 0, Width - 1, Height - 1);
                g.DrawEllipse(FuturePen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
