# Integrated NavigationView for the Window

<img src="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Assets/NavWindow.png" />

To implement the extended titlebar into your window application for Uno Platform, you will need to do two things:
* <p>Convert the regular window into a mica backdrop, which you do if you follow this guide-<a href="https://github.com/Ajjan90/Uno-WinUI3-Setup/blob/main/Winui-Uno-project/WinuiUno/WinuiUno/micaBackdrop.md">Mica backdrop window</a> </p>
* <p>Add the NavigationView into the Window</p>

Add this block of code into `MainPage.xaml` inside the `<Grid></Grid>`
```
        <NavigationView x:Name="NavViewMenu" IsPaneOpen="True"
                IsSettingsVisible="True" IsBackButtonVisible="Visible" SelectionChanged="NavViewMenu_SelectionChanged" >

            <NavigationView.MenuItems>
                <NavigationViewItem Content="Home" Icon="Home" />
                <NavigationViewItem Content="Video" Icon="Video" />
                <NavigationViewItem Content="Audio" Icon="Audio" />
                <NavigationViewItemSeparator/>
                <NavigationViewItem Content="Mail" Icon="Mail" >
                    <NavigationViewItem.MenuItems>
                        <NavigationViewItem Content="Mail Read" Icon="Read" />
                        <NavigationViewItem Content="Mail Sent" Icon="Send" />
                    </NavigationViewItem.MenuItems>
                </NavigationViewItem>
            </NavigationView.MenuItems>

            <NavigationView.FooterMenuItems>
                <NavigationViewItem Content="This Device" Icon="Comment" />
                <NavigationViewItem Content="Updates" Icon="Refresh" />
            </NavigationView.FooterMenuItems>

            <Frame x:Name="ContentFrame" />
        </NavigationView>

```


After adding these lines of code into the file, you can now run the `Build` and `Run (F5)` the application.