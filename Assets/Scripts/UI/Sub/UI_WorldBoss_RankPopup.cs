using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_WorldBoss_RankPopup : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Title");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("worldboss006");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Btn_Exit");
        var pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_RankPopup);
            return;
        });
        this.InitTabs();
        this.InitPage();
        return;
    }

    public void InitPage()
    {
        Transform pTVar1;
        GameObject pGVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank_Overall");
        pGVar2 = pTVar1.gameObject;
        pGVar2.AddComponent<UI_WorldBoss_RankPopup_Tab1>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank_Boss");
        pGVar2 = pTVar1.gameObject;
        pGVar2.AddComponent<UI_WorldBoss_RankPopup_Tab2>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank_Community");
        pGVar2 = pTVar1.gameObject;
        pGVar2.AddComponent<UI_WorldBoss_RankPopup_Tab3>();
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        TableManager pTVar3;
        string pSVar4;
        UILabel pUVar5;

        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab/UI_WorldBoss_RankPopup_Btn_Tab1");
        var pUVar2 = pTVar1.GetComponent<UIToggle>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss014");
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab/UI_WorldBoss_RankPopup_Btn_Tab2");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss015");
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab/UI_WorldBoss_RankPopup_Btn_Tab3");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss016");
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        return;
    }
}