using Quest.Enum;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static UI_TopInfo;
using static UPSceneManager;

[CanBack]
public class UI_Achievement : BaseSubUI
{
    private GameObject MAAKNEDPEOM;
    private GameObject NKFHLOCGAMO;
    private GameObject DIBEJMIFJCN;
    private GameObject FJJJAFPFFIK;
    private UIToggle ENHJGMOJLHP;
    private UIToggle MDLOJOPPILH;
    private UI_QuestAchievement_TimeLimited HHJBHHCENOE;
    private UI_QuestAchievement_Achievement MLBIGBLMBLN;

    public override void Awake()
    {
        UPResourceManager this_00;
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject pGVar7;
        UI_QuestAchievement_TimeLimited pUVar8;
        UI_QuestAchievement_Achievement pUVar9;
        UIToggle pUVar10;
        List<EventDelegate> pLVar11;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Top/Btn_Back");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar2.onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            SceneType UVar2;
            UPSceneManager this_00;
            UIManager pUVar3;

            this_00 = UPSceneManager.Instance;
            UVar2 = this_00.CurrentSceneType;
            if ((UVar2) == (UPSceneManager.SceneType.Lobby))
            {
                pUVar3 = UIManager.Instance;
                pUVar3.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
                return;
            }
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Achievement);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Top/Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("achievement_btn_0001");
        pUVar4.text = pSVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_TimeLimited");
        pGVar7 = pTVar1.gameObject;
        pUVar8 = pGVar7.AddComponent<UI_QuestAchievement_TimeLimited>();
        this.HHJBHHCENOE = pUVar8;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Achievement");
        pGVar7 = pTVar1.gameObject;
        pUVar9 = pGVar7.AddComponent<UI_QuestAchievement_Achievement>();
        this.MLBIGBLMBLN = pUVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab1");
        pUVar10 = pTVar1.GetComponent<UIToggle>();
        this.ENHJGMOJLHP = pUVar10;
        pLVar11 = pUVar10.onChange;
        EventDelegate.Set(pLVar11, () =>
        {
            bool EHBAEIFKANF;
            UI_QuestAchievement_TimeLimited this_00;

            this_00 = this.HHJBHHCENOE;
            EHBAEIFKANF = this.ENHJGMOJLHP.value;
            this_00.SetVisible(EHBAEIFKANF);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab1/Background/Badge");
        pGVar7 = pTVar1.gameObject;
        this.MAAKNEDPEOM = pGVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab1/Checkmark/Badge");
        pGVar7 = pTVar1.gameObject;
        this.NKFHLOCGAMO = pGVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab2");
        pUVar10 = pTVar1.GetComponent<UIToggle>();
        this.MDLOJOPPILH = pUVar10;
        pLVar11 = pUVar10.onChange;
        EventDelegate.Set(pLVar11, () =>
        {
            bool EHBAEIFKANF;
            UI_QuestAchievement_Achievement this_00;

            this_00 = this.MLBIGBLMBLN;
            EHBAEIFKANF = this.MDLOJOPPILH.value;
            this_00.SetVisible(EHBAEIFKANF);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab2/Background/Badge");
        pGVar7 = pTVar1.gameObject;
        this.DIBEJMIFJCN = pGVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab2/Checkmark/Badge");
        pGVar7 = pTVar1.gameObject;
        this.FJJJAFPFFIK = pGVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab1/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("achievement_btn_0002");
        pUVar4.text = pSVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab1/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("achievement_btn_0002");
        pUVar4.text = pSVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab2/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("achievement_btn_0003");
        pUVar4.text = pSVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Tab/Btn_Tab2/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pUVar4.text = pTVar5.GetDescription("achievement_btn_0003");
        this.UpdateBadge();
        return;
    }


    public void Start()
    {
        bool bVar2;
        UIManager this_00;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
            MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
            this_01.ShowOtherType(MKIHBKGJBNC);
        }
        return;
    }


    public override void CustomBackFunction()
    {
        SceneType UVar2;
        UPSceneManager this_00;
        UIManager pUVar3;

        this_00 = UPSceneManager.Instance;
        UVar2 = this_00.CurrentSceneType;
        if ((UVar2) == (UPSceneManager.SceneType.Lobby))
        {
            pUVar3 = UIManager.Instance;
            pUVar3.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
            return;
        }
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Achievement);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        return;
    }


    public override void UpdateTarget()
    {
        LogClass.DebugLog("í??ì?¤í?¸ UI ê°±ì? ", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        this.UpdateContents();
        this.UpdateBadge();
        return;
    }

    public void UpdateBadge()
    {
        int iVar1;
        bool bVar2;
        int[] pIVar3;
        GameObject pOVar5;
        GameObject pGVar6;

        pIVar3 = Quest.Manager.GetArrayCountByWorkType();
        iVar1 = pIVar3[3];
        pOVar5 = this.MAAKNEDPEOM;
        bVar2 = pOVar5 != null;
        if (bVar2)
        {
            pGVar6 = this.MAAKNEDPEOM;
            bVar2 = (0) < (iVar1);
            UtilityClass.SetActiveSafe(pGVar6, bVar2);
            UtilityClass.SetActiveSafe(this.NKFHLOCGAMO, bVar2);
        }
        iVar1 = pIVar3[2];
        pOVar5 = this.DIBEJMIFJCN;
        bVar2 = pOVar5 != null;
        if (bVar2)
        {
            pGVar6 = this.DIBEJMIFJCN;
            bVar2 = (0) < (iVar1);
            UtilityClass.SetActiveSafe(pGVar6, bVar2);
            UtilityClass.SetActiveSafe(this.FJJJAFPFFIK, bVar2);
            return;
        }
        return;
    }

    public void UpdateContents()
    {
        bool bVar1;
        UIToggle pUVar2;

        pUVar2 = this.ENHJGMOJLHP;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            bVar1 = this.ENHJGMOJLHP.value;
            if (bVar1)
            {
                this.HHJBHHCENOE.UpdateContents();
            }
        }
        pUVar2 = this.MDLOJOPPILH;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            bVar1 = this.MDLOJOPPILH.value;
            if (bVar1)
            {
                this.MLBIGBLMBLN.UpdateContents();
                return;
            }
        }
        return;
    }

    public void Open(WorkType ANCPINIMGLI)
    {
        bool bVar1;
        UIToggle pUVar2;
        if ((ANCPINIMGLI) == (WorkType.Achievement))
        {
            pUVar2 = this.MDLOJOPPILH;
            bVar1 = pUVar2 != null;
            if (!(bVar1))
            {
                return;
            }
            pUVar2 = this.MDLOJOPPILH;
        }
        else
        {
            if ((ANCPINIMGLI) != (WorkType.TimeLimited))
            {
                return;
            }
            pUVar2 = this.ENHJGMOJLHP;
            bVar1 = pUVar2 != null;
            if (!(bVar1))
            {
                return;
            }
            pUVar2 = this.ENHJGMOJLHP;
        }
        if ((pUVar2) != (null))
        {
            pUVar2.startsActive = true;
            return;
        }
    }
}