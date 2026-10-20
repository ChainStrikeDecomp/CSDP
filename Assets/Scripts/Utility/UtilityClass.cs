using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using static GameDefine;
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

    public static String StrFormat_1(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);
    public static String StrFormat_2(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);
    public static String StrFormat_3(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);
    public static String StrFormat_4(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);
    public static String StrFormat_5(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);
    public static String StrFormat_6(string BCLIJBDDECA, params object[] IPJKHGDPJFJ) => StrFormat(BCLIJBDDECA, IPJKHGDPJFJ);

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
        else if (Input.GetMouseButtonDown(0))
        {
            return true;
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
        else if (Input.GetMouseButton(0))
        {
            return true;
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
            // only true if mouse is held, or frame mouse is released.
            if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
            {
                VVar5 = Input.mousePosition;
            }
            else
            {
                VVar5 = Vector3.zero;
            }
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

    public static int GetCountAbleToEnterLimitedDungeon(ChapterType DFJLOANLGCJ)
    {
        int JCCKOJJLIHL;
        System.DayOfWeek GVar2;
        int uVar3;
        TableManager pTVar4;
        ChapterStr[] pGVar5;
        UserInfo this_00;
        DungeonLimitTalbeStr GVar10;
        SeasonalScheduleTable local_b0;
        DateTime local_48;

        local_48 = ServerTimeInfo.GetServerCurrentTime(true);
        pTVar4 = TableManager.Instance;
        pGVar5 = pTVar4.GetChapters(DFJLOANLGCJ);
        if ((DFJLOANLGCJ) == (GameDefine.ChapterType.Week))
        {
            pTVar4 = TableManager.Instance;
            GVar2 = Inlined.FUN_013a5800(local_48);
            local_b0 = pTVar4.GetSeasonalScheduleByStartDay(4, GVar2);
            var local_80 = local_b0;
            uVar3 = (local_80.mSeason) - (1);
        }
        else if (DFJLOANLGCJ == GameDefine.ChapterType.Event)
        {
            pTVar4 = TableManager.Instance;
            JCCKOJJLIHL = pGVar5[0].mSeasonal_schedule;
            GVar2 = Inlined.FUN_013a5800(local_48);
            local_b0 = pTVar4.GetSeasonalScheduleByStartDay(JCCKOJJLIHL, GVar2);
            var local_80 = local_b0;
            if ((local_80.mId) == (pGVar5[0].mSeasonal_schedule))
            {
                uVar3 = local_80.Equals(new SeasonalScheduleTable()) ? 1 : 0;
            }
            else
            {
                uVar3 = 1;
            }
        }
        else
        {
            uVar3 = 0;
        }
        pTVar4 = TableManager.Instance;
        GVar10 = pTVar4.GetDungeonLimitTable(pGVar5[uVar3].mDungeonLimitId);
        this_00 = UserInfo.Instance;
        var local_b0_1 = this_00.GetDungeonEnterLimitObj(GVar10.id);
        var result = local_b0_1.mLimitCount;
        if ((local_b0_1.mId) == (0))
        {
            result = GVar10.list[0].enterLimit;
        }
        return result;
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

    public static GameDefine.BattlePawnStatStr GetStat_Total(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, List<GameDefine.EquipmentObj> NAHAAJADCNH, GameDefine.ECHARACTER_STAT_TYPE FMDDJCAMENP, int GEKMACMCMKK, GameDefine.EquipmentCostumeStr CDFDNGMFLDD, int KDOKMHPKKFB)
    {
        GameDefine.BattlePawnStatStr GStack_a90;
        GameDefine.BattlePawnStatStr GStack_9f0;
        GameDefine.BattlePawnStatStr GStack_950;
        GameDefine.BattlePawnStatStr GStack_8b0;
        GameDefine.BattlePawnStatStr GStack_810;
        GameDefine.BattlePawnStatStr GStack_770;
        GameDefine.BattlePawnStatStr GStack_6d0;
        GameDefine.BattlePawnStatStr GStack_630;
        GameDefine.BattlePawnStatStr GStack_590;
        GameDefine.BattlePawnStatStr GStack_4f0;
        GameDefine.BattlePawnStatStr GStack_450;
        GameDefine.EquipmentCostumeStr local_3b0;
        GameDefine.BattlePawnStatStr GStack_380;
        GameDefine.BattlePawnStatStr GStack_2e0;
        GameDefine.BattlePawnStatStr GStack_240;
        GameDefine.BattlePawnStatStr GStack_1a0;
        GameDefine.BattlePawnStatStr GStack_100;

        GStack_100 = new();
        GStack_1a0 = new();
        GStack_240 = new();
        GStack_2e0 = new();
        GStack_380 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        GStack_100 = UtilityClass.GetStat_Equip(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, NAHAAJADCNH, KDOKMHPKKFB);
        GStack_1a0 = UtilityClass.GetStat_Set(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, NAHAAJADCNH, KDOKMHPKKFB);
        GStack_240 = UtilityClass.GetStat_Collection(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, FMDDJCAMENP, GEKMACMCMKK, KDOKMHPKKFB);
        local_3b0 = CDFDNGMFLDD;
        GStack_2e0 = UtilityClass.GetStat_Costume(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, local_3b0, KDOKMHPKKFB);
        GStack_590 = GStack_100;
        GStack_4f0 = GStack_380;
        GStack_450 = GStack_4f0 + GStack_590;
        GStack_770 = GStack_1a0;
        GStack_6d0 = GStack_450;
        GStack_630 = GStack_6d0 + GStack_770;
        GStack_950 = GStack_240;
        GStack_8b0 = GStack_630;
        GStack_810 = GStack_8b0 + GStack_950;
        GStack_a90 = GStack_2e0;
        GStack_9f0 = GStack_810;
        return GStack_9f0 + GStack_a90;
    }

    public static GameDefine.BattlePawnStatStr GetStat_Collection(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, GameDefine.ECHARACTER_STAT_TYPE FMDDJCAMENP, int GEKMACMCMKK, int KDOKMHPKKFB)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        TableManager this_01;
        TableManager this_00;
        ObscuredInt OVar4;
        ObscuredInt OVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        ObscuredInt OVar13;
        GameDefine.CharacterTableStr GStack_1b8;
        GameDefine.BattlePawnStatStr local_100;

        local_100 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        OVar4 = 0;
        OVar5 = 0;
        OVar6 = 0;
        OVar7 = 0;
        OVar8 = 0;
        OVar9 = 0;
        OVar10 = 0;
        OVar11 = 0;
        OVar12 = 0;
        OVar13 = 0;
        this_01 = TableManager.Instance;
        this_00 = TableManager.Instance;
        GStack_1b8 = this_00.GetCharacterTable(ODPHBOANMFA);
        iVar1 = this_01.GetCollectEffectAddStatPercent(GStack_1b8.mCharacterStatType, FMDDJCAMENP, GEKMACMCMKK);
        switch (FMDDJCAMENP)
        {
            case GameDefine.ECHARACTER_STAT_TYPE.HP:
                OVar7 = local_100.mHPValue;
                iVar2 = OVar7;
                iVar3 = Mathf.FloorToInt(10.0f);
                iVar1 = Mathf.FloorToInt(((iVar2) * ((iVar1) * (iVar3))) * (0.001f));
                OVar7 = iVar1;
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.ATTACK:
                OVar4 = local_100.mAttackValue;
                iVar2 = (OVar4);
                iVar3 = Mathf.FloorToInt(10.0f);
                iVar1 = Mathf.FloorToInt(((iVar2) * ((iVar1) * (iVar3))) * (0.001f));
                OVar4 = (iVar1);
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.DEFENSE:
                OVar5 = local_100.mDefenseValue;
                iVar2 = (OVar5);
                iVar3 = Mathf.FloorToInt(10.0f);
                iVar1 = Mathf.FloorToInt(((iVar2) * ((iVar1) * (iVar3))) * (0.001f));
                OVar5 = (iVar1);
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.SUPPORT:
                iVar2 = (local_100.mCoopAttackValue);
                iVar3 = Mathf.FloorToInt(10.0f);
                iVar1 = Mathf.FloorToInt(((iVar2) * ((iVar1) * (iVar3))) * (0.001f));
                OVar6 = (iVar1);
                break;
        }

        return new()
        {
            mAttackValue = OVar4,
            mDefenseValue = OVar5,
            mHPValue = OVar7,
            mCoopAttackValue = OVar6,
            mCriticalRate = OVar8,
            mCriticalDamageRate = OVar9,
            mCriticalDefenseRate = OVar10,
            mCriticalDamageDecreaseRate = OVar11,
            mSpellHitRate = OVar12,
            mSpellResistanceRate = OVar13
        };
    }

    public static BattlePawnStatStr GetStat_Costume(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, EquipmentCostumeStr CDFDNGMFLDD, int KDOKMHPKKFB)
    {
        GameDefine.EEQUIPMENT_STAT_TYPE uVar1;
        int iVar2;
        int iVar3;
        ObscuredInt OVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        BattlePawnStatStr local_160;

        if (0 >= CDFDNGMFLDD.mTableID)
        {
            return BattlePawnStatStr.New();
        }
        local_160 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        uVar1 = CDFDNGMFLDD.mMainOptionType;
        if (CDFDNGMFLDD.mTableID < 1)
        {
            iVar2 = 0;
        } else
        {
            iVar2 = TableManager.Instance.GetEquipmentCostumeTable(CDFDNGMFLDD.mTableID).mMainOptionValue;
        }
        if ((6) < (((int)uVar1) - (2)))
        {
            return BattlePawnStatStr.New();
        }
        OVar5 = 0;
        OVar7 = 0;
        OVar6 = 0;
        OVar8 = 0;

        switch (uVar1)
        {
            case EEQUIPMENT_STAT_TYPE.ATTACK_RATE:
                OVar5 = local_160.mAttackValue;
                iVar3 = (OVar5);
                iVar2 = BattleUtility.CalculatePercent(iVar3, iVar2);
                OVar5 = (iVar2);
                OVar6 = 0;
                OVar7 = 0;
                OVar8 = 0;
                break;
            case EEQUIPMENT_STAT_TYPE.DEFENSE_RATE:
                iVar3 = (local_160.mDefenseValue);
                iVar2 = BattleUtility.CalculatePercent(iVar3, iVar2);
                OVar6 = (iVar2);
                OVar5 = 0;
                OVar7 = 0;
                OVar8 = 0;
                break;
            case EEQUIPMENT_STAT_TYPE.HP_RATE:
                iVar3 = (local_160.mHPValue);
                iVar2 = BattleUtility.CalculatePercent(iVar3, iVar2);
                OVar7 = (iVar2);
                OVar5 = 0;
                OVar6 = 0;
                OVar8 = 0;
                break;
            case EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE:
                iVar3 = (local_160.mCoopAttackValue);
                iVar2 = BattleUtility.CalculatePercent(iVar3, iVar2);
                OVar8 = (iVar2);
                OVar5 = 0;
                OVar6 = 0;
                OVar7 = 0;
                break;
        }

        return new()
        {
            mAttackValue = OVar5,
            mDefenseValue = OVar6,
            mHPValue = OVar7,
            mCoopAttackValue = OVar8,
            mCriticalDamageDecreaseRate = 0,
            mCriticalDamageRate = 0,
            mCriticalDefenseRate = 0,
            mCriticalRate = 0,
            mSpellHitRate = 0,
            mSpellResistanceRate = 0
        };
    }

    public static BattlePawnStatStr GetStat_Equip(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, List<EquipmentObj> LGEMALEACMM, int KDOKMHPKKFB)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        Dictionary<EEQUIPMENT_STAT_TYPE, int> this_00;
        int uVar5;
        int uVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        ObscuredInt OVar13;
        ObscuredInt OVar14;
        BattlePawnStatStr local_130;

        local_130 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        this_00 = UtilityClass.GetEquipsStat(LGEMALEACMM);
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.ATTACK];
        iVar2 = (local_130.mAttackValue);
        iVar3 = this_00[EEQUIPMENT_STAT_TYPE.ATTACK_RATE];
        iVar4 = Mathf.FloorToInt(10.0f);
        iVar2 = Mathf.FloorToInt(((iVar3) * ((iVar2) * (iVar4))) * (0.001f));
        OVar7 = ((iVar2) + (iVar1));
        uVar5 = OVar7;
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.DEFENSE];
        iVar2 = (local_130.mDefenseValue);
        iVar3 = this_00[EEQUIPMENT_STAT_TYPE.DEFENSE_RATE];
        iVar4 = Mathf.FloorToInt(10.0f);
        iVar2 = Mathf.FloorToInt(((iVar3) * ((iVar2) * (iVar4))) * (0.001f));
        OVar8 = ((iVar2) + (iVar1));
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.COOPATTACK];
        OVar9 = local_130.mCoopAttackValue;
        iVar2 = (OVar9);
        iVar3 = this_00[EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE];
        iVar4 = Mathf.FloorToInt(10.0f);
        iVar2 = Mathf.FloorToInt(((iVar3) * ((iVar2) * (iVar4))) * (0.001f));
        OVar9 = ((iVar2) + (iVar1));
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.HP];
        OVar10 = local_130.mHPValue;
        iVar2 = (OVar10);
        iVar3 = this_00[EEQUIPMENT_STAT_TYPE.HP_RATE];
        iVar4 = Mathf.FloorToInt(10.0f);
        iVar2 = Mathf.FloorToInt(((iVar3) * ((iVar2) * (iVar4))) * (0.001f));
        OVar10 = ((iVar2) + (iVar1));
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE];
        OVar11 = (iVar1);
        uVar6 = OVar11;
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE];
        OVar12 = (iVar1);
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.SPELL_HIT_RATE];
        OVar13 = (iVar1);
        iVar1 = this_00[EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE];
        OVar14 = (iVar1);

        return new()
        {
            mCriticalRate = OVar11,
            mCriticalDamageRate = OVar12,
            mAttackValue = OVar7,
            mSpellHitRate = OVar13,
            mCriticalDefenseRate = 0,
            mCriticalDamageDecreaseRate = 0,
            mSpellResistanceRate = OVar14,
            mDefenseValue = OVar8,
            mHPValue = OVar10,
            mCoopAttackValue = OVar9
        };
    }

    public static Dictionary<EEQUIPMENT_STAT_TYPE, int> GetEquipsStat(List<EquipmentObj> ODLIMNHCPFK)
    {
        EEQUIPMENT_STAT_TYPE bVar1;
        int iVar2;
        Dictionary<EEQUIPMENT_STAT_TYPE, int> this_01;
        Array this_00;
        EEQUIPMENT_STAT_TYPE key;
        int index;
        uint uVar4;
        EquipmentObj GStack_180;
        EquipmentObj GStack_138;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        this_01 = new();
        key = 0;
        while (true)
        {
            this_00 = Enum.GetValues(typeof(EEQUIPMENT_STAT_TYPE));
            iVar2 = this_00.Length;
            if ((iVar2) <= ((int)key))
            {
                break;
            }
            this_01.Add(key, 0);
            key = (key) + (1);
        }
        index = 0;
        do
        {
            iVar2 = ODLIMNHCPFK.Count;
            if ((iVar2) <= (index))
            {
                return this_01;
            }
            GStack_a8 = ODLIMNHCPFK[index];
            bVar1 = GStack_a8.mMain_opt_type;
            iVar2 = this_01[GStack_a8.mMain_opt_type];
            GStack_f0 = ODLIMNHCPFK[index];
            this_01[bVar1] = (GStack_f0.mMain_opt_value) + (iVar2);
            GStack_138 = ODLIMNHCPFK[index];
            bVar1 = GStack_138.mPrefix_opt_type;
            iVar2 = this_01[GStack_138.mPrefix_opt_type];
            GStack_180 = ODLIMNHCPFK[index];
            this_01[bVar1] = (GStack_180.mPrefix_opt_value) + (iVar2);
            uVar4 = 0;
            while (true)
            {
                GStack_a8 = ODLIMNHCPFK[index];
                if ((GStack_a8.mSub_opt_type_list.Length) <= (uVar4))
                {
                    break;
                }
                GStack_a8 = ODLIMNHCPFK[index];
                bVar1 = (GStack_a8.mSub_opt_type_list[uVar4]);
                iVar2 = this_01[bVar1];
                GStack_f0 = ODLIMNHCPFK[index];
                this_01[bVar1] = (GStack_f0.mSub_opt_value_list[uVar4]) + (iVar2);
                uVar4 = (uVar4) + (1);
            }
            index = (index) + (1);
        } while (true);
    }

    public static BattlePawnStatStr GetStat_Normal(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, int KDOKMHPKKFB)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt value;
        ObscuredInt OVar9;
        BattlePawnStatStr local_160;

        iVar2 = UtilityClass.GetUltimateTranscendenceBonusStat(KDOKMHPKKFB);
        if ((iVar2) < (1))
        {
            pTVar5 = TableManager.Instance;
            return pTVar5.GetCharStat(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM);
        }
        else
        {
            pTVar5 = TableManager.Instance;
            local_160 = pTVar5.GetCharStat(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM);

            iVar3 = (local_160.mAttackValue);
            iVar4 = (local_160.mHPValue);
            iVar4 = BattleUtility.CalculatePercent(iVar4, iVar2);
            OVar6 = ((iVar4) + (iVar3));
            iVar3 = (local_160.mDefenseValue);
            iVar4 = (local_160.mDefenseValue);
            iVar4 = BattleUtility.CalculatePercent(iVar4, iVar2);
            OVar7 = ((iVar4) + (iVar3));
            iVar3 = (local_160.mHPValue);
            iVar4 = (local_160.mHPValue);
            iVar4 = BattleUtility.CalculatePercent(iVar4, iVar2);
            OVar8 = ((iVar4) + (iVar3));
            OVar9 = local_160.mCoopAttackValue;
            iVar3 = (OVar9);
            value = local_160.mCoopAttackValue;
            iVar4 = (value);
            iVar2 = BattleUtility.CalculatePercent(iVar4, iVar2);
            OVar9 = ((iVar2) + (iVar3));

            return new()
            {
                mCoopAttackValue = OVar9,
                mAttackValue = OVar6,
                mDefenseValue = OVar7,
                mHPValue = OVar8,
                mCriticalDamageDecreaseRate = local_160.mCriticalDamageDecreaseRate,
                mCriticalDamageRate = local_160.mCriticalDamageRate,
                mCriticalDefenseRate = local_160.mCriticalDefenseRate,
                mCriticalRate = local_160.mCriticalRate,
                mSpellHitRate = local_160.mSpellHitRate,
                mSpellResistanceRate = local_160.mSpellResistanceRate
            };
        }
    }

    public static BattlePawnStatStr GetStat_Set(int ODPHBOANMFA, int ABHFMFJJJKM, int ODIBFCIBNMM, List<EquipmentObj> LGEMALEACMM, int KDOKMHPKKFB)
    {
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        List<SetInfo> this_00;
        int index;
        ObscuredInt value;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt value_00;
        ObscuredInt value_01;
        ObscuredInt value_02;
        ObscuredInt value_03;
        int local_180;
        int local_160;
        int local_150;
        int local_140;
        int local_120;
        BattlePawnStatStr local_110_1;
        SetInfo local_110;

        local_110_1 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        value_02 = local_110_1.mAttackValue;
        value_03 = local_110_1.mDefenseValue;
        this_00 = UtilityClass.GetSetEffectInfos(LGEMALEACMM);
        value = (0);
        OVar8 = (0);
        OVar9 = (0);
        value_00 = (0);
        value_01 = (0);
        local_120 = 0;
        local_140 = 0;
        local_150 = 0;
        local_160 = 0;
        local_180 = 0;
        index = 0;
        while (true)
        {
            iVar7 = this_00.Count;
            if ((iVar7) <= (index))
            {
                break;
            }
            local_110 = this_00[index];
            switch (local_110.mEquipmentSet.mId)
            {
                case EEQUIPMENT_SET_TYPE.ATTACK_UP:
                    value_02 = local_110_1.mAttackValue;
                    iVar5 = (value_02);
                    local_110 = this_00[index];
                    iVar4 = local_110.mEquipmentSet.mValue;
                    iVar6 = Mathf.FloorToInt(10.0f);
                    iVar5 = Mathf.FloorToInt(((iVar4) * ((iVar5) * (iVar6))) * (0.001f));
                    local_140 = iVar5 + local_140;
                    break;
                case EEQUIPMENT_SET_TYPE.DEFENSE_UP:
                    value_02 = local_110_1.mDefenseValue;
                    iVar5 = (value_02);
                    local_110 = this_00[index];
                    iVar4 = local_110.mEquipmentSet.mValue;
                    iVar6 = Mathf.FloorToInt(10.0f);
                    iVar5 = Mathf.FloorToInt(((iVar4) * ((iVar5) * (iVar6))) * (0.001f));
                    local_150 = iVar5 + local_150;
                    break;
                case EEQUIPMENT_SET_TYPE.COOPATTACK_UP:
                    value_02 = local_110_1.mCoopAttackValue;
                    iVar5 = (value_02);
                    local_110 = this_00[index];
                    iVar4 = local_110.mEquipmentSet.mValue;
                    iVar6 = Mathf.FloorToInt(10.0f);
                    iVar5 = Mathf.FloorToInt(((iVar4) * ((iVar5) * (iVar6))) * (0.001f));
                    local_160 = iVar5 + local_160;
                    break;
                case EEQUIPMENT_SET_TYPE.HP_UP:
                    value_02 = local_110_1.mHPValue;
                    iVar5 = (value_02);
                    local_110 = this_00[index];
                    iVar4 = local_110.mEquipmentSet.mValue;
                    iVar6 = Mathf.FloorToInt(10.0f);
                    iVar5 = Mathf.FloorToInt(((iVar4) * ((iVar5) * (iVar6))) * (0.001f));
                    local_180 = iVar5 + local_180;
                    break;
                case EEQUIPMENT_SET_TYPE.CRITICAL_HIT_UP:
                    iVar7 = local_120;
                    local_110 = this_00[index];
                    local_120 = local_110.mEquipmentSet.mValue + iVar7;
                    break;
                case EEQUIPMENT_SET_TYPE.CRITICAL_DAMAGE_UP:
                    iVar7 = value;
                    local_110 = this_00[index];
                    value = local_110.mEquipmentSet.mValue + iVar7;
                    break;
                case EEQUIPMENT_SET_TYPE.SPELL_HIT_UP:
                    iVar7 = value_00;
                    local_110 = this_00[index];
                    value_00 = local_110.mEquipmentSet.mValue + iVar7;
                    break;
                case EEQUIPMENT_SET_TYPE.SPELL_RESISTANCE_UP:
                    iVar7 = value_01;
                    local_110 = this_00[index];
                    value_01 = local_110.mEquipmentSet.mValue + iVar7;
                    break;
            }
            index = (index) + (1);
        }

        return new()
        {
            mAttackValue = local_140,
            mDefenseValue = local_150,
            mHPValue = local_180,
            mCoopAttackValue = local_160,
            mCriticalRate = local_120,
            mCriticalDamageRate = value,
            mCriticalDefenseRate = OVar8,
            mCriticalDamageDecreaseRate = OVar9,
            mSpellHitRate = value_00,
            mSpellResistanceRate = value_01
        };
    }

    public static List<SetInfo> GetSetEffectInfos(List<EquipmentObj> ODLIMNHCPFK)
    {
        EEQUIPMENT_SET_TYPE uVar2;
        bool bVar3;
        int iVar4;
        EEQUIPMENT_SET_TYPE EODEHPPLFGM;
        int iVar5;
        int iVar6;
        Dictionary<EEQUIPMENT_SET_TYPE, List<EquipmentObj>> pDVar6;
        List<SetInfo> this_01;
        bool uVar7;
        TableManager pTVar8;
        List<EquipmentSet> this_00;
        List<EquipmentObj> pLVar9;
        List<EquipmentObj> pLVar10;
        int index;
        KeyValuePair<EEQUIPMENT_SET_TYPE, List<EquipmentObj>> KVar11;
        EquipmentSet GStack_190;
        GameDefine.EquipmentMainStr local_170;
        EquipmentObj local_108;
        KeyValuePair<EEQUIPMENT_SET_TYPE, List<EquipmentObj>> local_a0;
        Dictionary<EEQUIPMENT_SET_TYPE, List<EquipmentObj>>.Enumerator local_90;
        EquipmentObj local_170_1;

        pDVar6 = new();
        iVar5 = 0;
        while (true)
        {
            iVar4 = ODLIMNHCPFK.Count;
            if ((iVar4) <= (iVar5))
            {
                break;
            }
            pTVar8 = TableManager.Instance;
            local_108 = ODLIMNHCPFK[iVar5];
            local_170 = pTVar8.GetEquipmentMainTable(local_108.mID);
            uVar2 = local_170.mSetType;
            bVar3 = pDVar6.ContainsKey(local_170.mSetType);
            if (!(bVar3))
            {
                pLVar9 = new();
                pDVar6.Add(uVar2, pLVar9);
            }
            pLVar9 = pDVar6[uVar2];
            local_108 = ODLIMNHCPFK[iVar5];
            local_170_1 = local_108;
            pLVar9.Add(local_170_1);
            iVar5 = (iVar5) + (1);
        }
        this_01 = new();
        var local_170_2 = pDVar6.GetEnumerator();
        local_90 = local_170_2;
        uVar7 = local_90.MoveNext();
        do
        {
            if (!uVar7)
            {
                return this_01;
            }
            pTVar8 = TableManager.Instance;
            KVar11 = local_90.Current;
            local_a0 = KVar11;
            EODEHPPLFGM = local_a0.Key;
            this_00 = pTVar8.GetEquipmentSets(EODEHPPLFGM);
            iVar5 = this_00.Count;
            do
            {
                iVar5 = (iVar5) + (-(1));
                if ((iVar5) < (0))
                {
                    goto LAB_018f403c;
                }
                var local_170_3 = this_00[iVar5];
                iVar4 = local_170_3.mVolume;
                KVar11 = local_90.Current;
                local_a0 = KVar11;
                pLVar9 = local_a0.Value;
                iVar6 = pLVar9.Count;
            } while ((iVar6) < (iVar4));
            pLVar9 = new();
            index = 0;
            while (true)
            {
                var local_170_3 = this_00[iVar5];
                if ((local_170_3.mVolume) <= (index))
                {
                    break;
                }
                KVar11 = local_90.Current;
                local_a0 = KVar11;
                pLVar10 = local_a0.Value;
                local_108 = pLVar10[index];
                local_170_1 = local_108;
                pLVar9.Add(local_170_1);
                index = (index) + (1);
            }
            var local_108_1 = this_00[iVar5];
            KVar11 = local_90.Current;
            local_a0 = KVar11;
            pLVar10 = local_a0.Value;
            iVar4 = pLVar10.Count;
            GStack_190 = this_00[0];
            iVar5 = 0;
            if ((GStack_190.mVolume) != (0))
            {
                iVar5 = (iVar4) / (GStack_190.mVolume);
            }
            var local_170_4 = new SetInfo()
            {
                mEquips = pLVar9,
                mEffectNum = iVar5,
                mEquipmentSet = local_108_1
            };
            this_01.Add(local_170_4);
        LAB_018f403c:
            uVar7 = local_90.MoveNext();
        } while (true);
    }

    public static int GetUltimateTranscendenceBonusStat(int KDOKMHPKKFB)
    {
        TableManager this_00;
        Ultimate_Transcendence GStack_68;

        if ((KDOKMHPKKFB) < (0))
        {
            GStack_68.mBonus_stat = 0;
        }
        else
        {
            this_00 = TableManager.Instance;
            GStack_68 = this_00.GetUltimateTable(KDOKMHPKKFB);
        }
        return GStack_68.mBonus_stat;
    }

    public static string MakeTableResPath(string NKHOBNCEKHD)
    {
        return StrFormat("Table/{0}", NKHOBNCEKHD);
    }

    public static string[,] LoadCSV(string GFCLFFMPGJB)
    {
        string ppSVar1;
        int uVar2;
        int uVar3;
        bool bVar4;
        char[] pCVar5;
        string[] pSVar7;
        string[] pSVar8;
        string[,] pSVar9;
        int iVar10;
        string pSVar13;
        int uVar14;
        int uVar15;
        long local_70;
        int piVar12;

        pCVar5 = new char[1];
        pCVar5[0] = '\n';
        pSVar7 = GFCLFFMPGJB.Split(pCVar5);
        piVar12 = pSVar7.Length;
        iVar10 = piVar12;
        bVar4 = string.IsNullOrEmpty(pSVar7[piVar12 - 1]);
        pSVar13 = pSVar7[0];
        pCVar5 = new char[1];
        pCVar5[0] = ',';
        uVar3 = (iVar10) - (bVar4 ? 1 : 0);
        pSVar8 = pSVar13.Split(pCVar5);
        local_70 = uVar3;
        uVar2 = (pSVar8.Length) - (1);
        pSVar9 = new string[local_70,uVar2];
        if ((0) < (uVar3))
        {
            uVar15 = 0;
            do
            {
                pSVar13 = pSVar7[uVar15];
                pCVar5 = new char[1];
                pCVar5[0] = ',';
                pSVar8 = pSVar13.Split(pCVar5);
                if ((0) < (uVar2))
                {
                    uVar14 = 0;
                    do
                    {
                        ppSVar1 = pSVar8[uVar14];
                        pSVar9[uVar15,uVar14] = ppSVar1;
                        uVar14 = (uVar14) + (1);
                    } while ((uVar2) != (uVar14));
                }
                uVar15 = (uVar15) + (1);
            } while ((uVar15) != (uVar3));
        }
        return pSVar9;
    }

    public static string GetSystemLanguage_To_ISO639Code(SystemLanguage AHKBKODAAAJ)
    {
        string ppSVar1;
        string ppSVar3;

        if ((AHKBKODAAAJ) < SystemLanguage.Latvian)
        {
            if ((AHKBKODAAAJ) < SystemLanguage.German)
            {
                ppSVar1 = "fr";
                if ((AHKBKODAAAJ) != (SystemLanguage.French))
                {
                    ppSVar1 = "en";
                }
                ppSVar3 = "zh-hans";
                if ((AHKBKODAAAJ) != (SystemLanguage.Chinese))
                {
                    ppSVar3 = ppSVar1;
                }
                return ppSVar3;
            }
            if ((AHKBKODAAAJ) == (SystemLanguage.German))
            {
                ppSVar3 = "de";
                return ppSVar3;
            }
            if ((AHKBKODAAAJ) == (SystemLanguage.Japanese))
            {
                ppSVar3 = "ja";
                return ppSVar3;
            }
            if ((AHKBKODAAAJ) == (SystemLanguage.Korean))
            {
                ppSVar3 = "ko";
                return ppSVar3;
            }
        }
        else if (AHKBKODAAAJ < SystemLanguage.Swedish)
        {
            if (AHKBKODAAAJ < SystemLanguage.Spanish)
            {
                ppSVar3 = AHKBKODAAAJ.ToString();
                return ppSVar3;
            }
        }
        else
        {
            if (AHKBKODAAAJ < SystemLanguage.ChineseTraditional)
            {
                ppSVar3 = AHKBKODAAAJ.ToString();
                return ppSVar3;
            }
        }
        ppSVar3 = "en";
        return ppSVar3;
    }

    public static Transform FindRecursiveChildTransform(Transform CJHIHJKMNKJ, string IBNNNEKJJJF)
    {
        bool bVar1;
        int iVar2;
        Transform this_00;
        string strA;
        int index;
        Transform x;

        index = 0;
        x = null;
        while (true)
        {
            iVar2 = CJHIHJKMNKJ.childCount;
            if ((iVar2) <= (index))
            {
                return x;
            }
            this_00 = CJHIHJKMNKJ.GetChild(index);
            if ((this_00) == (null))
            {
                break;
            }
            strA = this_00.name;
            iVar2 = string.Compare(strA, IBNNNEKJJJF);
            if ((iVar2) == (0))
            {
                return this_00;
            }
            iVar2 = this_00.childCount;
            if ((0) < (iVar2))
            {
                x = UtilityClass.FindRecursiveChildTransform(this_00, IBNNNEKJJJF);
                bVar1 = x != null;
                if (bVar1)
                {
                    return x;
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public static bool GetMouseButtonUp()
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
            if ((iVar2) == TouchPhase.Ended)
            {
                return true;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            return true;
        }
        return false;
    }

    internal static string ChangeText(string CJKIHDINGAE)
    {
        int iVar1;
        int length;
        string pSVar2;
        string arg1;
        StringBuilder pSVar3;

        pSVar3 = UtilityClass.BFOLCBLBLGH;
        iVar1 = pSVar3.Length;
        pSVar3.Remove(0, iVar1);
        length = CJKIHDINGAE.IndexOf(' ');
        if ((-(1)) < (length))
        {
            pSVar2 = CJKIHDINGAE.Substring(0, length);
            iVar1 = CJKIHDINGAE.Length;
            arg1 = CJKIHDINGAE.Substring((length) + (1), iVar1 - length - 1);
            pSVar3 = UtilityClass.BFOLCBLBLGH;
            pSVar3.AppendFormat("{0}[ffffff00]-[-]{1}", pSVar2, arg1);
            pSVar3 = UtilityClass.BFOLCBLBLGH;
            pSVar2 = pSVar3.ToString();
            return pSVar2;
        }
        return CJKIHDINGAE;
    }

    public static EquipmentCostumeStr ChangeToInitEquipmentCostumeStr(EquipmentCostumeTableStr GPDLCOMIHMK)
    {
        int iVar1;
        bool bVar2;
        TableManager this_00;
        int iVar3;

        iVar1 = GPDLCOMIHMK.mID;
        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("133_7_1");
        iVar3 = 1;
        if (bVar2)
        {
            iVar3 = 2;
        }
        return new()
        {
            mTableID = iVar1,
            mVisibleType = (ECOSTUME_VISIBLE_TYPE)iVar3
        };
    }


    public static string GetStageDesc(string DPCALCCKIJP, string[] JJIFLGFEMEG)
    {
        bool bVar1;
        string pSVar2;

        bVar1 = DPCALCCKIJP.Contains("{0}");
        if (bVar1)
        {
            if ((0) < (JJIFLGFEMEG.Length))
            {
                DPCALCCKIJP = DPCALCCKIJP.Replace("{0}", JJIFLGFEMEG[0]);
            }
        }
        bVar1 = DPCALCCKIJP.Contains("{1}");
        if (bVar1)
        {
            if ((1) < (JJIFLGFEMEG.Length))
            {
                pSVar2 = DPCALCCKIJP.Replace("{1}", JJIFLGFEMEG[1]);
                return pSVar2;
            }
        }
        return DPCALCCKIJP;
    }

    public static string SetSkillDesc(string DKEHKIKNFOC, int AJEMJLOCMMM, int KINDEANMHEA)
    {
        bool bVar1;
        string pSVar2;
        int local_28;
        int iStack_24;

        local_28 = KINDEANMHEA;
        iStack_24 = AJEMJLOCMMM;
        bVar1 = DKEHKIKNFOC.Contains("{0}");
        if (bVar1)
        {
            pSVar2 = iStack_24.ToString();
            DKEHKIKNFOC = DKEHKIKNFOC.Replace("{0}", pSVar2);
        }
        bVar1 = DKEHKIKNFOC.Contains("{1}");
        if (bVar1)
        {
            pSVar2 = local_28.ToString();
            DKEHKIKNFOC = DKEHKIKNFOC.Replace("{1}", pSVar2);
        }
        return DKEHKIKNFOC;
    }

    public static float GetMinusAbsResult(float OAOFHECPFFP, float MMPNOKBLHED)
    {
        float fVar1;
        fVar1 = (OAOFHECPFFP) - (MMPNOKBLHED);
        if ((OAOFHECPFFP) < (MMPNOKBLHED))
        {
            fVar1 = (MMPNOKBLHED) - (OAOFHECPFFP);
        }
        return fVar1;
    }

    public static void PrecacheFontGlyphs(Font CJJNMJHGPGH, int DFLMGBHKEEH, FontStyle PBAIINBAKHH, string HEGPGFLGLGJ)
    {
        bool bVar1;
        int iVar2;
        string characters;
        int index;
        char auStack_44;

        index = 0;
        while (true)
        {
            iVar2 = HEGPGFLGLGJ.Length;
            if ((iVar2) <= (index))
            {
                return;
            }
            bVar1 = CJJNMJHGPGH == null;
            if ((!(bVar1)) && !string.IsNullOrEmpty(HEGPGFLGLGJ))
            {
                //HEGPGFLGLGJ.Length; ??
            }
            if ((HEGPGFLGLGJ) == (null))
            {
                break;
            }
            auStack_44 = HEGPGFLGLGJ[index];
            characters = Inlined.FUN_01242e4c(auStack_44);
            CJJNMJHGPGH.RequestCharactersInTexture(characters, DFLMGBHKEEH, PBAIINBAKHH);
            index = (index) + (1);
        }
    }

    public static int CheckMinMax_CriticalDamageRate(int JGFEFMGJIAI)
    {
        if ((1000) < (JGFEFMGJIAI))
        {
            return 1000;
        }
        return JGFEFMGJIAI;
    }

    public static void ChangeLayersRecursively(Transform AFLMBLNFPKE, string IBNNNEKJJJF)
    {
        int iVar1;
        GameObject this_00;
        Transform AFLMBLNFPKE_00;
        int index;

        this_00 = AFLMBLNFPKE.gameObject;
        iVar1 = LayerMask.NameToLayer(IBNNNEKJJJF);
        this_00.layer = iVar1;
        index = 0;
        while (true)
        {
            iVar1 = AFLMBLNFPKE.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            AFLMBLNFPKE_00 = AFLMBLNFPKE.GetChild(index);
            UtilityClass.ChangeLayersRecursively(AFLMBLNFPKE_00, IBNNNEKJJJF);
            index = (index) + (1);
        }
        return;
    }

    public static int CheckMinMax_Rate(int JGFEFMGJIAI)
    {
        if ((100) < (JGFEFMGJIAI))
        {
            return 100;
        }
        return JGFEFMGJIAI;
    }

    public static string ChangeNumber(int GJFGDJHLAGM)
    {
        object IPJKHGDPJFJ;
        string ppSVar1;
        int uVar2;
        int iVar3;
        int uVar4;
        string pSVar5;
        int iStack_24;

        iStack_24 = GJFGDJHLAGM;
        if ((0x1e847e) < ((GJFGDJHLAGM) + (999999U)))
        {
            uVar2 = 0;
            iVar3 = GJFGDJHLAGM;
            do
            {
                uVar4 = uVar2;
                iVar3 = (iVar3) / (1000000);
                uVar2 = (uVar4) + (1);
            } while ((0x1e847e) < ((iVar3) + (999999U)));
            if ((0) < ((uVar4) + (1)))
            {
                uVar2 = -1;
                do
                {
                    uVar2 = (uVar2) + (1);
                    GJFGDJHLAGM = (GJFGDJHLAGM) / (1000000);
                    iStack_24 = GJFGDJHLAGM;
                } while ((uVar4) != (uVar2));
            }
            if ((uVar4) < (4))
            {
                ppSVar1 = new string[] { "k", "m", "b", "t" }[uVar4];
                pSVar5 = ppSVar1;
                IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_24, "N0");
                pSVar5 = UtilityClass.StrFormat("{0}{1}", IPJKHGDPJFJ, pSVar5);
                return pSVar5;
            }
        }
        ppSVar1 = string.Empty;
        pSVar5 = ppSVar1;
        IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_24, "N0");
        pSVar5 = UtilityClass.StrFormat("{0}{1}", IPJKHGDPJFJ, pSVar5);
        return pSVar5;
    }

    public static void AddStringLocalData(LocalPlayerData.Type EODEHPPLFGM, int JHAMIPOKBNJ)
    {
        bool bVar1;
        string pSVar2;
        object IBCMBJBAJOD;
        int local_34;

        local_34 = JHAMIPOKBNJ;
        pSVar2 = LocalPlayerData.GetString(EODEHPPLFGM);
        if ((pSVar2) != (null))
        {
            bVar1 = pSVar2.Equals(String.Empty);
            if (bVar1)
            {
                pSVar2 = Inlined.FUN_024e61d4(local_34);
            }
            else
            {
                pSVar2 = LocalPlayerData.GetString(EODEHPPLFGM);
                IBCMBJBAJOD = Inlined.FUN_024e61d4(local_34);
                pSVar2 = UtilityClass.StrFormat("{0},{1}", pSVar2, IBCMBJBAJOD);
            }
            LocalPlayerData.SetData_2(EODEHPPLFGM, pSVar2);
            return;
        }
    }

    public static CharacterObj ChangeToInitCharObj(int ALDBJDMLJFN, int AIPDHOIMGJJ)
    {
        int iVar1;
        TableManager this_01;
        int[] pIVar2;
        UserInfo this_00;
        List<UserCharacterSkillStr> pLVar4;
        int uVar5;
        int lVar6;

        this_01 = TableManager.Instance;
        var GStack_188 = this_01.GetCharacterTable(ALDBJDMLJFN);
        pIVar2 = new int[7];
        uVar5 = 0;
        while (true)
        {
            iVar1 = GStack_188.mNormalSkillTableIDList.Count;
            if ((iVar1) <= (uVar5))
            {
                this_00 = UserInfo.Instance;
                var local_268 = new CharacterObj();
                local_268.mChar_type = EPvPCharacterType.NONE;
                local_268.mID = GStack_188.mID;
                local_268.mBattle_deck = false;
                local_268.mGuild_battle_deck = false;
                local_268.mSkill_leader = GStack_188.mLeaderSkillTableID;
                local_268.mSkill_leader_level = 1;
                local_268.mIs_lock = false;
                local_268.mSkillInfoList = null;
                local_268.mIsFriendChar = false;
                local_268.mLevel = AIPDHOIMGJJ;
                local_268.mSkillLevels = pIVar2;
                pLVar4 = this_00.GetSkillInfos(local_268);
                local_268.mChar_type = EPvPCharacterType.CHARACTER;
                local_268.mSkillInfoList = pLVar4;
                return local_268;
            }
            lVar6 = uVar5;
            if ((pIVar2.Length) <= (uVar5))
            {
                break;
            }
            uVar5 = (uVar5) + (1);
            pIVar2[lVar6] = 1;
        }
        return new();
    }

    public static DateTime GetDateTime(int FKBGDKBAFOL)
    {
        int iVar1;
        int iVar2;
        DateTime uStack_18 = new();

        iVar1 = Mathf.FloorToInt((FKBGDKBAFOL) + (((FKBGDKBAFOL) * (0.0001f)) * (-(10000))));
        iVar2 = Mathf.FloorToInt((iVar1) * (0.01f));
        Inlined.FUN_013a39e8(ref uStack_18, Mathf.FloorToInt((FKBGDKBAFOL) * (0.0001f)), iVar2, (iVar1) + ((iVar2) * (-(100))));
        return uStack_18;
    }

    public static List<int> GetStringSplitIntList(string CJKIHDINGAE, char MBGIDGNHHAA)
    {
        int item;
        List<int> this_00;
        char[] separator;
        string[] pSVar2;
        uint uVar3;

        this_00 = new();
        separator = new char[1];
        separator[0] = MBGIDGNHHAA;
        pSVar2 = CJKIHDINGAE.Split(separator);
        uVar3 = 0;
        while (true)
        {
            if ((pSVar2.Length) <= (uVar3))
            {
                return this_00;
            }
            item = int.Parse(pSVar2[uVar3]);
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            uVar3 = (uVar3) + (1);
        }
        return new();
    }

    public static string StrFormatThreadSafe(string BCLIJBDDECA, object IPJKHGDPJFJ)
    {
        StringBuilder this_00;
        string pSVar1;

        this_00 = new();
        if ((this_00) != (null))
        {
            this_00.AppendFormat(BCLIJBDDECA, IPJKHGDPJFJ);
            pSVar1 = this_00.ToString();
            return pSVar1;
        }
        return string.Empty;
    }

    public static bool CheckSpecialString(string JKLOBADAHCO)
    {
        bool bVar1;
        int iVar2;
        Regex this_00;
        string input;
        int index;

        this_00 = new("[a-z]|[A-Z]|[0-9]|[ê°?-í?£]|[\u4E00-\u9FFF]|[\u3040-\u30FC]");
        index = 0;
        while (true)
        {
            iVar2 = JKLOBADAHCO.Length;
            if ((iVar2) <= (index))
            {
                return false;
            }
            var auStack_34 = JKLOBADAHCO[index];
            input = Inlined.FUN_01242e4c(auStack_34);
            if ((this_00) == (null))
            {
                break;
            }
            bVar1 = this_00.IsMatch(input);
            index = (index) + (1);
            if (!(bVar1))
            {
                return true;
            }
        }
        return false;
    }

    public static int getByteCount(string JKLOBADAHCO)
    {
        char[] pCVar1;
        int iVar3;
        int uVar4;
        int iVar5;
        int lVar6;

        pCVar1 = JKLOBADAHCO.ToCharArray();
        uVar4 = 0;
        iVar3 = 0;
        while (true)
        {
            if ((pCVar1.Length) <= (uVar4))
            {
                break;
            }
            lVar6 = uVar4;
            uVar4 = (uVar4) + (1);
            iVar5 = 1;
            if ((0x7f) < (pCVar1[lVar6]))
            {
                iVar5 = 2;
            }
            iVar3 = (iVar5) + (iVar3);
        }
        return iVar3;
    }

    public static bool IsValidCurrTime(string PIMLCKLNKNK, string OOOLKEIFGEB)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string pSVar5;
        DateTime DVar6;
        TimeSpan TVar7;
        DateTime DStack_48;

        iVar2 = PIMLCKLNKNK.Length;
        if ((7) < (iVar2))
        {
            iVar2 = OOOLKEIFGEB.Length;
            if ((7) < (iVar2))
            {
                goto LAB_018f8934;
            }
        }
        pSVar5 = string.Format("Wrong value - start date : {0}, end date : {1}", PIMLCKLNKNK, OOOLKEIFGEB);
        LogClass.DebugLog(pSVar5, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
    LAB_018f8934:
        pSVar5 = PIMLCKLNKNK.Substring(0, 4);
        iVar2 = int.Parse(pSVar5);
        pSVar5 = PIMLCKLNKNK.Substring(4, 2);
        iVar3 = int.Parse(pSVar5);
        pSVar5 = PIMLCKLNKNK.Substring(6, 2);
        iVar4 = int.Parse(pSVar5);
        DStack_48 = new();
        Inlined.FUN_013a39e8(ref DStack_48, iVar2, iVar3, iVar4);
        DVar6 = ServerTimeInfo.GetServerCurrentTime(true);
        TVar7 = DStack_48 - DVar6;
        bVar1 = TVar7 > TimeSpan.Zero;
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            pSVar5 = OOOLKEIFGEB.Substring(0, 4);
            iVar2 = int.Parse(pSVar5);
            pSVar5 = OOOLKEIFGEB.Substring(4, 2);
            iVar3 = int.Parse(pSVar5);
            pSVar5 = OOOLKEIFGEB.Substring(6, 2);
            iVar4 = int.Parse(pSVar5);
            DStack_48 = new();
            Inlined.FUN_013a39e8(ref DStack_48, iVar2, iVar3, iVar4);
            DVar6 = ServerTimeInfo.GetServerCurrentTime(true);
            TVar7 = DStack_48 - DVar6;
            bVar1 = TVar7 > TimeSpan.Zero;
            bVar1 = !bVar1;
        }
        return bVar1;
    }

    public static GameObject Instantiate(GameObject KHEGAJCJHFF, Transform NLKOBBOKKGK)
    {
        bool bVar1;
        GameObject this_00;
        Transform pTVar2;
        Transform pTVar3;
        Vector3 VVar4;
        Quaternion value;

        this_00 = GameObject.Instantiate<GameObject>(KHEGAJCJHFF);
        bVar1 = NLKOBBOKKGK != null;
        if (bVar1)
        {
            pTVar2 = this_00.transform;
            pTVar2.parent = NLKOBBOKKGK;
            pTVar2 = this_00.transform;
            pTVar3 = KHEGAJCJHFF.transform;
            VVar4 = pTVar3.localPosition;
            pTVar2.localPosition = VVar4;
            pTVar2 = this_00.transform;
            pTVar3 = KHEGAJCJHFF.transform;
            value = pTVar3.localRotation;
            pTVar2.localRotation = value;
            pTVar2 = this_00.transform;
            pTVar3 = KHEGAJCJHFF.transform;
            VVar4 = pTVar3.localScale;
            pTVar2.localScale = VVar4;
        }
        return this_00;
    }

    public static BattlePawnStatStr GetStat_Enchant_For_UI(int ODPHBOANMFA, int ODIBFCIBNMM)
    {
        TableManager this_00;

        if ((ODIBFCIBNMM) == (0))
        {
            return BattlePawnStatStr.New();
        }
        this_00 = TableManager.Instance;
        return this_00.GetCharStat_Enchant_For_UI(ODPHBOANMFA, ODIBFCIBNMM);
    }

    public static string GetStatTypeDescriptionID(ECHARACTER_STAT_TYPE HFGKJGGEGHD, ECHARACTER_STAT_TYPE LEOJJGELECE)
    {
        string ppSVar1;
        ppSVar1 = "common1004";
        while (true)
        {
            if (HFGKJGGEGHD == ECHARACTER_STAT_TYPE.HP || HFGKJGGEGHD == ECHARACTER_STAT_TYPE.ATTACK || HFGKJGGEGHD == ECHARACTER_STAT_TYPE.DEFENSE || HFGKJGGEGHD == ECHARACTER_STAT_TYPE.SUPPORT)
            {
                break;
            }
            if (LEOJJGELECE == ECHARACTER_STAT_TYPE.NONE)
            {
                return ppSVar1;
            }
            HFGKJGGEGHD = LEOJJGELECE;
        }
        ppSVar1 = new string[] { "common1004", "common1001", "common1002", "common1003" }[(int)HFGKJGGEGHD - 1];
        return ppSVar1;
    }

    public static string GetLangStringForUIResources()
    {
        string ppSVar1;
        int iVar2;
        GameInfo this_00;
        string value;
        object pOVar3;
        SystemLanguage piVar4;
        int uVar5;
        string ppSVar6;
        string[] puVar7;

        this_00 = GameInfo.Instance;
        value = this_00.CurrentLanguage;
        pOVar3 = Enum.Parse(typeof(SystemLanguage), value);
        piVar4 = (SystemLanguage)pOVar3;
        iVar2 = (int)piVar4;
        if ((iVar2) < (0x18))
        {
            if ((iVar2) < (0xf))
            {
                ppSVar1 = "frn";
                if ((iVar2) != (0xe))
                {
                    ppSVar1 = "eng";
                }
                ppSVar6 = "zhcn";
                if ((iVar2) != (6))
                {
                    ppSVar6 = ppSVar1;
                }
                return ppSVar6;
            }
            if ((iVar2) == (0xf))
            {
                ppSVar6 = "grn";
                return ppSVar6;
            }
            if ((iVar2) == (0x16))
            {
                ppSVar6 = "jpn";
                return ppSVar6;
            }
            if ((iVar2) == (0x17))
            {
                ppSVar6 = "kor";
                return ppSVar6;
            }
            ppSVar6 = "eng";
        }
        else
        {
            if ((iVar2) < (0x23))
            {
                uVar5 = (iVar2) - (0x1c);
                if ((6) < (uVar5))
                {
                    return "eng";
                }
                puVar7 = new string[] { "prt", "eng", "rus", "eng", "eng", "eng", "esp" };
            }
            else
            {
                uVar5 = (iVar2) - (0x24);
                if ((5) < (uVar5))
                {
                    return "eng";
                }
                puVar7 = new string[] { "tha", "eng", "eng", "eng", "zhtn", "zhcw" };
            }
            ppSVar6 = puVar7[uVar5];
        }
        return ppSVar6;
    }

    public static CharacterObj ChangeToCharObj(NexusObj MMHECMHAGNH)
    {
        int iVar1;
        int iVar2;
        TableManager this_01;
        int[] pIVar3;
        UserInfo this_00;
        int iVar6;
        int[] pIVar8;

        this_01 = TableManager.Instance;
        var GStack_1b0 = this_01.GetCharacterTable(MMHECMHAGNH.mId);
        iVar2 = Inlined.FUN_01b27328(MMHECMHAGNH);
        iVar1 = MMHECMHAGNH.mUid;
        pIVar3 = new int[7];
        iVar6 = MMHECMHAGNH.mSkillLevels.Length;
        if ((0) < (iVar6))
        {
            var lVar9 = 8;
            var lVar7 = 0;
            do
            {
                pIVar8 = MMHECMHAGNH.mSkillLevels;
                var uVar10 = (lVar9) - (8);
                pIVar3[(lVar9) + (-(8))] = pIVar8[(lVar9) + (-(8))];
                if ((5) < (uVar10))
                {
                    break;
                }
                lVar7 = (lVar9) + (-(7));
                lVar9 = (lVar9) + (1);
            } while ((lVar7) < (iVar6));
        }
        this_00 = UserInfo.Instance;
        var local_2c0 = new CharacterObj()
        { 
            mChar_type = EPvPCharacterType.NEXUS,
            mUID = iVar1,
            mID = GStack_1b0.mID,
            mGrade = GStack_1b0.mGrade,
            mSkillLevels = pIVar3,
            mLevel = iVar2
        };
        local_2c0.mSkillInfoList = this_00.GetSkillInfos(local_2c0);
        return local_2c0;
    }
}
