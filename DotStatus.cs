using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ProxyClient.Controls
{
    public enum DotStatus
    {
        Running,
        Offline
    }

    public class StatusDot : Control
    {
        private Color _dotColor = Color.Gray;
        private DotStatus _status = DotStatus.Offline;
        private ToolTip _tooltip;

        [Browsable(false)]
        public DotStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                _dotColor = value switch
                {
                    DotStatus.Running => Color.LimeGreen,
                    DotStatus.Offline => Color.Orange,
                    _ => Color.Gray,
                };
                var _dotMessage = value switch
                {
                    DotStatus.Running => "运行中",
                    DotStatus.Offline => "已离线",
                    _ => "Unknown",
                };
                _tooltip.SetToolTip(this, _dotMessage);
                Invalidate();
            }
        }

        public StatusDot()
        {
            this.Size = new Size(14, 14);
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
            this._tooltip = new ToolTip();
            this.Status = DotStatus.Offline;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush brush = new SolidBrush(_dotColor))
            using (Pen border = new Pen(Color.DarkGray))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(brush, 0, 0, Width - 1, Height - 1);
                e.Graphics.DrawEllipse(border, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
