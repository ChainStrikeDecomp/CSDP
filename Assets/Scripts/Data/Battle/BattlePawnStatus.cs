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

}