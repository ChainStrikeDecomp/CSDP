using System;
using UnityEngine;
using static GameDefine;

public class DeviceInfo
{
    private static int HLKCOFKOKAO;
    private static int KBDKOPKENAH;

    public static int systemMemorySize
    {
        get
        {
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
            if ((DeviceInfo.HLKCOFKOKAO) == (0))
            {
                HLKCOFKOKAO = SystemInfo.systemMemorySize;
            }
            return HLKCOFKOKAO;
#elif UNITY_IOS
            throw new NotImplementedException();
#elif UNITY_ANDROID
            int iVar1;
            if ((DeviceInfo.HLKCOFKOKAO) == (0))
            {
                iVar1 = DeviceInfo.GetTotalMemory_AOS();
                DeviceInfo.HLKCOFKOKAO = iVar1;
            }
            return DeviceInfo.HLKCOFKOKAO;
#endif
        }
    }


    public static int graphicsMemorySize
    {
        get
        {
            int iVar1;
            if ((DeviceInfo.KBDKOPKENAH) == (0))
            {
                iVar1 = SystemInfo.graphicsMemorySize;
                DeviceInfo.KBDKOPKENAH = iVar1;
            }
            return DeviceInfo.KBDKOPKENAH;
        }
    }

    public static int GetTotalMemory_AOS()
    {
        long uVar1;
        AndroidJavaObject ajo;
        long uVar2;

        ajo = DeviceInfo.GetMemoryInfo_AOS();
        uVar2 = ajo.Get<Int64>("totalMem");
        uVar1 = (uVar2) + (0xfffff);
        if ((-(1)) < (uVar2))
        {
            uVar1 = uVar2;
        }
        if ((ajo) != (null))
        {
            ajo.Dispose();
        }
        return (int) ((uVar1) >> (0x14));
    }

    public static AndroidJavaObject GetMemoryInfo_AOS()
    {
        AndroidJavaObject ajo;
        AndroidJavaObject pAVar1;
        object[] pOVar2;
        AndroidJavaObject this_00;
        GUILayoutOption[] args;

        ajo = new("com.unity3d.player.UnityPlayer");
        pAVar1 = ajo.GetStatic<AndroidJavaObject>("currentActivity");
        pOVar2 = new object[1];
        pOVar2[0] = "activity";
        this_00 = pAVar1.Call<AndroidJavaObject>("getSystemService", pOVar2);
        args = Array.Empty<GUILayoutOption>();
        pAVar1 = new("android.app.ActivityManager$MemoryInfo", args);
        pOVar2 = new object[1];
        pOVar2[0] = pAVar1;
        this_00.Call("getMemoryInfo", pOVar2);
        if ((ajo) != (null))
        {
            ajo.Dispose();
        }
        return pAVar1;
    }

    public static bool IsHDRDevice()
    {
        bool bVar1;
        TableManager manager = TableManager.Instance;
        bVar1 = manager.GetHdrDevice();
        return bVar1;
    }

