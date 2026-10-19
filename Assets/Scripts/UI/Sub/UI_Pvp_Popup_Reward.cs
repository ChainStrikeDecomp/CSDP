using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Pvp_Popup_Reward : BaseSubUI
{
    private UI_Pvp_Popup_Reward_Honor FJHGJECEOKN;
    private UI_Pvp_Popup_Reward_Grade CAAFJPPFAMM;
    private UI_Pvp_Popup_Reward_Rank AGHEINFGGJC;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar6;
        UI_Pvp_Popup_Reward_Honor this_00;
        UI_Pvp_Popup_Reward_Grade this_01;
        UI_Pvp_Popup_Reward_Rank this_02;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("selectstage_0010");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Exit");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_Reward);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Point");
        pGVar6 = pTVar1.gameObject;
        this_00 = pGVar6.AddComponent<UI_Pvp_Popup_Reward_Honor>();
        this.FJHGJECEOKN = this_00;
        pGVar6 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        this.FJHGJECEOKN.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Weekly Grade");
        pGVar6 = pTVar1.gameObject;
        this_01 = pGVar6.AddComponent<UI_Pvp_Popup_Reward_Grade>();
        this.CAAFJPPFAMM = this_01;
        pGVar6 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        this.CAAFJPPFAMM.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Weekly Rank");
        pGVar6 = pTVar1.gameObject;
        this_02 = pGVar6.AddComponent<UI_Pvp_Popup_Reward_Rank>();
        this.AGHEINFGGJC = this_02;
        pGVar6 = this_02.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        this.AGHEINFGGJC.Init();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0024");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab1/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab1/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0025");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab2/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab2/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("goods_21");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab3/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab3/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = pSVar4;
        return;
    }
}