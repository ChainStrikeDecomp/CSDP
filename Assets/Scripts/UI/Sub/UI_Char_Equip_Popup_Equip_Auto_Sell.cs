using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Equip_Auto_Sell : BaseSubUI
{
    private GameDefine.eREPEAT_EQUIP LLADDCOAGMM;
    private List<UIToggle> HIHCIOCAPHF;
    private List<UIToggle> GAILDEHGBEL;
    private List<UIToggle> LNBCEHJMHJF;
    private List<UIToggle> CGICHIEHLOC;
    private List<UIToggle> OIGPOKJBCOI;

    public void Init(GameDefine.eREPEAT_EQUIP DJGCFHHJPLL)
    {
        List<UIToggle> pLVar1;
        Transform pTVar2;
        UILabel pUVar3;
        string pSVar4;
        TableManager pTVar5;
        UIButton pUVar6;
        List<EventDelegate> pLVar9;

        this.LLADDCOAGMM = DJGCFHHJPLL;
        pLVar1 = this.GetTgs_Type();
        this.HIHCIOCAPHF = pLVar1;
        pLVar1 = this.GetTgs_Grade();
        this.GAILDEHGBEL = pLVar1;
        pLVar1 = this.GetTgs_Set();
        this.LNBCEHJMHJF = pLVar1;
        pLVar1 = this.GetTgs_Quality();
        this.CGICHIEHLOC = pLVar1;
        pLVar1 = this.GetTgs_Option();
        this.OIGPOKJBCOI = pLVar1;
        this.InitTgsValue();
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/Base/Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pSVar4 = this.GetTitle(this.LLADDCOAGMM);
        pUVar3.text = pSVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Total/Label_Info");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pSVar4 = this.GetInfo(this.LLADDCOAGMM);
        pUVar3.text = pSVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_Button_Select_Remove/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("chain_battle_007_2");
        pUVar3.text = pSVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_Button_Save/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("guardianmanage_0112");
        pUVar3.text = pSVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/Base/Btn_x");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, this.ClickClose);
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_Button_Select_Remove");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, this.ClickRelease);
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_Button_Save");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, this.ClickSave);
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Auto_Sell);
        return;
    }

    public void ClickRelease()
    {
        int iVar1;
        UIToggle pUVar2;
        int iVar3;

        iVar3 = 0;
        while (true)
        {
            iVar1 = this.HIHCIOCAPHF.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pUVar2 = this.HIHCIOCAPHF[iVar3];
            pUVar2.value = false;
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.GAILDEHGBEL.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pUVar2 = this.GAILDEHGBEL[iVar3];
            pUVar2.value = false;
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.LNBCEHJMHJF.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pUVar2 = this.LNBCEHJMHJF[iVar3];
            pUVar2.value = false;
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.CGICHIEHLOC.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pUVar2 = this.CGICHIEHLOC[iVar3];
            pUVar2.value = false;
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.OIGPOKJBCOI.Count;
            if ((iVar1) <= (iVar3))
            {
                return;
            }
            pUVar2 = this.OIGPOKJBCOI[iVar3];
            if ((pUVar2) == (null))
            {
                break;
            }
            pUVar2.value = false;
            iVar3 = (iVar3) + (1);
        }
    }

    public void ClickSave()
    {
        eREPEAT_EQUIP uVar1;
        bool bVar2;
        int iVar3;
        List<bool> this_00;
        List<bool> this_01;
        List<bool> this_02;
        List<bool> this_03;
        List<bool> this_04;
        UIToggle pUVar4;
        GameInfo this_05;
        int iVar5;

        uVar1 = this.LLADDCOAGMM;
        this_00 = new();
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.HIHCIOCAPHF.Count;
            if ((iVar3) <= (iVar5))
            {
                break;
            }
            pUVar4 = this.HIHCIOCAPHF[iVar5];
            bVar2 = pUVar4.value;
            this_00.Add(bVar2);
            iVar5 = (iVar5) + (1);
        }
        this_01 = new();
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.GAILDEHGBEL.Count;
            if ((iVar3) <= (iVar5))
            {
                break;
            }
            pUVar4 = this.GAILDEHGBEL[iVar5];
            bVar2 = pUVar4.value;
            this_01.Add(bVar2);
            iVar5 = (iVar5) + (1);
        }
        this_02 = new();
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.LNBCEHJMHJF.Count;
            if ((iVar3) <= (iVar5))
            {
                break;
            }
            pUVar4 = this.LNBCEHJMHJF[iVar5];
            bVar2 = pUVar4.value;
            this_02.Add(bVar2);
            iVar5 = (iVar5) + (1);
        }
        this_03 = new();
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.CGICHIEHLOC.Count;
            if ((iVar3) <= (iVar5))
            {
                break;
            }
            pUVar4 = this.CGICHIEHLOC[iVar5];
            bVar2 = pUVar4.value;
            this_03.Add(bVar2);
            iVar5 = (iVar5) + (1);
        }
        this_04 = new();
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.OIGPOKJBCOI.Count;
            if ((iVar3) <= (iVar5))
            {
                this_05 = GameInfo.Instance;
                SaveData_RepeatOption_Equip pIStack_90 = new()
                {
                    mTypes = this_00,
                    mGrades = this_01,
                    mSets = this_02,
                    mQualities = this_03,
                    mOptions = this_04,
                    mState = uVar1
                };
                this_05.SaveRepeatOption_Equip(pIStack_90);
                this.ClickClose();
                return;
            }
            pUVar4 = this.OIGPOKJBCOI[iVar5];
            if ((pUVar4) == (null))
            {
                break;
            }
            bVar2 = pUVar4.value;
            this_04.Add(bVar2);
            iVar5 = (iVar5) + (1);
        }
    }

    public string GetInfo(GameDefine.eREPEAT_EQUIP DJGCFHHJPLL)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        if ((DJGCFHHJPLL) == (eREPEAT_EQUIP.SELL))
        {
            this_00 = TableManager.Instance;
            ppSVar2 = "chain_battle_008";
        }
        else
        {
            if ((DJGCFHHJPLL) != (eREPEAT_EQUIP.DISMANTLE))
            {
                return string.Empty;
            }
            this_00 = TableManager.Instance;
            ppSVar2 = "chain_battle_009";
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public List<UIToggle> GetTgs_Grade()
    {
        List<UIToggle> this_00;
        string n;
        UIToggle item;
        Transform pTVar1;
        int iVar2;
        int iStack_64;

        this_00 = new();
        iVar2 = 7;
        while (true)
        {
            pTVar1 = this.LOOBBJGDEEF;
            iStack_64 = iVar2;
            n = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:00}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.GetComponent<UIToggle>();
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (0xd))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public List<UIToggle> GetTgs_Option()
    {
        List<UIToggle> this_00;
        string pSVar2;
        UIToggle item;
        UILabel this_01;
        TableManager this_02;
        Transform pTVar3;
        int iVar4;
        int iStack_68;
        int iStack_64;

        this_00 = new();
        iVar4 = 0x1e;
        while (true)
        {
            pTVar3 = this.LOOBBJGDEEF;
            iStack_64 = iVar4;
            pSVar2 = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:00}", iStack_64);
            pTVar3 = pTVar3.Find(pSVar2);
            item = pTVar3.GetComponent<UIToggle>();
            pTVar3 = item.transform;
            pTVar3 = pTVar3.Find("Background/Label_Num");
            this_01 = pTVar3.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            iStack_68 = (iVar4) + (-(0x1d));
            pSVar2 = UtilityClass.StrFormat("equip_main_option_{0:D2}", iStack_68);
            pSVar2 = this_02.GetDescription(pSVar2);
            this_01.text = pSVar2;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar4 = (iVar4) + (1);
            if ((iVar4) == (0x20))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public List<UIToggle> GetTgs_Quality()
    {
        List<UIToggle> this_00;
        string pSVar2;
        UIToggle item;
        UILabel this_01;
        TableManager this_02;
        Transform pTVar3;
        int iVar4;
        int iStack_68;
        int iStack_64;

        this_00 = new();
        iVar4 = 0xd;
        while (true)
        {
            pTVar3 = this.LOOBBJGDEEF;
            iStack_64 = iVar4;
            pSVar2 = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:00}", iStack_64);
            pTVar3 = pTVar3.Find(pSVar2);
            item = pTVar3.GetComponent<UIToggle>();
            pTVar3 = item.transform;
            pTVar3 = pTVar3.Find("Background/Label_Num");
            this_01 = pTVar3.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            iStack_68 = (iVar4) + (-(0xc));
            pSVar2 = UtilityClass.StrFormat("equipment_quality_{0:D4}", iStack_68);
            pSVar2 = this_02.GetDescription(pSVar2);
            this_01.text = pSVar2;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar4 = (iVar4) + (1);
            if ((iVar4) == (0x12))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public List<UIToggle> GetTgs_Set()
    {
        List<UIToggle> this_00;
        string n;
        UIToggle item;
        UISprite DECODEPLDBM;
        EEQUIPMENT_SET_TYPE BOKHNFODICG;
        Transform pTVar1;
        int iStack_64;

        this_00 = new();
        BOKHNFODICG = EEQUIPMENT_SET_TYPE.ATTACK_UP;
        while (true)
        {
            pTVar1 = this.LOOBBJGDEEF;
            iStack_64 = ((int)BOKHNFODICG) + 16;
            n = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:00}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.GetComponent<UIToggle>();
            if ((item) == (null))
            {
                break;
            }
            pTVar1 = item.transform;
            pTVar1 = pTVar1.Find("Background/Icon");
            DECODEPLDBM = pTVar1.GetComponent<UISprite>();
            UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, BOKHNFODICG);
            this_00.Add(item);
            BOKHNFODICG = (BOKHNFODICG) + 1;
            if ((BOKHNFODICG) > EEQUIPMENT_SET_TYPE.SWOON)
            {
                return this_00;
            }
        }
        return this_00;
    }

    public List<UIToggle> GetTgs_Type()
    {
        List<UIToggle> this_00;
        string n;
        UIToggle item;
        Transform pTVar1;
        int iVar2;
        int iStack_64;

        this_00 = new();
        iVar2 = 1;
        while (true)
        {
            pTVar1 = this.LOOBBJGDEEF;
            iStack_64 = iVar2;
            n = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:00}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.GetComponent<UIToggle>();
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (7))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public string GetTitle(GameDefine.eREPEAT_EQUIP DJGCFHHJPLL)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        if ((DJGCFHHJPLL) == (eREPEAT_EQUIP.SELL))
        {
            this_00 = TableManager.Instance;
            ppSVar2 = "chain_battle_001";
        }
        else
        {
            if ((DJGCFHHJPLL) != (eREPEAT_EQUIP.DISMANTLE))
            {
                return string.Empty;
            }
            this_00 = TableManager.Instance;
            ppSVar2 = "chain_battle_002";
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public void InitTgsValue()
    {
        bool bVar1;
        int iVar2;
        GameInfo this_00;
        UIToggle pUVar7;
        int iVar8;
        SaveData_RepeatOption_Equip GStack_b0;

        this_00 = GameInfo.Instance;
        GStack_b0 = this_00.LoadRepeatOption_Equip(this.LLADDCOAGMM);
        var pLStack_68 = GStack_b0.mSets;
        var pLStack_70 = GStack_b0.mGrades;
        var pLStack_58 = GStack_b0.mOptions;
        var pLStack_60 = GStack_b0.mQualities;
        var pLStack_78 = GStack_b0.mTypes;
        var lStack_80 = GStack_b0;
        var uVar5 = lStack_80.Equals(new SaveData_RepeatOption());
        if (!uVar5)
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLStack_78.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pUVar7 = this.HIHCIOCAPHF[iVar8];
                bVar1 = pLStack_78[iVar8];
                pUVar7.value = bVar1;
                iVar8 = (iVar8) + (1);
            }
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLStack_70.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pUVar7 = this.GAILDEHGBEL[iVar8];
                bVar1 = pLStack_70[iVar8];
                pUVar7.value = bVar1;
                iVar8 = (iVar8) + (1);
            }
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLStack_68.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pUVar7 = this.LNBCEHJMHJF[iVar8];
                bVar1 = pLStack_68[iVar8];
                pUVar7.value = bVar1;
                iVar8 = (iVar8) + (1);
            }
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLStack_60.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pUVar7 = this.CGICHIEHLOC[iVar8];
                bVar1 = pLStack_60[iVar8];
                pUVar7.value = bVar1;
                iVar8 = (iVar8) + (1);
            }
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLStack_58.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pUVar7 = this.OIGPOKJBCOI[iVar8];
                bVar1 = pLStack_58[iVar8];
                pUVar7.value = bVar1;
                iVar8 = (iVar8) + (1);
            }
        }
        return;
    }
}