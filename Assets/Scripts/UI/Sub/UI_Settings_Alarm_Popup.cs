using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Settings_Alarm_Popup : BaseSubUI
{
    private bool OJBKGEODMEI;
    private bool KJPIAHAFHMN;
    private bool DPENLLFNGOF;
    private UIToggle MMNGIHFEFEG;
    private GameObject BAHKKNPNMIN;

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIToggle pUVar6;
        GameObject pGVar10;
        UIToggle pUVar11;
        GameInfo this_01;
        string b;
        List<EventDelegate> pLVar14;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_031");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Alarm/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_035");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Alarm/Toggle_Btn");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        var tgAlarm_Game = pUVar6;
        pLVar14 = pUVar6.onChange;
        EventDelegate.Add(pLVar14, () =>
        {
            bool BOJELLEDLJM;

            BOJELLEDLJM = tgAlarm_Game.value;
            this.ChangeAlarm_Game(BOJELLEDLJM);
            return;
        });
        var pPVar8 = PushManager.Instance;
        bVar1 = pPVar8.IsAllowPushToGame;
        this.OJBKGEODMEI = bVar1;
        tgAlarm_Game.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Notice_Alarm/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_036");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Notice_Alarm/Toggle_Btn");
        var pOVar9 = pTVar2.GetComponent<UIToggle>();
        var tgAlarm_Notice = pOVar9;
        var GKMEFHBPPKM = pOVar9.onChange;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            bool JHALFIGFMPG;

            JHALFIGFMPG = tgAlarm_Notice.value;
            this.ChangeAlarm_Notice(JHALFIGFMPG);
            return;
        });
        pPVar8 = PushManager.Instance;
        bVar1 = pPVar8.IsAllowPushToNotice;
        this.KJPIAHAFHMN = bVar1;
        tgAlarm_Notice.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Night_Alarm/DimBlock");
        pGVar10 = pTVar2.gameObject;
        this.BAHKKNPNMIN = pGVar10;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Night_Alarm/Toggle_Btn");
        pUVar11 = pTVar2.GetComponent<UIToggle>();
        this.MMNGIHFEFEG = pUVar11;
        this_01 = GameInfo.Instance;
        pSVar5 = this_01.CurrentLanguage;
        b = SystemLanguage.Korean.ToString();
        bVar1 = pSVar5 == b;
        pTVar2 = this.transform;
        if (bVar1)
        {
            pTVar2 = pTVar2.Find("Night_Alarm/Icon/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("game_option_037");
            pUVar3.text = pSVar5;
            pLVar14 = this.MMNGIHFEFEG.onChange;
            EventDelegate.Add(pLVar14, () =>
            {
                bool HAFIABOHDKB;

                HAFIABOHDKB = MMNGIHFEFEG.value;
                this.ChangeAlarm_Night(HAFIABOHDKB);
                return;
            });
            pPVar8 = PushManager.Instance;
            bVar1 = pPVar8.IsAllowPushToNight;
            this.DPENLLFNGOF = bVar1;
            this.MMNGIHFEFEG.value = bVar1;
            pGVar10 = this.BAHKKNPNMIN;
            bVar1 = this.KJPIAHAFHMN;
            bVar1 = (bVar1) == (false);
        }
        else
        {
            pTVar2 = pTVar2.Find("Night_Alarm");
            pGVar10 = pTVar2.gameObject;
            bVar1 = false;
        }
        UtilityClass.SetActiveSafe(pGVar10, bVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_038");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Ok");
        var pUVar6_00 = pTVar2.GetComponent<UIButton>();
        pLVar14 = pUVar6_00.onClick;
        EventDelegate.Add(pLVar14, this.ClickOk);
        pTVar2 = pUVar6_00.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        return;
    }

    public void ClickOk()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Alarm_Popup);
        return;
    }

    public void ChangeAlarm_Game(bool BOJELLEDLJM)
    {
        PushManager this_00;
        PushManager.GAME_PUSH_FLAG OKGJGMNMFPB;
        this.OJBKGEODMEI = BOJELLEDLJM;
        this_00 = PushManager.Instance;
        OKGJGMNMFPB = PushManager.GAME_PUSH_FLAG.Use;
        if ((this.OJBKGEODMEI) == (false))
        {
            OKGJGMNMFPB = PushManager.GAME_PUSH_FLAG.NotUse;
        }
        this_00.SetGamePushState(OKGJGMNMFPB);
        return;
    }

    public void ChangeAlarm_Night(bool HAFIABOHDKB)
    {
        string pSVar1;
        PushManager this_00;
        bool pbVar2;
        bool pbVar3;
        pbVar3 = this.KJPIAHAFHMN;
        if ((pbVar3) != (false))
        {
            pbVar2 = this.DPENLLFNGOF;
            if (((pbVar2) != (false)) != (HAFIABOHDKB))
            {
                pbVar2 = HAFIABOHDKB;
                pSVar1 = Inlined.FUN_01240194(pbVar3);
                UtilityClass.DeviceTestLogger("Set Push Notice", pSVar1);
                pSVar1 = Inlined.FUN_01240194(pbVar2);
                UtilityClass.DeviceTestLogger("Set Push Night", pSVar1);
                this_00 = PushManager.Instance;
                this_00.SetHivePushState((pbVar3) != (false), (pbVar2) != (false));
                return;
            }
        }
        return;
    }

    public void ChangeAlarm_Notice(bool JHALFIGFMPG)
    {
        bool bVar1;
        string pSVar2;
        PushManager this_00;
        bool pbVar3;
        UIToggle x;
        GameObject BGPFPBHEKJL;

        pbVar3 = this.KJPIAHAFHMN;
        pbVar3 = JHALFIGFMPG;
        if (!(JHALFIGFMPG))
        {
            this.DPENLLFNGOF = false;
            x = this.MMNGIHFEFEG;
            bVar1 = x != null;
            if (bVar1)
            {
                this.MMNGIHFEFEG.Set(false, true);
            }
        }
        BGPFPBHEKJL = this.BAHKKNPNMIN;
        bVar1 = this.KJPIAHAFHMN;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (bVar1) == (false));
        pSVar2 = Inlined.FUN_01240194(pbVar3);
        UtilityClass.DeviceTestLogger("Set Push Notice", pSVar2);
        pSVar2 = Inlined.FUN_01240194(this.DPENLLFNGOF);
        UtilityClass.DeviceTestLogger("Set Push Night", pSVar2);
        this_00 = PushManager.Instance;
        this_00.SetHivePushState((pbVar3) != (false), (this.DPENLLFNGOF) != (false));
        return;
    }

}