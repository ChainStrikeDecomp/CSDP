using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Equip_MaterialPopup : BaseSubUI
{
    private readonly int NNIGHNJIEFA;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string pSVar3;
        UIButton pUVar4;
        Transform pTVar6;
        UILabel pUVar7;
        UILabel pUVar8;
        UISprite pUVar9;
        List<EventDelegate> pLVar11;
        int iVar13;
        MaterialPopupItem GStack_88;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar3 = this_00.GetDescription("guardianmanage_0103");
        pUVar2.text = pSVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Btn_x");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickBack);
        if ((0) < (this.NNIGHNJIEFA))
        {
            iVar13 = 1;
            do
            {
                pTVar1 = this.LOOBBJGDEEF;
                iStack_64 = iVar13;
                pSVar3 = UtilityClass.StrFormat("Base/List/Grid/Item{0}", iStack_64);
                pTVar1 = pTVar1.Find(pSVar3);
                pTVar6 = pTVar1.Find("UI_Dungeon_Equip_MaterialPopup_Label_Name/UI_Dungeon_Equip_MaterialPopup_Label_Quantity");
                pUVar2 = pTVar6.GetComponent<UILabel>();
                pTVar6 = pTVar1.Find("UI_Dungeon_Equip_MaterialPopup_Label_Name/UI_Dungeon_Equip_MaterialPopup_Label_Count");
                pUVar7 = pTVar6.GetComponent<UILabel>();
                pTVar6 = pTVar1.Find("UI_Dungeon_Equip_MaterialPopup_Label_Name");
                pUVar8 = pTVar6.GetComponent<UILabel>();
                pTVar6 = pTVar1.Find("Slot/Icon");
                pUVar9 = pTVar6.GetComponent<UISprite>();
                GStack_88.mSpIcon = pUVar9;
                GStack_88.mLbName = pUVar8;
                GStack_88.mLbMaterialText = pUVar2;
                GStack_88.mLbMaterialCount = pUVar7;
                UIUtilityClass.ShowMaterialPopupItem(GStack_88, (iVar13) + (6000), false);
                pTVar6 = pTVar1.Find("Slot");
                var pUVar4_00 = pTVar6.GetComponent<UIEventTrigger>();
                pTVar1 = pTVar1.Find("Slot/TooltipPos");
                var tooltipPos = pTVar1;
                var selectedItemId = (iVar13) + (6000);
                pLVar11 = pUVar4_00.onPress;
                EventDelegate.Set(pLVar11, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    TableManager this_01;
                    ItemTableStr GStack_90;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    this_01 = TableManager.Instance;
                    if ((this_01) != (null))
                    {
                        GStack_90 = this_01.GetItemInfo(selectedItemId);
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(tooltipPos, GStack_90.mNameStr, GStack_90.mDescriptionStr);
                            return;
                        }
                    }
                });
                EventDelegate.Set(pUVar4_00.onDragOver, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    TableManager this_01;
                    ItemTableStr GStack_90;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    this_01 = TableManager.Instance;
                    if ((this_01) != (null))
                    {
                        GStack_90 = this_01.GetItemInfo(selectedItemId);
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(tooltipPos, GStack_90.mNameStr, GStack_90.mDescriptionStr);
                            return;
                        }
                    }
                });
                pLVar11 = pUVar4_00.onRelease;
                EventDelegate.Set(pLVar11, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                pLVar11 = pUVar4_00.onDragOut;
                EventDelegate.Set(pLVar11, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                iVar13 = (iVar13) + (1);
            } while ((iVar13) <= (this.NNIGHNJIEFA));
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Dungeon_Equip_MaterialPopup()
    {
        this.NNIGHNJIEFA = 3;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Equip_MaterialPopup);
        return;
    }

}