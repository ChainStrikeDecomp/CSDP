using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RealTimePvPManager : MonoSingletonT<RealTimePvPManager>
{
    public enum ArenaConnectType
    {
        PUBLIC_SERVER = 0,
        PUBLIC_SERVER_AUTO = 1,
        LOCAL_SERVER = 2,
        LOCAL_SERVER_AUTO = 3
    }

    public void ShowRealTimePvpUI()
    {
        throw new NotImplementedException();
    }
}
