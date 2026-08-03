using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Battle_Boss_Direction_Skip : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button/Button_Giveup");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, ClickSkip);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button/Button_Giveup/Label");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("common0065");
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void ClickSkip()
    {
        BattleRule this_00;

        this_00 = BattleRule.Instance;
        this_00.NotifyAppearSkip_EnemyBoss();
        return;
    }


    public override void CustomBackFunction()
    {
        BattleRule this_00;

        this_00 = BattleRule.Instance;
        this_00.NotifyAppearSkip_EnemyBoss();
        return;
    }
}