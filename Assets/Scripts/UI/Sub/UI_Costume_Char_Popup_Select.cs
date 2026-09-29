using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Costume_Char_Popup_Select : UI_Costume_Char_Popup_Base
{
    private UIToggle CBDLHADFOBH;
    private UIButton EKEOEHEBONF;
    private UIButton DKPJJKCFKLM;
    private UIButton GAADHHAIJHK;
    private GameObject PAGADPBIBDI;
    private BoxCollider KJELBGCGAOI;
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
        GameObject pGVar10;
        WaitForSeconds this_00;
        List<EventDelegate> pLVar12;
        GameTableDataStr GVar13;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Lock");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.EKEOEHEBONF = pUVar3;
        pLVar12 = pUVar3.onClick;
        EventDelegate.Set(pLVar12, this.ClickLock);
        pUVar5 = this.EKEOEHEBONF.GetComponent<UIToggle>();
        this.CBDLHADFOBH = pUVar5;
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Preview");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0611");
        pUVar7.text = pSVar9;
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickPreview);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Sell");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0070");
        pUVar7.text = pSVar9;
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickSell);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Buy");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.DKPJJKCFKLM = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0616");
        pUVar7.text = pSVar9;
        pLVar12 = this.DKPJJKCFKLM.onClick;
        EventDelegate.Set(pLVar12, this.ClickBuy);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Install");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.GAADHHAIJHK = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0071");
        pUVar7.text = pSVar9;
        pLVar12 = this.GAADHHAIJHK.onClick;
        EventDelegate.Set(pLVar12, this.ClickInstall);
        pTVar2 = this.GAADHHAIJHK.transform;
        pTVar2 = pTVar2.Find("Dim");
        pGVar10 = pTVar2.gameObject;
        this.PAGADPBIBDI = pGVar10;
        var pUVar6_1 = this.GAADHHAIJHK.GetComponent<BoxCollider>();
        this.KJELBGCGAOI = pUVar6_1;
        pTVar1 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Ability");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickAbility);
        pLVar12 = this.EFJNFLEILFD.onClick;
        EventDelegate.Set(pLVar12, this.ClickClose);
        pTVar8 = TableManager.Instance;
        GVar13 = pTVar8.GetGameInfo(0x4963c, 0);
        this_00 = new((GVar13.mValue01) / (1000.0f));
        this.KGOLNKHFKEM = this_00;
        return;
    }

    public UI_Costume_Char_Popup_Select()
    {
        this.LKBAIPPCCDJ = 1;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
            return;
        }
        return;
    }

    public void ClickInstall()
    {
        EquipmentCostumeStr pGVar1;
        UserInfo pUVar6;
        CommonMessageBox pCVar11;
        TableManager pTVar12;
        string pSVar13;
        string AACDGMKJPIM;

        pUVar6 = UserInfo.Instance;
        var GStack_e8 = pUVar6.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        this.BKGAIFJBKHI = GStack_e8;
        pGVar1 = this.BKGAIFJBKHI;
        var uVar9 = pGVar1.Equals(new EquipmentCostumeStr());
        if (!uVar9)
        {
            pTVar12 = TableManager.Instance;
            pSVar13 = pTVar12.GetDescription("guardianmanage_0205");
            pTVar12 = TableManager.Instance;
            var GStack_e8_00 = pTVar12.GetEquipmentCostumeTable(this.BKGAIFJBKHI.mTableID);
            var nPrice = GStack_e8_00.mReleasePrice;
            pUVar6 = UserInfo.Instance;
            var GStack_98 = pUVar6.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
            var lStack_70 = GStack_98;
            uVar9 = lStack_70.Equals(new GmsHotTimeEventObj());
            if (!uVar9)
            {
                nPrice = 0;
            }
            pCVar11 = CommonMessageBox.Instance;
            AACDGMKJPIM = Inlined.FUN_024e6208(nPrice, "N0");
            pCVar11.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar13, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action KMMBCADGIMN) =>
            {
                bool bVar2;
                int iVar3;
                UserInfo pUVar4;
                EquipmentCostumeStr[] pGVar5;
                CommonMessageBox pCVar6;
                TableManager pTVar7;
                string pSVar8;
                string AACDGMKJPIM;
                CharacterObj GStack_1c0;

                if ((KMMBCADGIMN) != (UI_MessageBox.Action.Yes))
                {
                    if ((this.BKGAIFJBKHI.mLock) != (false))
                    {
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        pSVar8 = pTVar7.GetDescription("equip_lock_02");
                        AACDGMKJPIM = String.Empty;
                        pCVar6.ShowOk(pSVar8, AACDGMKJPIM, AACDGMKJPIM, null);
                        return;
                    }
                    pCVar6 = CommonMessageBox.Instance;
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("guardianmanage_0206");
                    pCVar6.ShowYesNo(pSVar8, string.Empty, string.Empty, (UI_MessageBox.Action EEODNPGKBDI) =>
                    {
                        int LHKPECKFEBM;
                        int DAHNNHKLOEJ;
                        NetworkManager this_00;
                        HttpData_SetCostumeInstall this_01;

                        if ((EEODNPGKBDI) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = NetworkManager.Instance;
                        LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                        DAHNNHKLOEJ = this.NAJMBBMFFAI.mUID;
                        this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ);
                        this_00.SendPacket<HttpData_SetCostumeInstall>(this_01, this.ReceiveInstall, true);
                        return;
                    });
                    return;
                }
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetMaxCostumeCount();
                pUVar4 = UserInfo.Instance;
                GStack_1c0 = new();
                pGVar5 = pUVar4.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, GStack_1c0);
                if ((pGVar5.Length) < (iVar3))
                {
                    iVar3 = nPrice;
                    bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar3);
                    if (bVar2)
                    {
                        NetworkManager.Instance.SendPacket<HttpData_SetCostumeReplace>(new(FHKHNNOKAMK.mUID, NAJMBBMFFAI.mUID), this.ReceiveReplace, true);
                        return;
                    }
                    UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                }
                else
                {
                    pCVar6 = CommonMessageBox.Instance;
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("guardianmanage_0612");
                    pCVar6.ShowOk(pSVar8, string.Empty, string.Empty, null);
                }
                return;
            });
        }
        else
        {
            pCVar11 = CommonMessageBox.Instance;
            pTVar12 = TableManager.Instance;
            pSVar13 = pTVar12.GetDescription("guardianmanage_0236");
            pCVar11.ShowYesNo(pSVar13, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
            {
                int LHKPECKFEBM;
                int DAHNNHKLOEJ;
                NetworkManager this_00;
                HttpData_SetCostumeInstall this_01;

                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = NetworkManager.Instance;
                LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                DAHNNHKLOEJ = this.NAJMBBMFFAI.mUID;
                this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ);
                this_00.SendPacket<HttpData_SetCostumeInstall>(this_01, this.ReceiveInstall, true);
                return;
            });
        }
        return;
    }

    public void ClickBuy()
    {
        Debug.Log("ClickBuy");
        return;
    }


    public void ClickSell()
    {
        CommonMessageBox pCVar1;
        TableManager pTVar2;
        string pSVar3;
        string pSVar5;
        EquipmentCostumeTableStr GStack_90;
        int iStack_34;

        if ((this.NAJMBBMFFAI.mLock) != (false))
        {
            pCVar1 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("equip_lock_01");
            pSVar3 = UtilityClass.StrFormat("{0}", pSVar3);
            pSVar5 = String.Empty;
            pCVar1.ShowYesNo(pSVar3, pSVar5, pSVar5, (UI_MessageBox.Action HPKAGJKGDMC) =>
            {
                if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                {
                    this.ClickLock();
                    return;
                }
                return;
            });
            return;
        }
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("guardianmanage_0613");
        pTVar2 = TableManager.Instance;
        pSVar5 = pTVar2.GetDescription("guardianmanage_0075");
        pTVar2 = TableManager.Instance;
        GStack_90 = pTVar2.GetEquipmentCostumeTable(this.NAJMBBMFFAI.mTableID);
        pCVar1 = CommonMessageBox.Instance;
        iStack_34 = GStack_90.mSellPrice;
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}", pSVar5, iStack_34);
        pCVar1.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar3, pSVar5, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
        {
            NetworkManager this_00;
            List<int> this_01;
            HttpData_SellCostume this_02;

            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            this_01 = new();
            this_01.Add(this.NAJMBBMFFAI.mUID);
            this_02 = new(this_01);
            this_00.SendPacket<HttpData_SellCostume>(this_02, this.ReceiveSell, true);
            return;
        });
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
            EquipmentCostumeStr pGVar4;

            bVar2 = GDCDAPAAKAG.ContainsKey("costume_obj");
            if (!(bVar2))
            {
                return;
            }
            pUVar3 = UserInfo.Instance;
            NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
            pUVar3.UpdateCostume(NJHDLAAILAP, false);
            pUVar3 = UserInfo.Instance;
            pGVar4 = this.NAJMBBMFFAI;
            var auStack_68 = pUVar3.GetCostumeStr(pGVar4.mUID);
            this.NAJMBBMFFAI = auStack_68;
            pGVar4 = this.NAJMBBMFFAI;
            if ((this.DOOJBFIENFG) != (null))
            {
                this.DOOJBFIENFG.Invoke(pGVar4.mUID);
            }
            pUVar3 = UserInfo.Instance;
            auStack_68 = pUVar3.GetCostumeStr(pGVar4.mUID);
            this.CBDLHADFOBH.value = (auStack_68.mLock) != (false);
            if ((this.PGEGLPOPJAN) != (null))
            {
                this.PGEGLPOPJAN.SetLock((auStack_68.mLock) != (false));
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

    public void ClickAbility()
    {
        UIManager this_00;
        UI_Collection_Effect_State_Popup this_01;
        EquipmentCostumeStr GStack_80;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup) as UI_Collection_Effect_State_Popup;
        GStack_80 = this.NAJMBBMFFAI;
        this_01.SetCostumeObj(GStack_80, UI_Collection_Effect_State_Popup.eTYPE.COSTUME_SELECT);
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
        UI_Costume_Char_Popup_Select pUVar6;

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

    public void ReceiveInstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        UserInfo this_00;
        Dictionary<string, object> NJHDLAAILAP;
        UIManager pUVar3;
        UI_Char this_01;
        NetworkManager this_02;
        HttpData_GetVisitFriend this_03;
        UserInfoObj GStack_140;
        EquipmentCostumeStr GStack_78;

        pUVar2 = UserInfo.Instance;
        this_00 = UserInfo.Instance;
        GStack_78 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        pUVar2.UnInstallCostumeToChar(GStack_78.mUID, true);
        pUVar2 = UserInfo.Instance;
        NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
        pUVar2.UpdateCostume(NJHDLAAILAP, true);
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_01.RefreshCostume(true);
        this_02 = NetworkManager.Instance;
        pUVar2 = UserInfo.Instance;
        GStack_140 = pUVar2.UserInfoObj;
        this_03 = new(GStack_140.mUserId);
        this_02.SendPacket<HttpData_GetVisitFriend>(this_03, (Dictionary<string, object> HGHKHGHPLOG) =>
        {
            bool bVar2;
            List<object> EEKDBHKPEJG;
            UserInfo this_00;
            UIManager this_01;
            UI_Char_Costume_List_Costume this_02;

            EEKDBHKPEJG = HGHKHGHPLOG["costume_list"] as List<object>;
            this_00 = UserInfo.Instance;
            this_00.UpdateCostumeAll(EEKDBHKPEJG);
            this_01 = UIManager.Instance;
            this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume) as UI_Char_Costume_List_Costume;
            bVar2 = this_02 != null;
            if (bVar2)
            {
                this_02.Refresh();
            }
            return;
        }, true);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        return;
    }

    public void ReceiveReplace(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        UserInfo this_00;
        Dictionary<string, object> NJHDLAAILAP;
        UIManager pUVar3;
        UI_Char this_01;
        EquipmentCostumeStr GStack_68;

        pUVar2 = UserInfo.Instance;
        this_00 = UserInfo.Instance;
        GStack_68 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        pUVar2.UnInstallCostumeToChar(GStack_68.mUID, true);
        pUVar2 = UserInfo.Instance;
        NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
        pUVar2.UpdateCostume(NJHDLAAILAP, true);
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_01.RefreshCostume(true);
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
            return;
        }
    }

    public void ReceiveSell(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        UIManager pUVar3;
        List<object> EEKDBHKPEJG;
        UserInfo this_00;
        UI_Char_Costume_List_Costume this_01;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        EEKDBHKPEJG = GDCDAPAAKAG["costume_list"] as List<object>;
        this_00 = UserInfo.Instance;
        this_00.UpdateCostumeAll(EEKDBHKPEJG);
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume) as UI_Char_Costume_List_Costume;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.Refresh();
        }
        return;
    }

    public override void SetData(CharacterObj EANLOPNHBIE, EquipmentCostumeStr NJHDLAAILAP, bool KCIHJIMHDDA, Action PJHADGLDCNE, Action<int> MNENCCOOJKB)
    {
        bool bVar1;
        GameObject pGVar2;
        TableManager pTVar3;
        Collider this_00;
        EquipmentCostumeTableStr GStack_190;

        var auStack_110 = EANLOPNHBIE;
        var uStack_140 = NJHDLAAILAP;
        this.FHKHNNOKAMK = auStack_110;
        this.ICEOKCMKBKM = PJHADGLDCNE;
        this.DOOJBFIENFG = MNENCCOOJKB;
        var auStack_250 = uStack_140;
        this.SetCostumeData(auStack_250);
        this.CBDLHADFOBH.value = (NJHDLAAILAP.mLock) != (false);
        pGVar2 = this.DKPJJKCFKLM.gameObject;
        pGVar2.SetActive(false);
        pGVar2 = this.PAGADPBIBDI;
        pTVar3 = TableManager.Instance;
        GStack_190 = pTVar3.GetEquipmentCostumeTable(NJHDLAAILAP.mTableID);
        pTVar3 = TableManager.Instance;
        var auStack_250_00 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
        pGVar2.SetActive((GStack_190.mCharGroup) != (auStack_250_00.mCharacterGroupUID));
        this_00 = this.KJELBGCGAOI;
        bVar1 = this.PAGADPBIBDI.activeSelf;
        this_00.enabled = !bVar1;
        return;
    }

    public override void SetCostumeData(EquipmentCostumeStr NJHDLAAILAP)
    {
        EquipmentCostumeStr GStack_40;

        GStack_40 = NJHDLAAILAP;
        base.SetCostumeData(GStack_40);
        return;
    }

}