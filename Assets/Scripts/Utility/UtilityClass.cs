using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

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


    static UtilityClass()
    {
        StringBuilder sb = new();
        UtilityClass.BFOLCBLBLGH = sb;
        return;
    }
}
