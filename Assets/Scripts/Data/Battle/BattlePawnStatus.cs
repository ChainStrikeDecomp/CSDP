using System;
using static GameDefine;
using UnityEngine;

public class BattlePawnStatus : UnityEngine.Object
{
    private BattlePawn PODKGCPKEGF;
    private GameDefine.BattlePawnStatStr IPHAGELHNPP;
    private GameDefine.BattlePawnStatStr BFIPKDKNEIG;
    private GameDefine.BattlePawnStatStr GJDOHNNONPF;
    private GameDefine.BattlePawnStatStr BCAOGJKMNLG;
    private GameDefine.BattlePawnStatStr INDHPIMNILD;
    private GameDefine.BattlePawnStatStr HNIAMKDCLGB;
    private GameDefine.BattlePawnStatStr OENNBMCKICL;

    public BattlePawnStatus(ref GameDefine.JoinBattleCharacterStr KGDENFNJNOO, ref GameDefine.BattlePawnStatStr MEENPNKFCJG, BattlePawn KJJMCBFNOAG, ref GameDefine.ObjectBuffInfoStr EMIPIOCDLDA, ref GameDefine.ObjectBuffInfoStr FDPMMOGAEEH)
    {
        throw new NotImplementedException();
    }

    public int GetHPValue_Current() => GJDOHNNONPF.mHPValue;

