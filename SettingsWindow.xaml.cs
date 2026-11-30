using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Automation;

namespace Zegar;

public partial class SettingsWindow : Window
{
    private readonly WidgetSettings settings;
    private readonly WeatherService weather;
    private CancellationTokenSource? search;
    private Place? selected;
    private string searchedText = "";
    private bool ready;
    public bool ScaleWasEdited { get; private set; }
    private string backgroundColor = "#171E2B";
    private string fontColor = "";
    private string language = "pl";
    private string DefaultFont => T("Domyślna (HTC)");
    private string T(string text) => UiText.Get(text, language);
    private readonly Dictionary<TextBlock, string> labels = new();
    private readonly Dictionary<ContentControl, string> captions = new();
    private readonly Dictionary<HeaderedContentControl, string> headings = new();
    private readonly Dictionary<DependencyObject, string> accessibleNames = new();
    private readonly string? recoveryNotice;
    public Func<WidgetSettings, bool, Task<string?>>? CommitSettingsAsync { get; set; }
    private bool saving;
    private readonly System.Windows.Threading.DispatcherTimer previewTimer = new() { Interval=TimeSpan.FromSeconds(1) };
    public SettingsWindow(WidgetSettings settings, WeatherService weather, string? recoveryNotice = null, bool? startupEnabled = null)
    {
        InitializeComponent(); this.settings = settings.Clone(); this.weather = weather; this.recoveryNotice = recoveryNotice;
        UiTheme.Apply(this);
        CaptureLabels(this);
        language = settings.Language;
        LanguageInput.SelectedIndex = language == "en" ? 1 : 0;
        ClockFormatInput.SelectedIndex = settings.Use24HourClock ? 0 : 1;
        Height = Math.Min(Height, SystemParameters.WorkArea.Height - 24);
        CityInput.Text = settings.City;
        backgroundColor = settings.BackgroundColor;
        fontColor = settings.FontColor;
        var availableFonts = Fonts.SystemFontFamilies.Select(font => font.Source).Distinct().OrderBy(name => name).ToList();
        if (!string.IsNullOrEmpty(settings.FontFamily) && !availableFonts.Contains(settings.FontFamily)) availableFonts.Insert(0, settings.FontFamily);
        availableFonts.Insert(0, DefaultFont);
        FontInput.ItemsSource = availableFonts;
        FontInput.SelectedItem = string.IsNullOrEmpty(settings.FontFamily) ? DefaultFont : settings.FontFamily;
        UpdateColorSwatch();
        ScaleInput.Value = settings.Scale * 100; OpacityInput.Value = settings.Opacity * 100;
        TextOpacityInput.Value = settings.TextOpacity * 100;
        VersionLabel.Text = "Zegar HTC " + typeof(App).Assembly.GetName().Version!.ToString(3);
        IntervalInput.ItemsSource = new[] { 5, 10, 15, 30, 60, 120 }.Append(settings.RefreshMinutes).Distinct().Order().ToArray();
        IntervalInput.SelectedItem = settings.RefreshMinutes;
        StartupInput.IsChecked = startupEnabled ?? Autostart.Enabled;
        TopmostInput.IsChecked = settings.Topmost; LockInput.IsChecked = settings.Locked;
        CompactInput.IsChecked = settings.Compact;
        ShowHeaderInput.IsChecked=settings.ShowHeader;ShowDateInput.IsChecked=settings.ShowDate;ShowWeatherInput.IsChecked=settings.ShowWeather;
        SnapInput.IsChecked=settings.SnapToEdges;
        CardOpacityInput.Value=settings.CardOpacity*100;
        ClockStyleInput.SelectedIndex=settings.ClockStyle switch { "analog"=>1,"minimal"=>2,_=>0 };
        TemperatureInput.SelectedIndex = settings.TemperatureUnit == "F" ? 1 : 0;
        WindInput.SelectedIndex = settings.WindUnit switch { "ms"=>1,"mph"=>2,_=>0 };
        RefreshCollections();
        ready = true;
        ApplyLanguage();
        previewTimer.Tick += (_,_) => { var preview=PreviewSettings(); PreviewWidget.UpdateClock(preview,DateTime.Now); };
        Loaded += (_,_) => previewTimer.Start();
        Closed += (_, _) => { search?.Cancel(); previewTimer.Stop(); };
        Loaded += (_,_)=>LanguageInput.Focus();
        Closing += (_,args)=>{if(saving) args.Cancel=true;};
    }
    private async void Search(object sender, RoutedEventArgs e)
    {
        string query = CityInput.Text.Trim();
        SettingsTabs.SelectedIndex=1;
        if (query.Length < 2) { SearchStatus.Text = T("Wpisz przynajmniej 2 znaki."); return; }
        search?.Cancel(); var request = new CancellationTokenSource(); search = request;
        SearchButton.IsEnabled = false; SaveButton.IsEnabled = false;
        SearchStatus.Text = T("Wyszukiwanie w Open-Meteo…");
        try
        {
            var results = await weather.SearchAsync(query, request.Token, language);
            if (request.IsCancellationRequested || CityInput.Text.Trim() != query) return;
            searchedText = query; Places.ItemsSource = results;
            if (results.Count > 0) Places.SelectedIndex = 0;
            SearchStatus.Text = T(results.Count == 0 ? "Brak wyników. Spróbuj innej nazwy." : "Wybierz właściwą miejscowość i zapisz ustawienia.");
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException or InvalidOperationException or System.Collections.Generic.KeyNotFoundException or FormatException or OverflowException or ArgumentException)
        { if(!request.IsCancellationRequested) {SearchStatus.Text = T("Nie udało się wyszukać. Sprawdź połączenie i spróbuj ponownie.");AppLog.Write("geocoding-failure",ex);} }
        finally
        {
            if (ReferenceEquals(search, request)) { search = null; SearchButton.IsEnabled = true; SaveButton.IsEnabled = true; }
            request.Dispose();
        }
    }
    private void CityKeyDown(object sender, KeyEventArgs e)
    { if (e.Key == Key.Enter) { Search(sender, e); e.Handled = true; } }
    private void CityChanged(object sender, TextChangedEventArgs e)
    {
        if (!ready) return;
        selected = null; Places.ItemsSource = null; search?.Cancel();
        SearchStatus.Text = T("Kliknij Szukaj, aby wybrać miejscowość.");
    }
    private void PlaceSelected(object sender, SelectionChangedEventArgs e) => selected = Places.SelectedItem as Place;
    private void ScaleChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    { if (ScaleLabel != null) ScaleLabel.Text = $"{e.NewValue:0}%"; if (ready) { ScaleWasEdited = true; UpdateFontPreview(); } }
    private void OpacityChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    { if (OpacityLabel != null) OpacityLabel.Text = $"{e.NewValue:0}%"; if (ready) UpdateFontPreview(); }
    private async void Save(object sender, RoutedEventArgs e)
    {
        if(saving) return;
        if (CityInput.Text.Trim() != settings.City && (selected == null || searchedText != CityInput.Text.Trim()))
        { SaveStatus.Text = T("Wyszukaj miejscowość i wybierz wynik z listy."); return; }
        if (selected != null)
        { settings.City = selected.Name; settings.Latitude = selected.Latitude; settings.Longitude = selected.Longitude; }
        settings.Scale = ScaleInput.Value / 100; settings.Opacity = OpacityInput.Value / 100;
        settings.TextOpacity = TextOpacityInput.Value / 100;
        settings.BackgroundColor = backgroundColor;
        settings.FontColor = fontColor;
        settings.FontFamily = FontInput.SelectedItem is string family && family != DefaultFont ? family : "";
        settings.Language = language;
        settings.Use24HourClock = ClockFormatInput.SelectedIndex == 0;
        settings.RefreshMinutes = (int)(IntervalInput.SelectedItem ?? 15);
        settings.Topmost = TopmostInput.IsChecked == true; settings.Locked = LockInput.IsChecked == true;
        ReadAppearance();
        settings.TemperatureUnit = TemperatureInput.SelectedIndex == 1 ? "F" : "C";
        settings.WindUnit = WindInput.SelectedIndex switch { 1=>"ms",2=>"mph",_=>"kmh" };
        if (CommitSettingsAsync == null) { SaveStatus.Text = T("Nie udało się zapisać ustawień"); return; }
        string? error;
        saving=true;SaveButton.IsEnabled=false;
        try { error = await CommitSettingsAsync(settings.Clone(),StartupInput.IsChecked==true); }
        finally { saving=false;SaveButton.IsEnabled=true; }
        if (error != null) { SaveStatus.Text = error; return; }
        Close();
    }
    private void Cancel(object sender, RoutedEventArgs e) => Close();
    private void RefreshCollections()
    {
        FavoritesInput.ItemsSource = settings.Favorites.ToList(); ProfilesInput.ItemsSource = settings.Profiles.ToList();
    }
    private void UseFavorite(object sender, RoutedEventArgs e)
    {
        if (FavoritesInput.SelectedItem is not Place place) return;
        CityInput.Text=place.Name; searchedText=place.Name; Places.ItemsSource=new[]{place}; Places.SelectedIndex=0;
        SearchStatus.Text=T("Wybierz właściwą miejscowość i zapisz ustawienia.");
    }
    private void AddFavorite(object sender, RoutedEventArgs e)
    {
        Place? place=selected ?? (CityInput.Text.Trim()==settings.City ? new Place(settings.City,"","",settings.Latitude,settings.Longitude) : null);
        if (place==null) { SearchStatus.Text=T("Wyszukaj miejscowość i wybierz wynik z listy.");return; }
        if (settings.Favorites.Count>=30) { SearchStatus.Text=T("Maksymalnie 30 ulubionych.");return; }
        if (!settings.Favorites.Any(p=>WeatherState.SameLocation(p.Latitude,p.Longitude,place.Latitude,place.Longitude))) settings.Favorites.Add(place);
        RefreshCollections(); FavoritesInput.SelectedItem=place;
    }
    private void RemoveFavorite(object sender, RoutedEventArgs e)
    { if (FavoritesInput.SelectedItem is Place place) {settings.Favorites.Remove(place);RefreshCollections();} }
    private void ReadAppearance()
    {
        settings.BackgroundColor=backgroundColor;settings.FontColor=fontColor;
        settings.FontFamily=FontInput.SelectedItem is string family && family!=DefaultFont ? family : "";
        settings.Scale=ScaleInput.Value/100;settings.Opacity=OpacityInput.Value/100;settings.TextOpacity=TextOpacityInput.Value/100;
        settings.Compact=CompactInput.IsChecked==true;
        settings.CardOpacity=CardOpacityInput.Value/100;
        settings.ClockStyle=ClockStyleInput.SelectedIndex switch { 1=>"analog",2=>"minimal",_=>"flip" };
        settings.ShowHeader=ShowHeaderInput.IsChecked==true;settings.ShowDate=ShowDateInput.IsChecked==true;settings.ShowWeather=ShowWeatherInput.IsChecked==true;
        settings.SnapToEdges=SnapInput.IsChecked==true;
    }
    private void SaveProfile(object sender, RoutedEventArgs e)
    {
        string name=ProfileNameInput.Text.Trim();
        if (name.Length==0) { SaveStatus.Text=T("Wpisz nazwę profilu.");return; }
        if (settings.Profiles.Count>=20 && !settings.Profiles.Any(p=>string.Equals(p.Name,name,StringComparison.OrdinalIgnoreCase))) { SaveStatus.Text=T("Maksymalnie 20 profili.");return; }
        ReadAppearance();settings.Profiles.RemoveAll(p=>string.Equals(p.Name,name,StringComparison.OrdinalIgnoreCase));
        var profile=AppearanceProfile.Capture(name,settings);settings.Profiles.Add(profile);RefreshCollections();ProfilesInput.SelectedItem=profile;
        SaveStatus.Text=T("Zmiany zostaną zapisane przy zapisie ustawień.");
    }
    private void UseProfile(object sender, RoutedEventArgs e)
    {
        if (ProfilesInput.SelectedItem is not AppearanceProfile profile) return;
        profile=profile.Normalized();backgroundColor=profile.BackgroundColor;fontColor=profile.FontColor;
        if (FontInput.ItemsSource is List<string> fonts && !string.IsNullOrEmpty(profile.FontFamily) && !fonts.Contains(profile.FontFamily))
        { var updated=fonts.ToList();updated.Add(profile.FontFamily);FontInput.ItemsSource=updated; }
        FontInput.SelectedItem=string.IsNullOrEmpty(profile.FontFamily)?DefaultFont:profile.FontFamily;
        ScaleInput.Value=profile.Scale*100;OpacityInput.Value=profile.Opacity*100;TextOpacityInput.Value=profile.TextOpacity*100;CompactInput.IsChecked=profile.Compact;
        CardOpacityInput.Value=profile.CardOpacity*100;
        ClockStyleInput.SelectedIndex=profile.ClockStyle switch { "analog"=>1,"minimal"=>2,_=>0 };
        ShowHeaderInput.IsChecked=profile.ShowHeader;ShowDateInput.IsChecked=profile.ShowDate;ShowWeatherInput.IsChecked=profile.ShowWeather;
        ProfileNameInput.Text=profile.Name;UpdateColorSwatch();
    }
    private void RemoveProfile(object sender, RoutedEventArgs e)
    { if (ProfilesInput.SelectedItem is AppearanceProfile profile) { settings.Profiles.Remove(profile);RefreshCollections(); } }
    private void UpdateColorSwatch()
    {
        ColorSwatch.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(backgroundColor));
        ColorSwatch.ToolTip = backgroundColor;
        UpdateFontPreview();
    }
    private void ChooseColor(object sender, RoutedEventArgs e)
    {
        var color = PickColor(backgroundColor);
        if (color == null) return;
        backgroundColor = color;
        UpdateColorSwatch();
    }
    private string? PickColor(string initial)
    {
        using var dialog = new System.Windows.Forms.ColorDialog
        {
            FullOpen = true,
            Color = System.Drawing.ColorTranslator.FromHtml(initial)
        };
        var owner = new System.Windows.Forms.NativeWindow();
        owner.AssignHandle(new System.Windows.Interop.WindowInteropHelper(this).Handle);
        try
        {
            if (dialog.ShowDialog(owner) != System.Windows.Forms.DialogResult.OK) return null;
            return $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}";
        }
        finally { owner.ReleaseHandle(); }
    }
    private void ResetColor(object sender, RoutedEventArgs e)
    { backgroundColor = "#171E2B"; UpdateColorSwatch(); }
    private void FontChanged(object sender, SelectionChangedEventArgs e) => UpdateFontPreview();
    private WidgetSettings PreviewSettings()
    {
        var preview=settings.Clone();
        preview.BackgroundColor=backgroundColor;preview.FontColor=fontColor;
        preview.FontFamily=FontInput.SelectedItem is string family && family!=DefaultFont?family:"";
        preview.Scale=ScaleInput.Value/100;preview.Opacity=OpacityInput.Value/100;preview.TextOpacity=TextOpacityInput.Value/100;
        preview.CardOpacity=CardOpacityInput.Value/100;
        preview.ClockStyle=ClockStyleInput.SelectedIndex switch { 1=>"analog",2=>"minimal",_=>"flip" };
        preview.Compact=CompactInput.IsChecked==true;
        preview.ShowHeader=ShowHeaderInput.IsChecked==true;preview.ShowDate=ShowDateInput.IsChecked==true;preview.ShowWeather=ShowWeatherInput.IsChecked==true;
        preview.Language=language;preview.Use24HourClock=ClockFormatInput.SelectedIndex==0;
        preview.TemperatureUnit=TemperatureInput.SelectedIndex==1?"F":"C";
        preview.WindUnit=WindInput.SelectedIndex switch { 1=>"ms",2=>"mph",_=>"kmh" };
        return preview;
    }
    private void UpdateFontPreview()
    {
        if (!ready) return;
        var preview=PreviewSettings();
        var text=Appearance.TextColor(backgroundColor,fontColor);
        FontColorSwatch.Background=new SolidColorBrush(text);
        FontColorSwatch.ToolTip=string.IsNullOrEmpty(fontColor)?T("Automatyczny"):fontColor;
        PreviewWidget.Configure(preview,DateTime.Now);
        PreviewWidget.ShowSampleWeather(preview);
        PreviewBox.Width=Math.Min(270,PreviewWidget.Root.Width*preview.Scale*.50);
        CardOpacityLabel.Text=$"{CardOpacityInput.Value:0}%";
        double contrast=Appearance.MinimumContrast((Color)ColorConverter.ConvertFromString(backgroundColor),text,preview.TextOpacity);
        ContrastLabel.SetResourceReference(TextBlock.ForegroundProperty,contrast<4.5?"UiDanger":"UiMuted");
        ContrastLabel.Text=contrast<4.5?T("Niski kontrast tekstu — wybierz jaśniejszy lub ciemniejszy kolor."):preview.Opacity<1?T("Sprawdź czytelność na swojej tapecie."):"";
    }
    private void AppearanceChanged(object sender,RoutedEventArgs e) { if(ready) UpdateFontPreview(); }
    private void CardOpacityChanged(object sender,RoutedPropertyChangedEventArgs<double> e) { if(ready) UpdateFontPreview(); }
    private void NoBackground(object sender,RoutedEventArgs e) { OpacityInput.Value=0; }
    private void ChooseFontColor(object sender, RoutedEventArgs e)
    {
        var initial = Appearance.TextColor(backgroundColor, fontColor);
        var color = PickColor($"#{initial.R:X2}{initial.G:X2}{initial.B:X2}");
        if (color == null) return;
        fontColor = color;
        UpdateFontPreview();
    }
    private void ResetFontColor(object sender, RoutedEventArgs e)
    { fontColor = ""; UpdateFontPreview(); }
    private void CaptureLabels(DependencyObject element)
    {
        if (element is TextBlock block && block.Name is not ("SearchStatus" or "FontPreview" or "ScaleLabel" or "OpacityLabel" or "TextOpacityLabel" or "SaveStatus" or "RecoveryLabel" or "VersionLabel" or "ContrastLabel") && !string.IsNullOrEmpty(block.Text))
            labels[block] = block.Text;
        if (element is ContentControl control && control.Content is string content) captions[control] = content;
        if (element is HeaderedContentControl header && header.Header is string heading) headings[header] = heading;
        string name = AutomationProperties.GetName(element);
        if (!string.IsNullOrEmpty(name)) accessibleNames[element] = name;
        foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>()) CaptureLabels(child);
    }
    private void ApplyLanguage()
    {
        Title = T("Ustawienia zegara");
        foreach (var label in labels) label.Key.Text = T(label.Value);
        foreach (var caption in captions) caption.Key.Content = T(caption.Value);
        foreach (var heading in headings) heading.Key.Header = T(heading.Value);
        foreach (var name in accessibleNames) AutomationProperties.SetName(name.Key, T(name.Value));
        if (FontInput.ItemsSource is List<string> fonts)
        {
            bool wasDefault = FontInput.SelectedIndex == 0;
            var selectedFont = FontInput.SelectedItem;
            var updatedFonts = fonts.ToList(); updatedFonts[0] = DefaultFont;
            FontInput.ItemsSource = updatedFonts;
            FontInput.SelectedItem = wasDefault ? DefaultFont : selectedFont;
        }
        OpacityLabel.Text = $"{OpacityInput.Value:0}%";
        SearchStatus.Text = T(Places.Items.Count > 0 ? "Wybierz właściwą miejscowość i zapisz ustawienia." : "Wpisz nazwę i wybierz miejscowość z listy.");
        SaveStatus.Text = "";
        RecoveryLabel.Text = recoveryNotice == null ? "" : T(recoveryNotice);
        TextOpacityLabel.Text = $"{TextOpacityInput.Value:0}%";
        CompactInput.ToolTip=T("Tryb kompaktowy ukrywa datę i szczegóły pogody.");
        UpdateFontPreview();
    }
    private void LanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ready) return;
        language = LanguageInput.SelectedIndex == 1 ? "en" : "pl";
        ApplyLanguage();
    }
    private void ClockFormatChanged(object sender, SelectionChangedEventArgs e)
    { if (ready) UpdateFontPreview(); }
    private void TextOpacityChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    { if (TextOpacityLabel != null) TextOpacityLabel.Text = $"{e.NewValue:0}%"; if (ready) UpdateFontPreview(); }
}
