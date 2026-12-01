using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_WorldBoss_Attack_RankPopup : BaseSubUI
{
    private UI_WorldBoss_Attack_RankPopup_ScrollView EDNDFDGEOFE;
    private UILabel OIPOKLINIBL;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string LNENGBAHBKI;
        List<EventDelegate> pLVar7;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        LNENGBAHBKI = pTVar3.GetDescription("worldboss_attack_0025");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Btn_Exit");
        var pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Resizing_Tooltip);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RankPopup);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Info/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OIPOKLINIBL = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Text_Info/Text01");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pUVar2.text = pTVar3.GetDescription("arena_0006");
        this.InitPage();
        this.InitTabs();
        Action<Transform> openCallback = (Transform LFCNGGNAHAB) =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Popup_Resizing_Tooltip this_00;
            Transform DMPCKJLPPBC;
            TableManager pTVar4;
            string IBNNNEKJJJF;
            string MJIIKLLPGPJ;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Resizing_Tooltip) as UI_Popup_Resizing_Tooltip;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Resizing_Tooltip) as UI_Popup_Resizing_Tooltip;
            }
            DMPCKJLPPBC = this.transform;
            pTVar4 = TableManager.Instance;
            IBNNNEKJJJF = pTVar4.GetDescription("lobby_0018");
            pTVar4 = TableManager.Instance;
            MJIIKLLPGPJ = pTVar4.GetDescription("worldboss_attack_0033");
            if ((this_00) != (null))
            {
                this_00.Set_2(LFCNGGNAHAB, DMPCKJLPPBC, IBNNNEKJJJF, MJIIKLLPGPJ);
                return;
            }
        };
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Text_Info/UI_WorldBoss_Attack_RankPopup_Btn_Help");
        var pOVar5 = pTVar1.GetComponent<UIEventTrigger>();
        var etHelp = pOVar5;
        pLVar7 = pOVar5.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            Transform pTVar1;

            var this_00 = openCallback;
            pTVar1 = etHelp.transform;
            pTVar1 = pTVar1.Find("Tooltip_Position");
            this_00.Invoke(pTVar1);
            return;
        });
        var GKMEFHBPPKM_00 = pOVar5.onDragOver;
        EventDelegate.Set(GKMEFHBPPKM_00, () =>
        {
            Transform pTVar1;

            var this_00 = openCallback;
            pTVar1 = etHelp.transform;
            pTVar1 = pTVar1.Find("Tooltip_Position");
            this_00.Invoke(pTVar1);
            return;
        });
        pLVar7 = pOVar5.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Resizing_Tooltip);
            return;
        });
        var GKMEFHBPPKM = pOVar5.onDragOut;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Resizing_Tooltip);
            return;
        });
        return;
    }

    public void InitPage()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_WorldBoss_Attack_RankPopup_ScrollView pUVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Reward");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<UI_WorldBoss_Attack_RankPopup_ScrollView>();
        this.EDNDFDGEOFE = pUVar2;
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        TableManager pTVar3;
        string pSVar4;
        UILabel pUVar5;

        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RankPopup_Btn_Tab1");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tg1 = pOVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss_attack_0008");
        pTVar1 = tg1.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = tg1.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        var pIVar7 = tg1.onChange;
        EventDelegate.Set(pIVar7, () =>
        {
            bool bVar1;

            bVar1 = tg1.value;
            if (bVar1)
            {
                this.ClickToggle(HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.DAMAGE_RANKING);
                return;
            }
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tab1/UI_WorldBoss_RankPopup_Btn_Tab2");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tg2 = pOVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss_attack_0009");
        pTVar1 = tg2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pTVar1 = tg2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar5.text = pSVar4;
        pIVar7 = tg2.onChange;
        EventDelegate.Set(pIVar7, () =>
        {
            bool bVar1;

            bVar1 = tg2.value;
            if (bVar1)
            {
                this.ClickToggle(HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.JOIN_RANKING);
                return;
            }
            return;
        });
        return;
    }

    public void ClickToggle(HttpData_GetWorldBossAttackRanking.eRANKING_TYPE EODEHPPLFGM)
    {
        HttpData_GetWorldBossAttackRanking.eRANKING_TYPE DLFFKCJOHLK;
        NetworkManager this_01;
        WorldBossAttackManager this_02;
        HttpData_GetWorldBossAttackRanking this_03;
        TableManager this_05;
        string LNENGBAHBKI;
        string ppSVar1;
        UILabel this_06;
        WorldBossAttackManager.WorldBossAttackSeasonObj WStack_90;
        
        var eType = EODEHPPLFGM;
        this_01 = NetworkManager.Instance;
        this_02 = WorldBossAttackManager.Instance;
        WStack_90 = this_02.mWorldBossAttackSeasonObj;
        DLFFKCJOHLK = eType;
        this_03 = new(WStack_90.mSeason, DLFFKCJOHLK);
        this_01.SendPacket<HttpData_GetWorldBossAttackRanking>(this_03, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            UI_WorldBoss_Attack_RankPopup_ScrollView this_00;
            this_00 = this.EDNDFDGEOFE;
            this_00.SetState(eType, KPKFOPLHEJN);
            return;
        }, true);
        if (eType == HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.JOIN_RANKING)
        {
            this_06 = this.OIPOKLINIBL;
            this_05 = TableManager.Instance;
            ppSVar1 = "worldboss_attack_0011_1";
        }
        else
        {
            if (eType != HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.DAMAGE_RANKING)
            {
                return;
            }
            this_06 = this.OIPOKLINIBL;
            this_05 = TableManager.Instance;
            ppSVar1 = "worldboss_attack_0011";
        }
        LNENGBAHBKI = this_05.GetDescription(ppSVar1);
        if ((this_06) != (null))
        {
            this_06.text = LNENGBAHBKI;
            return;
        }
    }
}