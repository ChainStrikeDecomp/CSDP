using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Costume_Char_Popup_Use : UI_Costume_Char_Popup_Base
{
    private UIToggle CBDLHADFOBH;
    private UIButton EKEOEHEBONF;
    private UIButton CLEJLLHAJKF;
    private GameDefine.EquipmentCostumeStr BKGAIFJBKHI;
    private WaitForSeconds KGOLNKHFKEM;

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UIToggle pUVar5;
        UIButton pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        WaitForSeconds this_00;
        GameTableDataStr GVar12;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Lock");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.EKEOEHEBONF = pUVar3;
        EventDelegate.Set(pUVar3.onClick, ClickLock);
        pUVar5 = this.EKEOEHEBONF.GetComponent<UIToggle>();
        this.CBDLHADFOBH = pUVar5;
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Preview");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0611");
        pUVar7.text = pSVar9;
        EventDelegate.Set(pUVar6.onClick, ClickPreview);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Clear");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.CLEJLLHAJKF = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0067");
        pUVar7.text = pSVar9;
        EventDelegate.Set(this.CLEJLLHAJKF.onClick, ClickClear);
        pTVar1 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Ability");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6.onClick, ClickAbility);
        EventDelegate.Set(this.EFJNFLEILFD.onClick, ClickClose);
        pTVar8 = TableManager.Instance;
        GVar12 = pTVar8.GetGameInfo(0x4963c, 0);
        this_00 = new((GVar12.mValue01) / (1000.0f));
        this.KGOLNKHFKEM = this_00;
        return;
    }

    public void ClickPreview()
    {
        UIManager pUVar2;
        UI_Char this_00;
        UI_Costume_Char_Popup this_01;
        EquipmentCostumeStr GStack_90;

        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetCurrentMainUI() as UI_Char;
        this_00.Set3DCharPositionActive(false);
        pUVar2 = UIManager.Instance;
        this_01 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup) as UI_Costume_Char_Popup;
        GStack_90 = this.NAJMBBMFFAI;
        this_01.InitPawn_2(GStack_90, null);
        return;
    }

    public void ClickAbility()
    {
        UIManager this_00;
        UI_Collection_Effect_State_Popup this_01;
        EquipmentCostumeStr GStack_80;

        Debug.Log("ClickAbility");
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup) as UI_Collection_Effect_State_Popup;
        GStack_80 = this.NAJMBBMFFAI;
        this_01.SetCostumeObj(GStack_80, UI_Collection_Effect_State_Popup.eTYPE.COSTUME_USE);
        return;
    }

    public void ClickClear()
    {
        EquipmentCostumeStr pGVar1;
        UserInfo pUVar6;
        TableManager pTVar11;
        string NIALLLEJJJA;
        CommonMessageBox this_01;
        string AACDGMKJPIM;

        pUVar6 = UserInfo.Instance;
        var GStack_e8 = pUVar6.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        
        this.BKGAIFJBKHI = GStack_e8;
        pGVar1 = this.BKGAIFJBKHI;
        var uVar9 = pGVar1.Equals(new EquipmentCostumeStr());
        if (!uVar9)
        {
            pTVar11 = TableManager.Instance;
            NIALLLEJJJA = pTVar11.GetDescription("guardianmanage_0205");
            pTVar11 = TableManager.Instance;
            var GStack_e8_00 = pTVar11.GetEquipmentCostumeTable(this.BKGAIFJBKHI.mTableID);
            var nPrice = GStack_e8_00.mReleasePrice;
            pUVar6 = UserInfo.Instance;
            var GStack_98 = pUVar6.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
            var lStack_70 = GStack_98;
            uVar9 = lStack_70.Equals(new GmsHotTimeEventObj());
            if (!uVar9)
            {
                nPrice = 0;
            }
            this_01 = CommonMessageBox.Instance;
            AACDGMKJPIM = Inlined.FUN_024e6208(nPrice, "N0");
            this_01.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action KMMBCADGIMN) =>
            {
                bool bVar1;
                int iVar2;
                UserInfo pUVar3;
                EquipmentCostumeStr[] pGVar4;
                NetworkManager this_00;
                HttpData_SetCostumeUninstall this_01;
                CommonMessageBox this_03;
                TableManager this_04;
                string NIALLLEJJJA;
                CharacterObj GStack_1c0;

                if ((KMMBCADGIMN) == (UI_MessageBox.Action.Yes))
                {
                    pUVar3 = UserInfo.Instance;
                    iVar2 = pUVar3.GetMaxCostumeCount();
                    pUVar3 = UserInfo.Instance;
                    var auStack_100 = this.FHKHNNOKAMK;
                    GStack_1c0 = auStack_100;
                    pGVar4 = pUVar3.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, GStack_1c0);
                    if ((pGVar4.Length) < (iVar2))
                    {
                        iVar2 = nPrice;
                        bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar2);
                        if (bVar1)
                        {
                            this_00 = NetworkManager.Instance;
                            iVar2 = this.BKGAIFJBKHI.mUID;
                            this_01 = new(iVar2);
                            this_00.SendPacket<HttpData_SetCostumeUninstall>(this_01, this.ReceiveUninstall, true);
                        }
                        else
                        {
                            UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                        }
                    }
                    else
                    {
                        this_03 = CommonMessageBox.Instance;
                        this_04 = TableManager.Instance;
                        NIALLLEJJJA = this_04.GetDescription("equip_full_05");
                        this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    }
                }
                return;
            });
        }
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use);
        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
            return;
        }
        return;
    }

    public void ClickLock()
    {
        int PGGFKLCBGHP;
        UIManager this_00;
        IEnumerator routine;
        NetworkManager this_01;
        HttpData_SetCostumeLock this_02;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        routine = this.EnableRefreshCoroutine();
        this.StartCoroutine(routine);
        this_01 = NetworkManager.Instance;
        PGGFKLCBGHP = this.NAJMBBMFFAI.mUID;
        this_02 = new(PGGFKLCBGHP);
        this_01.SendPacket<HttpData_SetCostumeLock>(this_02, (Dictionary<string, object> GDCDAPAAKAG) =>
        {
            bool bVar2;
            UserInfo pUVar3;
            Dictionary<string, object> NJHDLAAILAP;
            UIManager this_00;
            EquipmentCostumeStr GStack_68;

            bVar2 = GDCDAPAAKAG.ContainsKey("costume_obj");
            if (!(bVar2))
            {
                return;
            }
            pUVar3 = UserInfo.Instance;
            NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
            pUVar3.UpdateCostume(NJHDLAAILAP, false);
            if ((this.DOOJBFIENFG) != (null))
            {
                this.DOOJBFIENFG.Invoke(this.NAJMBBMFFAI.mUID);
            }
            pUVar3 = UserInfo.Instance;
            GStack_68 = pUVar3.GetCostumeStr(this.NAJMBBMFFAI.mUID);
            this.CBDLHADFOBH.value = (GStack_68.mLock) != (false);
            if ((this.PGEGLPOPJAN) != (null))
            {
                this.PGEGLPOPJAN.SetLock((GStack_68.mLock) != (false));
                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    return;
                }
            }
        }, true);
        return;
    }

    public override void SetData(CharacterObj EANLOPNHBIE, EquipmentCostumeStr NJHDLAAILAP, bool KCIHJIMHDDA, Action PJHADGLDCNE, Action<int> MNENCCOOJKB)
    {
        var auStack_130 = EANLOPNHBIE;
        this.FHKHNNOKAMK = auStack_130;
        this.ICEOKCMKBKM = PJHADGLDCNE;
        this.DOOJBFIENFG = MNENCCOOJKB;
        var uStack_70 = NJHDLAAILAP;
        base.SetCostumeData(uStack_70);
        this.CBDLHADFOBH.value = (NJHDLAAILAP.mLock) != (false);
        return;
    }

    public override void SetCostumeData(EquipmentCostumeStr NJHDLAAILAP)
    {
        EquipmentCostumeStr GStack_40;

        GStack_40 = NJHDLAAILAP;
        base.SetCostumeData(GStack_40);
        return;
    }

    public IEnumerator EnableRefreshCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        WaitForSeconds pWVar4;
        UIButton pUVar5;
        UI_Costume_Char_Popup_Use pUVar6;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                pUVar6 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar5 = pUVar6.EKEOEHEBONF;
                    pUVar5.isEnabled = true;
                    pWVar4 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pUVar5 = pUVar6.EKEOEHEBONF;
                    pUVar5.isEnabled = false;
                    pWVar4 = pUVar6.KGOLNKHFKEM;
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = pWVar4;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void ReceiveUninstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        Dictionary<string, object> NJHDLAAILAP;
        UIManager pUVar3;
        UI_Char this_00;

        pUVar2 = UserInfo.Instance;
        pUVar2.UnInstallCostumeToChar(this.NAJMBBMFFAI.mUID, true);
        pUVar2 = UserInfo.Instance;
        NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
        pUVar2.UpdateCostume(NJHDLAAILAP, true);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_00.RefreshCostume(true);
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use);
            return;
        }
    }
}