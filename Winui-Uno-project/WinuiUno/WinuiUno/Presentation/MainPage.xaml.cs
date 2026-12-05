namespace WinuiUno.Presentation;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();

        // The AppTitleBar is a custom title bar that is defined in the MainPage.xaml file.
#if WINDOWS
        this.Loaded += (_, _) =>
            {
                var appWindow = App.CurrentWindow?.AppWindow;
                if (appWindow is null || AppTitleBar is null)
                {
                    return;
                }

                // Set the AppTitleBar as the drag region for the window.
                var dragRect = new Windows.Graphics.RectInt32(
                    0, 0,
                    (int)AppTitleBar.ActualWidth, (int)AppTitleBar.ActualHeight);

                appWindow.TitleBar.SetDragRectangles(new[] { dragRect });
            };
    #endif
    }

}
