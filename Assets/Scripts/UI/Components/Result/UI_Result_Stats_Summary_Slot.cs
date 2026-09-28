using Google.Protobuf.WellKnownTypes;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;

public class UI_Result_Stats_Summary_Slot : MonoBehaviour
{
    public GameDefine.BattleChartStr _KGCCDPEKGJH_k__BackingField; // 0x18
    public int _OFMEKMBOEKI_k__BackingField; // 0x48
    private List<Column> NHNLMOJBDEJ; // 0x50
    private TweenTransform IOFNFBOPFJB; // 0x58


    public struct Column
    {
        public GameObject mGoBackground; // 0x00
        public UILabel mLbNormal; // 0x08
        public UILabel mLbNo1; // 0x10
    }

    public void Init(CharacterObj EANLOPNHBIE, BattleChartStr GMIBDMICMBP)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        float fVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        TweenTransform pTVar12;
        Transform pTVar13;
        GameObject pGVar14;
        UI_PortraitInfo this_00;
        UILabel pUVar15;
        UILabel pUVar16;
        Column UStack_240;
        Column UStack_228;
        Column UStack_210;
        CharacterObj GStack_1f8;
        Column UStack_78;

        this._OFMEKMBOEKI_k__BackingField = EANLOPNHBIE.mUID;
        iVar4 = GMIBDMICMBP.mTotalDefenseDamageValue;
        fVar5 = GMIBDMICMBP.mTotalDefensePercent;
        iVar6 = GMIBDMICMBP.mMaxAttackValue;
        iVar7 = GMIBDMICMBP.mTotalDamageValue;
        iVar1 = GMIBDMICMBP.mTotalAssistValue;
        iVar2 = GMIBDMICMBP.mTotalHealValue;
        iVar3 = GMIBDMICMBP.mTotalGiveHealValue;
        iVar8 = GMIBDMICMBP.mJoinCoopCount;
        iVar9 = GMIBDMICMBP.mTotalAttackValue;
        iVar10 = GMIBDMICMBP.mUseSkillCount;
        iVar11 = GMIBDMICMBP.mUseMoveCount;
        this._KGCCDPEKGJH_k__BackingField.mTotalBossShieldDamageValue = GMIBDMICMBP.mTotalBossShieldDamageValue;
        this._KGCCDPEKGJH_k__BackingField.mTotalAssistValue = iVar1;
        this._KGCCDPEKGJH_k__BackingField.mTotalHealValue = iVar2;
        this._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue = iVar3;
        this._KGCCDPEKGJH_k__BackingField.mTotalDefenseDamageValue = iVar4;
        this._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent = fVar5;
        this._KGCCDPEKGJH_k__BackingField.mMaxAttackValue = iVar6;
        this._KGCCDPEKGJH_k__BackingField.mTotalDamageValue = iVar7;
        this._KGCCDPEKGJH_k__BackingField.mJoinCoopCount = iVar8;
        this._KGCCDPEKGJH_k__BackingField.mTotalAttackValue = iVar9;
        this._KGCCDPEKGJH_k__BackingField.mUseSkillCount = iVar10;
        this._KGCCDPEKGJH_k__BackingField.mUseMoveCount = iVar11;
        pTVar12 = this.GetComponent<TweenTransform>();
        this.IOFNFBOPFJB = pTVar12;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Portrait/UI_PortraitInfo");
        pGVar14 = pTVar13.gameObject;
        this_00 = pGVar14.AddComponent<UI_PortraitInfo>();
        this_00.Init();
        var auStack_138 = EANLOPNHBIE;
        GStack_1f8 = auStack_138;
        this_00.SetData(GStack_1f8, GameDefine.EPARTY_TYPE.USER, null);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Bg_Over");
        pGVar14 = pTVar13.gameObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Label_Normal");
        pUVar15 = pTVar13.GetComponent<UILabel>();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Label_No1");
        pUVar16 = pTVar13.GetComponent<UILabel>();
        UStack_210.mGoBackground = pGVar14;
        UStack_210.mLbNormal = pUVar15;
        UStack_210.mLbNo1 = pUVar16;
        this.SetText(UStack_210, GMIBDMICMBP.mUseSkillCount);
        UStack_78.mGoBackground = pGVar14;
        UStack_78.mLbNormal = pUVar15;
        UStack_78.mLbNo1 = pUVar16;
        this.NHNLMOJBDEJ.Add(UStack_78);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Bg_Over");
        pGVar14 = pTVar13.gameObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Label_Normal");
        pUVar15 = pTVar13.GetComponent<UILabel>();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Label_No1");
        pUVar16 = pTVar13.GetComponent<UILabel>();
        UStack_228.mGoBackground = pGVar14;
        UStack_228.mLbNormal = pUVar15;
        UStack_228.mLbNo1 = pUVar16;
        this.SetText(UStack_228, GMIBDMICMBP.mUseMoveCount);
        UStack_78.mGoBackground = pGVar14;
        UStack_78.mLbNormal = pUVar15;
        UStack_78.mLbNo1 = pUVar16;
        this.NHNLMOJBDEJ.Add(UStack_78);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value3/Bg_Over");
        pGVar14 = pTVar13.gameObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value3/Label_Normal");
        pUVar15 = pTVar13.GetComponent<UILabel>();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value3/Label_No1");
        pUVar16 = pTVar13.GetComponent<UILabel>();
        UStack_240.mGoBackground = pGVar14;
        UStack_240.mLbNormal = pUVar15;
        UStack_240.mLbNo1 = pUVar16;
        this.SetText(UStack_240, GMIBDMICMBP.mJoinCoopCount);
        UStack_78.mGoBackground = pGVar14;
        UStack_78.mLbNormal = pUVar15;
        UStack_78.mLbNo1 = pUVar16;
        this.NHNLMOJBDEJ.Add(UStack_78);
        return;
    }


    public UI_Result_Stats_Summary_Slot()
    {
        List<Column> this_00;

        this_00 = new();
        this.NHNLMOJBDEJ = this_00;
        return;
    }

    public void SetText(Column BAECHAPIMFI, int FFKGAOKGKID)
    {
        string pSVar1;
        UILabel pUVar2;
        int iStack_34;

        iStack_34 = FFKGAOKGKID;
        pUVar2 = BAECHAPIMFI.mLbNo1;
        pSVar1 = Inlined.FUN_024e6208(iStack_34, "N0");
        pUVar2.text = pSVar1;
        pUVar2 = BAECHAPIMFI.mLbNormal;
        pSVar1 = Inlined.FUN_024e6208(iStack_34, "N0");
        pUVar2.text = pSVar1;
        return;
    }

    public void MovePos(Transform OHJPMCMDAFE, bool DEGGANFGBPI)
    {
        List<EventDelegate> GKMEFHBPPKM;

        this.IOFNFBOPFJB.to = OHJPMCMDAFE;
        this.IOFNFBOPFJB.ResetToBeginning();
        this.IOFNFBOPFJB.PlayForward();
        var duration = this.IOFNFBOPFJB.duration;
        if (DEGGANFGBPI)
        {
            this.IOFNFBOPFJB.duration = 0.0f;
        }
        GKMEFHBPPKM = this.IOFNFBOPFJB.onFinished;
        // binds this.IOFNFBOPFJB.duration
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            TweenTransform pTVar1;
            pTVar1 = this.IOFNFBOPFJB;
            pTVar1.duration = duration;
            return;
        });
        return;
    }

    public void SetBackground(UI_Result_Stats_Summary.eTAB OJONMFMKKMO)
    {
        int iVar1;
        int index;
        List<Column> this_00;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((this_00) == (null))
            {
                break;
            }
            if ((iVar1) <= (index))
            {
                UStack_68 = this_00[(int)OJONMFMKKMO];
                UStack_68.mGoBackground.SetActive(true);
                return;
            }
            UStack_68 = this_00[index];
            UStack_68.mGoBackground.SetActive(false);
            index = (index) + (1);
        }
    }

    public void SetNo1(UI_Result_Stats_Summary.eTAB OJONMFMKKMO, bool CLKPBIDJEKB)
    {
        int iVar1;
        GameObject pGVar2;
        int index;
        List<Column> this_00;
        Column UStack_80;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((iVar1) <= (index))
            {
                break;
            }
            UStack_68 = this_00[index];
            pGVar2 = UStack_68.mLbNormal.gameObject;
            pGVar2.SetActive(true);
            UStack_80 = this.NHNLMOJBDEJ[index];
            pGVar2 = UStack_80.mLbNo1.gameObject;
            pGVar2.SetActive(false);
            index = (index) + (1);
        }
        UStack_68 = this_00[(int)OJONMFMKKMO];
        pGVar2 = UStack_68.mLbNormal.gameObject;
        pGVar2.SetActive(!CLKPBIDJEKB);
        UStack_80 = this.NHNLMOJBDEJ[(int)OJONMFMKKMO];
        pGVar2 = UStack_80.mLbNo1.gameObject;
        pGVar2.SetActive(CLKPBIDJEKB);
        return;
    }

    public void SetBackground_1(UI_Result_Stats_Summary02.eTAB OJONMFMKKMO)
    {
        int iVar1;
        int index;
        List<Column> this_00;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((this_00) == (null))
            {
                break;
            }
            if ((iVar1) <= (index))
            {
                UStack_68 = this_00[(int)OJONMFMKKMO];
                UStack_68.mGoBackground.SetActive(true);
                return;
            }
            UStack_68 = this_00[index];
            UStack_68.mGoBackground.SetActive(false);
            index = (index) + (1);
        }
    }

    public void SetNo1_1(UI_Result_Stats_Summary02.eTAB OJONMFMKKMO, bool CLKPBIDJEKB)
    {
        int iVar1;
        GameObject pGVar2;
        int index;
        List<Column> this_00;
        Column UStack_80;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((iVar1) <= (index))
            {
                break;
            }
            UStack_68 = this_00[index];
            pGVar2 = UStack_68.mLbNormal.gameObject;
            pGVar2.SetActive(true);
            UStack_80 = this.NHNLMOJBDEJ[index];
            pGVar2 = UStack_80.mLbNo1.gameObject;
            pGVar2.SetActive(false);
            index = (index) + (1);
        }
        UStack_68 = this_00[(int)OJONMFMKKMO];
        pGVar2 = UStack_68.mLbNormal.gameObject;
        pGVar2.SetActive(!CLKPBIDJEKB);
        UStack_80 = this.NHNLMOJBDEJ[(int)OJONMFMKKMO];
        pGVar2 = UStack_80.mLbNo1.gameObject;
        pGVar2.SetActive(CLKPBIDJEKB);
        return;
    }

    public void Init02(CharacterObj EANLOPNHBIE, BattleChartStr GMIBDMICMBP)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        float fVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        TweenTransform pTVar12;
        Transform pTVar13;
        GameObject pGVar14;
        UI_PortraitInfo this_00;
        UILabel pUVar15;
        UILabel pUVar16;
        Column UStack_228;
        Column UStack_210;
        CharacterObj GStack_1f8;
        Column UStack_78;

        this._OFMEKMBOEKI_k__BackingField = EANLOPNHBIE.mUID;
        iVar4 = GMIBDMICMBP.mTotalDefenseDamageValue;
        fVar5 = GMIBDMICMBP.mTotalDefensePercent;
        iVar6 = GMIBDMICMBP.mMaxAttackValue;
        iVar7 = GMIBDMICMBP.mTotalDamageValue;
        iVar1 = GMIBDMICMBP.mTotalAssistValue;
        iVar2 = GMIBDMICMBP.mTotalHealValue;
        iVar3 = GMIBDMICMBP.mTotalGiveHealValue;
        iVar8 = GMIBDMICMBP.mJoinCoopCount;
        iVar9 = GMIBDMICMBP.mTotalAttackValue;
        iVar10 = GMIBDMICMBP.mUseSkillCount;
        iVar11 = GMIBDMICMBP.mUseMoveCount;
        this._KGCCDPEKGJH_k__BackingField.mTotalBossShieldDamageValue = GMIBDMICMBP.mTotalBossShieldDamageValue;
        this._KGCCDPEKGJH_k__BackingField.mTotalAssistValue = iVar1;
        this._KGCCDPEKGJH_k__BackingField.mTotalHealValue = iVar2;
        this._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue = iVar3;
        this._KGCCDPEKGJH_k__BackingField.mTotalDefenseDamageValue = iVar4;
        this._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent = fVar5;
        this._KGCCDPEKGJH_k__BackingField.mMaxAttackValue = iVar6;
        this._KGCCDPEKGJH_k__BackingField.mTotalDamageValue = iVar7;
        this._KGCCDPEKGJH_k__BackingField.mJoinCoopCount = iVar8;
        this._KGCCDPEKGJH_k__BackingField.mTotalAttackValue = iVar9;
        this._KGCCDPEKGJH_k__BackingField.mUseSkillCount = iVar10;
        this._KGCCDPEKGJH_k__BackingField.mUseMoveCount = iVar11;
        pTVar12 = this.GetComponent<TweenTransform>();
        this.IOFNFBOPFJB = pTVar12;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Portrait/UI_PortraitInfo");
        pGVar14 = pTVar13.gameObject;
        this_00 = pGVar14.AddComponent<UI_PortraitInfo>();
        this_00.Init();
        var auStack_138 = EANLOPNHBIE;
        GStack_1f8 = auStack_138;
        this_00.SetData(GStack_1f8, EPARTY_TYPE.USER, null);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Bg_Over");
        pGVar14 = pTVar13.gameObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Label_Normal");
        pUVar15 = pTVar13.GetComponent<UILabel>();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value1/Label_No1");
        pUVar16 = pTVar13.GetComponent<UILabel>();
        UStack_210.mGoBackground = pGVar14;
        UStack_210.mLbNormal = pUVar15;
        UStack_210.mLbNo1 = pUVar16;
        this.SetText(UStack_210, GMIBDMICMBP.mUseSkillCount);
        UStack_78.mGoBackground = pGVar14;
        UStack_78.mLbNormal = pUVar15;
        UStack_78.mLbNo1 = pUVar16;
        this.NHNLMOJBDEJ.Add(UStack_78);
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Bg_Over");
        pGVar14 = pTVar13.gameObject;
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Label_Normal");
        pUVar15 = pTVar13.GetComponent<UILabel>();
        pTVar13 = this.transform;
        pTVar13 = pTVar13.Find("Value2/Label_No1");
        pUVar16 = pTVar13.GetComponent<UILabel>();
        UStack_228.mGoBackground = pGVar14;
        UStack_228.mLbNormal = pUVar15;
        UStack_228.mLbNo1 = pUVar16;
        this.SetText(UStack_228, GMIBDMICMBP.mJoinCoopCount);
        UStack_78.mGoBackground = pGVar14;
        UStack_78.mLbNormal = pUVar15;
        UStack_78.mLbNo1 = pUVar16;
        this.NHNLMOJBDEJ.Add(UStack_78);
        return;
    }
}