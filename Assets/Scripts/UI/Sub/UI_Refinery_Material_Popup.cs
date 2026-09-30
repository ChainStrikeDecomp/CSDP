using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Refinery_Material_Popup : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("guardianmanage_0103");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        this.SetGroup1();
        this.SetGroup2();
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Material_Popup);
        return;
    }

    public void SetGroup1()
    {
        string LNENGBAHBKI;
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        List<ItemTableStr> pLVar5;
        UISprite this_03;
        UIAtlas LNENGBAHBKI_00;
        UserInfo this_04;
        UIEventTrigger pUVar6;
        int index;
        List<EventDelegate> pLVar9;
        ItemTableStr GStack_180;
        CommonRscStr GStack_130;
        ItemTableStr GStack_110;
        ItemTableStr GStack_c0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/List/Group_1/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0013");
        pUVar2.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pLVar5 = pTVar3.GetItemTables(EITEM_TYPE.set_piece);
        var itemTables = pLVar5;
        index = 0;
        do
        {
            pTVar1 = this.transform;
            var iStack_6c = index;
            pSVar4 = UtilityClass.StrFormat("Base/List/Grid_1/Item{0}", iStack_6c);
            var this_02 = pTVar1.Find(pSVar4);
            var trRoot = this_02;
            pTVar1 = this_02.Find("Label_Name");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pLVar5 = itemTables;
            GStack_c0 = pLVar5[index];
            pUVar2.text = GStack_c0.mNameStr;
            pTVar1 = trRoot.Find("Icon");
            this_03 = pTVar1.GetComponent<UISprite>();
            pTVar3 = TableManager.Instance;
            pLVar5 = itemTables;
            GStack_110 = pLVar5[index];
            GStack_130 = pTVar3.GetCommonRscInfo(GStack_110.mCommonRscTableId);
            LNENGBAHBKI = GStack_130.mRsc1_Sprite;
            pSVar4 = GStack_130.mRsc1;
            LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(pSVar4);
            this_03.atlas = LNENGBAHBKI_00;
            this_03.spriteName = LNENGBAHBKI;
            pTVar1 = trRoot.Find("Label_Name/Label_Count");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this_04 = UserInfo.Instance;
            pLVar5 = itemTables;
            GStack_180 = pLVar5[index];
            var GStack_68 = this_04.GetItemObj(GStack_180.mTableID);
            pSVar4 = Inlined.FUN_024e6208(GStack_68.mCount, "N0");
            pUVar2.text = pSVar4;
            var nIndex = index;
            pUVar6 = trRoot.GetComponent<UIEventTrigger>();
            pLVar9 = pUVar6.onPress;
            EventDelegate.Set(pLVar9, () =>
            {
                Transform OHJPMCMDAFE;
                List<ItemTableStr> this_00;
                ItemTableStr GStack_80;

                OHJPMCMDAFE = trRoot.Find("TooltipPos");
                this_00 = itemTables;
                GStack_80 = this_00[nIndex];
                this.ShowTooltip(OHJPMCMDAFE, GStack_80);
                return;
            });
            pLVar9 = pUVar6.onRelease;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
                return;
            });
            index = (index) + (1);
        } while ((index) != (0xc));
        return;
    }

    public void SetGroup2()
    {
        string LNENGBAHBKI;
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        List<ItemTableStr> pLVar5;
        UISprite this_03;
        UIAtlas LNENGBAHBKI_00;
        UserInfo this_04;
        UIEventTrigger pUVar6;
        int index;
        List<EventDelegate> pLVar9;
        ItemTableStr GStack_180;
        CommonRscStr GStack_130;
        ItemTableStr GStack_110;
        ItemTableStr GStack_c0;
        int iStack_6c;
        ItemObj GStack_68;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/List/Group_2/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0014");
        pUVar2.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pLVar5 = pTVar3.GetItemTables(EITEM_TYPE.core_stone);
        var itemTables = pLVar5;
        index = 0;
        do
        {
            pTVar1 = this.transform;
            iStack_6c = index;
            pSVar4 = UtilityClass.StrFormat("Base/List/Grid_2/Item{0}", iStack_6c);
            var this_02 = pTVar1.Find(pSVar4);
            var trRoot = this_02;
            pTVar1 = this_02.Find("Label_Name");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pLVar5 = itemTables;
            GStack_c0 = pLVar5[index];
            pUVar2.text = GStack_c0.mNameStr;
            pTVar1 = trRoot.Find("Icon");
            this_03 = pTVar1.GetComponent<UISprite>();
            pTVar3 = TableManager.Instance;
            pLVar5 = itemTables;
            GStack_110 = pLVar5[index];
            GStack_130 = pTVar3.GetCommonRscInfo(GStack_110.mCommonRscTableId);
            LNENGBAHBKI = GStack_130.mRsc1_Sprite;
            pSVar4 = GStack_130.mRsc1;
            LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(pSVar4);
            this_03.atlas = LNENGBAHBKI_00;
            this_03.spriteName = LNENGBAHBKI;
            pTVar1 = trRoot.Find("Label_Name/Label_Count");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this_04 = UserInfo.Instance;
            pLVar5 = itemTables;
            GStack_180 = pLVar5[index];
            GStack_68 = this_04.GetItemObj(GStack_180.mTableID);
            pSVar4 = Inlined.FUN_024e6208(GStack_68.mCount, "N0");
            pUVar2.text = pSVar4;
            var nIndex = index;
            pUVar6 = trRoot.GetComponent<UIEventTrigger>();
            pLVar9 = pUVar6.onPress;
            EventDelegate.Set(pLVar9, () =>
            {
                Transform OHJPMCMDAFE;
                List<ItemTableStr> this_00;
                ItemTableStr GStack_80;

                OHJPMCMDAFE = trRoot.Find("TooltipPos");
                this_00 = itemTables;
                GStack_80 = this_00[nIndex];
                this.ShowTooltip(OHJPMCMDAFE, GStack_80);
                return;
            });
            pLVar9 = pUVar6.onRelease;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
                return;
            });
            index = (index) + (1);
        } while ((index) != (3));
        return;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

}