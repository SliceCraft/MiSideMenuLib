using System;

namespace MenuLib.API.Factories;

public class PauseMenuPageFactory
{
    private PauseMenu _parentMenu;
    private PauseMenu _sourceMenu;
    private string _title;
    private string _pageName;
    private PauseMenu _exitMenu;

    public PauseMenuPageFactory SetParentMenu(PauseMenu parentMenu)
    {
        _parentMenu = parentMenu;
        return this;
    }

    public PauseMenuPageFactory SetTitle(string title)
    {
        _title = title;
        return this;
    }

    public PauseMenuPageFactory SetExitMenu(PauseMenu exitMenu)
    {
        _exitMenu = exitMenu;
        return this;
    }

    public PauseMenuPageFactory FromExistingMenu(PauseMenu sourceMenu, string pageName)
    {
        _sourceMenu = sourceMenu;
        _pageName = pageName;
        return this;
    }

    public PauseMenuPage Build()
    {
        if (_parentMenu == null) throw new Exception("Parent menu must be set.");
        if (_sourceMenu == null) throw new Exception("Source menu must be set.");
        if (_sourceMenu.MenuObject == null) throw new Exception("Source menu object must be initialized.");
        if (string.IsNullOrWhiteSpace(_title)) throw new Exception("Title must be set.");
        if (string.IsNullOrWhiteSpace(_pageName)) throw new Exception("Page object name must be set.");

        var exitMenu = _exitMenu ?? _parentMenu;
        var page = new PauseMenuFactory()
            .FromExistingMenu(_sourceMenu, _pageName)
            .SetTitle(_title)
            .Build();
        
        return new PauseMenuPage
        {
            ObjectName = page.ObjectName,
            Title = page.Title,
            BackMenu = exitMenu,
            MenuObject = page.MenuObject
        };
    }
}
