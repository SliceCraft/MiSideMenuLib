using System;

namespace MenuLib.API.Events;

public static class InitializedPauseMenuManagerEvent
{
    public static event Action<PauseMenu> Initialized;

    internal static void Invoke(PauseMenu menu)
    {
        Initialized?.Invoke(menu);
    }
}
