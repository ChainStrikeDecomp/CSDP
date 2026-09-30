using Goto;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static Goto.ToMove;
using static UI_TopInfo;

public class UI_Refinery : BaseMainUI
{
    private UI_Refinery_Talk HMEMPCEPEEK;
    private GameObject NELPNOHAGDB;

    public enum eSTATE
    {
        DISMANTLE = 0,
        DIRECTION = 1,
        EQUIP = 2,
        RELIC = 3
    }

    public override void Awake()
    {
        UPResourceManager this_00;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIManager pUVar6;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;
        UIButton pUVar8;
        GameObject pGVar10;
        UI_Refinery_Talk pUVar11;
        UI_ChatBar this_02;
        SubscribeWhisperBadge this_03;
        List<EventDelegate> pLVar14;
        ActionPack TVar15;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("lobby_0013");
        pUVar3.text = pSVar5;
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_01.ShowOtherType(MKIHBKGJBNC);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Btn_Back");
        pUVar8 = pTVar2.GetComponent<UIButton>();
        pLVar14 = pUVar8.onClick;
        EventDelegate.Set(pLVar14, this.ClickBack);
        this.InitTabs();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Talk");
        pGVar10 = pTVar2.gameObject;
        if ((pGVar10) != (null))
        {
            pUVar11 = pGVar10.AddComponent<UI_Refinery_Talk>();
            this.HMEMPCEPEEK = pUVar11;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Btn_Material");
            pUVar8 = pTVar2.GetComponent<UIButton>();
            pLVar14 = pUVar8.onClick;
            EventDelegate.Set(pLVar14, this.ClickMatList);
            pTVar2 = pUVar8.transform;
            pTVar2 = pTVar2.Find("Label_Material");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardianmanage_0103");
            pUVar3.text = pSVar5;
            pTVar2 = this.transform;
            if ((pTVar2) != (null))
            {
                pTVar2 = pTVar2.Find("Btn_chat");
                pUVar8 = pTVar2.GetComponent<UIButton>();
                pLVar14 = pUVar8.onClick;
                EventDelegate.Set(pLVar14, () =>
                {
                    ChatManager this_00;

                    this_00 = ChatManager.Instance;
                    this_00.OpenMainUI();
                    return;
                });
                pTVar2 = pUVar8.transform;
                pTVar2 = pTVar2.Find("Background/Badge");
                pGVar10 = pTVar2.gameObject;
                this.NELPNOHAGDB = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
                pUVar6 = UIManager.Instance;
                if ((pUVar6) != (null))
                {
                    this_02 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
                    pTVar2 = pUVar8.transform;
                    this_02.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_B);
                    pTVar2 = this.transform;
                    if ((pTVar2) != (null))
                    {
                        pTVar2 = pTVar2.Find("Btn_Material/Background");
                        this_02.SetLeftAnchor(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_B, 1);
                        TVar15 = ToMove.GetData();
                        this.SetState((eSTATE)TVar15.mValue1);
                        SoundHelper.Play("bgm_menu01", 0.0f);
                        pGVar10 = this.NELPNOHAGDB;
                        this_03 = new(pGVar10);
                        this.mIWhisper = this_03;
                        return;
                    }
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Refinery_Direction x;
        UI_Refinery_Equip x_00;
        UI_Refinery_Relic this_00;

        pUVar3 = UIManager.Instance;
        x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Refinery_Direction) as UI_Refinery_Direction;
        pUVar3 = UIManager.Instance;
        x_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Refinery_Equip) as UI_Refinery_Equip;
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Refinery_Relic) as UI_Refinery_Relic;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            bVar2 = this_00.Is_Excute_Fx;
            if (bVar2)
            {
                return;
            }
        }
        bVar2 = x != null;
        if (bVar2)
        {
            if (x._FNFKFOHBIDI_k__BackingField)
            {
                return;
            }
        }
        bVar2 = x_00 != null;
        if (bVar2)
        {
            if (x_00._FNFKFOHBIDI_k__BackingField)
            {
                return;
            }
        }
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        ChatManager this_00;
        UIManager pUVar1;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar1 = UIManager.Instance;
        pUVar1.GoPrevMainUI();
        return;
    }

    public void ClickMatList()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Material_Popup);
        return;
    }

    public void InitTabs()
    {
        int iVar1;
        UIToggle item;
        Array this_04;
        UIToggle pDVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIToggle this_05;
        List<UIToggle> pLVar7;
        int iVar9;
        int iStack_64;

        var this_01 = new List<UIToggle>();
        var tgs = this_01;
        iVar9 = 1;
        while (true)
        {
            this_04 = Enum.GetValues(typeof(eSTATE));
            iVar1 = this_04.Length;
            if ((iVar1) <= ((iVar9) + (-(1))))
            {
                break;
            }
            pLVar7 = tgs;
            pTVar3 = this.transform;
            iStack_64 = iVar9;
            pSVar6 = UtilityClass.StrFormat("UI_Tab/Btn_Tab{0}", iStack_64);
            pTVar3 = pTVar3.Find(pSVar6);
            item = pTVar3.GetComponent<UIToggle>();
            pLVar7.Add(item);
            var nIndex = (iVar9) + (-(1));
            pLVar7 = tgs;
            pDVar2 = pLVar7[nIndex];
            var GKMEFHBPPKM = pDVar2.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;
                UIToggle this_00;
                List<UIToggle> this_01;

                this_01 = tgs;
                this_00 = this_01[nIndex];
                bVar1 = this_00.value;
                if (!(bVar1))
                {
                    return;
                }
                this.SetState((eSTATE)nIndex);
                return;
            });
            iVar9 = (iVar9) + (1);
        }
        pDVar2 = tgs[0];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0146");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[0];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0146");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[1];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("refinery_0009");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[1];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("refinery_0009");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[2];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0095");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[2];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0095");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[3];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0064");
        pUVar4.text = pSVar6;
        pDVar2 = tgs[3];
        pTVar3 = pDVar2.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0064");
        pUVar4.text = pSVar6;
        this_05 = tgs[0];
        this_05.value = true;
        return;
    }

    public void SetState(UI_Refinery.eSTATE DJGCFHHJPLL)
    {
        UIManager pUVar2;
        UI_Refinery_Dismantle this_00;
        UI_Refinery_Direction this_01;
        UI_Refinery_Equip this_02;
        UI_Refinery_Relic this_03;
        GameObject BGPFPBHEKJL;
        UI_Refinery_Equip_Slot OMAAIPIHBPC;
        GameObject[] pGVar3;
        UI_Refinery_Relic_Slot OMAAIPIHBPC_00;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Direction);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Equip);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Relic);
        this.HMEMPCEPEEK.SetData(DJGCFHHJPLL);
        switch (DJGCFHHJPLL)
        {
            case eSTATE.DISMANTLE:
                pUVar2 = UIManager.Instance;
                this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle) as UI_Refinery_Dismantle;
                this_00.ClearAllSelectedSlots();
                this_00.SetEquipList();
                this_00.SetNonSelect();
                return;
            case eSTATE.DIRECTION:
                pUVar2 = UIManager.Instance;
                this_01 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Direction) as UI_Refinery_Direction;
                this_01.SetFirstSlot();
                BGPFPBHEKJL = this_01.KBAIKKALGIM.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            case eSTATE.EQUIP:
                break;
            case eSTATE.RELIC:
                pUVar2 = UIManager.Instance;
                this_03 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Relic) as UI_Refinery_Relic;
                pGVar3 = this_03.OKANNJAGFLH.Slots;
                OMAAIPIHBPC_00 = pGVar3[0].GetComponent<UI_Refinery_Relic_Slot>();
                this_03.SetSelect(OMAAIPIHBPC_00);
                return;
            default:
                return;
        }
        pUVar2 = UIManager.Instance;
        this_02 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Equip) as UI_Refinery_Equip;
        pGVar3 = this_02.OKANNJAGFLH.Slots;
        OMAAIPIHBPC = pGVar3[0].GetComponent<UI_Refinery_Equip_Slot>();
        this_02.SetSelect(OMAAIPIHBPC);
        return;
    }
}