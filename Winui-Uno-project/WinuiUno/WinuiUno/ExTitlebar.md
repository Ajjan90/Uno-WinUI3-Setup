# Extended Titlebar for the Window

<img src="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Assets/ExTitleWindow.png" />

To implement the extended titlebar into your window application for Uno Platform, you will need to modify both the `MainPage.xaml` and `MainPage.xaml.cs`

Add this block of code into `MainPage.xaml`
```
<Grid utu:SafeArea.Insets="VisibleBounds">
        <Grid.RowDefinitions>
            <RowDefinition Height="48" />
            <RowDefinition Height="*" />
        </Grid.RowDefinitions>

        <Border x:Name="AppTitleBar"
                Grid.Row="0"
                Background="Transparent">
            <Grid Padding="16,0,12,0">
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="Auto" />
                    <ColumnDefinition Width="*" />
                    <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>

                <!--This will where the app title bar will be.
                    You can customize this area to include your app's logo, title, and any other relevant information.
                -->
                <StackPanel Grid.Column="0" Orientation="Horizontal" Spacing="10" VerticalAlignment="Center">
                    <Image Source="/Assets/Icons/icon.svg" Width="20" Height="20" Stretch="Uniform" ToolTipService.ToolTip="WinuiUno" />
                    <!--When using an image, ensure to navigate to the properties window to set
                        "Copy to Output Directory" to "Copy always" or "Copy if newer"-->
                    <TextBlock Text="WinuiUno" VerticalAlignment="Center"/> <!--The title of the app-->
                </StackPanel>
            </Grid>
        </Border>

        <TextBlock Grid.Row="1" Text="Hello World!" FontFamily="Comic Sans MS" FontSize="24" FontWeight="ExtraBlack"
                   Padding="10" Margin="10" />
    </Grid>

```

<p>For a better understanding on implementing contents or controls into the titlebar like the title, menubars and many more in <a href="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Winui-Uno-project/WinuiUno/WinuiUno/Presentation/MainPage.xaml">WinUI Extended Titlebar Project</a>. </p>


Add this block of code into `MainPage.xaml.cs` under `this.InitializeComponent();`: 

```
#if WINDOWS
        this.Loaded += (_, _) =>
            {
                var appWindow = App.CurrentWindow?.AppWindow;
                if (appWindow is null || AppTitleBar is null)
                {
                    return;
                }

                var dragRect = new Windows.Graphics.RectInt32(
                    0, 0,
                    (int)AppTitleBar.ActualWidth, (int)AppTitleBar.ActualHeight);

                appWindow.TitleBar.SetDragRectangles(new[] { dragRect });
            };
    #endif

```
<p>For better udnerstanding look in <a href="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Winui-Uno-project/WinuiUno/WinuiUno/Presentation/MainPage.xaml.cs">WinUI Extended Titlebar .cs Project</a>. </p>


After adding these lines of code into the file, you can now run the `Build` and `Run (F5)` the application.