namespace DevManUno.Presentation;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();

        NavViewMenu.SelectedItem = NavViewMenu.MenuItems[0];
    }

    private void NavViewMenu_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer is NavigationViewItem selectedItem)
        {
            switch (selectedItem.Content) // or you can use selectedItem.Tag
            {
                case "Home":
                    ContentFrame.Navigate(typeof(Presentation.ProList));
                    break;
                case "Settings":
                    ContentFrame.Navigate(typeof(Presentation.SettingsPage));
                    break;
            }
        }
    }
}
