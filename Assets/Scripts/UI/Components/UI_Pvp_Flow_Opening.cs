using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Flow_Opening : MonoBehaviour
{
    private UiOpening POGDEGLFAIC;
    private Action LAIPLLNOMAB;
    private WaitForSeconds MDOCIIDBKEE;

    public struct UiOpening
    {
        public GameObject mGoThis;
        public GameObject mGoFirstAtt_user;
        public GameObject mGoFirstAtt_enemy;
        public UILabel mLbName_user;
        public UILabel mLbName_enemy;
        public UIPlayTween mPt;
        public ParticleSystem[] mPss;
    }

    public struct UiStart
    {
        public GameObject mGoThis;
        public UIPlayTween mPt;
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject BGPFPBHEKJL;
        UiOpening UStack_58;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Opening/Group_Opening/Icon/Icon02");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        UStack_58 = this.GetUiOpening();
        this.POGDEGLFAIC.mGoFirstAtt_user = UStack_58.mGoFirstAtt_user;
        this.POGDEGLFAIC.mGoThis = UStack_58.mGoThis;
        this.POGDEGLFAIC.mPss = UStack_58.mPss;
        this.POGDEGLFAIC.mPt = UStack_58.mPt;
        this.POGDEGLFAIC.mLbName_enemy = UStack_58.mLbName_enemy;
        this.POGDEGLFAIC.mLbName_user = UStack_58.mLbName_user;
        this.POGDEGLFAIC.mGoFirstAtt_enemy = UStack_58.mGoFirstAtt_enemy;
        BGPFPBHEKJL = this.POGDEGLFAIC.mGoThis;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public UI_Pvp_Flow_Opening()
    {
        WaitForSeconds this_00;

        this_00 = new(1.5f);
        this.MDOCIIDBKEE = this_00;
        return;
    }

    public UiOpening GetUiOpening()
    {
        Transform pTVar1;
        GameObject this_00;
        GameObject this_01;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        GameObject this_02;
        UILabel pUVar5;
        UIPlayTween pUVar6;
        ParticleSystem[] pSVar7;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        this_00 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Opening/Group_Player/First Attack");
        this_01 = pTVar1.gameObject;
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Lable_First Attack");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0046_long");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Opening/Group_Enemy/First Attack");
        this_02 = pTVar1.gameObject;
        pTVar1 = this_02.transform;
        pTVar1 = pTVar1.Find("Lable_First Attack");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0046_long");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Opening/Group_Player/Label_Name_Player");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Opening/Group_Enemy/Label_Name_Enemy");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar6 = this_00.GetComponent<UIPlayTween>();
        GKMEFHBPPKM = pUVar6.onFinished;;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            if ((this.LAIPLLNOMAB) != (null))
            {
                this.LAIPLLNOMAB.Invoke();
                return;
            }
            return;
        });
        pTVar1 = this_00.transform;
        pSVar7 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        var __return_storage_ptr__ = new UiOpening
        {
            mGoThis = this_00,
            mGoFirstAtt_user = this_01,
            mGoFirstAtt_enemy = this_02,
            mLbName_user = pUVar2,
            mLbName_enemy = pUVar5,
            mPt = pUVar6,
            mPss = pSVar7
        };
        return __return_storage_ptr__;
    }

    public void ShowOpening(Action BPENLPIJFMM)
    {
        TableManager this_00;
        GameInfo this_01;
        UserInfo this_02;
        PvPManager this_03;
        ParticleSystem[] ELMJBFKFDFN;
        GameObject BGPFPBHEKJL;
        UILabel pUVar1;
        UIPlayTween this_04;
        BattleListData GStack_470;
        UserInfoObj GStack_320;
        StageStr GStack_258;
        RoundTableStr GStack_160;
        StageStr GStack_138;

        BGPFPBHEKJL = this.POGDEGLFAIC.mGoThis;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_138 = this_01.CurrentStage;
        GStack_258 = GStack_138;
        GStack_160 = this_00.GetRoundTable(GStack_258, 0);
        UtilityClass.SetActiveSafe(this.POGDEGLFAIC.mGoFirstAtt_user, (GStack_160.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.USER_TURN);
        UtilityClass.SetActiveSafe(this.POGDEGLFAIC.mGoFirstAtt_enemy, (GStack_160.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.ENEMY_TURN);
        pUVar1 = this.POGDEGLFAIC.mLbName_user;
        this_02 = UserInfo.Instance;
        GStack_320 = this_02.UserInfoObj;
        pUVar1.text = GStack_320.mGameNickName;
        pUVar1 = this.POGDEGLFAIC.mLbName_enemy;
        this_03 = PvPManager.Instance;
        GStack_470 = this_03.mSelectedEnemyBattleList;
        pUVar1.text = GStack_470.mGameNickName;
        this_04 = this.POGDEGLFAIC.mPt;
        this_04.Play(true);
        ELMJBFKFDFN = this.POGDEGLFAIC.mPss;
        this.LAIPLLNOMAB = BPENLPIJFMM;
        this.PlayParticle(ELMJBFKFDFN);
        return;
    }

    public void PlayParticle(ParticleSystem[] ELMJBFKFDFN)
    {
        int uVar2;

        uVar2 = 0;
        while (true)
        {
            if ((ELMJBFKFDFN.Length) <= (uVar2))
            {
                return;
            }
            if ((ELMJBFKFDFN[uVar2]) == (null))
            {
                break;
            }
            ELMJBFKFDFN[uVar2].Play();
            uVar2 = (uVar2) + (1);
        }
    }
}