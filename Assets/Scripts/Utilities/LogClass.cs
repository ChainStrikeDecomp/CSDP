using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LogClass
{
    public static EDEBUG_CATEGORY DebugFlags;
    private static bool mIsDevice;
    private static bool mIsForceShowLog;
    public static string[] DebugColors;

    [Flags]
    public enum EDEBUG_CATEGORY
    {
        DEBUG_MAP = 1,
        DEBUG_CONTROLLER = 2,
        DEBUG_PAWN = 4,
        DEBUG_EFFECT = 8,
        DEBUG_CAMERA = 16,
        DEBUG_UI = 32,
        DEBUG_BATTLE = 64,
        DEBUG_TURN = 128,
        DEBUG_AI = 256,
        DEBUG_STAT = 512,
        DEBUG_SPELL = 1024,
        DEBUG_DAMAGE = 2048,
        DEBUG_NETWORK = 4096,
        DEBUG_TUTORIAL = 8192,
        DEBUG_TCP = 16384,
        DEBUG_BATTLE_RULE = 32768,
        DEBUG_QUEST = 65536,
        DEBUG_PATCH = 131072,
        DEBUG_HIVE = 262144,
        DEBUG_NONE = 524288
    }

    static LogClass()
    {
        string[] pSVar1;
        LogClass.DebugFlags = EDEBUG_CATEGORY.DEBUG_NONE;
        LogClass.mIsDevice = false;
        LogClass.mIsForceShowLog = false;
        pSVar1 = new string[0x14];
        pSVar1[0] = "FF0000";
        pSVar1[1] = "FF9933";
        pSVar1[2] = "669999";
        pSVar1[3] = "52CC29";
        pSVar1[4] = "99CCFF";
        pSVar1[5] = "FFFF00";
        pSVar1[6] = "CC6699";
        pSVar1[7] = "D96EBF";
        pSVar1[8] = "66FFCC";
        pSVar1[9] = "0000FF";
        pSVar1[10] = "666699";
        pSVar1[0xb] = "BAC74A";
        pSVar1[0xc] = "FF0000";
        pSVar1[0xd] = "888888";
        pSVar1[0xe] = "CC5930";
        pSVar1[0xf] = "00D8FF";
        pSVar1[0x10] = "A04520";
        pSVar1[0x11] = "EEE8AA";
        pSVar1[0x12] = "20B2AA";
        pSVar1[0x13] = "AC5930";
        LogClass.DebugColors = pSVar1;
        return;
    }

    public static void Init(bool isDevice)
    {
        int iVar1;
        LogClass.mIsDevice = isDevice;
        if ((LogClass.mIsDevice) == (false))
        {
            iVar1 = PlayerPrefs.GetInt("LogClass", 0);
            LogClass.DebugFlags = (EDEBUG_CATEGORY) iVar1;
        }
        return;
    }


    public static void AddShowLogDebugCategory(EDEBUG_CATEGORY category)
    {
        LogClass.DebugFlags = (LogClass.DebugFlags) | (category);
        return;
    }


    public static void RemoveShowLogDebugCategory(EDEBUG_CATEGORY category)
    {
        LogClass.DebugFlags = (LogClass.DebugFlags) & ~category;
        return;
    }


    public static void SetForceShowLog(bool isForceShowLog)
    {
        LogClass.mIsForceShowLog = isForceShowLog;
        return;
    }

    public static void DebugLogError(object message, UnityEngine.Object context)
    {
        Debug.LogError(message, context);
        return;
    }


    public static void DebugLogWarning(object message, UnityEngine.Object context)
    {
        bool bVar1;
        if ((LogClass.mIsForceShowLog) == (false))
        {
            bVar1 = Debug.isDebugBuild;
            if (!(bVar1))
            {
                return;
            }
        }
        Debug.LogWarning(message, context);
        return;
    }

    public static void DebugLog(object message, EDEBUG_CATEGORY DebugCategory, int DebugLevel, GameObject context)
    {
        bool bVar1;
        string pOVar2;
        Array array;
        IEnumerator<EDEBUG_CATEGORY> pIVar3;
        EDEBUG_CATEGORY piVar4;
        object plVar6;
        string str0;
        object pOVar8;
        int piVar9;
        object[] args;
        long lVar11;
        bool uVar12;
        uint puVar14;
        uint uVar15;
        int iVar16;
        string[] pSVar17;
        string pSVar18;
        EDEBUG_CATEGORY local_6c;

        local_6c = 0;
        if ((LogClass.mIsForceShowLog) == (false))
        {
            bVar1 = Debug.isDebugBuild;
            if (!(bVar1))
            {
                return;
            }
        }
        pOVar2 = (string)message.ToString();
        pSVar17 = LogClass.DebugColors;
        pSVar18 = pSVar17[0];
        array = Enum.GetValues(typeof(EDEBUG_CATEGORY));
        pIVar3 = (IEnumerator<EDEBUG_CATEGORY>) array.GetEnumerator();
        uVar15 = 0;
        do
        {
            uVar12 = pIVar3.MoveNext();
            if (!uVar12)
            {
                pIVar3.Dispose();
                break;
            }
            plVar6 = pIVar3.Current;
            piVar4 = (EDEBUG_CATEGORY)plVar6;
            if ((piVar4) == (DebugCategory))
            {
                pSVar17 = LogClass.DebugColors;
                pSVar18 = pSVar17[(int)uVar15];
                pIVar3.Dispose();
                break;
            }
            uVar15 = (uVar15) + (1);
        } while (true);

        if (((LogClass.DebugFlags) & (DebugCategory)) != (0))
        {
            str0 = "";
            if ((0) < (DebugLevel))
            {
                iVar16 = 1;
                do
                {
                    str0 = string.Concat(str0, "  - ");
                    iVar16 = (iVar16) + (1);
                } while ((iVar16) <= (DebugLevel));
            }
            pOVar8 = DebugCategory.ToString();
            args = new object[9];
            args[0] = (object)"<color=#";
            args[1] = (object)pSVar18;
            args[2] = (object)">[";
            args[3] = pOVar8;
            args[4] = (object)"]";
            args[5] = (object)str0;
            args[6] = (object)"<b>";
            args[7] = (object)pOVar2;
            args[8] = (object)"</b></color>";
            pSVar18 = string.Concat(args);
            Debug.Log((object)pSVar18, (UnityEngine.Object)context);
        }
        return;
    }
}
