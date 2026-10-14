using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Awaken_MaterialPopup : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        TableManager pTVar2;
        List<StageStr> this_01;
        UILabel pUVar4;
        string LNENGBAHBKI;
        UIButton pUVar5;
        UISprite pUVar7;
        UILabel pUVar8;
        UILabel pUVar9;
        List<EventDelegate> pLVar11;
        MaterialPopupItem GStack_228;
        RewardTableStr GStack_208;
        StageStr GStack_1e0;
        ChapterStr GStack_e8;

        base.Awake();
        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar2 = TableManager.Instance;
        GStack_e8 = pTVar2.GetChapter(ChapterType.Awaken_Material, ChapterIndex.None, ComplexType.NONE);
        pTVar2 = TableManager.Instance;
        this_01 = pTVar2.GetStageList(GStack_e8.mID);
        pTVar2 = TableManager.Instance;
        GStack_1e0 = this_01[0];
        var pOVar3 = pTVar2.GetRewardTable(GStack_1e0.mAdditional_reward_1);
        var reward = pOVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Title/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        LNENGBAHBKI = pTVar2.GetDescription("guardianmanage_0103");
        pUVar4.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar5.onClick;
        EventDelegate.Set(pLVar11, this.ClickBack);
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/Slot/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/UI_Dungeon_Awaken_MaterialPopup_Label_Name/UI_Dungeon_Awaken_MaterialPopup_Label_Quantity");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/UI_Dungeon_Awaken_MaterialPopup_Label_Name/UI_Dungeon_Awaken_MaterialPopup_Label_Count");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/UI_Dungeon_Awaken_MaterialPopup_Label_Name");
        pUVar9 = pTVar1.GetComponent<UILabel>();
        GStack_208 = reward[0];
        GStack_228.mSpIcon = pUVar7;
        GStack_228.mLbName = pUVar9;
        GStack_228.mLbMaterialText = pUVar4;
        GStack_228.mLbMaterialCount = pUVar8;
        UIUtilityClass.ShowMaterialPopupItem(GStack_228, GStack_208.mRewardID, false);
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/Slot");
        var pUVar5_00 = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = this.LOOBBJGDEEF.Find("Base/List/Grid/Item1/Slot/TooltipPos");
        var tooltipPos = pTVar1;
        if ((pUVar5_00) != (null))
        {
            EventDelegate.Set(pUVar5_00.onPress, () =>
            {
                bool bVar2;
                UIManager pUVar3;
                UI_Popup_Material_Tooltip this_00;
                TableManager this_01;
                ItemTableStr GStack_b8;
                RewardTableStr GStack_68;

                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                bVar2 = this_00 == null;
                if (bVar2)
                {
                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                }
                this_01 = TableManager.Instance;
                GStack_68 = reward[0];
                GStack_b8 = this_01.GetItemInfo(GStack_68.mRewardID);
                if ((this_00) != (null))
                {
                    this_00.Set_1(tooltipPos, GStack_b8.mNameStr, GStack_b8.mDescriptionStr);
                    return;
                }
            });
            EventDelegate.Set(pUVar5_00.onDragOver, () =>
            {
                bool bVar2;
                UIManager pUVar3;
                UI_Popup_Material_Tooltip this_00;
                TableManager this_01;
                ItemTableStr GStack_b8;
                RewardTableStr GStack_68;

                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                bVar2 = this_00 == null;
                if (bVar2)
                {
                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                }
                this_01 = TableManager.Instance;
                GStack_68 = reward[0];
                GStack_b8 = this_01.GetItemInfo(GStack_68.mRewardID);
                if ((this_00) != (null))
                {
                    this_00.Set_1(tooltipPos, GStack_b8.mNameStr, GStack_b8.mDescriptionStr);
                    return;
                }
            });
            pLVar11 = pUVar5_00.onRelease;
            EventDelegate.Set(pLVar11, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                return;
            });
            pLVar11 = pUVar5_00.onDragOut;
            EventDelegate.Set(pLVar11, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                return;
            });
            return;
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar2;
        UI_Dungeon_Awaken this_00;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetCurrentMainUI() as UI_Dungeon_Awaken;
        this_00.SetActiveFx(true, false);
        pUVar2 = UIManager.Instance;
        if ((pUVar2) != (null))
        {
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Awaken_MaterialPopup);
            return;
        }
    }
}