using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static UI_TopInfo;
using static UPSceneManager;

[CanBack]
public class UI_MainQuest : BaseSubUI
{
    private UI_QuestAchievement_Quest IOHOHAOPPAM;

    public override void Awake()
    {
        UPResourceManager this_00;
        Transform pTVar1;
        UIButton pUVar2;
        UILabel this_02;
        TableManager this_03;
        string LNENGBAHBKI;
        GameObject this_04;
        UI_QuestAchievement_Quest this_05;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Top/Btn_Back");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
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
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_MainQuest);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Top/Label_Title");
        this_02 = pTVar1.GetComponent<UILabel>();
        this_03 = TableManager.Instance;
        LNENGBAHBKI = this_03.GetDescription("quest_txt_0001");
        this_02.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/Group_Quest");
        this_04 = pTVar1.gameObject;
        this_05 = this_04.AddComponent<UI_QuestAchievement_Quest>();
        this.IOHOHAOPPAM = this_05;
        this_05.SetVisible(true);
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
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_MainQuest);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        return;
    }

    public override void UpdateTarget()
    {
        bool bVar1;
        UI_QuestAchievement_Quest x;

        x = this.IOHOHAOPPAM;
        bVar1 = x != null;
        if (bVar1)
        {
            this.IOHOHAOPPAM.UpdateContents();
            return;
        }
        return;
    }
}