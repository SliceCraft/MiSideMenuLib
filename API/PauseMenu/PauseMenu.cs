using UnityEngine;

namespace MenuLib.API;

public class PauseMenu
{
    public string ObjectName { get; internal set; }
    public string Title { get; internal set; }
    public PauseMenu BackMenu { get; internal set; }
    public GameObject MenuObject { get; set; }
}
