using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDefine : MonoBehaviour
{
    public enum EDevicePerformanceType
    {
        None = -1,
        Lowest = 0,
        Low = 1,
        Normal = 2,
        High = 3,
        Highest = 4,
        MAX = 5
    }

    public enum EditorRuntimePlatform
    {
        Android = 0,
        IOS_ENT = 1,
        IOS_UNIVERSAL = 2
    }
}
