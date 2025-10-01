using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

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

    private void EndAni()
    {
        throw new NotImplementedException();
    }
}