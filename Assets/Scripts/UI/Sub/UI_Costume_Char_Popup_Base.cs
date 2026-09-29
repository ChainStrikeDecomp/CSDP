using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Costume_Char_Popup_Base : BaseSubUI
{
    protected GameDefine.CharacterObj FHKHNNOKAMK;
    protected GameDefine.EquipmentCostumeStr NAJMBBMFFAI;
    protected Stat[] OGELHBGPHBJ;
    protected UILabel HMGMLAPEKHK;
    protected UICostumeItemBase PGEGLPOPJAN;
    protected Action ICEOKCMKBKM;
    protected Action<int> DOOJBFIENFG;
    public int LKBAIPPCCDJ;
    protected eTYPE IJJNPDEFMJL;
    protected UIButton EFJNFLEILFD;
    protected UILabel LEGDMGJOALF;

    public enum eTYPE
    {
        NONE = 0,
        SELECT = 1,
        USE = 2
    }

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public UI_Costume_Char_Popup_Base()
    {
        LKBAIPPCCDJ = 1;
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject this_00;
        UICostumeItemBase pUVar2;
        Stat[] pUVar3;
        string n;
        UILabel pUVar5;
        Transform pTVar6;
        UIButton pUVar7;
        int uVar8;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar1 = pTVar1.Find("Costum");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<UICostumeItemBase>();
        this.PGEGLPOPJAN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data");
        pUVar3 = new Stat[this.LKBAIPPCCDJ];
        this.OGELHBGPHBJ = pUVar3;
        uVar8 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar8))
            {
                pTVar1 = pTVar1.Find("Group_Char/Label_Name");
                pUVar5 = pTVar1.GetComponent<UILabel>();
                this.LEGDMGJOALF = pUVar5;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base");
                pTVar6 = pTVar1.Find("Btn_x");
                pUVar7 = pTVar6.GetComponent<UIButton>();
                this.EFJNFLEILFD = pUVar7;
                pTVar1 = pTVar1.Find("Title/Label");
                pUVar5 = pTVar1.GetComponent<UILabel>();
                this.HMGMLAPEKHK = pUVar5;
                return;
            }
            pUVar3 = this.OGELHBGPHBJ;
            iStack_64 = (uVar8) + (1);
            n = UtilityClass.StrFormat("Group_stat_Sub/Label_stat{0}", iStack_64.ToString());
            pTVar6 = pTVar1.Find(n);
            pUVar5 = pTVar6.GetComponent<UILabel>();
            pUVar3[uVar8].mLbName = pUVar5;
            pUVar3 = this.OGELHBGPHBJ;
            pUVar5 = pUVar3[uVar8].mLbName;
            pTVar6 = pUVar5.transform;
            if ((pTVar6) == (null))
            {
                break;
            }
            pTVar6 = pTVar6.Find("Label_data");
            pUVar5 = pTVar6.GetComponent<UILabel>();
            pUVar3[uVar8].mLbValue = pUVar5;
            pUVar3 = this.OGELHBGPHBJ;
            uVar8 = (uVar8) + (1);
        }
    }

    public virtual void SetData(GameDefine.CharacterObj EANLOPNHBIE, GameDefine.EquipmentCostumeStr NJHDLAAILAP, bool KCIHJIMHDDA, Action PJHADGLDCNE, Action<int> MNENCCOOJKB = null)
    {
        EquipmentCostumeStr uStack_60;

        // TODO: KCIHJIMHDDA?
        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.ICEOKCMKBKM = PJHADGLDCNE;
        this.DOOJBFIENFG = MNENCCOOJKB;
        uStack_60 = NJHDLAAILAP;
        this.SetCostumeData(uStack_60);
        return;
    }

    public virtual void SetCostumeData(GameDefine.EquipmentCostumeStr NJHDLAAILAP)
    {
        TableManager pTVar10;
        List<CharacterTableStr> this_00;
        string pSVar11;
        string pSVar12;
        UICostumeItemBase this_01;
        UILabel pUVar13;
        EquipmentCostumeStr GStack_240;
        CharacterTableStr GStack_218;
        EquipmentCostumeTableStr GStack_160;
        EquipmentCostumeStr GStack_110;
        EquipmentCostumeTableStr auStack_b0;

        auStack_b0 = new();
        this_01 = this.PGEGLPOPJAN;
        this.NAJMBBMFFAI = NJHDLAAILAP;
        GStack_110 = NJHDLAAILAP;
        this_01.SetData(GStack_110);
        pTVar10 = TableManager.Instance;
        GStack_160 = pTVar10.GetEquipmentCostumeTable(NJHDLAAILAP.mTableID);
        auStack_b0 = GStack_160;
        pUVar13 = this.HMGMLAPEKHK;
        pTVar10 = TableManager.Instance;
        this_00 = pTVar10.GetCharacterTableListByGroupId(auStack_b0.mCharGroup);
        GStack_218 = this_00[0];
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription(auStack_b0.mDescTitle);
        pSVar11 = UtilityClass.StrFormat("{0} {1}", GStack_218.mCharNameStr, pSVar11);
        pUVar13.text = pSVar11;
        pUVar13 = this.LEGDMGJOALF;
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("guardianmanage_0610_1");
        pTVar10 = TableManager.Instance;
        pSVar12 = auStack_b0.mCharGroup.ToString(); // unconfirmed.
        pSVar12 = pTVar10.GetDescription(pSVar12);
        pSVar11 = UtilityClass.StrFormat(pSVar11, pSVar12);
        pUVar13.text = pSVar11;
        GStack_240 = NJHDLAAILAP;
        this.SetStats(GStack_240);
        return;
    }

    public void SetStats(EquipmentCostumeStr NJHDLAAILAP)
    {
        string pSVar3;
        TableManager this_00;
        Stat[] pUVar4;
        UILabel pUVar5;
        int iStack_84;
        EquipmentCostumeTableStr GStack_80;

        pUVar4 = this.OGELHBGPHBJ;
        pUVar5 = pUVar4[0].mLbName;
        var bVar1 = NJHDLAAILAP.mMainOptionType;
        pSVar3 = UIUtilityClass.GetDescription_StatName(bVar1);
        pUVar5.text = pSVar3;
        pUVar4 = this.OGELHBGPHBJ;
        pUVar5 = pUVar4[0].mLbValue;
        this_00 = TableManager.Instance;
        GStack_80 = this_00.GetEquipmentCostumeTable(NJHDLAAILAP.mTableID);
        iStack_84 = GStack_80.mMainOptionValue;
        pSVar3 = UtilityClass.StrFormat("{0}%", iStack_84);
        pUVar5.text = pSVar3;
        return;
    }
}