    public static GameDefine.EDevicePerformanceType GetDeviceMemoryType()
    {
        bool bVar1;
        int iVar2;
        EDevicePerformanceType GVar3;
        TableManager manager;

        manager = TableManager.Instance;
        bVar1 = manager.IsBlockedFunctionControl("709001");
        if (bVar1)
        {
            iVar2 = DeviceInfo.graphicsMemorySize;
            if ((0x80) < (iVar2))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0x200) < (iVar2))
                {
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((iVar2) < (0x101))
                    {
                        return EDevicePerformanceType.Low;
                    }
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((iVar2) < (0x401))
                    {
                        return EDevicePerformanceType.Low;
                    }
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((iVar2) < (0x201))
                    {
                        return EDevicePerformanceType.Normal;
                    }
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((iVar2) < (0x801))
                    {
                        return EDevicePerformanceType.Normal;
                    }
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((0x400) < (iVar2))
                    {
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((0x1000) < (iVar2))
                        {
                            return EDevicePerformanceType.Highest;
                        }
                        return EDevicePerformanceType.High;
                    }
                    return EDevicePerformanceType.High;
                }
            }
            GVar3 = EDevicePerformanceType.Lowest;
        }
        else
        {
            bVar1 = DeviceInfo.IsHDRDevice();
            if (!(bVar1))
            {
                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        return EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            iVar2 = DeviceInfo.systemMemorySize;
            if ((iVar2) < (0x801))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0xfff) < (iVar2))
                {
                    return EDevicePerformanceType.Highest;
                }

                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        return EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            iVar2 = DeviceInfo.systemMemorySize;
            if ((0xfff) < (iVar2))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0xfff) < (iVar2))
                {
                    return EDevicePerformanceType.Highest;
                }

                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        return EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            GVar3 = EDevicePerformanceType.High;
        }
        return GVar3;
    }

    public static GameDefine.EDevicePerformanceType GetDevicePerformanceType()
    {
        bool bVar1;
        int iVar2;
        EDevicePerformanceType GVar3;
        TableManager manager;

        manager = TableManager.Instance;
        bVar1 = manager.IsBlockedFunctionControl("709001");
        if (bVar1)
        {
            iVar2 = DeviceInfo.graphicsMemorySize;
            if ((0x80) < (iVar2))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0x200) < (iVar2))
                {
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((iVar2) < (0x101))
                    {
                        return EDevicePerformanceType.Low;
                    }
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((iVar2) < (0x401))
                    {
                        return EDevicePerformanceType.Low;
                    }
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((iVar2) < (0x201))
                    {
                        return EDevicePerformanceType.Normal;
                    }
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((iVar2) < (0x801))
                    {
                        return EDevicePerformanceType.Normal;
                    }
                    iVar2 = DeviceInfo.graphicsMemorySize;
                    if ((0x400) < (iVar2))
                    {
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((0x1000) < (iVar2))
                        {
                            return EDevicePerformanceType.Highest;
                        }
                        return EDevicePerformanceType.High;
                    }
                    GVar3 = EDevicePerformanceType.High;
                }
            }
            GVar3 = EDevicePerformanceType.Lowest;
        }
        else
        {
            bVar1 = DeviceInfo.IsHDRDevice();
            if (!(bVar1))
            {
                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        GVar3 = EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            iVar2 = DeviceInfo.systemMemorySize;
            if ((iVar2) < (0x801))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0xfff) < (iVar2))
                {
                    return EDevicePerformanceType.Highest;
                }
                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        GVar3 = EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            iVar2 = DeviceInfo.systemMemorySize;
            if ((0xfff) < (iVar2))
            {
                iVar2 = DeviceInfo.systemMemorySize;
                if ((0xfff) < (iVar2))
                {
                    return EDevicePerformanceType.Highest;
                }
                iVar2 = DeviceInfo.graphicsMemorySize;
                if ((0x80) < (iVar2))
                {
                    iVar2 = DeviceInfo.systemMemorySize;
                    if ((0x200) < (iVar2))
                    {
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x101))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x401))
                        {
                            return EDevicePerformanceType.Low;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((iVar2) < (0x201))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.systemMemorySize;
                        if ((iVar2) < (0x801))
                        {
                            return EDevicePerformanceType.Normal;
                        }
                        iVar2 = DeviceInfo.graphicsMemorySize;
                        if ((0x400) < (iVar2))
                        {
                            iVar2 = DeviceInfo.systemMemorySize;
                            if ((0x1000) < (iVar2))
                            {
                                return EDevicePerformanceType.Highest;
                            }
                            return EDevicePerformanceType.High;
                        }
                        GVar3 = EDevicePerformanceType.High;
                    }
                }
                GVar3 = EDevicePerformanceType.Lowest;
            }
            GVar3 = EDevicePerformanceType.High;
        }
        return GVar3;
    }
}
