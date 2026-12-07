using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MenuLib.API;

internal static class PauseMenuButtonResolver
{
    private const string MenuPathPrefix = "/Buttons/Location Menu";

    internal static bool TryGetButton(Transform rowRoot, out ButtonMouseClick click)
    {
        click = null;
        if (rowRoot == null || !rowRoot.gameObject.activeInHierarchy)
        {
            return false;
        }

        if (rowRoot.GetComponent<ScrollRect>() != null)
        {
            return false;
        }

        click = rowRoot.GetComponentInChildren<ButtonMouseClick>(false);
        return click != null && click.gameObject.activeInHierarchy;
    }

    internal static IEnumerable<GameObject> GetButtons(
        Transform locationMenu,
        Transform excludeChild = null,
        string excludeName = null)
    {
        if (locationMenu == null)
        {
            yield break;
        }

        int n = locationMenu.childCount;
        for (int i = 0; i < n; i++)
        {
            Transform child = locationMenu.GetChild(i);
            if (excludeChild != null && child == excludeChild)
            {
                continue;
            }

            if (excludeName != null && child.name.Equals(excludeName, StringComparison.Ordinal))
            {
                continue;
            }

            if (TryGetButton(child, out _))
            {
                yield return child.gameObject;
            }
        }
    }

    internal static GameObject GetButton(Transform locationMenu, string name)
    {
        foreach (var button in GetButtons(locationMenu))
        {
            if (button.name.Equals(name, StringComparison.Ordinal))
            {
                return button;
            }
        }

        return null;
    }
    
    internal static bool TryGetLocationMenu(Transform root, out Transform locationMenu)
    {
        locationMenu = null;
        var transforms = root.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < transforms.Length; i++)
        {
            var t = transforms[i];
            if (!t.name.Equals("Location Menu", StringComparison.Ordinal))
            {
                continue;
            }

            string path = GetPath(t);
            if (IsLocationMenu(path))
            {
                locationMenu = t;
                return true;
            }
        }

        return false;
    }

    private static string GetPath(Transform transform)
    {
        if (transform == null)
        {
            return "null";
        }

        var parts = new List<string>();
        var current = transform;
        int depth = 0;
        while (current != null && depth < 16)
        {
            parts.Add(current.name);
            current = current.parent;
            depth++;
        }

        parts.Reverse();
        return string.Join("/", parts);
    }

    private static bool IsLocationMenu(string path)
    {
        return path.Contains(MenuPathPrefix, StringComparison.Ordinal);
    }
}
