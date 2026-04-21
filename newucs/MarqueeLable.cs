using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VNS.UCs
{
    public class Marquee : Label
    {
        private  SolidBrush _backBrush;
        private  SolidBrush _textBrush;
        private int _offset;

        public Marquee()
        {
         
            yOffset = 0;
            Speed = 10;
            MarqueeTimer = new Timer();
            MarqueeTimer.Interval = 50;
            MarqueeTimer.Enabled = true;
            MarqueeTimer.Tick += (aSender, eArgs) =>
            {
                _offset = (_offset - Speed);
                if (_offset < -(ClientSize.Width)) _offset = 0;
                Invalidate();
            };
        }

        public Timer MarqueeTimer { get; set; }
        public int Speed { get; set; }
        public int yOffset { get; set; }

        public void Start()
        {
            MarqueeTimer.Start();
        }

        public void Stop()
        {
            MarqueeTimer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            _textBrush = new SolidBrush(ForeColor);
            _backBrush = new SolidBrush(BackColor);
            base.OnPaint(e);
            e.Graphics.FillRectangle(_backBrush, e.ClipRectangle);
            e.Graphics.DrawString(Text, Font, _textBrush, _offset  , yOffset);
            e.Graphics.DrawString(Text, Font, _textBrush, ClientSize.Width  + _offset, yOffset);
        }
    }
}