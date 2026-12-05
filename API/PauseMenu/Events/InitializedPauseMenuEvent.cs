using System;

namespace MenuLib.API.Events;

public static class InitializedPauseMenuEvent
{
    public static event Action<PauseMenu> Initialized;

    internal static void Invoke(PauseMenu menu)
    {
        Initialized?.Invoke(menu);
    }
}
