using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_QuestAchievement_Quest_Slot_Hidden : UI_QuestAchievement_Quest_Slot
{
    private GameObject NMKENJNFOME;
    private UIButton DGOGCAJJIGJ;
    private UISprite PHLKOKIHKLC;
    private UISprite ADPGKHJFOIO;
    private UILabel JCPLOBGOOGA;
    private UILabel DAMPALGIMAM;
    private UILabel EEGKJLNNKIN;
    private UILabel AANOLOCJADB;
    private UILabel AGHDJKNCMGF;
    private UILabel IMIAHLBLMCJ;

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        TableManager this_00;
        string LNENGBAHBKI;
        UIButton pUVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Bar_Hidden/Group_Reward/Group_Item");
        pGVar2 = pTVar1.gameObject;
        this.NMKENJNFOME = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JCPLOBGOOGA = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Textbox/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.DAMPALGIMAM = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Btn_Scenario/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.EEGKJLNNKIN = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Light/Portrait");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Label_chapter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AGHDJKNCMGF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Label_chapter/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IMIAHLBLMCJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Group_Item/Label_Item/Icon");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Group_Item/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AANOLOCJADB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Group_Item/Label_scenario");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("quest_btn_0008");
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Hidden/Group_Reward/Btn_Scenario");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.DGOGCAJJIGJ = pUVar5;
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickButton);
        this.EEGKJLNNKIN.text = String.Empty;
        pGVar2 = this.NMKENJNFOME;
        UtilityClass.SetActiveSafe(pGVar2, false);
        return;
    }

    public void ClickButton()
    {
        int iVar1;
        bool bVar2;
        TableManager this_00;
        string GKPINPJNDFO;

        iVar1 = this.KNMJKOEKELH.mID;
        bVar2 = Quest.Manager.IsComplete(iVar1);
        if (bVar2)
        {
            iVar1 = this.KNMJKOEKELH.mScenario_ID;
            Story.Manager.ShowDirect(iVar1, Story.Enum.MainType.Quest, null);
            return;
        }
        iVar1 = this.KNMJKOEKELH.mID;
        bVar2 = Quest.Manager.IsClear(iVar1);
        if (bVar2)
        {
            iVar1 = this.KNMJKOEKELH.mID;
            this_00 = TableManager.Instance;
            GKPINPJNDFO = this_00.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
            Quest.Manager.ReqReward(iVar1, GKPINPJNDFO);
            return;
        }
        return;
    }

    public virtual void EventHandler(int LNENGBAHBKI)
    {
        QuestMainStr GStack_70;

        GStack_70 = this.KNMJKOEKELH;
        this.SetData(GStack_70, this.BJKHOEDNLOB);
        return;
    }

    public UI_QuestAchievement_Quest_Slot_Hidden SetData(QuestMainStr HHHAAPFAKPI, UITable PGOLDJJCLBL)
    {
        ChapterIndex GKMBPABFCML;
        TableManager pTVar1;
        string pSVar2;
        GameObject BGPFPBHEKJL;
        UILabel pUVar3;
        int iStack_38;
        int iStack_34;

        this.KNMJKOEKELH = HHHAAPFAKPI;
        this.BJKHOEDNLOB = PGOLDJJCLBL;
        this.ADPGKHJFOIO.spriteName = this.KNMJKOEKELH.mIcon_Res;
        pUVar3 = this.DAMPALGIMAM;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(this.KNMJKOEKELH.mDescription);
        pUVar3.text = pSVar2;
        pUVar3 = this.AGHDJKNCMGF;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
        pUVar3.text = pSVar2;
        pUVar3 = this.IMIAHLBLMCJ;
        GKMBPABFCML = (ChapterIndex)this.KNMJKOEKELH.mChapter;
        iStack_34 = Quest.Manager.GetCompleteCount(GKMBPABFCML);
        iStack_38 = this.KNMJKOEKELH.mCondition_Value;
        pSVar2 = UtilityClass.StrFormat_1("{0} / {1}", iStack_34, iStack_38);
        pUVar3.text = pSVar2;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(this.KNMJKOEKELH.mTitle);
        this.JCPLOBGOOGA.text = pSVar2;
        BGPFPBHEKJL = this.DGOGCAJJIGJ.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.UpdateState();
        return this;
    }

    public void UpdateState()
    {
        int DACPJPKFMAG;
        bool uVar1;
        GameObject pGVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        string ppSVar3;
        UILabel this_01;

        DACPJPKFMAG = this.KNMJKOEKELH.mID;
        var auStack_80 = Quest.Manager.Get(DACPJPKFMAG);
        var auStack_50 = auStack_80;
        uVar1 = Inlined.FUN_01b27ae4(auStack_50);
        if (!uVar1)
        {
            uVar1 = Inlined.FUN_01b27b14(auStack_50);
            pGVar2 = this.NMKENJNFOME;
            if (!uVar1)
            {
                UtilityClass.SetActiveSafe(pGVar2, true);
                var iStack_54 = 0;
                this.GetRewardInfo(this.KNMJKOEKELH.mReward_ID, this.PHLKOKIHKLC, out iStack_54);
                this_01 = this.AANOLOCJADB;
                LNENGBAHBKI = UtilityClass.StrFormat("x {0}", iStack_54);
                this_01.text = LNENGBAHBKI;
                return;
            }
            pGVar2 = pGVar2.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.DGOGCAJJIGJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            this_01 = this.EEGKJLNNKIN;
            this_00 = TableManager.Instance;
            ppSVar3 = "quest_btn_0007";
        }
        else
        {
            pGVar2 = this.NMKENJNFOME.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.DGOGCAJJIGJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            this_01 = this.EEGKJLNNKIN;
            this_00 = TableManager.Instance;
            ppSVar3 = "quest_btn_0006";
        }
        LNENGBAHBKI = this_00.GetDescription(ppSVar3);
        this_01.text = LNENGBAHBKI;
        return;
    }
}