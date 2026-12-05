using System;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MenuLib.API.Factories;

public class PauseMenuFactory
{
    private string _objectName;
    private PauseMenu _backMenu;
    private string _title;
    private GameObject _menuObject;
    private bool _isClonedMenu;
    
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
        _isClonedMenu = false;
        return this;
    }

    public PauseMenuFactory FromExistingMenu(PauseMenu sourceMenu, string menuName = null)
    {
        if (sourceMenu?.MenuObject == null)
        {
            throw new Exception("Template menu must have a MenuObject before cloning.");
        }

        var submenuObject = Object.Instantiate(sourceMenu.MenuObject, sourceMenu.MenuObject.transform.parent);
        if (!string.IsNullOrWhiteSpace(menuName))
        {
            submenuObject.name = menuName;
        }
        
        submenuObject.SetActive(false);
        // The clone can retain the dialogue view even after the game destroys the original.
        var dialogueView = submenuObject.transform.Find("Scroll View Dialogue");
        if (dialogueView != null) dialogueView.gameObject.SetActive(false);

        _menuObject = submenuObject;
        _isClonedMenu = true;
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

        if (_isClonedMenu && pauseMenu.MenuObject != null)
        {
            var titleNode = pauseMenu.MenuObject.transform.Find("Text");
            if (titleNode != null)
            {
                var titleText = titleNode.GetComponent<Text>();
                if (titleText != null)
                {
                    var localizer = titleNode.GetComponent<Localization_UIText>();
                    if (localizer != null) Object.Destroy(localizer);
                    titleText.text = pauseMenu.Title;
                }
            }
        }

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
