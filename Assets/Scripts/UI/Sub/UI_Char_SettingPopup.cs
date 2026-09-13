using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_SettingPopup : BaseSubUI
{
    private UIToggle MCCJMBJHFMI;
    private UIToggle CBDLHADFOBH;
    private GameObject FGNHAFJMOLG;
    private GameDefine.CharacterObj FHKHNNOKAMK;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        UIToggle pUVar7;
        GameObject pGVar8;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0190");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box/Label_leader/Btn");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        this.MCCJMBJHFMI = pUVar7;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.parent;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0191");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box/Label_Is leader");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0191");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box/Label_Lock/Btn");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        this.CBDLHADFOBH = pUVar7;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.parent;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0192");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box/Label_Is leader");
        pGVar8 = pTVar1.gameObject;
        this.FGNHAFJMOLG = pGVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Save");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_Save");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0112");
        pUVar2.text = pSVar4;
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickSave);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Delete");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_Deletet");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0193");
        pUVar2.text = pSVar4;
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickSell);
        return;
    }

    public void ClickSell()
    {
        int iVar1;
        TableManager pTVar2;
        UserInfo this_00;
        CommonMessageBox pCVar3;
        string pSVar4;
        string pSVar5;
        string ppSVar6;
        string AHFAENKFOJE;

        pTVar2 = TableManager.Instance;
        var auStack_128 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        if ((auStack_128.mGrade) < (3))
        {
            iVar1 = this.FHKHNNOKAMK.mUID;
            this_00 = UserInfo.Instance;
            var auStack_128_1 = this_00.UserInfoObj;
            if ((iVar1) == (auStack_128_1.mRepresentative))
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0020";
            }
            else if ((this.FHKHNNOKAMK).mIs_lock == false)
            {
                if ((this.FHKHNNOKAMK.mLobbyCharNum) < (1))
                {
                    if (((this.FHKHNNOKAMK.mBattle_deck) == (false)) && ((this.FHKHNNOKAMK.mGuild_battle_deck) == (false)))
                    {
                        if ((this.FHKHNNOKAMK.mExpeditionState) == (0))
                        {
                            pTVar2 = TableManager.Instance;
                            pSVar4 = pTVar2.GetDescription("guardianmanage_0029");
                            pTVar2 = TableManager.Instance;
                            var auStack_128_2 = pTVar2.GetCharGradeTable(auStack_128.mBorn_grade, auStack_128.mGrade, auStack_128.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
                            var iStack_54 = auStack_128_2.mSell_value;
                            pTVar2 = TableManager.Instance;
                            if ((pTVar2) != (null))
                            {
                                pSVar5 = pTVar2.GetDescription("guardianmanage_0075");
                                pSVar5 = UtilityClass.StrFormat_1("{0} {1}", iStack_54, pSVar5);
                                pCVar3 = CommonMessageBox.Instance;
                                AHFAENKFOJE = String.Empty;
                                if ((pCVar3) != (null))
                                {
                                    pCVar3.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.GOLD, pSVar4, pSVar5, AHFAENKFOJE, (HAIGDEJKPGC) =>
                                    {
                                        NetworkManager this_00;
                                        List<int> this_01;
                                        HttpData_SellCharacter BMNGCPCMGPJ;

                                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                                        {
                                            return;
                                        }
                                        this_00 = NetworkManager.Instance;
                                        this_01 = new();
                                        this_01.Add(this.FHKHNNOKAMK.mUID);
                                        BMNGCPCMGPJ = new(this_01);
                                        this_00.SendPacket<HttpData_SellCharacter>(BMNGCPCMGPJ, this.ReceiveSellCharacter, true);
                                        return;
                                    });
                                    return;
                                }
                            }
                        }
                        pCVar3 = CommonMessageBox.Instance;
                        pTVar2 = TableManager.Instance;
                        ppSVar6 = "guardianmanage_0515";
                    }
                    else
                    {
                        pCVar3 = CommonMessageBox.Instance;
                        pTVar2 = TableManager.Instance;
                        ppSVar6 = "guardianmanage_0022";
                    }
                }
                else
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    ppSVar6 = "guardianmanage_0224";
                }
            }
            else
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0021";
            }
        }
        else
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            ppSVar6 = "guardianmanage_0254";
        }
        pSVar4 = pTVar2.GetDescription(ppSVar6);
        if ((pCVar3) != (null))
        {
            pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
    }

    public void ClickClose()
    {
        string AACDGMKJPIM;
        bool bVar1;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        UIManager this_03;
        UserInfoObj GStack_118;

        bVar1 = this.MCCJMBJHFMI.value;
        if (bVar1)
        {
            this_00 = UserInfo.Instance;
            GStack_118 = this_00.UserInfoObj;
            if ((GStack_118.mRepresentative) != (this.FHKHNNOKAMK.mUID))
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("guardianmanage_0240");
                AACDGMKJPIM = string.Empty;
                if ((this_01) != (null))
                {
                    this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
                    {
                        UIManager this_00;
                        if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SettingPopup);
                        return;
                    });
                    return;
                }
                return;
            }
        }
        bVar1 = this.CBDLHADFOBH.value;
        if ((bVar1) == ((this.FHKHNNOKAMK.mIs_lock) != (false)))
        {
            this_03 = UIManager.Instance;
            if ((this_03) != (null))
            {
                this_03.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SettingPopup);
                return;
            }
        }
        this_01 = CommonMessageBox.Instance;
        this_02 = TableManager.Instance;
        NIALLLEJJJA = this_02.GetDescription("guardianmanage_0240");
        AACDGMKJPIM = string.Empty;
        if ((this_01) != (null))
        {
            this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
            {
                UIManager this_00;
                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SettingPopup);
                return;
            });
            return;
        }
    }

    public void ClickSave()
    {
        int iVar1;
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        NetworkManager this_01;
        CharacterTableStr GStack_f8;

        pTVar3 = TableManager.Instance;
        GStack_f8 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
        bVar2 = this.MCCJMBJHFMI.value;
        if (bVar2)
        {
            if ((GStack_f8.mMaterial_type) != (0))
            {
                this_00 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                if ((pTVar3) != (null))
                {
                    NIALLLEJJJA = pTVar3.GetDescription("guardianmanage_0252");
                    if ((this_00) != (null))
                    {
                        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                        return;
                    }
                }
            }
            this_01 = NetworkManager.Instance;
            iVar1 = this.FHKHNNOKAMK.mUID;
            var BMNGCPCMGPJ = new HttpData_SetCharRepresentative(iVar1);
            this_01.SendPacket(BMNGCPCMGPJ, this.ReceiveMainChar, true);
        }
        else
        {
            bVar2 = this.CBDLHADFOBH.value;
            if ((bVar2) == ((this.FHKHNNOKAMK.mIs_lock) != (false)))
            {
                return;
            }
            this_01 = NetworkManager.Instance;
            iVar1 = this.FHKHNNOKAMK.mUID;
            var BMNGCPCMGPJ = new HttpData_SetCharLock(iVar1);
            this_01.SendPacket(BMNGCPCMGPJ, this.ReceiveSetCharLock, true);
        }
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        UserInfo this_00;
        Transform pTVar2;
        bool LNENGBAHBKI;
        GameObject pGVar3;
        UserInfoObj GStack_108;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.CBDLHADFOBH.value = (EANLOPNHBIE.mIs_lock) != (false);
        this.MCCJMBJHFMI.value = false;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pGVar3 = this.FGNHAFJMOLG;
        if ((GStack_108.mRepresentative) == (EANLOPNHBIE.mUID))
        {
            UtilityClass.SetActiveSafe(pGVar3, true);
            pTVar2 = this.MCCJMBJHFMI.transform;
            pTVar2 = pTVar2.parent;
            pGVar3 = pTVar2.gameObject;
            LNENGBAHBKI = false;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            pTVar2 = this.MCCJMBJHFMI.transform;
            pTVar2 = pTVar2.parent;
            pGVar3 = pTVar2.gameObject;
            LNENGBAHBKI = true;
        }
        UtilityClass.SetActiveSafe(pGVar3, LNENGBAHBKI);
        return;
    }

    public void ReceiveMainChar(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        UserInfo this_00;
        Dictionary<string, object> IAKILILEHAE;

        bVar2 = GDCDAPAAKAG.ContainsKey("user_data");
        if (bVar2)
        {
            this_00 = UserInfo.Instance;
            IAKILILEHAE = GDCDAPAAKAG["user_data"] as Dictionary<string, object>;
            this_00.UpdateUserInfo(IAKILILEHAE);
        }


        UtilityClass.SetActiveSafe(FGNHAFJMOLG, true);
        var pTVar3 = MCCJMBJHFMI.transform;
        pTVar3 = pTVar3.parent;
        var BGPFPBHEKJL = pTVar3.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);

        var this_01 = UIManager.Instance.GetCurrentMainUI() as UI_Char;
        this_01.Refresh_1();
        if (CBDLHADFOBH.value != FHKHNNOKAMK.mIs_lock)
        {
            NetworkManager.Instance.SendPacket(new HttpData_SetCharLock(FHKHNNOKAMK.mUID), this.ReceiveSetCharLock, true);
        }

        return;
    }

    public void ReceiveSetCharLock(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        UserInfo this_00;
        Dictionary<string, object> DGHADNOFDPD;
        UIManager pUVar3;
        UI_Char this_01;
        UI_Char_Conversion_Popup this_02;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this_00 = UserInfo.Instance;
        DGHADNOFDPD = GDCDAPAAKAG["char"] as Dictionary<string, object>;
        GStack_110 = this_00.UpdateCharacter(DGHADNOFDPD);
        GStack_1d0 = GStack_110;
        this.SetData(GStack_1d0);
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
        var auStack_290 = this.FHKHNNOKAMK;
        GStack_350 = auStack_290;
        this_01.Refresh(GStack_350, false);
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup) as UI_Char_Conversion_Popup;
            GStack_110 = this_01.GetSelectedChar();
            GStack_410 = GStack_110;
            this_02.ClickChar(GStack_410);
        }
        return;
    }

    public void ReceiveSellCharacter(Dictionary<string, object> GDCDAPAAKAG)
    {
        TableManager pTVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        UserInfo this_01;
        UI_Char this_02;
        CharGradeTable GStack_190;
        CharacterTableStr GStack_110;

        pTVar2 = TableManager.Instance;
        GStack_110 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        pTVar2 = TableManager.Instance;
        GStack_190 = pTVar2.GetCharGradeTable(GStack_110.mBorn_grade, GStack_110.mGrade, GStack_110.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        this_00.ShowAddGold(GStack_190.mSell_value);
        this_01 = UserInfo.Instance;
        this_01.RemoveChar(this.FHKHNNOKAMK.mUID);
        pUVar3 = UIManager.Instance;
        this_02 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_02.Refresh(new(), true);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SettingPopup);
        return;
    }
}