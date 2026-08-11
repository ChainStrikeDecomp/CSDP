using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using static EventDelegate;
using UnityEngine;

[CanBack]
public class UI_Result_Repeat_Option : BaseSubUI
{
    private Action PEOJEGONINK;
    private UILabel CLBPGHHJPOK;
    private int CNPNKFPCCBP;
    private UIToggle MCNOLBPNDAE;
    private UIToggle JOODJKKHBBO;
    private UIToggle CJKABEABNFN;
    private UIToggle EJDPCLMPJOG;
    private UIToggle OGHHKPGGCAM;
    private UIToggle OLPKFJCNBBE;

    public override void CustomBackFunction()
    {
        Action this_00;

        this_00 = this.PEOJEGONINK;
        if ((this_00) != (null))
        {
            this_00.Invoke();
        }
        Close();
        return;
    }

    public void Init(Action PEKCEGADOCP)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar7;

        this.PEOJEGONINK = PEKCEGADOCP;
        pTVar1 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0064");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List01/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("expedition_0012");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_36_2");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Help01/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_34");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Help02/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_33");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List06/UI_Result_Repeat_Option_Btn_Help03/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_35");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List07/UI_Result_Repeat_Option_Btn_Help04/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_36");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Cancel/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0008");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Ok/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0112");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Cancel");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickCancel);
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSave);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Option01");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, () => { this.OpenEquipOption(GameDefine.eREPEAT_EQUIP.DISMANTLE); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Option02");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, () => { this.OpenEquipOption(GameDefine.eREPEAT_EQUIP.SELL); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Help01");
        var pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        pGVar7 = pTVar1.gameObject;
        // pGVar7
        EventDelegate.Set(pUVar5_et.onPress, () => { pGVar7.SetActive(true); });
        EventDelegate.Set(pUVar5_et.onRelease, () => { pGVar7.SetActive(false); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Help02");
        pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        var pOVar8 = pTVar1.gameObject;
        // pOVar8
        EventDelegate.Set(pUVar5_et.onPress, () => { pOVar8.SetActive(true); });
        EventDelegate.Set(pUVar5_et.onRelease, () => { pOVar8.SetActive(false); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List06/UI_Result_Repeat_Option_Btn_Help03");
        pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        pGVar7 = pTVar1.gameObject;
        if ((pUVar5_et) != (null))
        {
            // pGVar7
            EventDelegate.Set(pUVar5_et.onPress, () => { pGVar7.SetActive(true); });
            EventDelegate.Set(pUVar5_et.onRelease, () => { pGVar7.SetActive(false); });
            pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List07/UI_Result_Repeat_Option_Btn_Help04");
            pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
            pTVar1 = pUVar5_et.transform;
            pTVar1 = pTVar1.Find("ToolTip");
            pOVar8 = pTVar1.gameObject;
            if ((pUVar5_et) != (null))
            {
                // pOVar8
                EventDelegate.Set(pUVar5_et.onPress, () => { pOVar8.SetActive(true); });
                EventDelegate.Set(pUVar5_et.onRelease, () => { pOVar8.SetActive(false); });
                this.InitTgs();
                this.InitCount();
                return;
            }
        }
    }

    private void OpenEquipOption(GameDefine.eREPEAT_EQUIP DJGCFHHJPLL)
    {
        throw new NotImplementedException();
    }

    private void InitCount()
    {
        throw new NotImplementedException();
    }

    private void InitTgs()
    {
        throw new NotImplementedException();
    }

    private void Close()
    {
        throw new NotImplementedException();
    }

    private void ClickCancel()
    {
        throw new NotImplementedException();
    }

    private void ClickSave()
    {
        throw new NotImplementedException();
    }
}