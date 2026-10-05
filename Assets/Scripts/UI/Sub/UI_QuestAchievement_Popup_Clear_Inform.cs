using Quest.Table;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_QuestAchievement_Popup_Clear_Inform : BaseSubUI
{
    private UILabel DDNLDGNMECP;
    private UILabel HFBGOCEAHLD;
    private UISprite ADPGKHJFOIO;
    private TweenPosition CMNJNAKDDFL;
    private int POBJMKBIGHN;

    public override void Awake()
    {
        TweenPosition pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UIButton pUVar5;
        TableManager pTVar7;
        string pSVar8;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.GetComponentInChildren<TweenPosition>();
        this.CMNJNAKDDFL = pTVar1;
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/ProgressText");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/CondText");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HFBGOCEAHLD = pUVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/BtnConfirmQuest");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ConfirmQuest);
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/BtnReward");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ReqReward);
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/BtnConfirmQuest/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("quest_btn_0004");
        pUVar3.text = pSVar8;
        pTVar2 = this.LOOBBJGDEEF.Find("Anchor/Root/BtnReward/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("quest_btn_0009");
        pUVar3.text = pSVar8;
        return;
    }


    public override void CustomBackFunction()
    {
        TweenPosition this_00;

        this.CMNJNAKDDFL.PlayReverse();
        this_00 = this.CMNJNAKDDFL;
        this_00.AddOnFinished(() =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            return;
        });
        return;
    }


    public void Show(int EPDJNLGKAGN)
    {
        bool bVar2;
        int BNIBFABJFMI;
        bool uVar3;
        TableManager pTVar4;
        string pSVar5;
        UILabel pUVar6;
        UISprite pUVar7;
        StoryRscTableStr GStack_128;

        this.POBJMKBIGHN = EPDJNLGKAGN;
        var auStack_a0 = Main.Get(EPDJNLGKAGN);
        uVar3 = Inlined.FUN_01b27ce8(auStack_a0);
        pSVar5 = auStack_a0.mIcon_Res;
        if (uVar3)
        {
            bVar2 = UIUtilityClass.IsAwaken(pSVar5);
            if (bVar2)
            {
                GStack_128 = Story.Manager.GetRsc(auStack_a0.mIcon_Res);
                pSVar5 = GStack_128.mAwakenCharRscID;
            }
            else
            {
                GStack_128 = Story.Manager.GetRsc(auStack_a0.mIcon_Res);
                pSVar5 = GStack_128.mNormalCharRscID;
            }
            bVar2 = string.IsNullOrEmpty(pSVar5);
            if (!(bVar2))
            {
                pTVar4 = TableManager.Instance;
                BNIBFABJFMI = pTVar4.GetCharacterResourceTabelID(pSVar5);
                if ((BNIBFABJFMI) != (0))
                {
                    pTVar4 = TableManager.Instance;
                    var GStack_128_1 = pTVar4.GetCharResourceTable(BNIBFABJFMI);
                    pUVar7 = this.ADPGKHJFOIO;
                    UIUtilityClass.SetSprite(GStack_128_1.mPortraitIngame, pUVar7);
                    pUVar7 = this.ADPGKHJFOIO;
                    pUVar7.MakePixelPerfect();
                }
            }
            pUVar6 = this.DDNLDGNMECP;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("quest_txt_0004");
            pUVar6.text = pSVar5;
            pUVar6 = this.HFBGOCEAHLD;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription(auStack_a0.mCondition_Desc);
            pUVar6.text = pSVar5;
            this.CMNJNAKDDFL.ResetToBeginning();
        }
        return;
    }

    public void ConfirmQuest()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar3;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar1)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        pUVar3 = UIManager.Instance;
        pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_MainQuest);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        return;
    }

    public void ReqReward()
    {
        int DACPJPKFMAG;
        string GKPINPJNDFO;

        this.Close();
        DACPJPKFMAG = this.POBJMKBIGHN;
        GKPINPJNDFO = this.HFBGOCEAHLD.text;
        Quest.Manager.ReqReward(DACPJPKFMAG, GKPINPJNDFO);
        return;
    }

    public void Close()
    {
        TweenPosition this_00;

        this.CMNJNAKDDFL.PlayReverse();
        this_00 = this.CMNJNAKDDFL;
        this_00.AddOnFinished(() =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            return;
        });
        return;
    }
}