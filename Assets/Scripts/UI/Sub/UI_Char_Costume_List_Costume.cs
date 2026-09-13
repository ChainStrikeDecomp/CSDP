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

    private void ClickClose()
    {
        throw new NotImplementedException();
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

    private void InitExpand()
    {
        throw new NotImplementedException();
    }

    private void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        throw new NotImplementedException();
    }

    private void SetCostumeList()
    {
        throw new NotImplementedException();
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

}