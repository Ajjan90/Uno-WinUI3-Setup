# Mica Backdrop Window

<img src="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Assets/micaBD.png" />

To implement the mica backdrop for your window application, you will need to modify the `App.xaml` on `line 10` and  `line 88`

Add this line of code in line 10
```
public static Window? CurrentWindow { get; private set; }
```

Add this block of code in line 88: 

```
CurrentWindow = MainWindow;
        MainWindow.SystemBackdrop = new MicaBackdrop
        {
            Kind = MicaKind.Base
        };

#if WINDOWS
        var appWindow = MainWindow.AppWindow;
        var titleBar = appWindow.TitleBar;
        titleBar.ExtendsContentIntoTitleBar = true;
        titleBar.ButtonBackgroundColor = Windows.UI.Color.FromArgb(0, 0, 0, 0);
        titleBar.ButtonInactiveBackgroundColor = Windows.UI.Color.FromArgb(0, 0, 0, 0);
        titleBar.ButtonHoverBackgroundColor = Windows.UI.Color.FromArgb(20, 255, 255, 255);
        titleBar.ButtonPressedBackgroundColor = Windows.UI.Color.FromArgb(30, 255, 255, 255);
#endif

```

After adding these lines of code into the file, you can now run the `Build` and `Run (F5)` the application.