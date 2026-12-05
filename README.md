# MiSide MenuLib
This library aims to help implementing custom menu options in the main menu of the MiSide game.  
This library only works for BepInEx.

# Features
- Create custom menus and menu buttons
- Edit existing menus and menu buttons
- Modify or add navigation to different menus and run code when a button is pressed
- Menu dividers

# How to implement
Currently this mod is only available through this Github repository.  
You can download the dll file and add it as a reference to your project while developing.  
When you compile your mod copy both your own mod and the menulib to the bepinex plugin folder.  
Your mod should now be able to work with the menulib.

# API
## Events
There are a few events so you can run code in certain scenarios.

### InitializedEvent
This event is invoked after the main menu scene has been loaded when the library has been fully setup and is ready to be used.  
It's recommended that you add your menu options after this event has been invoked.  
To register to this event you can call the method in `InitializedEvent#AddEventListener(Action listener)`.

### InitializedMenuManagerEvent
This event is invoked right after the MenuManager has initialized the cache.
To register to this event you can call the method in `InitializedMenuManagerEvent#AddEventListener(Action listener)`.
#### IMPORTANT
It's recommended to use `InitializedEvent` instead of this event since the full library won't be ready yet when this event is invoked.

### InitializedPauseMenuManagerEvent
This event is invoked when game pause menu root is available.  
Use this event to create pause submenus and pause options.

### InitializedPauseMenuEvent
This event is invoked after MenuLib has injected registered pause options.

## Folder layout
The API is split into two focused areas:

- `API/GameMenu/*`: main menu abstractions, events and factories (`GameMenu`, `MenuOption`, `MenuManager`, `SettingsManager`, `MenuFactory`, `MenuOptionFactory`)
- `API/PauseMenu/*`: pause menu integration (`PauseMenuManager`, pause option model, pause factories and internal injectors)

Namespaces remain unchanged (`MenuLib.API`, `MenuLib.API.Events`, `MenuLib.API.Factories`).

## MenuManager
The MenuManager is using the singleton pattern and can be accessed using `MenuManager.Instance`.

### Menus
The `Menus` field will return all currently created menus.

### Find(string name)
The `Find` method searches for a menu with the provided name.  
The name is not case sensitive but duplicate names will cause the first found object to be returned.  

## SettingsManager
The settings manager creates a menu for every mod that is registered through this manager.

### GetModMenu(string modName)
This method will return a GameMenu instance for your mod which will be created based on the name provided.

## GameMenu
The GameMenu object contains information about a specific menu.

### Fields
- Title: Title of the menu
- TextComponent: The text component of the Title
- MenuOptions: A list of the menu options this menu has

### Find(string name)
The `Find` method searches for a menu option with the provided name.  
The name is not case sensitive but duplicate names will cause the first found object to be returned.

## MenuOption
The MenuOption object contains information about a specific menu option.

### Fields
- Text: Text on the button
- TextComponent: The text component of the button
- NextLocation: The GameObject of the menu that will be switched to when pressing this button
- OnClick: The UnityEvent that will be invoked when the button is pressed

### IsDivider()
Returns whether this menu option is a divider.  
It's not intended to modify existing dividers.

## MenuFactory
This factory can create new GameMenus, the methods in this factory can be chained.  
Example:
```C#
new MenuFactory()
    .SetObjectName("Cool Menu")
    .SetBackButton(previousMenu)
    .SetTitle("BUTTON")
    .Build();
```

### SetObjectName(string objectName)
Set the name of the GameObject that will be used for this menu.

### SetBackButton(GameMenu gotoGameMenu)
Enables the back button, the back button will open the menu specified in the `gotoGameMenu` parameter.

### SetTitle(string title)
Set the title of the menu.

### Build()
Create the menu with the specified settings and return the GameMenu instance.  
The title is a required setting that needs to be set before calling the Build method.

