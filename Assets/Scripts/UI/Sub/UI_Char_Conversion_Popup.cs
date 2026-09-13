using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Conversion_Popup : BaseSubUI
{
    private UILabel GHBIGGNFJHI;
    private UILabel ICOLIIPFKGN;
    private UI_PortraitInfo LHALJGKIHAE;
    private List<int> GJIMFJJDMGE;
    private int HOFIPDPLIGL;
    private GameObject HJFJNCPABJO;
    private GameObject JKMKEAAMPGD;
    private GameObject KCIIJNPJEHA;
    private GameObject BDGKEIBKAOC;
    private GameObject IDEGAJBBHIB;

    public enum eSTATE
    {
        POSSIBLE = 0,
        HAS_LOCKED_EQUIP = 1,
        CANNOT = 2
    }

    public override void Awake()
    {
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        GameObject pGVar6;
        UI_PortraitInfo this_00;
        UIButton pUVar7;
        UIManager this_01;
        UI_Char this_02;
        List<EventDelegate> pLVar10;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0276");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_SoulStone/Label_Main");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0278");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_SoulStone/Back/Label_Sub");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.GHBIGGNFJHI = pUVar3;
        this.UpdateCurrSoulStone();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Item/Label_Name");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.ICOLIIPFKGN = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/UI_PortraitInfo");
        pGVar6 = pTVar2.gameObject;
        this_00 = pGVar6.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Btn_x");
        pUVar7 = pTVar2.GetComponent<UIButton>();
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, this.CustomBackFunction);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/UI_Char_Conversion_Popup_Btn_conversion_all");
        pUVar7 = pTVar2.GetComponent<UIButton>();
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, this.ClickConversionAll);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/UI_Char_Conversion_Popup_Btn_conversion");
        pUVar7 = pTVar2.GetComponent<UIButton>();
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, this.ClickConversionOne);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/UI_Char_Conversion_Popup_Btn_Help");
        pUVar7 = pTVar2.GetComponent<UIButton>();
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, this.ClickHelp);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Item");
        var pUVar7_1 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar10 = pUVar7_1.onPress;
        EventDelegate.Set(pLVar10, this.ClickSoulStone);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/UI_Char_Conversion_Popup_Btn_conversion_all/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        if ((pTVar4) != (null))
        {
            pSVar5 = pTVar4.GetDescription("guardianmanage_0279");
            pUVar3.text = pSVar5;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/UI_Char_Conversion_Popup_Btn_conversion/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardianmanage_0280");
            pUVar3.text = pSVar5;
            this_01 = UIManager.Instance;
            this_02 = this_01.GetCurrentMainUI() as UI_Char;
            GStack_110 = this_02.GetSelectedChar();
            this.HOFIPDPLIGL = GStack_110.mUID;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/Icon_Setting/Icon_Leader");
            pGVar6 = pTVar2.gameObject;
            this.HJFJNCPABJO = pGVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/Icon_Setting/Icon_Lock");
            pGVar6 = pTVar2.gameObject;
            this.JKMKEAAMPGD = pGVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/Icon_Setting/Icon_Defence");
            pGVar6 = pTVar2.gameObject;
            this.KCIIJNPJEHA = pGVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/Icon_Setting/Icon_Lobby");
            if ((pTVar2) != (null))
            {
                pGVar6 = pTVar2.gameObject;
                this.BDGKEIBKAOC = pGVar6;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Base/Group_Info/Slot_Chracter/Icon_Setting/Icon_Expedition");
                if ((pTVar2) != (null))
                {
                    pGVar6 = pTVar2.gameObject;
                    this.IDEGAJBBHIB = pGVar6;
                    GStack_1d0 = this_02.GetSelectedChar();
                    GStack_290 = GStack_1d0;
                    this.ClickChar(GStack_290);
                    return;
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        return;
    }

    public UI_Char_Conversion_Popup()
    {
        List<int> this_00;

        this_00 = new();
        this.GJIMFJJDMGE = this_00;
        return;
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        bool LNENGBAHBKI;
        UserInfo this_00;
        TableManager this_01;
        string LNENGBAHBKI_00;
        UILabel this_02;
        UI_PortraitInfo this_03;
        GameObject pGVar2;
        UserInfoObj GStack_298;
        CharacterObj GStack_1d0;

        this_03 = this.LHALJGKIHAE;
        this.HOFIPDPLIGL = EANLOPNHBIE.mUID;
        var aiStack_110 = EANLOPNHBIE;
        GStack_1d0 = aiStack_110;
        this_03.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, null);
        pGVar2 = this.HJFJNCPABJO;
        this_00 = UserInfo.Instance;
        GStack_298 = this_00.UserInfoObj;
        iVar1 = EANLOPNHBIE.mUID;
        UtilityClass.SetActiveSafe(pGVar2, (GStack_298.mRepresentative) == (iVar1));
        UtilityClass.SetActiveSafe(this.JKMKEAAMPGD, (EANLOPNHBIE.mIs_lock) != (false));
        pGVar2 = this.KCIIJNPJEHA;
        if ((EANLOPNHBIE.mBattle_deck) == (false))
        {
            LNENGBAHBKI = (EANLOPNHBIE.mGuild_battle_deck) != (false);
        }
        else
        {
            LNENGBAHBKI = true;
        }
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        UtilityClass.SetActiveSafe(this.BDGKEIBKAOC, (EANLOPNHBIE.mLobbyCharNum) != (0));
        UtilityClass.SetActiveSafe(this.IDEGAJBBHIB, (EANLOPNHBIE.mExpeditionState) != (0));
        this_02 = this.ICOLIIPFKGN;
        this_01 = TableManager.Instance;
        var GStack_298_1 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
        LNENGBAHBKI_00 = UtilityClass.StrFormat("x {0}", GStack_298_1.mChangeSoulStone);
        this_02.text = LNENGBAHBKI_00;
        return;
    }

    public void ClickConversionAll()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Bundle);
        return;
    }

    public void ClickConversionOne()
    {
        this.GJIMFJJDMGE.Clear();
        this.GJIMFJJDMGE.Add(this.HOFIPDPLIGL);
        this.Conversion(this.GJIMFJJDMGE);
        return;
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x28488, false, null);
        return;
    }

    public void ClickSoulStone()
    {
        TableManager this_00;
        UIManager this_01;
        UI_Common_MaterialTooltip this_02;

        this_00 = TableManager.Instance;
        var GStack_c0 = this_00.GetGoodsTable(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
        var auStack_78 = GStack_c0;
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
        var auStack_108 = auStack_78;
        var GStack_150 = auStack_108;
        this_02.SetData_1(GStack_150);
        return;
    }

    public void UpdateCurrSoulStone()
    {
        UserInfo this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        int iStack_24;

        iStack_24 = 0;
        this_01 = this.GHBIGGNFJHI;
        this_00 = UserInfo.Instance;
        iStack_24 = this_00.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
        LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_24);
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void Conversion(List<int> GKMEFHBPPKM)
    {
        int BPEEGAMCDDK;
        int iVar1;
        int index;

        var unaff_w23 = 0;
        var unaff_x20 = this;
        int uVar1;
        UI_Char_Conversion_Popup.eSTATE UVar2;
        int iVar3;
        UserInfo pUVar4;
        CommonMessageBox pCVar5;
        TableManager pTVar6;
        string pSVar7;
        string pSVar8;
        string ppSVar9;
        string pSVar11;

        var list = GKMEFHBPPKM;
        index = 0;
        while (true)
        {
            iVar1 = list.Count;
            if ((iVar1) <= (index))
            {
                pUVar4 = UserInfo.Instance;
                uVar1 = pUVar4.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                if ((uVar1) < (unaff_w23))
                {
                    pCVar5 = CommonMessageBox.Instance;
                    pTVar6 = TableManager.Instance;
                    pSVar7 = pTVar6.GetDescription("common_msg0009");
                    pSVar11 = string.Empty;
                    pCVar5.ShowYesNo(pSVar7, pSVar11, pSVar11, (HAIGDEJKPGC) =>
                    {
                        UIManager this_00;
                        UI_Shop this_01;
                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                            this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                            this_01.SetFocus(1.0f);
                            return;
                        }
                        return;
                    });
                    return;
                }
                UVar2 = this.IsAbleToConversion(unaff_x20.HOFIPDPLIGL);
                if ((UVar2) == (eSTATE.HAS_LOCKED_EQUIP))
                {
                    pCVar5 = CommonMessageBox.Instance;
                    pTVar6 = TableManager.Instance;
                    ppSVar9 = "guardianmanage_0289";
                }
                else
                {
                    if ((UVar2) != (eSTATE.CANNOT))
                    {
                        pUVar4 = UserInfo.Instance;
                        iVar3 = pUVar4.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
                        var before = iVar3;
                        var after = 0;
                        pTVar6 = TableManager.Instance;
                        pSVar7 = pTVar6.GetDescription("guardianmanage_0137");
                        pSVar7 = UtilityClass.StrFormat_1("{0}{1}", unaff_w23, pSVar7);
                        pTVar6 = TableManager.Instance;
                        pSVar11 = pTVar6.GetDescription("guardianmanage_0285");
                        pTVar6 = TableManager.Instance;
                        pSVar8 = pTVar6.GetDescription("guardianmanage_0290");
                        pCVar5 = CommonMessageBox.Instance;
                        pSVar11 = UtilityClass.StrFormat_1("{0}\n{1}\n", pSVar11, pSVar8);
                        pTVar6 = TableManager.Instance;
                        pSVar8 = pTVar6.GetDescription("common0003");
                        pCVar5.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.GOLD, pSVar11, pSVar7, pSVar8, (HAIGDEJKPGC) =>
                        {
                            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }

                            // inlined 'act' since it's not used elsewhere
                            NetworkManager this_00;
                            HttpData_SetCharDisassemble this_01;
                            List<int> DLBPINJBHLD;

                            this_00 = NetworkManager.Instance;
                            DLBPINJBHLD = list;
                            this_01 = new(DLBPINJBHLD);
                            this_00.SendPacket<HttpData_SetCharDisassemble>(this_01, (KPKFOPLHEJN) =>
                            {
                                int iVar2;
                                UIManager pUVar3;
                                UI_Char this_00;
                                UserInfo pUVar5;
                                UI_Char_Conversion_Result this_01;
                                CharacterObj EANLOPNHBIE;
                                int index;
                                List<int> this_03;
                                CharacterObj GStack_360;
                                CharacterObj GStack_2a0;
                                CharacterObj GStack_1e0;

                                index = 0;
                                while (true)
                                {
                                    iVar2 = list.Count;
                                    if ((iVar2) <= (index))
                                    {
                                        break;
                                    }
                                    pUVar5 = UserInfo.Instance;
                                    iVar2 = list[index];
                                    pUVar5.RemoveChar(iVar2);
                                    index = (index) + (1);
                                }
                                pUVar3 = UIManager.Instance;
                                this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
                                GStack_1e0 = new();
                                EANLOPNHBIE = GStack_1e0;
                                this_00.Refresh(EANLOPNHBIE, true);
                                this.UpdateCurrSoulStone();
                                this_03 = this.GJIMFJJDMGE;
                                this_03.Clear();
                                pUVar5 = UserInfo.Instance;
                                iVar2 = pUVar5.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
                                after = iVar2;
                                pUVar3 = UIManager.Instance;
                                this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Result) as UI_Char_Conversion_Result;
                                this_01.Set((after) - (before));
                                GStack_2a0 = this_00.GetSelectedChar();
                                GStack_360 = GStack_2a0;
                                this.ClickChar(GStack_360);
                                return;
                            }, true);
                            return;
                        });
                        return;
                    }
                    pCVar5 = CommonMessageBox.Instance;
                    pTVar6 = TableManager.Instance;
                    ppSVar9 = "guardianmanage_0281";
                }
                pSVar7 = pTVar6.GetDescription(ppSVar9);
                pSVar11 = String.Empty;
                pTVar6 = TableManager.Instance;
                pSVar8 = pTVar6.GetDescription("common0003");
                pCVar5.ShowOk(pSVar7, pSVar11, pSVar8, null);
                return;
            }
            BPEEGAMCDDK = list[index];
            unaff_w23 += this.GetCalculateNeedGold(BPEEGAMCDDK);
            index = (index) + (1);
        }
    }

    public int GetCalculateNeedGold(int BPEEGAMCDDK)
    {
        UserInfo this_00;
        TableManager pTVar1;
        CharGradeTable GStack_238;
        CharacterTableStr GStack_1b8;
        CharacterObj GStack_100;

        this_00 = UserInfo.Instance;
        GStack_100 = this_00.GetCharObj(BPEEGAMCDDK);
        pTVar1 = TableManager.Instance;
        GStack_1b8 = pTVar1.GetCharacterTable(GStack_100.mID);
        pTVar1 = TableManager.Instance;
        GStack_238 = pTVar1.GetCharGradeTable(GStack_1b8.mBorn_grade, GStack_1b8.mGrade, GStack_1b8.mAttackRangeTableID, GStack_1b8.mLegendType);
        return GStack_238.mCha_gold_price;
    }

    public eSTATE IsAbleToConversion(int BPEEGAMCDDK)
    {
        bool uVar1;
        eSTATE UVar2;
        int iVar3;
        UserInfo pUVar4;
        TableManager this_00;
        List<EquipmentObj> this_01;

        pUVar4 = UserInfo.Instance;
        var auStack_360 = pUVar4.GetCharObj(BPEEGAMCDDK);
        var iStack_120 = auStack_360;
        this_00 = TableManager.Instance;
        var GStack_1d8 = this_00.GetCharacterTable(iStack_120.mID);
        uVar1 = iStack_120.Equals(new CharacterObj());
        UVar2 = eSTATE.CANNOT;
        if ((((2) < (GStack_1d8.mBorn_grade)) && ((GStack_1d8.mMaterial_type) == (0))) && ((!uVar1) != false))
        {
            pUVar4 = UserInfo.Instance;
            var GStack_360 = pUVar4.UserInfoObj;
            if ((((GStack_360.mRepresentative) == (iStack_120.mUID)) || ((iStack_120.mIs_lock) != false)) || (((iStack_120.mExpeditionState) != (0)) || (((iStack_120.mBattle_deck) != false) || ((iStack_120.mGuild_battle_deck) != false))))
            {
                UVar2 = eSTATE.CANNOT;
            }
            else
            {
                UVar2 = eSTATE.CANNOT;
                if (((GStack_1d8.mCombination) != (1)) && ((GStack_1d8.mLegendType) == (0)) && iStack_120.mLobbyCharNum == 0)
                {
                    pUVar4 = UserInfo.Instance;
                    this_01 = pUVar4.GetInstalledEquips(BPEEGAMCDDK);
                    iVar3 = this_01.Count;
                    if ((iVar3) < (1))
                    {
                        pUVar4 = UserInfo.Instance;
                        var auStack_360_2 = pUVar4.GetEquipCostumeStr(BPEEGAMCDDK);
                        UVar2 = (0) < (auStack_360_2.mTableID) ? eSTATE.HAS_LOCKED_EQUIP : eSTATE.POSSIBLE;
                    }
                    else
                    {
                        UVar2 = eSTATE.HAS_LOCKED_EQUIP;
                    }
                }
            }
        }
        return UVar2;
    }
}