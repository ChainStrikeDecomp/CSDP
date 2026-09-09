using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Summon_Select_CharacterOk : BaseSubUI
{
    public UI_PortraitInfo mPortrait;
    private UI_Summon CAGAMGOHHOE;
    private GameDefine.CharacterTableStr BNLKLGBLHPN;
    private GameDefine.SummonInfoStr PMKAFBJIKHL;

    public override void Awake()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_PortraitInfo this_01;
        UIButton pUVar2;
        UILabel this_02;
        TableManager this_03;
        string LNENGBAHBKI;
        List<EventDelegate> pLVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Slot/UI_PortraitInfo");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_PortraitInfo>();
        this.mPortrait = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Close");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar4 = pUVar2.onClick;
        EventDelegate.Set(pLVar4, this.OnButtonClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Summon_Select_CharacterOk_Btn_Ok");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar4 = pUVar2.onClick;
        EventDelegate.Set(pLVar4, this.OnButtonOk);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Summon_Select_CharacterOk_Btn_Ok/Label_Ok");
        this_02 = pTVar1.GetComponent<UILabel>();
        this_03 = TableManager.Instance;
        LNENGBAHBKI = this_03.GetDescription("lobby_0002");
        this_02.text = LNENGBAHBKI;
        return;
    }

    public void Init(SummonInfoStr KDKDABOMHEC, CharacterTableStr OAPADMMDIGJ, UI_Summon LLHGOKOKLFA)
    {
        Transform pTVar1;
        UILabel pUVar2;
        string pSVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        UI_PortraitInfo this_01;
        CharacterAttackRangeTableStr GStack_248;
        int iStack_214;

        this.PMKAFBJIKHL = KDKDABOMHEC;
        this.CAGAMGOHHOE = LLHGOKOKLFA;
        this.BNLKLGBLHPN = OAPADMMDIGJ;
        this_01 = this.mPortrait;
        var auStack_108 = this.BNLKLGBLHPN;
        var GStack_1e8 = auStack_108;
        this_01.SetData_1(GStack_1e8, GameDefine.EPARTY_TYPE.USER, 1, new());
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Summon_Select_CharacterOk_Btn_Ok/Label_Ok/Label_Item");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        iStack_214 = KDKDABOMHEC.mGoldValue;
        pSVar3 = string.Format("x {0}", iStack_214);
        pUVar2.text = pSVar3;
        this_00 = TableManager.Instance;
        GStack_248 = this_00.GetAttackRangeTable(this.BNLKLGBLHPN.mAttackRangeTableID);
        pSVar3 = UIUtilityClass.GetAttackRangeTypeDescription(GStack_248.mAttackRangeTypeEnum);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        LNENGBAHBKI = UIUtilityClass.GetFormatDescription_1("summon_0145", this.BNLKLGBLHPN.mCharNameStr, pSVar3);
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar3 = UIUtilityClass.GetFormatDescription_1("summon_0146", this.BNLKLGBLHPN.mCharNameStr, pSVar3);
        pUVar2.text = pSVar3;
        return;
    }

    public void OnButtonOk()
    {
        int iVar1;
        UserInfo pUVar2;
        UIManager pUVar3;
        EGAME_GOODS_TYPE JJCBDGAEEIK;
        UI_Summon this_00;
        SummonInfoStr GStack_180;

        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetGoodsCount(this.PMKAFBJIKHL.mPriceType);
        if ((iVar1) < (this.PMKAFBJIKHL.mPriceValue))
        {
            JJCBDGAEEIK = this.PMKAFBJIKHL.mPriceType;
        }
        else
        {
            pUVar2 = UserInfo.Instance;
            iVar1 = pUVar2.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
            if ((this.PMKAFBJIKHL.mGoldValue) <= (iVar1))
            {
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_Character);
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterDirection);
                pUVar3 = UIManager.Instance;
                if ((pUVar3) != (null))
                {
                    pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterOk);
                    this_00 = this.CAGAMGOHHOE;
                    var auStack_e0 = this.PMKAFBJIKHL;
                    iVar1 = this.BNLKLGBLHPN.mID;
                    if ((this_00) != (null))
                    {
                        GStack_180 = auStack_e0;
                        this_00.StartSummonBySelectTicket(GStack_180, iVar1);
                        return;
                    }
                }
            }
            JJCBDGAEEIK = EGAME_GOODS_TYPE.GOLD;
        }
        UIUtilityClass.ShowNotEnoughGoodsPopup(JJCBDGAEEIK, null, null);
        return;
    }

    public void OnButtonClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterOk);
        return;
    }
}