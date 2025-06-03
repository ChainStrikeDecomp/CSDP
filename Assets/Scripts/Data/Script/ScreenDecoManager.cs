using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScreenDecoManager : ScriptableObject
{
    private List<GameObject> mScreenEffect;

    public ScreenDecoManager()
    {
        List<GameObject> this_00;

        this_00 = new();
        this.mScreenEffect = this_00;
    }
}