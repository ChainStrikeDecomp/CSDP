using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Result_Stats : BaseSubUI
{
    public enum eTYPE
    {
        NORMAL = 0,
        GUILD = 1
    }

    public void Init(UI_Result_Stats.eTYPE EODEHPPLFGM)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_Result_Stats_Summary this_00;
        UI_Result_Stats_Summary02 this_01;
        UIToggledObjects pUVar3;
        GameObject value;
        UI_Result_Stats_Attack this_02;
        UI_Result_Stats_Defence this_03;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<GameObject> this_04;
        List<EventDelegate> GKMEFHBPPKM;
        Callback this_05;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Summary");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_Result_Stats_Summary>();
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Summary02");
        pGVar2 = pTVar1.gameObject;
        this_01 = pGVar2.AddComponent<UI_Result_Stats_Summary02>();
        this_01.Init();
        if ((EODEHPPLFGM) == (UI_Result_Stats.eTYPE.GUILD))
        {
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab1");
            pUVar3 = pTVar1.GetComponent<UIToggledObjects>();
            this_04 = pUVar3.activate;
            value = this_01.gameObject;
            this_04[0] = value;
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Attack");
        pGVar2 = pTVar1.gameObject;
        this_02 = pGVar2.AddComponent<UI_Result_Stats_Attack>();
        this_02.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Defence");
        pGVar2 = pTVar1.gameObject;
        this_03 = pGVar2.AddComponent<UI_Result_Stats_Defence>();
        this_03.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Exit");
        var pUVar3_1 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Result_Stats);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab1/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_01");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab2/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_02");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab3/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_03");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab1/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_01");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab2/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_02");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Top_Menu/Btn_Tab3/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_03");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title/Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_13");
        pUVar4.text = pSVar6;
        return;
    }
}