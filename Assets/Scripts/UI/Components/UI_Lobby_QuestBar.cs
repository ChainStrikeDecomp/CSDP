using System;
using UnityEngine;

public class UI_Lobby_QuestBar : MonoBehaviour
{
    private Transform LOGKECEGFMB;
    private GameObject CBHADDEHNFB;
    private TweenAlpha JAMDGKALGEG;
    private TweenPosition PIFONNEPLNJ;
    private UILabel FCPPDMNMEDH;
    private UILabel OFHFJKMEGHL;
    private GameObject BPGFFHKDKPG;
    private GameObject EGLOLEPFLHE;
    private GameDefine.QuestMainStr ODFCLDCFCHL;
    public static eSTATE QuestBarState;

    public enum eSTATE
    {
        DISABLE = 0,
        OPEN = 1,
        CLOSE = 2
    }

    static UI_Lobby_QuestBar()
    {
        QuestBarState = eSTATE.OPEN;
    }

    internal void Init(Transform EEEDHJHDAME)
    {
        throw new NotImplementedException();
    }

    internal void SetState(eSTATE IINBFAGPPKF)
    {
        throw new NotImplementedException();
    }

    public void SetAlpha(bool DBGHPIJENHO)
    {
        TweenAlpha this_00;
        if ((UI_Lobby_QuestBar.QuestBarState) == (0))
        {
            return;
        }
        this_00 = this.JAMDGKALGEG;
        if (DBGHPIJENHO)
        {
            this_00.PlayForward();
            return;
        }
        this_00.PlayReverse();
        return;
    }

    public void UpdateContents()
    {
        bool uVar1;
        eSTATE IINBFAGPPKF;

        uVar1 = Inlined.FUN_01b27ce8(this.ODFCLDCFCHL);
        if (!uVar1)
        {
            IINBFAGPPKF = UI_Lobby_QuestBar.eSTATE.DISABLE;
        }
        else
        {
            IINBFAGPPKF = UI_Lobby_QuestBar.QuestBarState;
        }
        this.SetState(IINBFAGPPKF);
        return;
    }

}