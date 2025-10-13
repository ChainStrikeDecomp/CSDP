using System;

public class CheckContentsOpen : ICheckContentsOpen
{
    public bool IsFunctionLock(GameDefine.ECONTENTS_TYPE OMFLOJFMKNO)
    {
        throw new System.NotImplementedException();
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

    private bool IsOpenLegendLand()
    {
        throw new NotImplementedException();
    }
}