## MenuOptionFactory
This factory can create new MenuOptions, the methods in this factory can be chained.  
Example:
```C#
new MenuOptionFactory()
    .SetName("START OF GAME")
    .SetParent(menu)
    .PlaceOptionBefore(menu.MenuOptions.Count - 1)
    .SetNextLocation(startOfGameMenu) 
    .Build();
```

### SetName(string name)
Set the text that will be displayed on the button.

### SetNextLocation(GameMenu nextLocation)
Set what GameMenu will be opened when the button is pressed.

### SetOnClick(Action unityAction)
Set the action that should be invoked when the button has been clicked.

### SetParent(GameMenu parent)
Set what GameMenu this button is part of.

### PlaceOptionBefore(int placeBefore)
Change before what button this button should be placed.  
When this option isn't defined or -1 is specified the button will be added to the end.  
This option has to be undefined or -1 if there are no existing buttons in the menu.

### PlaceOptionBefore(MenuOption placeBefore)
This method hasn't been implemented yet and will return null.

### SetObjectName(string name
Set the name of the GameObject that will be used for this menu option.

### Build()
This method will build the menu option based on the settings provided in the other method calls.  
The return value is the instantiated MenuOption.  
The name, parent and the next location are required settings that need to be set before calling the Build method.

### BuildMenuDivider()
This method will build a menu divider based on the settings provided in the other method calls.  
The return value is the instantiated MenuOption.  
The parent is a required setting that needs to be set before calling the BuildMenuDivider method.  
Any other parameters other than parent and place before are ignored.

## In-game pause menu integration

You can add options for in-game pause menu through `PauseMenuManager`.  
Injection is handled by MenuLib when game builds `InterfaceFastMenu`.

Typical flow:

1. Wait for `InitializedPauseMenuManagerEvent`.
2. Build submenu from current pause root (`PauseMenuFactory` / `PauseMenuPageFactory`).
3. Add options with `PauseMenuOptionFactory`.

Example:

```C#
InitializedPauseMenuManagerEvent.Initialized += rootMenu =>
{
    var toolsMenu = new PauseMenuFactory()
        .FromExistingMenu(rootMenu, "ExampleToolsMenu")
        .SetTitle("EXAMPLE TOOLS")
        .SetBackButton(rootMenu)
        .Build();

    new PauseMenuOptionFactory()
        .SetObjectName("ExampleToggleOption")
        .SetName("TOGGLE EXAMPLE")
        .SetParent(toolsMenu)
        .SetOnClick(ToggleExample)
        .SetOrder(-1)
        .Build();

    new PauseMenuOptionFactory()
        .SetObjectName("OpenExampleTools")
        .SetName("EXAMPLE TOOLS")
        .SetParent(rootMenu)
        .SetNextLocation(toolsMenu)
        .SetOrder(-1)
        .Build();
};
```

Direct registration for click-only root option is also available:

```C#
PauseMenuManager.RegisterOption("example_toggle", "TOGGLE EXAMPLE", ToggleExample, -1);
```

## PauseMenuManager
`PauseMenuManager` is the runtime bridge between your option definitions and the in-game pause UI.
It stores registered options and injects them when the game creates pause menu.

### RegisterOption(PauseOption option)
Registers a pause option object.
Use this when you build options through `PauseMenuOptionFactory`.

### RegisterOption(string id, string text, Action onClick, int order = -1)
Registers a simple click-only option on root pause menu.
Useful for quick toggles where you do not need submenu navigation.

### UnregisterOption(PauseOption option)
Removes previously registered option by object reference.

### UnregisterOption(string id)
Removes previously registered option by id.

## PauseMenu
Represents a pause menu object.

### Fields
- ObjectName: Name used to identify this pause menu object.
- Title: Display title for this menu.
- BackMenu: Parent/previous menu used by BACK navigation.
- MenuObject: Runtime Unity `GameObject` instance (available only when pause menu exists in scene).

