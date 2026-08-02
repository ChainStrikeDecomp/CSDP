using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_RoundAni : MonoBehaviour
{
    private Start BMLIHKIJGII;
    private GuildWarStone PCDPEEMFJML;
    private Round PNEMAOGMCHC;
    private Wave HPHAJCNEJLC;
    private Action MCFJIPGEHJB;

    public enum eSTATE
    {
        STAGE = 0,
        ROUND = 1,
        WAVE = 2
    }

    public struct Start
    {
        public UIPlayTween mPt;
        public ParticleSystem mParticle;
        public UILabel mLbStageNum;
        public UILabel mLbStageName;
    }

    public struct GuildWarStone
    {
        public Animator mAnimator;
        public UILabel mLbGuildName;
        public UILabel mLbGuildUserName;
        public UI_GuildEmblem mGuildEmblem;
    }

    public struct Round
    {
        public UIPlayTween mPt;
        public UISprite mSpNumber;
    }

    public struct Wave
    {
        public UIPlayTween mPt;
        public UISprite mSpNumber;
        public UISprite mSpNumber1;
    }

    public void Init()
    {
        Vector3 value;
        Transform pTVar1;
        UIPlayTween pUVar2;
        GameObject pGVar3;
        UILabel pUVar5;
        UI_GuildEmblem pUVar6;
        UISprite pUVar7;
        UIPlayTween pUVar8;
        Vector3 VStack_60;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave/Wave");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave/Wave/Back Light");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave/Wave");
        pTVar1 = pTVar1.transform;
        VStack_60 = new(0.65f, 0.65f, 1.0f);
        value = VStack_60;
        pTVar1.localScale = value;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Start");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.BMLIHKIJGII.mPt = pUVar2;
        pGVar3 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pUVar8 = this.BMLIHKIJGII.mPt;
        EventDelegate.Set(pUVar8.onFinished, EndAni);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Start/Particle System");
        var pUVar2_ps = pTVar1.GetComponent<ParticleSystem>();
        this.BMLIHKIJGII.mParticle = pUVar2_ps;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Start/Label-stage");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.BMLIHKIJGII.mLbStageNum = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Stage-Start/Start");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.BMLIHKIJGII.mLbStageName = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Guildwar");
        var pUVar2_ani = pTVar1.GetComponent<Animator>();
        this.PCDPEEMFJML.mAnimator = pUVar2_ani;
        pGVar3 = pUVar2_ani.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Guildwar/Group_Object/UI_Battle_RoundAni_Label_Guild_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.PCDPEEMFJML.mLbGuildName = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Guildwar/Group_Object/UI_Battle_RoundAni_Label_Guild_User_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.PCDPEEMFJML.mLbGuildUserName = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Guildwar/Group_Object/Emblem");
        pGVar3 = pTVar1.gameObject;
        pUVar6 = pGVar3.AddComponent<UI_GuildEmblem>();
        this.PCDPEEMFJML.mGuildEmblem = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Round");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.PNEMAOGMCHC.mPt = pUVar2;
        pGVar3 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pUVar8 = this.PNEMAOGMCHC.mPt;
        EventDelegate.Set(pUVar8.onFinished, EndAni);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Round/Round/RoundNumber");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.PNEMAOGMCHC.mSpNumber = pUVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.HPHAJCNEJLC.mPt = pUVar2;
        pGVar3 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pUVar8 = this.HPHAJCNEJLC.mPt;
        EventDelegate.Set(pUVar8.onFinished, EndAni);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave/Wave/RoundNumber");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.HPHAJCNEJLC.mSpNumber = pUVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Wave/Wave/RoundNumber1");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.HPHAJCNEJLC.mSpNumber1 = pUVar7;
        return;
    }

    public void EndAni()
    {
        GameObject BGPFPBHEKJL;
        if ((this.MCFJIPGEHJB) != (null))
        {
            this.MCFJIPGEHJB.Invoke();
        }
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }


    public void Show(UI_Battle_RoundAni.eSTATE DJGCFHHJPLL, Action IFPABIPOPIC)
    {
        int uVar1;
        GuildEmblemObj ANOKFBIHBDN;
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar5;
        GameObject pGVar6;
        GameInfo pGVar7;
        GuildWarManager pGVar8;
        IEnumerator routine;
        Stage this_00;
        RealTimePvPManager pRVar10;
        TableManager pTVar11;
        string pSVar12;
        Animator this_01;
        UILabel pUVar13;
        UI_GuildEmblem this_02;
        UISprite pUVar14;
        UIPlayTween pUVar15;
        ParticleSystem this_03;
        StageStr local_200;
        OpponentGuardStone GStack_80;
        GuildBattleStepBattle local_108;
        SubTitle local_108_st;

        this.MCFJIPGEHJB = IFPABIPOPIC;
        pGVar6 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        if ((DJGCFHHJPLL) == (UI_Battle_RoundAni.eSTATE.WAVE))
        {
            pUVar15 = this.HPHAJCNEJLC.mPt;
            pGVar6 = pUVar15.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar15 = this.HPHAJCNEJLC.mPt;
            pUVar15.Play(true);
            this_00 = Stage.Instance;
            iVar4 = this_00.CurrentWaveIndex;
            pUVar14 = this.HPHAJCNEJLC.mSpNumber;
            uVar1 = (iVar4) + (1);
            if ((uVar1) < (10))
            {
                pSVar12 = UtilityClass.StrFormat("ui_in_round_num{0}", uVar1);
                pUVar14.spriteName = pSVar12;
                pUVar14 = this.HPHAJCNEJLC.mSpNumber1;
                pUVar14.spriteName = String.Empty;
                pUVar14 = this.HPHAJCNEJLC.mSpNumber1;
                bVar2 = false;
            }
            else
            {
                pSVar12 = UtilityClass.StrFormat("ui_in_round_num{0}", (uVar1) * (0.1f));
                pUVar14.spriteName = pSVar12;
                pUVar14 = this.HPHAJCNEJLC.mSpNumber1;
                pSVar12 = UtilityClass.StrFormat("ui_in_round_num{0}", (uVar1) % (10));
                pUVar14.spriteName = pSVar12;
                pUVar14 = this.HPHAJCNEJLC.mSpNumber1;
                bVar2 = true;
            }
            pUVar14.enabled = bVar2;
            return;
        }
        if ((DJGCFHHJPLL) == (UI_Battle_RoundAni.eSTATE.ROUND))
        {
            pUVar15 = this.PNEMAOGMCHC.mPt;
            pGVar6 = pUVar15.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar15 = this.PNEMAOGMCHC.mPt;
            if ((pUVar15) != (null))
            {
                pUVar15.Play(true);
                return;
            }
        }
        if ((DJGCFHHJPLL) != (UI_Battle_RoundAni.eSTATE.STAGE))
        {
            return;
        }
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == ESTAGE_TYPE.GUILD_WAR_STONE)
        {
            this_01 = this.PCDPEEMFJML.mAnimator;
            pGVar6 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar13 = this.PCDPEEMFJML.mLbGuildName;
            pGVar8 = GuildWarManager.Instance;
            var local_200_step = pGVar8.GetGuildBattleStepBattle();
            pUVar13.text = local_200_step.mTopBannerInfo.mOpponentGuildName;
            pUVar13 = this.PCDPEEMFJML.mLbGuildUserName;
            pGVar8 = GuildWarManager.Instance;
            if ((pGVar8) != (null))
            {
                GStack_80 = pGVar8.GetEnemyGuildWarStoneInfo();
                pUVar13.text = GStack_80.mGuardUserInfo.mNickName;
                this_02 = this.PCDPEEMFJML.mGuildEmblem;
                pGVar8 = GuildWarManager.Instance;
                if ((pGVar8) != (null))
                {
                    local_108 = pGVar8.GetGuildBattleStepBattle();
                    ANOKFBIHBDN = local_108.mTopBannerInfo.mOppenentGuildMark;
                    if ((this_02) != (null))
                    {
                        this_02.Set(ANOKFBIHBDN);
                        routine = this.CoroutineGuildWarStoneEnd();
                        this.StartCoroutine(routine);
                        return;
                    }
                }
            }
        }
        pUVar15 = this.BMLIHKIJGII.mPt;
        pGVar6 = pUVar15.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pUVar15 = this.BMLIHKIJGII.mPt;
        pUVar15.Play(true);
        this_03 = this.BMLIHKIJGII.mParticle;
        this_03.Play(true);
        pRVar10 = RealTimePvPManager.Instance;
        RVar5 = pRVar10.GetRealTimePvpState();
        if ((RVar5) != (RealTimePvPManager.EREALTIMEPVP_STATE.NONE))
        {
            pRVar10 = RealTimePvPManager.Instance;
            bVar2 = pRVar10.GetFriendShipBattle();
            if (bVar2)
            {
                pUVar13 = this.BMLIHKIJGII.mLbStageNum;
                pTVar11 = TableManager.Instance;
                pSVar12 = pTVar11.GetDescription("stage_name_03500");
                pUVar13.text = pSVar12;
                pTVar11 = TableManager.Instance;
                pGVar7 = GameInfo.Instance;
                local_200 = pGVar7.CurrentStage;
                local_108_st = pTVar11.GetSubTitle(local_200.mID);
                if (((local_108_st.mId) != (0)) && !string.IsNullOrEmpty(local_108_st.mDescription))
                {
                    pUVar13 = this.BMLIHKIJGII.mLbStageName;
                    pTVar11 = TableManager.Instance;
                    if ((pTVar11) != (null))
                    {
                        pSVar12 = pTVar11.GetDescription(local_108_st.mDescription);
                        if ((pUVar13) != (null))
                        {
                            pUVar13.text = pSVar12;
                            SoundHelper.Play(local_108_st.mVoiceSoundTableID, 0.0f);
                            return;
                        }
                    }
                }
                pUVar13 = this.BMLIHKIJGII.mLbStageName;
                pTVar11 = TableManager.Instance;
                if ((pTVar11) != (null))
                {
                    pSVar12 = pTVar11.GetDescription("battleready0035");
                    if ((pUVar13) != (null))
                    {
                        pUVar13.text = pSVar12;
                        return;
                    }
                }
            }
        }
        pUVar13 = this.BMLIHKIJGII.mLbStageNum;
        pGVar7 = GameInfo.Instance;
        var local_108_ch = pGVar7.CurrentChapter;
        pGVar7 = GameInfo.Instance;
        local_200 = pGVar7.CurrentStage;
        pSVar12 = UtilityClass.StrFormat("{0} {1}", local_108_ch.mTapNameStr, local_200.mStage_NameStr);
        pUVar13.text = pSVar12;
        pTVar11 = TableManager.Instance;
        pGVar7 = GameInfo.Instance;
        local_200 = pGVar7.CurrentStage;
        local_108_st = pTVar11.GetSubTitle(local_200.mID);
        if (((local_108_st.mId) != (0)) && !string.IsNullOrEmpty(local_108_st.mDescription))
        {
            pUVar13 = this.BMLIHKIJGII.mLbStageName;
            pTVar11 = TableManager.Instance;
            if ((pTVar11) != (null))
            {
                pSVar12 = pTVar11.GetDescription(local_108_st.mDescription);
                if ((pUVar13) != (null))
                {
                    pUVar13.text = pSVar12;
                    SoundHelper.Play(local_108_st.mVoiceSoundTableID, 0.0f);
                    return;
                }
            }
        }
        pUVar13 = this.BMLIHKIJGII.mLbStageName;
        pTVar11 = TableManager.Instance;
        if ((pTVar11) != (null))
        {
            pSVar12 = pTVar11.GetDescription("battleready0035");
            if ((pUVar13) != (null))
            {
                pUVar13.text = pSVar12;
                return;
            }
        }
    }

    public IEnumerator CoroutineGuildWarStoneEnd()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds this_00;
        UI_Battle_RoundAni this_01;
        Animator this_02;
        float seconds;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        this_01 = this;
        while(true) 
        { 
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.EndAni();
                bVar1 = false;
            }
            else
            {
                bVar1 = false;
                if ((DKPPOLODFOJ) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    this_02 = this_01.PCDPEEMFJML.mAnimator;
                    AStack_88 = this_02.GetCurrentAnimatorStateInfo(0);
                    AStack_60 = AStack_88;
                    seconds = Inlined.FUN_0160dcb8(AStack_60);
                    this_00 = new(seconds);
                    bVar1 = true;
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                }
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }
}