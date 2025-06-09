using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static NetworkManager;

public static class UtilityClass
{
    private static StringBuilder BFOLCBLBLGH;

    public static void SetActiveSafe(GameObject BGPFPBHEKJL, bool LNENGBAHBKI)
    {
        bool bVar1;
        bVar1 = (UnityEngine.Object)BGPFPBHEKJL != null;
        if (bVar1)
        {
            bVar1 = BGPFPBHEKJL.activeSelf;
            if ((bVar1) != (LNENGBAHBKI))
            {
                BGPFPBHEKJL.SetActive(LNENGBAHBKI);
                return;
            }
        }
        return;
    }

    public static void CalculateSize(GameObject BGPFPBHEKJL, out float FKHHKNCMDPK, out float FGGFCJMLKGM)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        UIRoot this_00;

        this_00 = NGUITools.FindInParents<UIRoot>(BGPFPBHEKJL);
        iVar1 = this_00.activeHeight;
        iVar2 = Screen.height;
        iVar3 = Screen.width;
        FKHHKNCMDPK = ((iVar1) / (iVar2)) * (iVar3);
        iVar3 = Screen.height;
        FGGFCJMLKGM = ((iVar1) / (iVar2)) * (iVar3);
        return;
    }


    public static String GetLanguageByDeviceLanguage()
    {
        SystemLanguage SVar1;
        SystemLanguage local_24;

        SVar1 = Application.systemLanguage;
        if ((SVar1) < SystemLanguage.Latvian)
        {
            if ((SVar1) < SystemLanguage.German)
            {
                if ((SVar1) == (SystemLanguage.Chinese))
                {
                    local_24 = SystemLanguage.ChineseSimplified;
                    return local_24.ToString();
                }
                if ((SVar1) == (SystemLanguage.French))
                {
                    local_24 = SystemLanguage.French;
                    return local_24.ToString();
                }
            }
            else
            {
                if ((SVar1) == (SystemLanguage.German))
                {
                    local_24 = SystemLanguage.German;
                    return local_24.ToString();
                }
                if ((SVar1) == (SystemLanguage.Japanese))
                {
                    local_24 = SystemLanguage.Japanese;
                    return local_24.ToString();
                }
                if ((SVar1) == (SystemLanguage.Korean))
                {
                    local_24 = SystemLanguage.Korean;
                    return local_24.ToString();
                }
            }
        }
        else if (SVar1 < SystemLanguage.Swedish)
        {
            if ((SVar1) == (SystemLanguage.Portuguese))
            {
                local_24 = SystemLanguage.Portuguese;
                return local_24.ToString();
            }
            if ((SVar1) == (SystemLanguage.Russian))
            {
                local_24 = SystemLanguage.Russian;
                return local_24.ToString();
            }
            if ((SVar1) == (SystemLanguage.Spanish))
            {
                local_24 = SystemLanguage.Spanish;
                return local_24.ToString();
            }
        }
        else
        {
            if ((SVar1) == (SystemLanguage.Thai))
            {
                local_24 = SystemLanguage.Thai;
                return local_24.ToString();
            }
            if ((SVar1) == (SystemLanguage.ChineseSimplified))
            {
                local_24 = SystemLanguage.ChineseSimplified;
                return local_24.ToString();
            }
            if ((SVar1) == (SystemLanguage.ChineseTraditional))
            {
                local_24 = SystemLanguage.ChineseTraditional;
                return local_24.ToString();
            }
        }
        local_24 = SystemLanguage.English;
        return local_24.ToString();
    }

    public static String StrFormat(string BCLIJBDDECA, params object[] IPJKHGDPJFJ)
    {
        int length;
        string pSVar1;
        StringBuilder pSVar2;

        pSVar2 = UtilityClass.BFOLCBLBLGH;
        length = pSVar2.Length;
        pSVar2.Remove(0, length);
        pSVar2 = UtilityClass.BFOLCBLBLGH;
        pSVar2.AppendFormat(BCLIJBDDECA, IPJKHGDPJFJ);
        pSVar2 = UtilityClass.BFOLCBLBLGH;
        pSVar1 = pSVar2.ToString();
        return pSVar1;
    }

    public static void DeviceTestLogger(string LHHOMOBODPM, string MOBPMGIGFHI)
    {
        bool bVar1;
        string message;
        bVar1 = EditorGameOption.IsShowLog;
        if (bVar1)
        {
            bVar1 = string.IsNullOrEmpty(MOBPMGIGFHI);
            if (bVar1)
            {
                message = string.Format("{0}", LHHOMOBODPM);
            }
            else
            {
                message = string.Format("{0} : {1}", LHHOMOBODPM, MOBPMGIGFHI);
            }
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        return;
    }

    public static void ResetShader(GameObject KPABBBGBLAP)
    {
        return;
    }

    public static bool IsShowLog()
    {
        bool bVar1;
        bVar1 = Debug.isDebugBuild;
        if (bVar1)
        {
            return true;
        }
        bVar1 = EditorGameOption.IsShowLog;
        return bVar1;
    }

    public static bool GetMouseButtonDown()
    {
        int iVar1;
        TouchPhase iVar2;
        Touch TStack_a0;
        Touch auStack_58;

        iVar1 = Input.touchCount;
        if ((0) < (iVar1))
        {
            TStack_a0 = Input.GetTouch(0);
            auStack_58 = TStack_a0;
            iVar2 = auStack_58.phase;
            if ((iVar2) == TouchPhase.Began)
            {
                return true;
            }
        }
        return false;
    }

    public static bool GetMouseButton()
    {
        int iVar1;
        TouchPhase iVar2;
        Touch TStack_a0;
        Touch auStack_58;

        iVar1 = Input.touchCount;
        if ((0) < (iVar1))
        {
            TStack_a0 = Input.GetTouch(0);
            auStack_58 = TStack_a0;
            iVar2 = auStack_58.phase;
            if ((iVar2) == TouchPhase.Moved)
            {
                return true;
            }
        }
        return false;
    }

    public static Vector3 GetMousePosition()
    {
        int iVar1;
        float fVar2;
        Vector2 v;
        Vector3 VVar5;
        Touch TStack_c0;
        Touch auStack_78;
        float fVar3;
        float fVar4;

        iVar1 = Input.touchCount;
        if ((iVar1) < (1))
        {
            VVar5 = Vector3.zero;
            fVar4 = VVar5.z;
            fVar3 = VVar5.y;
            fVar2 = VVar5.x;
        }
        else
        {
            TStack_c0 = Input.GetTouch(0);
            auStack_78 = TStack_c0;
            v = auStack_78.position;
            VVar5 = v;
            fVar4 = VVar5.z;
            fVar3 = VVar5.y;
            fVar2 = VVar5.x;
        }
        VVar5.y = fVar3;
        VVar5.x = fVar2;
        VVar5.z = fVar4;
        return VVar5;
    }

    internal static int GetCountAbleToEnterLimitedDungeon(GameDefine.ChapterType DFJLOANLGCJ)
    {
        throw new NotImplementedException();
    }

    public static string StrFormatErrorCode(string BCLIJBDDECA, int IPJKHGDPJFJ)
    {
        bool bVar1;
        ServerType NVar2;
        int iVar3;
        string pSVar4;
        object arg1;
        StringBuilder pSVar6;
        int local_38;
        int local_34;
        int piVar5;

        bVar1 = string.IsNullOrEmpty(BCLIJBDDECA);
        if (bVar1)
        {
            pSVar4 = String.Empty;
        }
        else
        {
            NVar2 = EditorGameOption.ServerType;
            if (NVar2 == NetworkManager.ServerType.DEV || NVar2 == NetworkManager.ServerType.QA || NVar2 == NetworkManager.ServerType.QA2 || NVar2 == NetworkManager.ServerType.STAGING)
            {
                pSVar6 = UtilityClass.BFOLCBLBLGH;
                iVar3 = pSVar6.Length;
                pSVar6.Remove(0, iVar3);
                pSVar6 = UtilityClass.BFOLCBLBLGH;
                local_34 = IPJKHGDPJFJ;
                piVar5 = local_34;
            }
            else
            {
                pSVar6 = UtilityClass.BFOLCBLBLGH;
                iVar3 = pSVar6.Length;
                pSVar6.Remove(0, iVar3);
                pSVar6 = UtilityClass.BFOLCBLBLGH;
                local_38 = IPJKHGDPJFJ;
                piVar5 = local_38;
            }
            arg1 = piVar5.ToString();
            pSVar6.AppendFormat("{0}\n({1})", BCLIJBDDECA, arg1);
            pSVar6 = UtilityClass.BFOLCBLBLGH;
            pSVar4 = pSVar6.ToString();
        }
        return pSVar4;
    }

    internal static void Decompress(byte[] nIALLLEJJJA, byte[] pBStack_38)
    {
        throw new NotImplementedException();
    }

    static UtilityClass()
    {
        StringBuilder sb = new();
        UtilityClass.BFOLCBLBLGH = sb;
        return;
    }
}
