using static EventDelegate;
using static GameDefine;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UI_Ready_Overlap : BaseSubUI
{
    public enum eMessageType
    {
        OVERLAP_CHAR = 0,
        OVERLAP_DIRECTION = 1,
        FOLLOWING_DUNGEON_DIRECTION = 2,
        CUSTOM = 3
    }

    public void Init(UI_Ready_Overlap.eMessageType EODEHPPLFGM, string AHBJNFOEKMG)
    {
        GameInfo this_00;
        TableManager pTVar1;
        string pSVar2;
        object[] BHHJNHCDMPF;
        Transform pTVar3;
        UILabel this_01;
        UIPlayTween this_02;
        string ppSVar4;
        ChapterStr GStack_c8;
        int local_34;

        switch (EODEHPPLFGM)
        {
            case eMessageType.OVERLAP_CHAR:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Base/Label");
                this_01 = pTVar3.GetComponent<UILabel>();
                pTVar1 = TableManager.Instance;
                ppSVar4 = "battleready0047";
                break;
            case eMessageType.OVERLAP_DIRECTION:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Base/Label");
                this_01 = pTVar3.GetComponent<UILabel>();
                pTVar1 = TableManager.Instance;
                ppSVar4 = "battleready0027";
                break;
            case eMessageType.FOLLOWING_DUNGEON_DIRECTION:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Base/Label");
                this_01 = pTVar3.GetComponent<UILabel>();
                pTVar1 = TableManager.Instance;
                pSVar2 = pTVar1.GetDescription("battleready0027_1");
                BHHJNHCDMPF = Array.Empty<object>();
                AHBJNFOEKMG = UtilityClass.StrFormat(pSVar2, BHHJNHCDMPF);
                this_01.text = AHBJNFOEKMG;
                this_02 = this.GetComponent<UIPlayTween>();
                EventDelegate.Set(this_02.onFinished, () => UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Overlap));
                this_02.Play(true);
                return;
            case eMessageType.CUSTOM:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Base/Label");
                this_01 = pTVar3.GetComponent<UILabel>();
                this_01.text = AHBJNFOEKMG;
                this_02 = this.GetComponent<UIPlayTween>();
                EventDelegate.Set(this_02.onFinished, () => UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Overlap));
                this_02.Play(true);
                return;
            default:
                this_02 = this.GetComponent<UIPlayTween>();
                EventDelegate.Set(this_02.onFinished, () => UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Overlap));
                this_02.Play(true);
                return;
        }
        pSVar2 = pTVar1.GetDescription(ppSVar4);
        this_00 = GameInfo.Instance;
        GStack_c8 = this_00.CurrentChapter;
        local_34 = GStack_c8.mAdmission_char;
        AHBJNFOEKMG = UtilityClass.StrFormat(pSVar2, local_34);
        this_01.text = AHBJNFOEKMG;
        this_02 = this.GetComponent<UIPlayTween>();
        EventDelegate.Set(this_02.onFinished, () => UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Overlap));
        this_02.Play(true);
        return;
    }
}