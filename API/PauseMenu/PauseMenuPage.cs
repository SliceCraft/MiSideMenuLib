using System;
using MenuLib.API.Factories;

namespace MenuLib.API;

public class PauseMenuPage : PauseMenu
{
    private PauseMenu _previousPage;
    private PauseMenu _nextPage;
    private bool _navigationBuilt;

    public PauseMenuPage SetPreviousPage(PauseMenu previousPage)
    {
        _previousPage = previousPage;
        _navigationBuilt = false;
        return this;
    }

    public PauseMenuPage SetNextPage(PauseMenu nextPage)
    {
        _nextPage = nextPage;
        _navigationBuilt = false;
        return this;
    }

    public PauseMenuPage Build()
    {
        if (_navigationBuilt)
        {
            return this;
        }

        if (_previousPage != null)
        {
            new PauseMenuOptionFactory()
                .SetObjectName($"{ObjectName}_Previous")
                .SetName("PREVIOUS")
                .SetParent(this)
                .SetNextLocation(_previousPage)
                .SetOrder(-1)
                .Build();
        }

        if (_nextPage != null)
        {
            new PauseMenuOptionFactory()
                .SetObjectName($"{ObjectName}_Next")
                .SetName("NEXT")
                .SetParent(this)
                .SetNextLocation(_nextPage)
                .SetOrder(-1)
                .Build();
        }
        
        if (BackMenu != null)
        {
            new PauseMenuOptionFactory()
                .SetObjectName($"{ObjectName}_Back")
                .SetName("BACK")
                .SetParent(this)
                .SetNextLocation(BackMenu)
                .SetOrder(-1)
                .Build();
        }

        _navigationBuilt = true;
        return this;
    }
}
