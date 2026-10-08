using System;
using static GameDefine;

public class CheckContentsOpen : ICheckContentsOpen
{
    public bool IsFunctionLock(GameDefine.ECONTENTS_TYPE OMFLOJFMKNO)
    {
        return false;
    }

    public bool IsOpenContents(GameDefine.ECONTENTS_TYPE OMFLOJFMKNO)
    {
        bool bVar2;
        UIManager this_00;
        UI_Char_Grow this_01;

        if ((OMFLOJFMKNO) != (GameDefine.ECONTENTS_TYPE.ULTIMATE_TRENSCENDENCE))
        {
            if ((OMFLOJFMKNO) != (GameDefine.ECONTENTS_TYPE.LEGEND_LAND))
            {
                return false;
            }
            if (!DebugOption.IsCheatOn)
            {
                bVar2 = IsOpenLegendLand();
                return bVar2;
            }
            return true;
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return false;
        }
        if ((this_01) != (null))
        {
            bVar2 = this_01.GetIsValidUltimate();
            return bVar2;
        }

        return false;
    }

    public bool IsOpenLegendLand()
    {
        string message;
        int DACPJPKFMAG;
        int iVar2;
        QuestAchievementObj auStack_60;

        iVar2 = -(1);
        DACPJPKFMAG = 0x93030;
        while (true)
        {
            var auStack_88 = Quest.Manager.Get(DACPJPKFMAG);
            auStack_60 = auStack_88;
            var uVar1 = Inlined.FUN_01b27ae4(auStack_60);
            if (uVar1)
            {
                break;
            }
            var auVar3 = Inlined.FUN_01b27b14(auStack_60);
            if (auVar3)
            {
                break;
            }
            iVar2 = (iVar2) + (1);
            DACPJPKFMAG = (DACPJPKFMAG) + (10);
            if ((3) < (iVar2))
            {
                return false;
            }
        }
        message = string.Format("quest cleared: {0}", auStack_60.mID);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        return true;
    }
}