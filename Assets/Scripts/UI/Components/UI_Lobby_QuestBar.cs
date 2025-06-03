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
}