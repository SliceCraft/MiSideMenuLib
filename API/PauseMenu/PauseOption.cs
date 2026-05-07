using System;

namespace MenuLib.API;

public sealed class PauseOption
{
    public string Id { get; set; }
    public string Name { get; set; }
    public Action OnClick { get; set; }
    public int Order { get; set; } = -1;
    public PauseMenu Parent { get; set; }
    public PauseMenu NextLocation { get; set; }
}
