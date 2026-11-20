using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_WorldBoss_RewardPopup : BaseSubUI
{
    public override void Awake()
    {
        Transform this_00;
        UILabel this_01;
        TableManager this_02;

        this.Awake();
        this_00 = this.LOOBBJGDEEF.Find("Title");
        this_01 = this_00.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        this_01.text = this_02.GetDescription("cronous_tower_txt_06");
        this.InitButtons();
        this.InitTabs();
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Exit");
        var pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_RewardPopup);
            return;
        });
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_WorldBoss_RewardPopup_Grade this_00;
        UI_WorldBoss_RewardPopup_Rank this_01;
        UI_WorldBoss_RewardPopup_Join this_02;
        TableManager pTVar3;
        string pSVar4;
        UILabel pUVar5;

        pTVar1 = this.LOOBBJGDEEF.Find("Group_List_Weekly Grade");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_WorldBoss_RewardPopup_Grade>();
        pGVar2 = this_00.gameObject;
        pGVar2.SetActive(true);
        this_00.Init();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List_Weekly Rank");
        pGVar2 = pTVar1.gameObject;
        this_01 = pGVar2.AddComponent<UI_WorldBoss_RewardPopup_Rank>();
        pGVar2 = this_01.gameObject;
        pGVar2.SetActive(true);
        this_01.Init();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List_Point");
        pGVar2 = pTVar1.gameObject;
        this_02 = pGVar2.AddComponent<UI_WorldBoss_RewardPopup_Join>();
        pGVar2 = this_02.gameObject;
        pGVar2.SetActive(true);
        this_02.Init();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss008");
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab1/Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab1/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss009");
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab2/Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab2/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss010");
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab3/Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RewardPopup_Btn_Tab3/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        return;
    }
}