using System;

namespace MenuLib.API.Factories;

public class PauseMenuOptionFactory
{
    private string _name;
    private PauseMenu _nextLocation;
    private Action _onClickAction;
    private PauseMenu _parent;
    private int _order = -1;
    private bool _closeOnClick;
    private string _objectName;

    public PauseMenuOptionFactory SetName(string name)
    {
        _name = name;
        return this;
    }

    public PauseMenuOptionFactory SetNextLocation(PauseMenu nextLocation)
    {
        _nextLocation = nextLocation;
        return this;
    }

    public PauseMenuOptionFactory SetOnClick(Action onClickAction)
    {
        _onClickAction = onClickAction;
        return this;
    }

    public PauseMenuOptionFactory SetParent(PauseMenu parent)
    {
        _parent = parent;
        return this;
    }

    public PauseMenuOptionFactory SetOrder(int order)
    {
        _order = order;
        return this;
    }

    public PauseMenuOptionFactory SetObjectName(string objectName)
    {
        _objectName = objectName;
        return this;
    }

    public PauseMenuOptionFactory CloseOnClick(bool closeOnClick = true)
    {
        _closeOnClick = closeOnClick;
        return this;
    }

    public PauseOption Build()
    {
        if (string.IsNullOrWhiteSpace(_name))
        {
            throw new Exception("Name must be set before building an option.");
        }

        bool hasClick = _onClickAction != null;
        bool hasNav = _nextLocation != null;

        Action clickAction = _onClickAction;
        if (_closeOnClick)
        {
            clickAction = WrapClosePauseMenus(_onClickAction);
        }

        var option = new PauseOption
        {
            Id = BuildId(),
            Name = _name.Trim(),
            OnClick = clickAction,
            Order = _order,
            Parent = _parent,
            NextLocation = _nextLocation
        };
    
        if (!PauseMenuManager.RegisterOption(option))
        {
            throw new Exception("Failed to register in-game option: registry rejected option.");
        }

        return option;
    }

    private string BuildId()
    {
        if (!string.IsNullOrWhiteSpace(_objectName))
        {
            return _objectName.Trim();
        }

        if (!string.IsNullOrWhiteSpace(_name))
        {
            return _name.Trim().Replace(" ", "_");
        }

        return "PauseOption";
    }

    private static Action WrapClosePauseMenus(Action onClickAction)
    {
        return () =>
        {
            var menus = UnityEngine.Object.FindObjectsOfType<InterfaceFastMenu>(true);
            for (int i = 0; i < menus.Length; i++)
            {
                var menu = menus[i];
                if (menu?.gameObject == null)
                {
                    continue;
                }

                menu.gameObject.SetActive(false);
            }

            onClickAction?.Invoke();
        };
    }
}
