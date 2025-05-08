using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class UPResourceManager : MonoSingletonT<UPResourceManager>
{
    private int JPJLONJGFEA;
    private int IHJNAFGJOEK;
    private int BAKMDCDIAHP;
    private Dictionary<string, MemoryInfo> LOGKGNAINPC;
    private List<string> PEDNPJFIKAI;
    private Dictionary<string, PrefabInfo> FCNLIDICKOI;
    private const int AFNENMIFPPI = 5;
    private Transform EOKFAOPJIBH;
    private List<int> IKGNCODFAMO;
    private UnityEngine.Object KDFAFKECJDA;
    private List<Font> DJPGCBIPLGK;

    public class MemoryInfo
    {
        public int mSceneChangeLifeTime;
        public UnityEngine.Object mObject;
        public UPSoundManager.Type mEnumSoundType;
    }

    public class PrefabInfo
    {
        public int mPrefabIndex;
        public List<GameObject> mListGameObject;
    }

    public UPResourceManager()
    {
        Dictionary<String, MemoryInfo> this_02;
        List<System.String> this_01;
        Dictionary<String, PrefabInfo> this_03;
        List<UnityEngine.Font> pLVar1;
        JPJLONJGFEA = 6;
        IHJNAFGJOEK = 3;
        BAKMDCDIAHP = 300;
        this_02 = new Dictionary<String, MemoryInfo>();
        LOGKGNAINPC = this_02;
        this_01 = new List<System.String>();
        PEDNPJFIKAI = this_01;
        this_03 = new Dictionary<String, PrefabInfo>();
        FCNLIDICKOI = this_03;
        pLVar1 = new List<UnityEngine.Font>();
        DJPGCBIPLGK = pLVar1;
        return;
    }

    private void Release()
    {

    }

    private new void OnDestroy()
    {
        Release();
    }

    private void Awake()
    {
        GameDefine.EDevicePerformanceType GVar1;
        Transform pUVar2;
        int iVar2;
        DontDestroyOnLoad(this);
        pUVar2 = GetComponent<Transform>();
        EOKFAOPJIBH = pUVar2;
        GVar1 = DeviceInfo.GetDeviceMemoryType();
        if (GVar1 < GameDefine.EDevicePerformanceType.Normal)
        {
            iVar2 = 0;
            JPJLONJGFEA = 0;
            IHJNAFGJOEK = 0;
        }
        else if (GVar1 == GameDefine.EDevicePerformanceType.Normal)
        {
            JPJLONJGFEA = 6;
            IHJNAFGJOEK = 3;
            iVar2 = 300;
        }
        else
        {
            JPJLONJGFEA = 6;
            IHJNAFGJOEK = 6;
            iVar2 = 700;
            if (GVar1 < GameDefine.EDevicePerformanceType.Highest)
            {
                iVar2 = 500;
            }
        }
        BAKMDCDIAHP = iVar2;
        ResetResource(true);
        return;
    }
}
