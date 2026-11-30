using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Zegar;

public partial class ClockView : UserControl
{
    public event RoutedEventHandler? ForecastRequested;
    public event RoutedEventHandler? ReminderRequested;
    public event RequestNavigateEventHandler? AttributionRequested;
    public ClockView() { InitializeComponent(); }
    private static Visibility Visible(bool value) => value ? Visibility.Visible : Visibility.Collapsed;
    private void OpenForecast(object sender,RoutedEventArgs e) => ForecastRequested?.Invoke(this,e);
    private void OpenReminder(object sender,RoutedEventArgs e) => ReminderRequested?.Invoke(this,e);
    private void OpenAttribution(object sender,RequestNavigateEventArgs e) => AttributionRequested?.Invoke(this,e);
    public void Configure(WidgetSettings settings, DateTime now)
    {
        ApplyAppearance(settings);
        var font=new FontFamily(string.IsNullOrEmpty(settings.FontFamily)?"Segoe UI":settings.FontFamily);
        System.Windows.Documents.TextElement.SetFontFamily(Root,font);
        Hours.FontFamily=Minutes.FontFamily=string.IsNullOrEmpty(settings.FontFamily)?new FontFamily("Arial"):font;
        Root.Width=settings.Compact?320:420;
        Root.LayoutTransform=new ScaleTransform(settings.Scale,settings.Scale);
        HeaderRow.Visibility=Visible(settings.ShowHeader);
        DateRow.Visibility=Visible(settings.ShowDate && !settings.Compact);
        WeatherRow.Visibility=WeatherFooter.Visibility=WeatherDivider.Visibility=Visible(settings.ShowWeather);
        FlipClock.Visibility=Visible(settings.ClockStyle=="flip");
        AnalogFace.Visibility=Visible(settings.ClockStyle=="analog");
        MinimalFace.Visibility=Visible(settings.ClockStyle=="minimal");
        WidgetContent.RowDefinitions[0].Height=new GridLength(settings.ShowHeader?(settings.Compact?18:24):0);
        WidgetContent.RowDefinitions[1].Height=new GridLength(settings.ClockStyle=="analog"?(settings.Compact?140:198):(settings.Compact?100:146));
        WidgetContent.RowDefinitions[2].Height=new GridLength(settings.ShowDate && !settings.Compact?39:0);
        WidgetContent.RowDefinitions[3].Height=new GridLength(settings.ShowWeather?1:0);
        WidgetContent.RowDefinitions[4].Height=new GridLength(settings.ShowWeather?(settings.Compact?66:105):0);
        WidgetContent.RowDefinitions[5].Height=new GridLength(settings.ShowWeather?19:0);
        ConditionLabel.Visibility=DetailsLabel.Visibility=ForecastButton.Visibility=Visible(!settings.Compact);
        WeatherIcon.Width=settings.Compact?44:66;WeatherIcon.Height=settings.Compact?44:64;
        CelsiusLabel.Visibility=Visible(!settings.Compact);
        TemperatureLabel.FontSize=settings.Compact?30:37;
        StatusLabel.MaxWidth=settings.Compact?160:255;
        CityLabel.Text=settings.City; CityLabel.ToolTip=settings.City;
        HeaderLabel.Text=UiText.Get("ZEGAR / POGODA",settings.Language);
        CelsiusLabel.Text=settings.TemperatureUnit=="F"?UiText.Get("FAHRENHEITA",settings.Language):UiText.Get("CELSJUSZA",settings.Language);
        ForecastButton.Content=UiText.Get("Prognoza…",settings.Language);
        UpdateClock(settings,now);
    }
    public void UpdateClock(WidgetSettings settings,DateTime now)
    {
        string T(string value)=>UiText.Get(value,settings.Language);
        Hours.Text=ClockFormat.Hour(now,settings.Use24HourClock);
        Minutes.Text=now.ToString("mm");
        MinimalTime.Text=ClockFormat.Time(now,settings.Use24HourClock);
        DateLabel.Text=ClockFormat.Date(now,settings.Language);
        PeriodLabel.Text=ClockFormat.Period(now,settings.Use24HourClock);
        PeriodLabel.Visibility=Visible(!settings.Use24HourClock && !settings.Compact && settings.ShowDate);
        LockMark.Text=settings.Compact ? (settings.Use24HourClock?"24 H":ClockFormat.Period(now,false))+(settings.Locked?" · "+T("Blokada"):"")
            : settings.Locked?T("POŁOŻENIE ZABLOKOWANE"):settings.Use24HourClock?"24 H":"12 H";
        LockMark.ToolTip=settings.Locked?T("POŁOŻENIE ZABLOKOWANE"):null;
        if(settings.ClockStyle=="analog")
        {
            var face=Appearance.Background((Color)ColorConverter.ConvertFromString(settings.BackgroundColor));
            face.Opacity=settings.CardOpacity;
            AnalogFace.Update(now,(Brush)Resources["ThemePrimary"],face,settings.Language);
        }
        bool active=settings.Reminder.DueAt!=null;
        ReminderBadge.Visibility=Visible(active);
        ReminderBadge.Content=settings.Reminder.Ringing?T("Czas minął — otwórz alarm"):
            T(settings.Reminder.Kind=="alarm"?"Alarm":"Minutnik")+" · "+settings.Reminder.Remaining(new DateTimeOffset(now));
        System.Windows.Automation.AutomationProperties.SetName(ReminderBadge,ReminderBadge.Content.ToString());
        FacePeriod.Text=ClockFormat.Period(now,settings.Use24HourClock);
        FacePeriod.Visibility=Visible(!settings.Use24HourClock && settings.ClockStyle!="minimal" && (!settings.ShowDate || settings.Compact) && (!settings.Compact || !settings.ShowHeader));
        Root.Height=48+WidgetContent.RowDefinitions.Take(6).Sum(row=>row.Height.Value)+(active?38:0);
    }
    public void ApplyAppearance(WidgetSettings settings)
    {
        var background = (Color)ColorConverter.ConvertFromString(settings.BackgroundColor);
        static Color Blend(Color a, Color b, double amount) => Color.FromRgb(
            (byte)(a.R + (b.R - a.R) * amount), (byte)(a.G + (b.G - a.G) * amount), (byte)(a.B + (b.B - a.B) * amount));
        bool light = Appearance.IsLight(background);
        var primary = Appearance.TextColor(settings.BackgroundColor, settings.FontColor);
        bool customText = !string.IsNullOrEmpty(settings.FontColor);
        Resources["ThemePrimary"] = new SolidColorBrush(primary) { Opacity = settings.TextOpacity };
        Resources["ThemeSecondary"] = new SolidColorBrush(customText ? primary : Blend(primary, background, .12)) { Opacity = settings.TextOpacity };
        Resources["ThemeMuted"] = new SolidColorBrush(customText ? primary : Blend(primary, background, .20)) { Opacity = settings.TextOpacity };
        Resources["ThemeDigits"] = new SolidColorBrush(customText ? primary : Color.FromRgb(34, 38, 45)) { Opacity = settings.TextOpacity };
        Resources["ThemeLine"] = new SolidColorBrush(Blend(light ? Colors.Black : Colors.White, background, .75));
        bool darkCards = customText && Appearance.IsLight(primary);
        Resources["Card"] = new LinearGradientBrush(new GradientStopCollection
        {
            new(darkCards ? Color.FromRgb(56, 62, 74) : Colors.White, 0),
            new(darkCards ? Color.FromRgb(43, 48, 60) : Color.FromRgb(242, 241, 238), .49),
            new(darkCards ? Color.FromRgb(25, 29, 39) : Color.FromRgb(212, 213, 215), .5),
            new(darkCards ? Color.FromRgb(44, 50, 62) : Color.FromRgb(250, 250, 247), 1)
        }, new Point(0, 0), new Point(0, 1));
        var outline = ((SolidColorBrush)Resources["ThemeLine"]).Clone(); outline.Opacity=settings.Opacity;
        Shell.BorderBrush = outline;
        Shell.Background = new LinearGradientBrush(new GradientStopCollection
        {
            new(Blend(background, Colors.White, .13), 0), new(background, .55), new(Blend(background, Colors.Black, .3), 1)
        }, new Point(0, 0), new Point(.7, 1));
        Shell.Background.Opacity = settings.Opacity;
        if(Shell.Effect is System.Windows.Media.Effects.DropShadowEffect shadow) shadow.Opacity=.5*settings.Opacity;
        ((Brush)Resources["Card"]).Opacity=settings.CardOpacity;
        // Fade card decorations, while keeping the digits independently readable.
        foreach (var child in FlipClock.Children.OfType<Border>())
        {
            if(child.Child is Viewbox) child.BorderBrush = new SolidColorBrush(Color.FromArgb((byte)(255*settings.CardOpacity),18,24,32));
            else child.Opacity=settings.CardOpacity;
        }
    }
    public void ShowSampleWeather(WidgetSettings settings)
    {
        TemperatureLabel.Text=settings.Compact?WeatherUnits.Temperature(8,settings):WeatherUnits.Temperature(8,settings).Replace(settings.TemperatureUnit,"");
        ConditionLabel.Text=UiText.Get("Pochmurno",settings.Language);
        DetailsLabel.Text=UiText.Get("Odcz.",settings.Language)+" "+WeatherUnits.Temperature(5,settings)+" · "+WeatherUnits.Wind(10,settings);
        StatusLabel.Text=UiText.Get("Dane przykładowe",settings.Language);
        WeatherIcon.Source=WeatherArtwork.Create(3,true,Appearance.IsLight((Color)ColorConverter.ConvertFromString(settings.BackgroundColor))?Appearance.TextColor(settings.BackgroundColor,settings.FontColor):null);
        WeatherIcon.Opacity=settings.TextOpacity;
    }
}
