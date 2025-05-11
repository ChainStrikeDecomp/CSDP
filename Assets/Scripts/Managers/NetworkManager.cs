using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkManager : MonoSingletonT<NetworkManager>
{
    public enum ServerType
    {
        NONE = 0,
        DEV = 1,
        QA = 2,
        STAGING = 3,
        SERVICE = 4,
        QA2 = 5
    }
}
