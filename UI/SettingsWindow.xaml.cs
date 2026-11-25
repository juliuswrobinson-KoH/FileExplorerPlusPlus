using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace UI;

public sealed partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    public Grid SettingsRoot => settingsRoot;
    public TreeView Categories => categories;
    public StackPanel TextPage => textPage;
    public StackPanel BackgroundPage => backgroundPage;
    public StackPanel UiPage => uiPage;
    public StackPanel MiscPage => miscPage;
    public ComboBox FontFamilyInput => fontFamilyInput;
    public NumberBox FontSizeInput => fontSizeInput;
    public NumberBox FileIconSizeInput => fileIconSizeInput;
    public NumberBox TabWidthInput => tabWidthInput;
    public TextBlock PreviewText => previewText;
    public TextBlock FontCatalogNote => fontCatalogNote;
    public Button FontColorButton => fontColorButton;
    public Border FontColorSwatch => fontColorSwatch;
    public CheckBox AcrylicToggle => acrylicToggle;
    public Button BackgroundTintButton => backgroundTintButton;
    public Border BackgroundTintSwatch => backgroundTintSwatch;
    public Button FallbackColorButton => fallbackColorButton;
    public Border FallbackColorSwatch => fallbackColorSwatch;
    public Slider TintOpacitySlider => tintOpacitySlider;
    public Slider LuminosityOpacitySlider => luminosityOpacitySlider;
    public TextBlock TintOpacityLabel => tintOpacityLabel;
    public TextBlock LuminosityOpacityLabel => luminosityOpacityLabel;
    public TextBlock AcrylicSupportNote => acrylicSupportNote;
    public CheckBox DesktopLaunchToggle => desktopLaunchToggle;
    public Button ResetButton => resetButton;
    public Button CancelButton => cancelButton;
    public Button ApplyButton => applyButton;
    public Button SaveButton => saveButton;
}
