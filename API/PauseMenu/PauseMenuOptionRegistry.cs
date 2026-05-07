using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MenuLib.API;

internal static class PauseMenuOptionRegistry
{
    internal static readonly List<PauseOption> Options = [];

    internal static int Count => Options.Count;

    internal static bool Register(string id, string text, Action onClick, int order = -1)
    {
        return Register(new PauseOption
        {
            Id = id.Trim(),
            Name = text,
            OnClick = onClick,
            Order = order,
            NextLocation = null
        });
    }

    internal static bool Register(PauseOption option)
    {
        if (option == null || string.IsNullOrWhiteSpace(option.Id))
        {
            return false;
        }

        bool hasClick = option.OnClick != null;
        bool hasNav = option.NextLocation != null;

        if (!hasClick && !hasNav)
        {
            return false;
        }

        string normalizedId = option.Id.Trim();
        string normalizedText = string.IsNullOrWhiteSpace(option.Name) ? normalizedId : option.Name.Trim();
        int existingIndex = Options.FindIndex(o => o.Id.Equals(normalizedId, StringComparison.OrdinalIgnoreCase));
        option.Id = normalizedId;
        option.Name = normalizedText;

        if (existingIndex >= 0)
        {
            Options[existingIndex] = option;
            return true;
        }

        Options.Add(option);
        return true;
    }

    internal static bool Unregister(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        int removed = Options.RemoveAll(option => option.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
        return removed > 0;
    }

    internal static PauseOption[] FindOptionsBy(GameObject parent)
    {
        return [.. Options.Where(o => o.Parent?.MenuObject == parent)];
    }
    
    internal static PauseOption[] FindSubmenusBy(GameObject parent)
    {
        return Options
            .Where(o => o.Parent?.MenuObject != null && o.Parent?.MenuObject != parent)
            .DistinctBy(o => o.Parent?.MenuObject)
            .ToArray();
    }
}
