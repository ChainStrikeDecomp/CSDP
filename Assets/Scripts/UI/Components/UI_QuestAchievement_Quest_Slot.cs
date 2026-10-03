using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_QuestAchievement_Quest_Slot : MonoBehaviour
{
    protected Transform LOOBBJGDEEF;
    protected UITable BJKHOEDNLOB;
    protected GameDefine.QuestMainStr KNMJKOEKELH;

    public enum State
    {
        Simple = 0,
        Detail = 1,
        Locked = 2,
        Clear = 4,
        Clear_Detail = 8
    }

    public virtual void Awake()
    {
        Transform pTVar1;
        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        return;
    }

    public void GetRewardInfo(int BBKMJKODOCB, UISprite AFGHGGHIJIN, out int IKNPJEDDCOB)
    {
        int iVar1;
        TableManager this_00;
        List<RewardTableStr> this_01;
        string message;
        RewardTableStr GStack_b8;
        RewardTableStr GStack_90;
        RewardTableStr GStack_68;
        UISprite pUStack_38;

        pUStack_38 = AFGHGGHIJIN;
        this_00 = TableManager.Instance;
        this_01 = this_00.GetRewardTable(BBKMJKODOCB);
        iVar1 = this_01.Count;
        if ((iVar1) == (0))
        {
            message = string.Concat("RewardTableì?? í?´ë?¹ ì ?ë³´ê°? ì??ë?¤ : ", this.KNMJKOEKELH.mReward_ID);
            LogClass.DebugLogError(message, null);
            IKNPJEDDCOB = 0;
        }
        else
        {
            GStack_68 = this_01[0];
            GStack_90 = this_01[0];
            UIUtilityClass.LoadUISpriteInfomationToReward(GStack_68.mType, GStack_90.mRewardID, pUStack_38);
            GStack_b8 = this_01[0];
            IKNPJEDDCOB = GStack_b8.mReward_value;
        }
        return;
    }

}