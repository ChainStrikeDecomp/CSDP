using System;
using System.Collections.Generic;
using static EventDelegate;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Char_Costume_List_Costume : BaseSubUI
{
    private GameDefine.EquipmentCostumeStr GCCKOBDJPCF;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.EquipmentCostumeStr[] KODKFCOJMLM;
    private UILabel GFMDDLDONNG;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private int AIELDBBBMDO;
    private List<int> OKIMGLMBKEM;

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public void ClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume);
        return;
    }


    public void OnDisable()
    {
        return;
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel pUVar4;
        GameObject this_02;
        UI_CommonSort_Costume this_03;
        UserInfo this_05;
        List<int> pLVar5;
        TableManager this_06;
        string LNENGBAHBKI;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList");
        pTVar2 = pTVar1.Find("Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = pTVar1.Find("Btn_x");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, ClickClose);
        pTVar2 = pTVar1.Find("Scroll View/Grid");
        var pUVar3_gr = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar3_gr;
        pUVar3_gr.InitSlots<UI_CostumeSlot>(InitSlot);
        pTVar2 = pTVar1.Find("Label_title/Count/Label_Count");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar4;
        pTVar2 = pTVar1.Find("Button_Sort");
        this_02 = pTVar2.gameObject;
        this_03 = this_02.AddComponent<UI_CommonSort_Costume>();
        this_03.Init(SetCostumeList);
        this_05 = UserInfo.Instance;
        pLVar5 = this_05.GetNewCostumes();
        this.OKIMGLMBKEM = pLVar5;
        this.InitExpand();
        pTVar1 = pTVar1.Find("Label_title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_06 = TableManager.Instance;
        LNENGBAHBKI = this_06.GetDescription("guardianmanage_0601");
        pUVar4.text = LNENGBAHBKI;
        return;
    }

    public void InitExpand()
    {
        Transform pTVar1;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title/Count/UI_Char_Costume_List_Costume_Plus");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickExpand);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        EquipmentCostumeStr pGVar1;
        int MONJFKNKBEP;
        int uVar2;
        EquipmentCostumeStr pGVar4;
        bool bVar9;
        EquipmentCostumeStr[] pGVar17;
        List<int> this_02;

        var nIndex = FGNBLEPEEJI;
        var pOVar11 = KPABBBGBLAP.GetComponent<UI_CostumeSlot>();
        var slot = pOVar11;
        if ((nIndex) < (this.KODKFCOJMLM.Length))
        {
            pGVar17 = this.KODKFCOJMLM;
            uVar2 = nIndex;
            pGVar1 = pGVar17[uVar2];
            var uStack_70 = pGVar17[uVar2];
            MONJFKNKBEP = this.AIELDBBBMDO;
            var auStack_a0 = uStack_70;
            pOVar11.SetData(auStack_a0, MONJFKNKBEP, false, () =>
            {
                int uVar1;
                EquipmentCostumeStr[] pGVar4;
                EquipmentCostumeStr GStack_60;

                pGVar4 = this.KODKFCOJMLM;
                uVar1 = nIndex;
                GStack_60 = pGVar4[uVar1];
                this.ClickEquip(GStack_60);
                return;
            });
            pOVar11 = slot;
            this_02 = this.OKIMGLMBKEM;
            bVar9 = this_02.Exists((int LGMPNDOONNL) =>
            {
                EquipmentCostumeStr GStack_48;
                GStack_48 = slot.mEquipObj;
                return (GStack_48.mUID) == (LGMPNDOONNL);
            });
            pOVar11.SetNew(bVar9);
            pOVar11 = slot;
            pGVar17 = this.KODKFCOJMLM;
            uVar2 = nIndex;
            pGVar1 = this.GCCKOBDJPCF;
            pGVar4 = pGVar17[uVar2];
            var uStack_d0 = pGVar17[uVar2];
            var bVar10 = pGVar1.Equals(uStack_d0);
            pOVar11.SetSelect(bVar10);
            pOVar11 = slot;
            bVar9 = false;
        }
        else
        {
            pOVar11.SetData(new(), 0, false, this.ClickExpand);
            slot.SetNew(false);
            slot.SetSelect(false);
            slot.SetCheck(false);
            pOVar11 = slot;
            bVar9 = true;
        }
        pOVar11.SetPlus(bVar9);
        return;
    }

    public void SetCostumeList()
    {
        UI_CommonSort_Costume.eMENU GMKOHIOAFOF;
        UserInfo pUVar1;
        EquipmentCostumeStr[] pGVar2;
        string LNENGBAHBKI;
        UILabel this_01;
        int local_288;
        CharacterObj GStack_280;
        CharacterObj GStack_100;

        pUVar1 = UserInfo.Instance;
        GMKOHIOAFOF = pUVar1.LoadCostumeSortType();
        GStack_100 = this.FHKHNNOKAMK;
        pGVar2 = this.GetUnInstalledCostume(GMKOHIOAFOF, GStack_100);
        this.KODKFCOJMLM = pGVar2;
        this.OKANNJAGFLH.UpdateSlotDatas((pGVar2.Length) + (1));
        this_01 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        var auStack_1c0 = this.FHKHNNOKAMK;
        GStack_280 = auStack_1c0;
        pGVar2 = pUVar1.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, GStack_280);
        var local_284 = pGVar2.Length;
        pUVar1 = UserInfo.Instance;
        local_288 = pUVar1.GetMaxCostumeCount();
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", local_284, local_288);
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int KLNBJIGCNCJ;
        TableManager this_00;
        CharacterTableStr GStack_e8;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_00 = TableManager.Instance;
        KLNBJIGCNCJ = this.FHKHNNOKAMK.mID;
        GStack_e8 = this_00.GetCharacterTable(KLNBJIGCNCJ);
        this.AIELDBBBMDO = GStack_e8.mCharacterGroupUID;
        this.SetCostumeList();
        return;
    }

    public void Refresh()
    {
        UI_CommonSort_Costume.eMENU GMKOHIOAFOF;
        UserInfo pUVar1;
        EquipmentCostumeStr[] pGVar2;
        string LNENGBAHBKI;
        UILabel this_01;
        int iStack_288;
        CharacterObj GStack_280;
        CharacterObj GStack_100;

        pUVar1 = UserInfo.Instance;
        GMKOHIOAFOF = pUVar1.LoadCostumeSortType();
        GStack_100 = this.FHKHNNOKAMK;
        pGVar2 = this.GetUnInstalledCostume(GMKOHIOAFOF, GStack_100);
        this.KODKFCOJMLM = pGVar2;
        this.OKANNJAGFLH.UpdateSlotDatas((pGVar2.Length) + (1));
        this_01 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        var auStack_1c0 = this.FHKHNNOKAMK;
        GStack_280 = auStack_1c0;
        pGVar2 = pUVar1.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, GStack_280);
        pUVar1 = UserInfo.Instance;
        iStack_288 = pUVar1.GetMaxCostumeCount();
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", pGVar2.Length, iStack_288);
        this_01.text = LNENGBAHBKI;
        return;
    }

    public EquipmentCostumeStr[] GetUnInstalledCostume(UI_CommonSort_Costume.eMENU GMKOHIOAFOF, CharacterObj EANLOPNHBIE)
    {
        UserInfo this_00;
        EquipmentCostumeStr[] pGVar1;
        CharacterObj GStack_1b0;

        this_00 = UserInfo.Instance;
        var auStack_f0 = EANLOPNHBIE;
        GStack_1b0 = auStack_f0;
        pGVar1 = this_00.GetUnInstalledCostumes(GMKOHIOAFOF, GStack_1b0);
        return pGVar1;
    }

    public void ClickExpand()
    {
        int iVar2;
        TableManager pTVar3;
        UserInfo this_00;
        UIManager this_01;
        UI_Char_SlotExpand this_02;
        CommonMessageBox this_03;
        string pSVar4;
        GameTableDataStr GVar6;
        int iStack_34;

        pTVar3 = TableManager.Instance;
        GVar6 = pTVar3.GetGameInfo(0x49648, 0);
        this_00 = UserInfo.Instance;
        iVar2 = this_00.GetMaxCostumeCount();
        if ((GVar6.mValue01) <= (iVar2))
        {
            this_03 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("guardianmanage_0608");
            iStack_34 = GVar6.mValue01;
            pSVar4 = UtilityClass.StrFormat(pSVar4, iStack_34);
            if ((this_03) != (null))
            {
                this_03.ShowOk(pSVar4, string.Empty, string.Empty, null);
                return;
            }
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand) as UI_Char_SlotExpand;
        this_02.Init(UI_Char_SlotExpand.eSTATE.COSTUME);
        return;
    }

    public void ClickEquip(EquipmentCostumeStr DKEENLDPPDI)
    {
        UIManager this_00;
        UI_Costume_Char_Popup_Select pBVar11;
        UI_UPGridReuse this_03;
        EquipmentCostumeStr[] pGVar15;

        this_00 = UIManager.Instance;
        pBVar11 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select) as UI_Costume_Char_Popup_Select;
        pBVar11.SetData(this.FHKHNNOKAMK, DKEENLDPPDI, true, this.SetNonSelect, this.SetLock);
        this.CheckNewCostume(DKEENLDPPDI.mUID);
        this_03 = this.OKANNJAGFLH;
        pGVar15 = this.KODKFCOJMLM;
        this.GCCKOBDJPCF = DKEENLDPPDI;
        if ((this_03) != (null))
        {
            this_03.UpdateSlotDatas((pGVar15.Length) + (1));
            return;
        }
    }

    public void CheckNewCostume(int AHJAPNIPEPO)
    {
        bool bVar1;
        UserInfo pUVar2;
        List<int> pLVar3;

        pUVar2 = UserInfo.Instance;
        bVar1 = pUVar2.CheckNewCostume(AHJAPNIPEPO);
        if (bVar1)
        {
            pUVar2 = UserInfo.Instance;
            pLVar3 = pUVar2.GetNewCostumes();
            this.OKIMGLMBKEM = pLVar3;
        }
        return;
    }

    public void SetLock(int FCPIJADDPDE)
    {
        EquipmentCostumeStr pGVar1;
        UserInfo this_00;
        int uVar3;
        EquipmentCostumeStr[] pGVar4;

        this_00 = UserInfo.Instance;
        var auStack_70 = this_00.GetCostumeStr(FCPIJADDPDE);
        uVar3 = 0;
        this.GCCKOBDJPCF = auStack_70;
        pGVar1 = this.GCCKOBDJPCF;
        do
        {
            if ((this.KODKFCOJMLM.Length) <= (uVar3))
            {
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas((this.KODKFCOJMLM.Length) + (1));
                    return;
                }
            }
            pGVar4 = this.KODKFCOJMLM;
            if ((pGVar4[uVar3].mUID) == (pGVar1.mUID))
            {
                auStack_70 = pGVar1;
                pGVar4[uVar3] = auStack_70;
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas((this.KODKFCOJMLM.Length) + (1));
                    return;
                }
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public void SetNonSelect()
    {
        UI_UPGridReuse this_00;
        EquipmentCostumeStr[] pGVar1;

        this_00 = this.OKANNJAGFLH;
        pGVar1 = this.KODKFCOJMLM;
        this.GCCKOBDJPCF = new();
        if ((this_00) != (null))
        {
            this_00.UpdateSlotDatas((pGVar1.Length) + (1));
            return;
        }
    }


}