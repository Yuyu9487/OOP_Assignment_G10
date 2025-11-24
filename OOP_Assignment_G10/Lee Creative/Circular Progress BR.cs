using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class CircularProgressBar : Control
{
    private int _value = 0;          // current displayed value (0..100) , what is currently showing 
    private int _targetValue = 0;    // animation target
    private int _thickness = 10;      //thickness
    private int _startAngle = -90;   // start at 12 o’clock

    private Color _trackColor = Color.Gainsboro;   //background circle
    private Color _progressColor = Color.MediumSeaGreen;  //coloured progress
    private Color _textColor = Color.Black;      // text number inside % colour 

    private bool _autoColor = true;    //0-60% green
    private int _amberThreshold = 60; // <= amberThreshold → green, <= redThreshold → amber, else red
    private int _redThreshold = 85;

    private Timer _timer;                // tick.... tick.... tick.... every  15 milisecond 
    private int _animationStep = 1;       //step (every 15mili second it go forward 1 step)
    private int _animationInterval = 15;  // 15ms

    public CircularProgressBar()     // when erase old drawing then draw new drawing 
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);

        Size = new Size(140, 140);   //default size of 140 x 140

        _timer = new Timer();
        _timer.Interval = _animationInterval;    // .Interval  -> built-in-properties, set _timer.Interval = 15milisecond 
        _timer.Tick += (s, e) =>
        {
            if (_value == _targetValue) { _timer.Stop(); return; }    //if current value = target -> stop animation 
            if (_value < _targetValue) _value = Math.Min(_value + _animationStep, _targetValue); // if current < targetvalue -> increase slowly
            else _value = Math.Max(_value - _animationStep, _targetValue);
            Invalidate();
        };
    }

    // -------- Appearance --------

    [Category("Appearance")]
    [Description("Thickness of the circular stroke.")]
    public int Thickness
    {
        get => _thickness;     // _thickiness = 10
        set { _thickness = Math.Max(1, value); Invalidate(); }  //   Keyword: Max , comparison function -> choose the biggest number 
    }

    [Category("Appearance")]
    [Description("Angle in degrees where the progress begins. -90 = 12 o’clock.")]
    public int StartAngle
    {
        get => _startAngle;
        set { _startAngle = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color TrackColor //track colour  = Color.Gainsboro; 
    {
        get => _trackColor;
        set { _trackColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color ProgressColor
    {
        get => _progressColor;
        set { _progressColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color TextColor
    {
        get => _textColor;
        set { _textColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    [Description("If true, progress color changes based on value thresholds.")]
    public bool AutoColor
    {
        get => _autoColor;
        set { _autoColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    [Description("<= AmberThreshold is green; <= RedThreshold is amber; otherwise red.")]
    public int AmberThreshold
    {
        get => _amberThreshold;
        set { _amberThreshold = Math.Max(0, Math.Min(100, value)); Invalidate(); }
    }

    [Category("Appearance")]
    [Description("<= RedThreshold is amber; otherwise red.")]
    public int RedThreshold
    {
        get => _redThreshold;
        set { _redThreshold = Math.Max(0, Math.Min(100, value)); Invalidate(); }
    }

    // -------- Value & Animation --------

    [Category("Behavior")]    //sets value instantly 
    [Description("Current progress value (0..100). SetValueAnimated for smooth transitions.")]
    public int Value
    {
        get => _value;   
        set
        {
            _targetValue = _value = Clamp01(value);
            Invalidate();
        }
    }   //this property make sure it doesnt go error, stays safely between 0 - 100 before the control is redrawn

    [Browsable(false)]
    public int TargetValue => _targetValue;

    [Category("Behavior")]
    [Description("Milliseconds between animation ticks.")]
    public int AnimationInterval
    {
        get => _animationInterval;
        set
        {
            _animationInterval = Math.Max(1, value);
            _timer.Interval = _animationInterval;
        }
    }

    [Category("Behavior")]
    [Description("How many value units to move per animation tick.")]
    public int AnimationStep
    {
        get => _animationStep;
        set { _animationStep = Math.Max(1, value); }
    }

    public int Minimum { get; internal set; }
    public int Maximum { get; internal set; }

    public void SetValueAnimated(int target)  // get the argument of the target value
    {
        _targetValue = Clamp01(target);  
        if (_targetValue != _value)      // if the new target is different that the current value , start the animation    
            _timer.Start();
    }

    public void StopAnimation() => _timer.Stop();

    // -------- Drawing the circular bar ---------- //
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);  

        var g = e.Graphics; //e = window calls 'OnPaint' & hands in 'graphics object'
        g.SmoothingMode = SmoothingMode.AntiAlias;      

        // Square bounds
        int d = Math.Min(ClientSize.Width, ClientSize.Height);
        int pad = _thickness / 2 + 2; // ensure stroke fully visible  
        var rect = new Rectangle(
            (ClientSize.Width - d) / 2 + pad,
            (ClientSize.Height - d) / 2 + pad,
            d - pad * 2,
            d - pad * 2);    // this creates a perfect square for drawing arcs 

        // Track
        using (var penTrack = new Pen(_trackColor, _thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            //private int _thickness = 10;

            g.DrawArc(penTrack, rect, 0, 360);  // 'private colour' _trackColour = Color.Gainsboro;

        // Progress sweep
        float sweep = 360f * _value / 100f;    // know where to draw the 90angle circle , 180 circle 

        // Determine progress color
        Color progColor = _progressColor;
        if (_autoColor)
        {
            if (_value <= _amberThreshold) progColor = Color.MediumSeaGreen;        // green , autocolour is 'green' 
            else if (_value <= _redThreshold) progColor = Color.Goldenrod;          // amber
            else progColor = Color.IndianRed;                                       // red
        }

        using (var penProg = new Pen(progColor, _thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            //penProg = the 'pen' used to draw the progress arc 
            //progColor = _progressColour
            //private int _thickness = 10;

            g.DrawArc(penProg, rect, _startAngle, sweep); 
        //var g = e.Graphics
        //rect = new rectangle, this rectangle defines the position of the size and position, rmb the 
        //private Color _progressColor = Color.MediumSeaGreen;

        // Center text
        var txt = _value.ToString() + "%";
        var fmt = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, txt, Font, ClientRectangle, _textColor, fmt);
        // private Color _textColor = Color.Black;

    }

    private static int Clamp01(int v) => Math.Max(0, Math.Min(100, v));
}