## PauseOption
Represents a pause menu option.

### Fields
- Id: Unique option id in pause option registry.
- Name: Text shown on pause button.
- OnClick: Action invoked when button is pressed.
- Order: Relative insertion order (`-1` appends to end).
- Parent: Pause menu where this option is injected.
- NextLocation: Target pause menu opened by this option (submenu navigation).

## PauseMenuFactory
This factory can create new `PauseMenu` objects, methods can be chained.  
Example:
```C#
var submenu = new PauseMenuFactory()
    .FromExistingMenu(rootMenu, "MySubmenu")
    .SetTitle("MY SUBMENU")
    .SetBackButton(rootMenu)
    .Build();
```

### SetObjectName(string objectName)
Set the name of the GameObject used for this pause menu.
Use this when you want stable object naming for lookup/debugging.

### SetBackButton(PauseMenu backMenu)
Enable back navigation to `backMenu`.
This automatically creates BACK behavior for this menu.

### SetTitle(string title)
Set the title of this pause menu.

### SetMenuObject(GameObject menuObject)
Set runtime GameObject directly.
Usually not needed when cloning from an existing menu.

### FromExistingMenu(PauseMenu sourceMenu, string menuName = null)
Clone existing pause menu as template.
Recommended way to create custom pause submenus that match game layout.

### Build()
Create pause menu with provided settings.
`SetTitle(...)` is required before calling `Build()`.

## PauseMenuOptionFactory
This factory can create new pause options, methods can be chained.  
Example:
```C#
new PauseMenuOptionFactory()
    .SetObjectName("MyPauseOption")
    .SetName("DO ACTION")
    .SetParent(submenu)
    .SetOnClick(DoAction)
    .SetOrder(-1)
    .Build();
```

### SetName(string name)
Set option text.
Required before `Build()`.

### SetNextLocation(PauseMenu nextLocation)
Set target pause menu opened by this option.
Use this for navigation buttons like OPEN SUBMENU, NEXT, PREVIOUS, BACK.

### SetOnClick(Action onClickAction)
Set click action.
Use this for actions/toggles.

### CloseOnClick(bool closeOnClick = true)
Close active pause menu before running click action.
Useful for actions that immediately load scene or resume gameplay.

### SetParent(PauseMenu parent)
Set parent pause menu.
Option is injected into this menu.

### SetOrder(int order)
Set option insertion order.
Negative values place near end (`-1` means append).

### SetObjectName(string objectName)
Set GameObject name/id for option.
Useful for stable identifiers across reopen/injection cycles.

### Build()
Create option and register it through `PauseMenuManager`.
At least one of `SetOnClick(...)` or `SetNextLocation(...)` is required.

## PauseMenuPageFactory
Factory for creating `PauseMenuPage` objects (paged submenu flow).

### SetParentMenu(PauseMenu parentMenu)
Set page owner menu.
This is menu you return to when exiting page (unless `SetExitMenu(...)` overrides it).

### SetTitle(string title)
Set page title.
Required before `Build()`.

### SetExitMenu(PauseMenu exitMenu)
Set menu opened by page back button.
If omitted, parent menu is used as exit target.

### FromExistingMenu(PauseMenu sourceMenu, string pageName)
Clone source pause menu as page template.
Use source menu that already has valid runtime menu object.

### Build()
Create `PauseMenuPage`.
Returns page object ready for `SetPreviousPage(...)`, `SetNextPage(...)`, and `Build()`.

## PauseMenuPage
Represents a page that can build PREVIOUS/NEXT/BACK navigation options.

### SetPreviousPage(PauseMenu previousPage)
Set previous page.
Adds PREVIOUS navigation when page is built.

### SetNextPage(PauseMenu nextPage)
Set next page.
Adds NEXT navigation when page is built.

### Build()
Build page navigation options.
Creates PREVIOUS/NEXT/BACK options once for this page instance.