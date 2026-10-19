using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Pvp_Battle_Info : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Exit");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Battle/Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0024");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Battle/Title/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0025");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Streak Point/Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0026");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Streak Point/Title/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0027");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Refresh/Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0028");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Info_Refresh/Title/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0029");
        pUVar3.text = pSVar5;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Battle_Info);
        return;
    }
}