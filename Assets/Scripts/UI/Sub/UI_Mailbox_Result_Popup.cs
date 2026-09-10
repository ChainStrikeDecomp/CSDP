using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Mailbox_Result_Popup : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.RewardItemObj> AMMLDDNHKGJ;

    public class Slot : MonoBehaviour
    {
        private UILabel LJGPIBIDCMC;
        private UILabel CLBPGHHJPOK;
        private UI_PortraitInfo BNLKLGBLHPN;
        private UIEventTrigger EMABBPKCADG;
        private UI_PortraitInfo_Equip HHDCLGBKOLN;
        private UIEventTrigger BKCEDLLMGPN;
        private UISprite MDCEIFPBLPD;
        private UIEventTrigger JOEABCEBOLH;

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            UILabel pUVar3;
            GameObject pGVar4;
            UI_PortraitInfo this_00;
            UIEventTrigger pUVar5;
            UI_PortraitInfo_Equip this_01;
            UISprite pUVar6;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("Label_Name");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar3;
            pTVar2 = pTVar1.Find("Label_Name/Label_Count");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.CLBPGHHJPOK = pUVar3;
            pTVar2 = pTVar1.Find("Icon/Char");
            pGVar4 = pTVar2.gameObject;
            this_00 = pGVar4.AddComponent<UI_PortraitInfo>();
            this.BNLKLGBLHPN = this_00;
            this_00.Init();
            pTVar2 = this.BNLKLGBLHPN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.EMABBPKCADG = pUVar5;
            pTVar2 = pTVar1.Find("Icon/Equip");
            pGVar4 = pTVar2.gameObject;
            this_01 = pGVar4.AddComponent<UI_PortraitInfo_Equip>();
            this.HHDCLGBKOLN = this_01;
            this_01.Init();
            pTVar2 = this.HHDCLGBKOLN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.BKCEDLLMGPN = pUVar5;
            pTVar2 = pTVar1.Find("Icon/Item/Item");
            pUVar6 = pTVar2.GetComponent<UISprite>();
            this.MDCEIFPBLPD = pUVar6;
            pTVar1 = pTVar1.Find("Icon/Item");
            pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
            this.JOEABCEBOLH = pUVar5;
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("letter_sys_017");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("UI_UI_Mailbox_Result_Popup_Btn_Ok/Label_Ok");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("UI_UI_Mailbox_Result_Popup_Btn_Ok");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar1 = pTVar1.Find("List/Grid");
        var pUVar6_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6_1;
        pUVar6_1.InitSlots<Slot>(this.InitSlot);
        this.OKANNJAGFLH.UpdateSlotDatas(0);
        return;
    }

    public UI_Mailbox_Result_Popup()
    {
        List<RewardItemObj> this_00;

        this_00 = new();
        this.AMMLDDNHKGJ = this_00;
        return;
    }

    public void ClickBack()
    {
        bool bVar1;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        UIManager this_02;
        string AACDGMKJPIM;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.mIsGetMailBoxCharSlotOver;
        if (bVar1)
        {
            this_01 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("letter_sys_020");
            AACDGMKJPIM = String.Empty;
            pTVar2 = TableManager.Instance;
            AHFAENKFOJE = pTVar2.GetDescription("common0003");
            this_01.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
        }
        this_02 = UIManager.Instance;
        this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Mailbox_Result_Popup);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        Slot this_00;
        RewardItemObj BGPFPBHEKJL;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        BGPFPBHEKJL = this.AMMLDDNHKGJ[IDMNGAEOCBB];
        this_00.Set(BGPFPBHEKJL);
        return;
    }

}