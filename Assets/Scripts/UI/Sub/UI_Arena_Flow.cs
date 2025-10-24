using System;
using UnityEngine;

public class UI_Arena_Flow : BaseSubUI
{
    private UiOpening POGDEGLFAIC;
    private UiStart ELPIPBLHNJO;
    private UiPick JNPOPLJDHFA;
    private Action LAIPLLNOMAB;
    private Action CHGEGLJINAL;
    private bool HAJPKMIPAFB;
    private WaitForSeconds MDOCIIDBKEE;

    public struct UiOpening
    {
        public GameObject mGoThis;
        public GameObject mGoFirstAtt_user;
        public GameObject mGoFirstAtt_enemy;
        public UILabel mLbName_user;
        public UILabel mLbBan_user;
        public UISprite mSpFlage_user;
        public UILabel mLbName_enemy;
        public UILabel mLbBan_enemy;
        public UISprite mSpFlage_enemy;
        public UIPlayTween mPt;
        public ParticleSystem[] mPss;
    }

    public struct UiPick
    {
        public GameObject mGoThis;
        public UIPlayTween mPtBase;
        public UIPlayTween mPtSub;
        public TweenFill mTf;
        public UILabel mLbTxt1;
        public UILabel mLbTxt2;
        public UIPlayTween mPtTxt_wait;
    }

    public struct UiStart
    {
        public GameObject mGoThis;
        public UIPlayTween mPt;
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject BGPFPBHEKJL;
        UiStart UVar3;
        UiPick UStack_b0;
        UiOpening UStack_78;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Opening/Group_Opening/Icon/Icon02");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        UStack_78 = this.GetUiOpening();
        this.POGDEGLFAIC = UStack_78;
        BGPFPBHEKJL = this.POGDEGLFAIC.mGoThis;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UVar3 = this.GetUiStart();
        this.ELPIPBLHNJO = UVar3;
        UtilityClass.SetActiveSafe(UVar3.mGoThis, false);
        UStack_b0 = this.GetUiPick();
        this.JNPOPLJDHFA = UStack_b0;
        UtilityClass.SetActiveSafe(this.JNPOPLJDHFA.mGoThis, false);
        return;
    }

    private UiPick GetUiPick()
    {
        throw new NotImplementedException();
    }

    private UiStart GetUiStart()
    {
        throw new NotImplementedException();
    }

    private UiOpening GetUiOpening()
    {
        throw new NotImplementedException();
    }

    public UI_Arena_Flow()
    {
        WaitForSeconds this_00;

        this_00 = new(1.5f);
        this.MDOCIIDBKEE = this_00;
    }
}