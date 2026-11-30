using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Zegar;

public sealed class AnalogClock : FrameworkElement
{
    private DateTime time;
    private Brush ink = Brushes.White, face = Brushes.Transparent;
    private string language = "pl";
    public void Update(DateTime value, Brush foreground, Brush background, string locale)
    {
        time=value; ink=foreground; face=background; language=locale;
        System.Windows.Automation.AutomationProperties.SetName(this,ClockFormat.Time(time,true));
        InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double size=Math.Min(ActualWidth,ActualHeight), radius=size/2-6;
        if(radius<=0)return;
        dc.PushTransform(new TranslateTransform(ActualWidth/2,ActualHeight/2));
        dc.DrawEllipse(face,new Pen(ink,1),new Point(),radius,radius);
        Point At(double degrees,double length)
        { double angle=degrees*Math.PI/180; return new Point(Math.Sin(angle)*length,-Math.Cos(angle)*length); }
        for(int tick=0;tick<60;tick++)
            dc.DrawLine(new Pen(ink,tick%5==0?2:0.7),At(tick*6,radius-5),At(tick*6,radius-(tick%5==0?14:9)));
        foreach(int hour in new[]{12,3,6,9})
        {
            var text=new FormattedText(hour.ToString(CultureInfo.InvariantCulture),UiText.Culture(language),FlowDirection.LeftToRight,
                new Typeface("Segoe UI"),Math.Max(10,size*.065),ink,VisualTreeHelper.GetDpi(this).PixelsPerDip);
            var point=At(hour*30,radius-26);
            dc.DrawText(text,new Point(point.X-text.Width/2,point.Y-text.Height/2));
        }
        void Hand(double angle,double length,double width,Brush color)
        { dc.DrawLine(new Pen(color,width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},At(angle,-radius*.1),At(angle,length)); }
        Hand((time.Hour%12+time.Minute/60.0)*30,radius*.46,4,ink);
        Hand((time.Minute+time.Second/60.0)*6,radius*.70,2.5,ink);
        Hand(time.Second*6,radius*.79,1,new SolidColorBrush(Color.FromRgb(70,184,220)){Opacity=ink.Opacity});
        dc.DrawEllipse(ink,null,new Point(),3.5,3.5);
        dc.Pop();
    }
}