    public int GetHPValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mHPValue;
        iVar1 = value;
        return iVar1;
    }

    public void CopyStatusByRate(BattlePawnStatus NMEMAMKOHOK, int JAJNOPCBFDC, bool ODDAFOIAPCC)
    {
        BattlePawnStatStr pGVar1;
        BattlePawnStatStr pGVar2;
        int iVar3;
        int iVar4;
        ObscuredInt OVar5;

        if ((NMEMAMKOHOK) != (null))
        {
            pGVar1 = this.IPHAGELHNPP;
            this.IPHAGELHNPP = NMEMAMKOHOK.IPHAGELHNPP;
            pGVar2 = this.BFIPKDKNEIG;
            this.BFIPKDKNEIG = NMEMAMKOHOK.BFIPKDKNEIG;
            this.GJDOHNNONPF = NMEMAMKOHOK.GJDOHNNONPF;
            OVar5 = pGVar1.mAttackValue;
            iVar3 = OVar5;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            pGVar1.mAttackValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mDefenseValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mDefenseValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mHPValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mHPValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mCoopAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCoopAttackValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDamageRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDamageRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDefenseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDefenseRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDamageDecreaseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDamageDecreaseRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mSpellHitRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mSpellHitRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mSpellResistanceRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mSpellResistanceRate = OVar5;
            iVar3 = pGVar2.mAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            pGVar2.mAttackValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mDefenseValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mDefenseValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mHPValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mHPValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCoopAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCoopAttackValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDamageRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDamageRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDefenseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDefenseRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDamageDecreaseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDamageDecreaseRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mSpellHitRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mSpellHitRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mSpellResistanceRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mSpellResistanceRate = OVar5;
            if (ODDAFOIAPCC)
            {
                this.GJDOHNNONPF = pGVar2;
            }
            else
            {
                OVar5 = this.GJDOHNNONPF.mAttackValue;
                iVar3 = OVar5;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mAttackValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mDefenseValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mDefenseValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mHPValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mHPValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mCoopAttackValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCoopAttackValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDamageRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDamageRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDefenseRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDefenseRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDamageDecreaseRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDamageDecreaseRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mSpellHitRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mSpellHitRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mSpellResistanceRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mSpellResistanceRate = OVar5;
            }
            return;
        }
    }

    public void SetHPValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int iVar2;
        int LNENGBAHBKI;
        int iVar3;
        GameInfo this_00;
        UI_Battle this_01;
        ObscuredInt OVar4;

        OVar4 = this.GJDOHNNONPF.mHPValue;
        LNENGBAHBKI = LEAMPJFHAOA;
        if (9999998 < (LNENGBAHBKI))
        {
            LNENGBAHBKI = 9999999;
        }
        iVar2 = (OVar4);
        if (((LNENGBAHBKI) == (0)) && ((0) < (iVar2)))
        {
            this.PODKGCPKEGF.SetDieThisTurn(true);
        }
        OVar4 = this.BFIPKDKNEIG.mHPValue;
        iVar2 = (OVar4);
        if ((iVar2) < (LNENGBAHBKI))
        {
            OVar4 = this.BFIPKDKNEIG.mHPValue;
            LNENGBAHBKI = (OVar4);
        }
        this.PODKGCPKEGF.CheckHPSharePawn(LNENGBAHBKI);
        OVar4 = (LNENGBAHBKI);
        this.GJDOHNNONPF.mHPValue = OVar4;
        iVar2 = (OVar4);
        iVar3 = (this.BFIPKDKNEIG.mHPValue);
        if ((iVar2) == (iVar3))
        {
            this.PODKGCPKEGF.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.CHARACTER_FULL_HP);
        }
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (!(bVar1))
        {
            return;
        }
        this_01 = UI_Battle.Instance;
        this_01.ShowPortraits(true);
        return;
    }

    public int GetAttackValue_Current()
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        AppliedSpellStr GStack_1e8;

        bVar1 = this.PODKGCPKEGF.IsAppliedSpell(GameDefine.ESPELL_TYPE.FIXED_STAT_ATTACK, false);
        if (!(bVar1))
        {
            value = this.GJDOHNNONPF.mAttackValue;
            iVar2 = value;
            return iVar2;
        }
        GStack_1e8 = this.PODKGCPKEGF.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.FIXED_STAT_ATTACK);
        return GStack_1e8.mSpellInfo.mChangeValue01;
    }

    public int GetAttackValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCoopAttackValue_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCoopAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCoopAttackValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCoopAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageDecreaseRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDamageDecreaseRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDamageRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCriticalDamageRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDefenseRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDefenseRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCriticalRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetDefenseValue_Current()
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        AppliedSpellStr GStack_1e8;

        bVar1 = this.PODKGCPKEGF.IsAppliedSpell(GameDefine.ESPELL_TYPE.FIXED_STAT_DEFENSE, false);
        if (!(bVar1))
        {
            value = this.GJDOHNNONPF.mDefenseValue;
            iVar2 = (value);
            return iVar2;
        }
        GStack_1e8 = this.PODKGCPKEGF.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.FIXED_STAT_DEFENSE);
        return GStack_1e8.mSpellInfo.mChangeValue01;
    }

    public int GetDefenseValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mDefenseValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellHitRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mSpellHitRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellHitRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mSpellHitRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellResistanceRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mSpellResistanceRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellResistanceRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mSpellResistanceRate;
        iVar1 = (value);
        return iVar1;
    }

    public void SetAttackValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int value;
        BattlePawn x;
        ObscuredInt OVar2;

        x = this.PODKGCPKEGF;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsMutation();
            if ((0) >= (LEAMPJFHAOA) && bVar1)
            {
                value = 1;
            }
        }
        OVar2 = (value);
        this.GJDOHNNONPF.mAttackValue = OVar2;
        return;
    }

    public void SetCoopAttackValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int value;
        BattlePawn x;
        ObscuredInt OVar2;
        x = this.PODKGCPKEGF;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsMutation();
            if ((0) >= (LEAMPJFHAOA) && bVar1)
            {
                value = 1;
            }
        }
        OVar2 = (value);
        this.GJDOHNNONPF.mCoopAttackValue = OVar2;
        return;
    }

    public void SetCriticalDamageDecreaseRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalDamageDecreaseRate = OVar1;
        return;
    }

    public void SetCriticalDamageRate_Current(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = UtilityClass.CheckMinMax_CriticalDamageRate(LEAMPJFHAOA);
        OVar1 = (value);
        this.GJDOHNNONPF.mCriticalDamageRate = OVar1;
        return;
    }

    public void SetCriticalDefenseRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalDefenseRate = OVar1;
        return;
    }

    public void SetCriticalRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalRate = OVar1;
        return;
    }

    public void SetDefenseValue_Current(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = (value);
        this.GJDOHNNONPF.mDefenseValue = OVar1;
        return;
    }

    public void SetHPValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = (value);
        this.BFIPKDKNEIG.mHPValue = OVar1;
        return;
    }

    public void SetHPValue_Zero()
    {
        ObscuredInt OVar1;

        OVar1 = (0);
        this.GJDOHNNONPF.mHPValue = OVar1;
        return;
    }

    public void SetSpellHitRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mSpellHitRate = OVar1;
        return;
    }

    public void SetSpellResistanceRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mSpellResistanceRate = OVar1;
        return;
    }

    public void ResetWaveBattlePawnStatus(int BPFACAFDGBG, ref WaveTableStr LFFIFAEIBNB, ref int ABHFMFJJJKM)
    {
        int a;
        int iVar1;
        WaveManager this_00;
        TableManager pTVar2;
        int iVar3;
        BattlePawnStatStr GStack_2f8;
        CharacterTableStr GStack_258;
        BattlePawnStatStr local_1a0;
        BattlePawnStatStr GStack_100;

        GStack_100 = new();
        local_1a0 = new();
        this_00 = WaveManager.Instance;
        iVar1 = this_00.GetCurrentRepeatWaveCount();
        ABHFMFJJJKM = (ABHFMFJJJKM) + ((LFFIFAEIBNB.mLevelUp) * (iVar1));
        pTVar2 = TableManager.Instance;
        GStack_258 = pTVar2.GetCharacterTable(BPFACAFDGBG);
        a = ABHFMFJJJKM;
        iVar3 = (a) - (GStack_258.mMaxLevel);
        iVar1 = Mathf.Min(a, GStack_258.mMaxLevel);
        ABHFMFJJJKM = iVar1;
        pTVar2 = TableManager.Instance;
        GStack_2f8 = pTVar2.GetCharStat(BPFACAFDGBG, ABHFMFJJJKM, 0);
        GStack_100 = GStack_2f8;
        this.CopyStatusStr(ref GStack_100);
        if ((0) < (iVar3))
        {
            local_1a0 = new();
            iVar1 = LFFIFAEIBNB.mStatUpAttack;
            local_1a0.mAttackValue = (iVar1);
            local_1a0.mDefenseValue = (LFFIFAEIBNB.mStatUpDefense);
            local_1a0.mHPValue = (LFFIFAEIBNB.mStatUpHp);
            local_1a0.mCoopAttackValue = (LFFIFAEIBNB.mStatUpCoopAttack);
            // SOMETHING is wrong here, but i don't know what.
            // the `ref` copies the data into `GStack_100`, but it never gets put
            // anywhere else. maybe il2cpp is doing something funky with
            // the `CopyStatusStr` above?
            do
            {
                this.PlusStat(ref GStack_100, ref local_1a0);
                iVar3 = (iVar3) + (-(1));
            } while ((iVar3) != (0));
        }
        return;
    }

    public void SetHPValue_Share(int LNENGBAHBKI)
    {
        int iVar1;
        int iVar2;
        ObscuredInt OVar3;
        OVar3 = this.GJDOHNNONPF.mHPValue;
        iVar1 = (OVar3);
        if (((LNENGBAHBKI) == (0)) && ((0) < (iVar1)))
        {
            this.PODKGCPKEGF.SetDieThisTurn(true);
        }
        OVar3 = (LNENGBAHBKI);
        this.GJDOHNNONPF.mHPValue = OVar3;
        iVar1 = (OVar3);
        iVar2 = (this.BFIPKDKNEIG.mHPValue);
        if ((iVar1) == (iVar2))
        {
            this.PODKGCPKEGF.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.CHARACTER_FULL_HP);
            return;
        }
        return;
    }

    public void CopyStatusStr(ref BattlePawnStatStr JCKLJDNOLDB)
    {
        BattlePawnStatStr GStack_210;
        BattlePawnStatStr GStack_170;
        BattlePawnStatStr GStack_d0;

        GStack_d0 = JCKLJDNOLDB;
        this.IPHAGELHNPP.Copy(GStack_d0);
        GStack_170 = JCKLJDNOLDB;
        this.BFIPKDKNEIG.Copy(GStack_170);
        GStack_210 = JCKLJDNOLDB;
        this.GJDOHNNONPF.Copy(GStack_210);
        return;
    }

    public void PlusStat(ref BattlePawnStatStr MANPOHAALAB, ref BattlePawnStatStr HMEGEAHDNAE)
    {
        int uVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        ObscuredInt OVar5;

        OVar5 = MANPOHAALAB.mAttackValue;
        iVar3 = OVar5;
        iVar4 = HMEGEAHDNAE.mAttackValue;
        uVar1 = (iVar4) + (iVar3);
        uVar2 = 9999999;
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mAttackValue = OVar5;
        iVar3 = MANPOHAALAB.mDefenseValue;
        iVar4 = HMEGEAHDNAE.mDefenseValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mDefenseValue = OVar5;
        iVar3 = MANPOHAALAB.mHPValue;
        iVar4 = HMEGEAHDNAE.mHPValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mHPValue = OVar5;
        iVar3 = MANPOHAALAB.mCoopAttackValue;
        iVar4 = HMEGEAHDNAE.mCoopAttackValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = (uVar1);
        MANPOHAALAB.mCoopAttackValue = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalRate);
        iVar4 = (HMEGEAHDNAE.mCriticalRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDamageRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDamageRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDamageRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDefenseRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDefenseRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDefenseRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDamageDecreaseRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDamageDecreaseRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDamageDecreaseRate = OVar5;
        iVar3 = (MANPOHAALAB.mSpellHitRate);
        iVar4 = (HMEGEAHDNAE.mSpellHitRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mSpellHitRate = OVar5;
        iVar3 = (MANPOHAALAB.mSpellResistanceRate);
        iVar4 = (HMEGEAHDNAE.mSpellResistanceRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mSpellResistanceRate = OVar5;
        return;
    }

    public void CopyStatusForMutation(BattlePawnStatus NMEMAMKOHOK, bool IINFILAAHMA)
    {
        this.CopyStatusForMutation_New(NMEMAMKOHOK, IINFILAAHMA);
        return;
    }

    public void CopyStatusForMutation_New(BattlePawnStatus NMEMAMKOHOK, bool IINFILAAHMA)
    {
        int LEAMPJFHAOA;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager this_00;
        GameTableDataStr GVar8;

        if (IINFILAAHMA)
        {
            this.IPHAGELHNPP = NMEMAMKOHOK.IPHAGELHNPP;
            this.BFIPKDKNEIG = NMEMAMKOHOK.BFIPKDKNEIG;
            this.GJDOHNNONPF = this.BFIPKDKNEIG;
        }
        else
        {
            this.GJDOHNNONPF = this.BFIPKDKNEIG;
        }
        this.GJDOHNNONPF.mHPValue = NMEMAMKOHOK.GJDOHNNONPF.mHPValue;
        this_00 = TableManager.Instance;
        GVar8 = this_00.GetGameInfo(0x927c9, 0);
        if (IINFILAAHMA)
        {
            iVar3 = this.GetAttackValue_Origin();
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar5 = this.GetAttackValue_Current();
            iVar3 = Mathf.FloorToInt(((iVar3) * ((GVar8.mValue01) * (iVar4))) * (0.001f));
            LEAMPJFHAOA = (iVar5) - (iVar3);
            this.SetAttackValue_Current(LEAMPJFHAOA);
            iVar3 = this.GetCoopAttackValue_Origin();
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar5 = this.GetCoopAttackValue_Current();
            iVar3 = Mathf.FloorToInt(((iVar3) * ((GVar8.mValue01) * (iVar4))) * (0.001f));
            this.SetCoopAttackValue_Current((iVar5) - (iVar3));
            this.SetAttackValue_Origin(LEAMPJFHAOA);
            this.SetCoopAttackValue_Origin((iVar5) - (iVar3));
            return;
        }
        return;
    }

    public void SetAttackValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mAttackValue = OVar1;
        return;
    }

    public void SetCoopAttackValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCoopAttackValue = OVar1;
        return;
    }

    public void ApplyHPValue_Current(int BENGKCIABPI, bool DCDDGEIFDMO)
    {
        bool bVar1;
        int iVar2;
        GameDefine.EMultiHPType GVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int LAANBJJGDPH;
        int iVar7;
        TableManager pTVar8;
        object[] args;
        string message;
        int iVar12;
        int iVar15;
        BattlePawn pBVar16;
        BattlePawn ppBVar17;
        int local_64;
        int local_58;
        int local_54;

        if ((BENGKCIABPI) == (0))
        {
            return;
        }
        iVar2 = this.GetHPValue_Current();
        iVar15 = (iVar2) + (BENGKCIABPI);
        if (DCDDGEIFDMO)
        {
            this.SetHPValue_Current(iVar15);
            if ((this.PODKGCPKEGF) != (null))
            {
                this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                return;
            }
            return;
        }
        ppBVar17 = this.PODKGCPKEGF;
        GVar3 = ppBVar17.GetMultiHPType();
        if ((GVar3) != (GameDefine.EMultiHPType.INFINITE))
        {
            if ((GVar3) == (GameDefine.EMultiHPType.COUNT))
            {
                iVar2 = ppBVar17.GetMultiHPCount_Current();
                if (((iVar2) < (2)) && GetHPValue_Current() < 1)
                {
                    if ((this.PODKGCPKEGF) != (null))
                    {
                        this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                        return;
                    }
                    return;
                }
                if ((BENGKCIABPI) < (0))
                {
                    if ((iVar15) < (0))
                    {
                        iVar2 = ppBVar17.GetMultiHPCount_Current();
                        if ((1) < (iVar2))
                        {
                            iVar2 = this.GetHPValue_Origin();
                            iVar4 = 0;
                            if ((iVar2) != (0))
                            {
                                iVar4 = (-(iVar15)) / (iVar2);
                            }
                            iVar2 = Mathf.FloorToInt(iVar4);
                            iVar5 = this.GetHPValue_Origin();
                            iVar6 = this.GetHPValue_Origin();
                            iVar7 = this.PODKGCPKEGF.GetMultiHPCount_Current();
                            pBVar16 = ppBVar17;
                            if ((0) < ((iVar7) - ((iVar2) + (1))))
                            {
                                iVar15 = (iVar5) + ((iVar15) + ((iVar6) * (iVar2)));
                                iVar5 = pBVar16.GetMultiHPCount_Current();
                                iVar4 = (iVar5) - ((iVar2) + (1));
                                pBVar16.SetMultiHPCount_Current(iVar4);
                                this.SetHPValue_Current(iVar15);
                                if ((this.PODKGCPKEGF) != (null))
                                {
                                    this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                                    return;
                                }
                                return;
                            }
                            pBVar16.SetMultiHPCount_Current(1);
                        }
                        this.SetHPValue_Current(0);
                        if ((this.PODKGCPKEGF) != (null))
                        {
                            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                            return;
                        }
                        return;
                    }
                }
                else
                {
                    iVar2 = this.GetHPValue_Origin();
                    iVar4 = 0;
                    if ((iVar2) != (0))
                    {
                        iVar4 = (iVar15) / (iVar2);
                    }
                    iVar4 = Mathf.FloorToInt(iVar4);
                    pTVar8 = TableManager.Instance;
                    bVar1 = pTVar8.IsBlockedFunctionControl("138_3_1");
                    if ((!(bVar1)) && GetHPValue_Origin() <= iVar15)
                    {
                        iVar2 = this.GetHPValue_Origin();
                        iVar12 = 0;
                        if ((iVar2) != (0))
                        {
                            iVar12 = (iVar15) / (iVar2);
                        }
                        iVar4 = (iVar4) - (((iVar15) == ((iVar12) * (iVar2))) ? 1 : 0);
                    }
                    iVar2 = this.GetHPValue_Origin();
                    iVar5 = this.PODKGCPKEGF.GetMultiHPCount_Current();
                    iVar6 = ppBVar17.GetMultiHPCount_Default();
                    pBVar16 = ppBVar17;
                    if ((iVar6) < ((iVar5) + (iVar4)))
                    {
                        LAANBJJGDPH = pBVar16.GetMultiHPCount_Default();
                        pBVar16.SetMultiHPCount_Current(LAANBJJGDPH);
                        iVar2 = this.GetHPValue_Origin();
                        this.SetHPValue_Current(iVar2);
                        if ((this.PODKGCPKEGF) != (null))
                        {
                            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                            return;
                        }
                        return;
                    }
                    iVar15 = (int)((iVar15) - ((iVar2) * (iVar4)));
                    iVar2 = pBVar16.GetMultiHPCount_Current();
                    iVar4 = (iVar2) + (iVar4);
                    pBVar16.SetMultiHPCount_Current(iVar4);
                }
            }
            else if (GVar3 != GameDefine.EMultiHPType.NONE)
            {
                if ((this.PODKGCPKEGF) != (null))
                {
                    this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                    return;
                }
                return;
            }
            this.SetHPValue_Current(iVar15);
            if ((this.PODKGCPKEGF) != (null))
            {
                this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                return;
            }
            return;
        }
        if ((BENGKCIABPI) < (0))
        {
            if ((iVar15) < (1))
            {
                iVar4 = -(iVar15);
                if ((-(1)) < (iVar15))
                {
                    iVar4 = iVar15;
                }
                iVar2 = this.GetHPValue_Origin();
                iVar15 = 0;
                if ((iVar2) != (0))
                {
                    iVar15 = (iVar4) / (iVar2);
                }
                iVar2 = Mathf.FloorToInt(iVar15);
                iVar5 = this.GetHPValue_Origin();
                iVar6 = this.GetHPValue_Origin();
                pBVar16 = this.PODKGCPKEGF;
                iVar15 = (int)((((iVar6) * (iVar2)) - (iVar4)) + (iVar5));
                iVar4 = (iVar2) + (1);
                iVar2 = pBVar16.GetMultiHPCount_Current();
                iVar12 = (iVar2) - (iVar4);
                pBVar16.SetMultiHPCount_Current(iVar12);
                this.SetHPValue_Current(iVar15);
            } 
            else
            {
                this.SetHPValue_Current(iVar15);
                iVar4 = 0;
            }
        }
        else
        {
            iVar2 = this.GetHPValue_Origin();
            iVar4 = 0;
            if ((iVar2) != (0))
            {
                iVar4 = (iVar15) / (iVar2);
            }
            iVar4 = Mathf.FloorToInt(iVar4);
            pTVar8 = TableManager.Instance;
            bVar1 = pTVar8.IsBlockedFunctionControl("138_3_1");
            if ((!(bVar1)) && GetHPValue_Origin() <= iVar15)
            {
                iVar2 = this.GetHPValue_Origin();
                iVar12 = 0;
                if ((iVar2) != (0))
                {
                    iVar12 = (iVar15) / (iVar2);
                }
                iVar4 = (iVar4) - (((iVar15) == ((iVar12) * (iVar2))) ? 1 : 0);
            }
            iVar2 = this.GetHPValue_Origin();
            pBVar16 = this.PODKGCPKEGF;
            iVar15 = (iVar15) - ((iVar2) * (iVar4));
            iVar2 = pBVar16.GetMultiHPCount_Current();
            iVar12 = (iVar2) + (iVar4);
            pBVar16.SetMultiHPCount_Current(iVar12);
            this.SetHPValue_Current(iVar15);
        }
        args = new object[6];
        args[0] = "ApplyHPValue_Current iVar4 = ";
        local_54 = iVar4;
        args[1] = local_54;
        args[2] = ", MultiHPCount_Current = ";
        local_58 = ppBVar17.GetMultiHPCount_Current();
        args[3] = local_58;
        args[4] = ", iVar15 HP = ";
        local_64 = iVar15;
        args[5] = local_64;
        message = string.Concat(args);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, null);
        if ((this.PODKGCPKEGF) != (null))
        {
            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
            return;
        }
        return;
    }

    public int GetHPValue_Table()
    {
        ObscuredInt value;
        int iVar1;

        value = this.IPHAGELHNPP.mHPValue;
        iVar1 = value;
        return iVar1;
    }
}