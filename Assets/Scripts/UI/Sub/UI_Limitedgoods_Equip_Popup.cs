using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Limitedgoods_Equip_Popup : BaseSubUI
{
    private UIToggle[] GGLGKCCLCPF;
    private UILabel INLJKIKPIAH;
    private UILabel DPBEJJDGCJB;
    private Transform JMEODLGHBMN;
    private int OCDBIBJAJMP;
    private GameDefine.EEQUIPMENT_SET_TYPE PKAKHAIMCME;

    public UI_Limitedgoods_Equip_Popup()
    {
        UIToggle[] pUVar1;

        pUVar1 = new UIToggle[12];
        this.GGLGKCCLCPF = pUVar1;
        this.PKAKHAIMCME = GameDefine.EEQUIPMENT_SET_TYPE.ATTACK_UP;
        return;
    }

    public void SetChooseType(int DACPJPKFMAG, EEQUIPMENT_SET_TYPE OGDMNBKFDAK, Action KHEGDFADIMO)
    {
        Transform pTVar1;
        UIPanel this_00;
        Transform pTVar2;
        UILabel pUVar3;
        UIToggle pUVar4;
        UIButton pUVar6;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar11;
        UIToggle[] pUVar12;
        int uVar13;
        int iStack_64;

        this.OCDBIBJAJMP = DACPJPKFMAG;
        this.PKAKHAIMCME = OGDMNBKFDAK;
        pTVar1 = this.transform;
        this_00 = pTVar1.GetComponent<UIPanel>();
        this_00.depth = 0xb4;
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Text_Bg/Label_SetName");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.INLJKIKPIAH = pUVar3;
        pTVar2 = pTVar1.Find("Text_Bg/Label_Option");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.DPBEJJDGCJB = pUVar3;
        uVar13 = 0;
        while (true)
        {
            if ((this.GGLGKCCLCPF.Length) <= (uVar13))
            {
                break;
            }
            var selectedIndex = uVar13;
            pUVar12 = this.GGLGKCCLCPF;
            iStack_64 = (uVar13) + (1);
            pSVar9 = UtilityClass.StrFormat("Group_Slot/Group/Slot{0:D2}", iStack_64);
            pTVar2 = pTVar1.Find(pSVar9);
            pUVar4 = pTVar2.GetComponent<UIToggle>();
            pUVar12[uVar13] = pUVar4;
            pUVar12 = this.GGLGKCCLCPF;
            pLVar11 = pUVar12[uVar13].onChange;
            EventDelegate.Set(pLVar11, () => this.SetOption(selectedIndex));
            uVar13 = (uVar13) + (1);
        }
        pTVar2 = pTVar1.Find("Btn_Exit");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar6.onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            UIManager this_00;
            UI_Popup_Reward_Equip this_01;
            GameObject this_02;

            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
            this_02 = this_01.gameObject;
            UtilityClass.SetActiveSafe(this_02, true);
            this.ClickBack();
            return;
        });
        pTVar2 = pTVar1.Find("Btn_Select");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar6.onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            UIManager this_00;
            UI_Popup_Reward_Equip this_01;
            GameObject this_02;

            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
            this_01.SetChangeSetType(this.PKAKHAIMCME);
            this_02 = this_01.gameObject;
            UtilityClass.SetActiveSafe(this_02, true);
            this.ClickBack();
            return;
        });
        pTVar2 = pTVar1.Find("Btn_Select/Label_Select");
        if ((pTVar2) != (null))
        {
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0057");
            pUVar3.text = pSVar9;
            pTVar1 = pTVar1.Find("Back/Line_Top/Label_Title");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0041");
            pUVar3.text = pSVar9;
            if ((this.PKAKHAIMCME) == (0))
            {
                this.INLJKIKPIAH.text = string.Empty;
                this.DPBEJJDGCJB.text = string.Empty;
                pUVar12 = this.GGLGKCCLCPF;
                pUVar12[0].Set(true, true);
            }
            else
            {
                pUVar12 = this.GGLGKCCLCPF;
                uVar13 = ((int)this.PKAKHAIMCME) - (2);
                pUVar12[uVar13].Set(true, false);
                this.SetOption(uVar13);
            }
            return;
        }
    }

    public void SetOption(int IDMNGAEOCBB)
    {
        bool bVar1;
        TableManager pTVar3;
        string pSVar5;
        UIToggle[] pUVar6;
        UILabel pUVar7;
        int iStack_58;
        int iStack_54;

        if ((-(1)) < (IDMNGAEOCBB))
        {
            pUVar6 = this.GGLGKCCLCPF;
            bVar1 = pUVar6[IDMNGAEOCBB].value;
            if (bVar1)
            {
                pUVar7 = this.INLJKIKPIAH;
                pTVar3 = TableManager.Instance;
                iStack_54 = (IDMNGAEOCBB) + (1);
                pSVar5 = UtilityClass.StrFormat("equipment_set_name_{0:D4}", iStack_54);
                pSVar5 = pTVar3.GetDescription(pSVar5);
                pUVar7.text = pSVar5;
                pUVar7 = this.DPBEJJDGCJB;
                pTVar3 = TableManager.Instance;
                iStack_58 = (IDMNGAEOCBB) + (1);
                pSVar5 = UtilityClass.StrFormat("equipment_set_{0:D4}", iStack_58);
                pSVar5 = pTVar3.GetDescription(pSVar5);
                pSVar5 = UtilityClass.StrFormat_1("{0}{1}", string.Empty, pSVar5);
                pUVar7.text = pSVar5;
                this.PKAKHAIMCME = (EEQUIPMENT_SET_TYPE)((IDMNGAEOCBB) + (2));
            }
        }
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Equip_Popup);
        return;
    }

    public void Set(Transform DMPCKJLPPBC, EEQUIPMENT_SET_TYPE OGDMNBKFDAK)
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UIToggle pUVar4;
        UIButton pUVar6;
        TableManager pTVar8;
        string pSVar9;
        UIToggle[] pUVar11;
        List<EventDelegate> pLVar12;
        int uVar13;
        int iStack_64;

        this.JMEODLGHBMN = DMPCKJLPPBC;
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Text_Bg/Label_SetName");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.INLJKIKPIAH = pUVar3;
        pTVar2 = pTVar1.Find("Text_Bg/Label_Option");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.DPBEJJDGCJB = pUVar3;
        uVar13 = 0;
        while (true)
        {
            if ((this.GGLGKCCLCPF.Length) <= (uVar13))
            {
                break;
            }
            var selectedIndex = uVar13;
            pUVar11 = this.GGLGKCCLCPF;
            iStack_64 = (uVar13) + (1);
            pSVar9 = UtilityClass.StrFormat("Group_Slot/Group/Slot{0:D2}", iStack_64);
            pTVar2 = pTVar1.Find(pSVar9);
            pUVar4 = pTVar2.GetComponent<UIToggle>();
            pUVar11[uVar13] = pUVar4;
            pUVar11 = this.GGLGKCCLCPF;
            pLVar12 = pUVar11[uVar13].onChange;
            EventDelegate.Set(pLVar12, () =>
            {
                this.SetOption(selectedIndex);
                return;
            });
            uVar13 = (uVar13) + (1);
        }
        pTVar2 = pTVar1.Find("Btn_Exit");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickBack);
        pTVar2 = pTVar1.Find("Btn_Select");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickSelect);
        pTVar2 = pTVar1.Find("Btn_Select/Label_Select");
        if ((pTVar2) != (null))
        {
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0057");
            pUVar3.text = pSVar9;
            pTVar1 = pTVar1.Find("Back/Line_Top/Label_Title");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0041");
            pUVar3.text = pSVar9;
            if (OGDMNBKFDAK == (0))
            {
                this.INLJKIKPIAH.text = string.Empty;
                this.DPBEJJDGCJB.text = string.Empty;
                pUVar11 = this.GGLGKCCLCPF;
                pUVar11[0].Set(true, true);
            }
            else
            {
                pUVar11 = this.GGLGKCCLCPF;
                uVar13 = (int)OGDMNBKFDAK - 1;
                pUVar11[uVar13].Set(true, false);
                this.SetOption(uVar13);
            }
            return;
        }
    }

    public void ClickSelect()
    {
        int uVar1;
        int uVar3;
        bool bVar4;
        Transform pTVar6;
        GameObject pGVar7;
        string pSVar9;
        char pcVar10;
        UIToggle[] pUVar11;
        int uVar12;
        int uVar13;

        uVar1 = 0;
        uVar3 = -1;
        while (true)
        {
            uVar12 = uVar3;
            uVar13 = uVar1;
            if ((this.GGLGKCCLCPF.Length) <= (uVar13))
            {
                if ((-(1)) < (uVar12))
                {
                    pTVar6 = this.JMEODLGHBMN.Find("item_legendEquipSet/Icon_Equip_Active");
                    pGVar7 = pTVar6.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                    pTVar6 = this.JMEODLGHBMN;
                    var iStack_68 = (uVar12) + (1);
                    pSVar9 = UtilityClass.StrFormat("item_legendEquipSet/Icon_Equip_Active/Icon_Set{0:D2}", iStack_68);
                    pTVar6 = pTVar6.Find(pSVar9);
                    pGVar7 = pTVar6.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                }
                this.ClickBack();
                return;
            }
            pTVar6 = this.JMEODLGHBMN;
            uVar1 = (uVar13) + (1);
            var uStack_64 = uVar1;
            pSVar9 = UtilityClass.StrFormat("item_legendEquipSet/Icon_Equip_Active/Icon_Set{0:D2}", uStack_64);
            pTVar6 = pTVar6.Find(pSVar9);
            pGVar7 = pTVar6.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            pUVar11 = this.GGLGKCCLCPF;
            if ((pUVar11) == (null))
            {
                break;
            }
            bVar4 = pUVar11[uVar13].value;
            uVar3 = uVar12;
            if (bVar4)
            {
                pTVar6 = this.JMEODLGHBMN;
                bVar4 = pTVar6 != null;
                uVar3 = uVar13;
                if (!(bVar4))
                {
                    uVar3 = uVar12;
                }
            }
        }
    }
}