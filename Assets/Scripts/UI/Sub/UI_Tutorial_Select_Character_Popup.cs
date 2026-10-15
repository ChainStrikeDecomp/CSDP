using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Tutorial_Select_Character_Popup : BaseSubUI
{
    private UI_Tutorial_BackBoard MONPCIOJHND;
    private List<int> OBIPJEGHDFJ;
    private List<int> ONKBPJOPAHC;
    private List<int> JIFCFOBPPJP;

    public enum TUTORIALID
    {
        character_tuto1 = 0,
        character_tuto2 = 1,
        character_tuto3 = 2
    }

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        int iVar8;
        List<EventDelegate> pLVar9;
        int iVar10;
        int iStack_88;
        int iStack_84;
        int iStack_80;
        int iStack_7c;
        int iStack_78;
        int iStack_74;
        int iStack_70;
        int iStack_6c;
        int iStack_68;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Tutorial_Select_Character_Popup_Btn_Exit");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("5star_select_01");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("5star_select_02");
        pUVar4.text = pSVar6;
        iVar8 = 0;
        iVar10 = 0x94f35;
        do
        {
            this.OBIPJEGHDFJ.Add((iVar8) + (0x5dd));
            this.ONKBPJOPAHC.Add(iVar10);
            this.JIFCFOBPPJP.Add(iVar8);
            iVar8 = (iVar8) + (1);
            iVar10 = (iVar10) + (100);
        } while ((iVar8) != (3));
        iVar8 = 0;
        while (true)
        {
            pTVar1 = this.transform;
            iVar10 = (iVar8) + (1);
            iStack_64 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Base/List0{0}/UI_Tutorial_Select_Character_Popup_Btn_Collection", iStack_64);
            pTVar1 = pTVar1.Find(pSVar6);
            pUVar2 = pTVar1.GetComponent<UIButton>();
            pTVar1 = pUVar2.transform;
            iStack_68 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Btn_5star_select_info_{0}", iStack_68);
            pTVar1.name = pSVar6;
            pLVar9 = pUVar2.onClick;
            // iVar8
            var i = (TUTORIALID)iVar8;
            EventDelegate.Set(pLVar9, () => this.ClickGoCollection(i));
            pTVar1 = this.transform;
            iStack_6c = iVar10;
            pSVar6 = UtilityClass.StrFormat("Base/List0{0}/UI_Tutorial_Select_Character_Popup_Btn_Talk", iStack_6c);
            pTVar1 = pTVar1.Find(pSVar6);
            pUVar2 = pTVar1.GetComponent<UIButton>();
            pTVar1 = pUVar2.transform;
            iStack_70 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Btn_5star_select_scenario_{0}", iStack_70);
            pTVar1.name = pSVar6;
            pTVar1 = pUVar2.transform;
            pTVar1 = pTVar1.Find("Label_Talk");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("5star_select_09");
            pUVar4.text = pSVar6;
            pLVar9 = pUVar2.onClick;
            // i/iVar8
            var i00 = i;
            EventDelegate.Set(pLVar9, () => this.ClickTalk(i00));
            pTVar1 = this.transform;
            iStack_74 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Base/List0{0}/UI_Tutorial_Select_Character_Popup_Btn_Get", iStack_74);
            pTVar1 = pTVar1.Find(pSVar6);
            pUVar2 = pTVar1.GetComponent<UIButton>();
            pTVar1 = pUVar2.transform;
            iStack_78 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Btn_5star_select_get_{0}", iStack_78);
            if ((pTVar1) == (null))
            {
                break;
            }
            pTVar1.name = pSVar6;
            pTVar1 = pUVar2.transform;
            pTVar1 = pTVar1.Find("Label_Get");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("event_speciallogin_11");
            pUVar4.text = pSVar6;
            pLVar9 = pUVar2.onClick;
            // i/iVar8
            var i01 = i;
            EventDelegate.Set(pLVar9, () => this.ClickGet(i01));
            pTVar1 = this.transform;
            iStack_7c = iVar10;
            pSVar6 = UtilityClass.StrFormat("Base/List0{0}/Bg/Group_Info/Label_Info", iStack_7c);
            pTVar1 = pTVar1.Find(pSVar6);
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            iStack_80 = (iVar8) + (6);
            pSVar6 = UtilityClass.StrFormat("5star_select_0{0}", iStack_80);
            pSVar6 = pTVar5.GetDescription(pSVar6);
            pUVar4.text = pSVar6;
            pTVar1 = this.transform;
            iStack_84 = (iVar8) + (1);
            pSVar6 = UtilityClass.StrFormat("Base/List0{0}/Bg/Group_Info/Label_Name", iStack_84);
            pTVar1 = pTVar1.Find(pSVar6);
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            iStack_88 = (iVar8) + (3);
            pSVar6 = UtilityClass.StrFormat("5star_select_0{0}", iStack_88);
            pSVar6 = pTVar5.GetDescription(pSVar6);
            pUVar4.text = pSVar6;
            iVar8 = (iVar8) + (1);
            if ((iVar8) == (3))
            {
                return;
            }
        }
    }

    public void Init()
    {
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial_BackBoard);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial_Select_Character_Popup);
        return;
    }


    public UI_Tutorial_Select_Character_Popup()
    {
        List<int> pLVar1;

        pLVar1 = new();
        this.OBIPJEGHDFJ = pLVar1;
        pLVar1 = new();
        this.ONKBPJOPAHC = pLVar1;
        pLVar1 = new();
        this.JIFCFOBPPJP = pLVar1;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial_BackBoard);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial_Select_Character_Popup);
        return;
    }

    public void ClickGet(UI_Tutorial_Select_Character_Popup.TUTORIALID AMOFIOKGLDG)
    {
        int iVar1;
        TableManager pTVar2;
        object[] pGVar3;
        string pSVar4;
        string pSVar5;
        CommonMessageBox this_01;
        string AHFAENKFOJE;

        iVar1 = this.JIFCFOBPPJP[(int)AMOFIOKGLDG];
        var idx = iVar1;
        pTVar2 = TableManager.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar4 = UtilityClass.StrFormat("5star_select_13", pGVar3);
        pSVar4 = pTVar2.GetDescription(pSVar4);
        pTVar2 = TableManager.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar5 = UtilityClass.StrFormat("5star_select_14", pGVar3);
        pSVar5 = pTVar2.GetDescription(pSVar5);
        pSVar4 = UtilityClass.StrFormat("{0}\n {1}", pSVar4, pSVar5);
        this_01 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        pSVar5 = UtilityClass.StrFormat("5star_select_1{0}", idx);
        pSVar5 = pTVar2.GetDescription(pSVar5);
        pTVar2 = TableManager.Instance;
        AHFAENKFOJE = pTVar2.GetDescription("common0003");
        this_01.ShowYesNo_Move(pSVar5, pSVar4, AHFAENKFOJE, "common0001", "common0008", (IHDIMAPMCNH) =>
        {
            int HMLBBCBOGAL;
            UIManager this_00;
            UI_Summon this_01;
            List<int> this_02;

            if ((IHDIMAPMCNH) != (UI_MessageBox_Move.Action.Yes))
            {
                return;
            }
            this_00 = UIManager.Instance;
            this_01 = this_00.GetCurrentMainUI() as UI_Summon;
            this_02 = this.OBIPJEGHDFJ;
            if ((this_02) != (null))
            {
                HMLBBCBOGAL = this_02[idx];
                this_01.Summon_Tutorial(HMLBBCBOGAL);
                return;
            }
        });
        return;
    }

    public void ClickGoCollection(UI_Tutorial_Select_Character_Popup.TUTORIALID AMOFIOKGLDG)
    {
        int iVar2;
        TableManager pTVar3;
        List<RewardTableStr> this_00;
        UIManager this_01;
        UI_Collection_Info_Popup this_02;
        CharacterTableStr HPFPEOIINDC;
        string ppSVar6;
        UI_Collection_Info_Popup pUVar7;
        CharacterTableStr GStack_4c8;
        RewardTableStr GStack_358;
        TutorialTableStr GStack_330;

        iVar2 = this.OBIPJEGHDFJ[(int)AMOFIOKGLDG];
        pTVar3 = TableManager.Instance;
        GStack_330 = pTVar3.GetTutorialInfo(iVar2);
        if ((GStack_330.mRewardID) == (0))
        {
            ppSVar6 = "no reward data";
            LogClass.DebugLog(ppSVar6, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetRewardTable(GStack_330.mRewardID);
        iVar2 = this_00.Count;
        if (((this_00) == (null)) || ((iVar2) == (0)))
        {
            ppSVar6 = "no rewardtable data";
            LogClass.DebugLog(ppSVar6, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        pTVar3 = TableManager.Instance;
        GStack_358 = this_00[0];
        var GStack_330_1 = pTVar3.GetCharacterTable(GStack_358.mRewardID);
        var auStack_100 = GStack_330_1;
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        var auStack_410 = auStack_100;
        var auStack_270 = auStack_410;
        var auStack_1b8 = auStack_270;
        if ((this_02) != (null))
        {
            GStack_4c8 = auStack_1b8;
            HPFPEOIINDC = GStack_4c8;
            this_02.SetDirectionOnly(HPFPEOIINDC, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Tutorial_Select_Character_Popup);
                return;
            });
            this.ClickBack();
            return;
        }
    }

    public void ClickTalk(UI_Tutorial_Select_Character_Popup.TUTORIALID AMOFIOKGLDG)
    {
        bool bVar2;
        int ONFEJCNFMCD;
        UIManager pUVar3;
        GameObject BGPFPBHEKJL;
        UI_Tutorial_BackBoard this_01;

        ONFEJCNFMCD = this.ONKBPJOPAHC[(int)AMOFIOKGLDG];
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Tutorial_BackBoard);
        if (!(bVar2))
        {
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Tutorial_BackBoard) as UI_Tutorial_BackBoard;
            this.MONPCIOJHND = this_01;
        }
        this_01 = this.MONPCIOJHND;
        BGPFPBHEKJL = this_01.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        Story.Manager.ShowDirect(ONFEJCNFMCD, Story.Enum.MainType.Book, () =>
        {
            bool bVar1;
            GameObject BGPFPBHEKJL;
            UI_Tutorial_BackBoard x;

            x = this.MONPCIOJHND;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.MONPCIOJHND.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            return;
        });
        return;
    }
}