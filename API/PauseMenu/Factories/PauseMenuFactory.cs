using System;
using UnityEngine;

namespace MenuLib.API.Factories;

public class PauseMenuFactory
{
    private string _objectName;
    private PauseMenu _backMenu;
    private string _title;
    private GameObject _menuObject;
    
    public PauseMenuFactory SetObjectName(string objectName)
    {
        _objectName = objectName;
        return this;
    }

    public PauseMenuFactory SetBackButton(PauseMenu backMenu)
    {
        _backMenu = backMenu;
        return this;
    }
    
    public PauseMenuFactory SetTitle(string title)
    {
        _title = title;
        return this;
    }

    public PauseMenuFactory SetMenuObject(GameObject menuObject)
    {
        _menuObject = menuObject;
        return this;
    }

    public PauseMenuFactory FromExistingMenu(PauseMenu sourceMenu, string menuName = null)
    {
        if (sourceMenu?.MenuObject == null)
        {
            throw new Exception("Template menu must have a MenuObject before cloning.");
        }

        var submenuObject = UnityEngine.Object.Instantiate(sourceMenu.MenuObject, sourceMenu.MenuObject.transform.parent);
        if (!string.IsNullOrWhiteSpace(menuName))
        {
            submenuObject.name = menuName;
        }
        
        submenuObject.SetActive(false);
        _menuObject = submenuObject;
        _objectName ??= submenuObject.name;
        return this;
    }

    public PauseMenu Build()
    {
        if (_title == null) throw new Exception("Title must be set before building an in-game menu");

        var pauseMenu = new PauseMenu
        {
            ObjectName = _objectName ?? _title,
            Title = _title,
            BackMenu = _backMenu,
            MenuObject = _menuObject
        };

        if (_backMenu != null)
        {
            new PauseMenuOptionFactory()
                .SetObjectName($"{pauseMenu.ObjectName}_Back")
                .SetName("BACK")
                .SetParent(pauseMenu)
                .SetNextLocation(_backMenu)
                .SetOrder(-1)
                .Build();
        }

        return pauseMenu;
    }
}
