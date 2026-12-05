using System;
using System.Collections.Generic;
using System.Linq;
using MenuLib.API.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MenuLib.API;

public static class PauseMenuManager
{
    private const string OptionObjectPrefix = "MenuLib_PauseOption_";
    private const float MenuSpacing = 55f;
    private const float ExitSpacing = 80f;
    private const string ExitButtonObjectName = "Button Exit";

    public static bool RegisterOption(PauseOption option)
    {
        if (option == null)
        {
            Plugin.Log.LogWarning("Unable to register in-game menu option: option is null");
            return false;
        }

        return PauseMenuOptionRegistry.Register(option);
    }

    public static bool RegisterOption(string id, string text, Action onClick, int order = -1)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            Plugin.Log.LogWarning("Unable to register in-game menu option: id is empty");
            return false;
        }

        if (onClick == null)
        {
            Plugin.Log.LogWarning($"Unable to register in-game menu option '{id}': callback is null");
            return false;
        }

        return PauseMenuOptionRegistry.Register(id, text, onClick, order);
    }

    public static bool UnregisterOption(PauseOption option)
    {
        if (option == null)
        {
            return false;
        }

        return PauseMenuOptionRegistry.Unregister(option.Id);
    }

    public static bool UnregisterOption(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        return PauseMenuOptionRegistry.Unregister(id.Trim());
    }

    internal static void InjectIntoMenu(InterfaceFastMenu menu)
    {
        if (menu == null)
        {
            return;
        }

        try
        {
            if (!PauseMenuButtonResolver.TryGetLocationMenu(menu.transform, out var locationMenu))
            {
                Plugin.Log.LogWarning("Unable to inject in-game menu options: Location Menu not found");
                return;
            }

            var pauseMenu = new PauseMenu
            {
                ObjectName = locationMenu.name,
                Title = locationMenu.name,
                BackMenu = null,
                MenuObject = locationMenu.gameObject
            };

            InitializedPauseMenuManagerEvent.Invoke(pauseMenu);

            if (PauseMenuOptionRegistry.Count == 0)
            {
                return;
            }

            var templateButton = PauseMenuButtonResolver
                .GetButtons(locationMenu, excludeName: ExitButtonObjectName)
                .FirstOrDefault();
            
            if (templateButton == null)
            {
                Plugin.Log.LogWarning($"Unable to inject in-game menu options: no row template under '{locationMenu.name}'");
                return;
            }

            var rootOptions = PauseMenuOptionRegistry.FindOptionsBy(locationMenu.gameObject);
            InjectOptions(locationMenu, templateButton, rootOptions);

            var submenus = PauseMenuOptionRegistry.FindSubmenusBy(locationMenu.gameObject);
            foreach (var parentMenu in submenus)
            {
                var parentMenuObject = parentMenu.Parent?.MenuObject;
                if (parentMenuObject == null)
                {
                    continue;
                }

                var currentOptions = PauseMenuOptionRegistry.FindOptionsBy(parentMenuObject);
                if (currentOptions.Length == 0)
                {
                    continue;
                }

                ClearOptions(parentMenuObject.transform);
                InjectOptions(parentMenuObject.transform, templateButton, currentOptions);
            }

            InitializedPauseMenuEvent.Invoke(pauseMenu);
        }
        catch (Exception e)
        {
            string inner = e.InnerException != null ? $" | Inner: {e.InnerException}" : string.Empty;
            Plugin.Log.LogWarning($"Unable to inject in-game menu options: {e}{inner}");
        }
    }

    private static void InjectOptions(Transform locationMenu, GameObject templateButton, PauseOption[] options)
    {
        if (locationMenu == null || options == null || options.Length == 0)
        {
            return;
        }

        List<GameObject> buttons = [.. PauseMenuButtonResolver.GetButtons(locationMenu, excludeName: ExitButtonObjectName)];
        var pending = new List<PauseOption>(options);
        while (pending.Count > 0)
        {
            PauseOption candidate = null;
            int orderIndex = int.MinValue;
            int totalCount = buttons.Count;
            foreach (var option in pending)
            {
                int index = ResolveOrderToIndex(option.Order, totalCount);
                if (candidate == null || index > orderIndex)
                {
                    candidate = option;
                    orderIndex = index;
                }
            }

            pending.Remove(candidate);
            var objectName = BuildOptionObjectName(candidate.Id);
            if (PauseMenuButtonResolver.GetButton(locationMenu, objectName) != null)
            {
                continue;
            }

            int insertIndex = ResolveInsertIndex(orderIndex, totalCount);
            var optionObject = BuildOptionObject(templateButton, locationMenu, candidate);
            buttons.Insert(insertIndex, optionObject);
        }

        RebuildLayout(locationMenu, templateButton, buttons);
        RepairNavigation(buttons);
    }

    private static void RebuildLayout(Transform locationMenu, GameObject root, IReadOnlyList<GameObject> buttons)
    {
        if (locationMenu == null || buttons == null || buttons.Count == 0 || root == null)
        {
            return;
        }

        var rootRect = root.GetComponent<RectTransform>();
        if (rootRect == null)
        {
            return;
        }

        int firstSibling = buttons[0].transform.GetSiblingIndex();
        float x = rootRect.anchoredPosition.x;
        float y = rootRect.anchoredPosition.y;

        for (int i = 0; i < buttons.Count; i++)
        {
            var button = buttons[i];
            button.transform.SetSiblingIndex(firstSibling + i);
            var buttonRect = button.GetComponent<RectTransform>();
            if (buttonRect == null)
            {
                continue;
            }

            buttonRect.anchorMin = rootRect.anchorMin;
            buttonRect.anchorMax = rootRect.anchorMax;
            buttonRect.pivot = rootRect.pivot;
            buttonRect.sizeDelta = rootRect.sizeDelta;
            buttonRect.anchoredPosition = new Vector2(x, y);
            y -= MenuSpacing;
        }

        var exitButton = PauseMenuButtonResolver.GetButton(locationMenu, ExitButtonObjectName);
        if (exitButton != null)
        {
            exitButton.transform.SetSiblingIndex(firstSibling + buttons.Count);
            var exitRect = exitButton.GetComponent<RectTransform>();
            if (exitRect != null)
            {
                exitRect.anchoredPosition = new Vector2(x, y - (ExitSpacing - MenuSpacing));
            }
        }
    }

    private static void RepairNavigation(IReadOnlyList<GameObject> buttons)
    {
        var clicks = new List<ButtonMouseClick>(buttons.Count);
        for (int i = 0; i < buttons.Count; i++)
        {
            var transform = buttons[i].transform;
            if (!PauseMenuButtonResolver.TryGetButton(transform, out ButtonMouseClick click))
            {
                continue;
            }

            clicks.Add(click);
        }

        if (clicks.Count == 0)
        {
            return;
        }

        for (int i = 0; i < clicks.Count; i++)
        {
            ButtonMouseClick current = clicks[i];
            current.changeUp = i > 0 ? clicks[i - 1] : current;
            current.changeDown = i < clicks.Count - 1 ? clicks[i + 1] : current;
            current.changeLeft ??= current.changeUp;
            current.changeRight ??= current.changeDown;
        }
    }

    private static int ResolveOrderToIndex(int order, int totalCount)
    {
        if (totalCount <= 0)
        {
            return -1;
        }

        if (order >= 0)
        {
            int r = Mathf.Clamp(order, 0, totalCount - 1);
            return r;
        }

        int raw = totalCount + order;
        return Mathf.Clamp(raw, -1, totalCount - 1);
    }

    private static int ResolveInsertIndex(int placeAfter, int totalCount)
    {
        return Mathf.Clamp(placeAfter + 1, 0, totalCount);
    }

    private static GameObject BuildOptionObject(GameObject templateButton, Transform locationMenu, PauseOption option)
    {
        var optionObject = Object.Instantiate(templateButton, locationMenu);
        optionObject.name = BuildOptionObjectName(option.Id);
        optionObject.SetActive(true);

        var clickComponents = optionObject.GetComponentsInChildren<ButtonMouseClick>(true);
        ButtonMouseClick clickComponent = clickComponents.Length > 0 ? clickComponents[0] : null;

        SetButtonLabel(optionObject, clickComponent, option.Name);
        HandleButtonClick(locationMenu, clickComponent, option);

        return optionObject;
    }

    private static void HandleButtonClick(
        Transform locationMenu,
        ButtonMouseClick clickComponent,
        PauseOption option)
    {
        if (clickComponent == null || option == null || locationMenu == null)
        {
            return;
        }

        var nextMenuObject = option.NextLocation?.MenuObject;
        bool hasDirectNavigation = nextMenuObject != null;
        bool hasCustomClick = option.OnClick != null;

        if (hasDirectNavigation || hasCustomClick)
        {
            clickComponent.eventClick = new UnityEvent();
        }

        if (hasDirectNavigation)
        {
            clickComponent.eventClick.AddListener((UnityAction)(() => OpenNextLocation(locationMenu, nextMenuObject)));
        }

        if (hasCustomClick)
        {
            clickComponent.eventClick.AddListener((UnityAction)option.OnClick);
        }
    }

    private static void OpenNextLocation(Transform currentLocation, GameObject nextLocation)
    {
        if (nextLocation == null)
        {
            return;
        }

        if (currentLocation?.parent != null)
        {
            var parent = currentLocation.parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                var sibling = parent.GetChild(i);
                if (sibling == null)
                {
                    continue;
                }

                bool hasMenuRows = sibling.GetComponentsInChildren<ButtonMouseClick>(true).Length > 0;
                if (!hasMenuRows)
                {
                    continue;
                }

                sibling.gameObject.SetActive(sibling.gameObject == nextLocation);
            }

        }
        else if (currentLocation != null)
        {
            currentLocation.gameObject.SetActive(false);
            nextLocation.SetActive(true);
        }
    }

    private static void ClearOptions(Transform locationMenu)
    {
        if (locationMenu == null)
        {
            return;
        }

        for (int i = locationMenu.childCount - 1; i >= 0; i--)
        {
            var child = locationMenu.GetChild(i);
            if (child == null)
            {
                continue;
            }

            if (child.GetComponentInChildren<ButtonMouseClick>(true) == null)
            {
                continue;
            }

            if (child.name.StartsWith(OptionObjectPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            child.SetParent(null);
            Object.Destroy(child.gameObject);
        }
    }

    private static void SetButtonLabel(GameObject root, ButtonMouseClick clickComponent, string text)
    {
        if (root != null)
        {
            var localizers = root.GetComponentsInChildren<Localization_UIText>(true);
            for (int i = 0; i < localizers.Length; i++)
            {
                Object.Destroy(localizers[i]);
            }
        }

        GameObject textScope = clickComponent != null ? clickComponent.gameObject : root;

        var uiTexts = textScope.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < uiTexts.Length; i++)
        {
            uiTexts[i].text = text;
            if (GlobalGame.fontUse != null)
            {
                uiTexts[i].font = GlobalGame.fontUse;
            }
        }
    }

    private static string BuildOptionObjectName(string id)
    {
        return $"{OptionObjectPrefix}{id}";
    }
}
